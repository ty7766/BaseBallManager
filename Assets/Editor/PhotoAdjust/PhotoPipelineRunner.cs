using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

/// <summary>
/// 사진 스크립트(PhotoPipeline/build_photos.py)를 뒤에서 한 번에 하나씩 돌린다.
/// 저장은 줄을 세워 모두 끝내고, 누끼 요청은 마지막 한 장만 남긴다. 창을 닫아도 저장은 계속된다
/// </summary>
[InitializeOnLoad]
public static class PhotoPipelineRunner
{
    /// <summary>
    /// 누끼가 준비되거나 실패했다 (사진 키, 실패 이유 — 성공이면 null)
    /// </summary>
    public static event Action<string, string> CutoutFinished;

    /// <summary>
    /// 저장이 끝나거나 실패했다 (사진 키, 실패 이유 — 성공이면 null)
    /// </summary>
    public static event Action<string, string> SaveFinished;

    /// <summary>
    /// 사진 작업 폴더 (저장소의 PhotoPipeline)
    /// </summary>
    public static string PipelineFolder => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "PhotoPipeline");

    private const string PythonCommand = "python";
    private const string ScriptName = "build_photos.py";
    //목록을 빠르게 넘길 때 지나치는 선수마다 파이썬을 띄우지 않도록 잠깐 기다린다
    private const double CutoutDelaySeconds = 0.4;
    private const string PhotoAssetFormat = "Assets/Resources/Photos/{0}.png";
    private const string ThumbAssetFormat = "Assets/Resources/Photos/Thumb/{0}.png";

    private static readonly Queue<Job> SaveQueue = new Queue<Job>();
    private static Job _running;
    private static Job _cutoutRequest;
    private static double _cutoutStartTime;

    static PhotoPipelineRunner()
    {
        EditorApplication.update += Poll;
        AssemblyReloadEvents.beforeAssemblyReload += FinishSaves;
        EditorApplication.quitting += FinishSaves;
    }

    /// <summary>
    /// 틀에 맞춰 자르기 전 누끼를 준비하게 한다. 먼저 부탁한 다른 선수 누끼는 그만둔다
    /// </summary>
    public static void RequestCutout(string photoKey)
    {
        CancelCutout();
        _cutoutRequest = new Job(photoKey, false, $"--cutout \"{photoKey}\"");
        _cutoutStartTime = EditorApplication.timeSinceStartup + CutoutDelaySeconds;
    }

    /// <summary>
    /// 누끼 요청을 거둔다
    /// </summary>
    public static void CancelCutout()
    {
        _cutoutRequest = null;

        if (_running == null || _running.IsSave)
            return;

        _running.Kill();
        _running = null;
    }

    /// <summary>
    /// 옮긴 자리를 조정표에 적고, 그 자리로 자른 사진을 게임 폴더에 넣게 한다
    /// </summary>
    public static void RequestSave(string photoKey, PhotoPlacement placement)
    {
        string arguments = string.Format(CultureInfo.InvariantCulture, "--move \"{0}\" {1:0.#####} {2:0.#####} {3:0.#####}",
            photoKey, placement.Zoom, placement.Offset.x, placement.Offset.y);

        SaveQueue.Enqueue(new Job(photoKey, true, arguments));
    }

    /// <summary>
    /// 이 사진을 저장하는 중이거나 저장하려고 기다리는 중인지
    /// </summary>
    public static bool IsSaving(string photoKey)
    {
        if (_running != null && _running.IsSave && _running.PhotoKey == photoKey)
            return true;

        foreach (Job job in SaveQueue)
        {
            if (job.PhotoKey == photoKey)
                return true;
        }

        return false;
    }

    //끝난 작업을 알리고 다음 작업을 건다. 저장이 누끼보다 먼저다
    private static void Poll()
    {
        if (_running != null)
        {
            if (!_running.HasExited)
                return;

            Job finished = _running;

            _running = null;
            Finish(finished);
        }

        if (_running != null)
            return;

        if (SaveQueue.Count > 0)
        {
            Launch(SaveQueue.Dequeue());
        }
        else if (_cutoutRequest != null && EditorApplication.timeSinceStartup >= _cutoutStartTime)
        {
            Job request = _cutoutRequest;

            _cutoutRequest = null;
            Launch(request);
        }
    }

    //파이썬을 띄운다. 못 띄우면 바로 실패로 알린다
    private static void Launch(Job job)
    {
        if (job.TryStart())
            _running = job;
        else
            Finish(job);
    }

    //저장한 사진은 바로 다시 읽어 들이고, 부탁한 쪽에 결과를 알린다
    private static void Finish(Job job)
    {
        string error = job.GetError();

        if (error != null)
            Debug.LogWarning($"[PhotoPipelineRunner]: '{job.PhotoKey}' 작업에 실패했습니다 — {error}\n{job.Log}");

        if (!job.IsSave)
        {
            CutoutFinished?.Invoke(job.PhotoKey, error);
            return;
        }

        if (error == null)
        {
            AssetDatabase.ImportAsset(string.Format(PhotoAssetFormat, job.PhotoKey));
            AssetDatabase.ImportAsset(string.Format(ThumbAssetFormat, job.PhotoKey));
        }

        SaveFinished?.Invoke(job.PhotoKey, error);
    }

    //스크립트 재컴파일 · 플레이 시작 · 에디터 종료로 이 클래스가 사라지기 전에 남은 저장을 마친다
    private static void FinishSaves()
    {
        CancelCutout();

        if (_running != null)
            _running.WaitForExit();

        while (SaveQueue.Count > 0)
        {
            Job job = SaveQueue.Dequeue();

            if (job.TryStart())
                job.WaitForExit();
        }
    }

    /// <summary>
    /// 스크립트 실행 1번
    /// </summary>
    private sealed class Job
    {
        public string PhotoKey { get; }
        public bool IsSave { get; }
        public bool HasExited => _process.HasExited;

        /// <summary>
        /// 스크립트가 찍은 글 전체
        /// </summary>
        public string Log
        {
            get
            {
                lock (_log)
                    return _log.ToString();
            }
        }

        private readonly string _arguments;
        private readonly StringBuilder _log = new StringBuilder();
        private Process _process;
        private string _launchError;

        public Job(string photoKey, bool isSave, string arguments)
        {
            PhotoKey = photoKey;
            IsSave = isSave;
            _arguments = arguments;
        }

        /// <summary>
        /// 파이썬을 창 없이 띄운다. 파이썬이 없으면 false
        /// </summary>
        public bool TryStart()
        {
            ProcessStartInfo info = new ProcessStartInfo(PythonCommand, $"{ScriptName} {_arguments}")
            {
                WorkingDirectory = PipelineFolder,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            info.EnvironmentVariables["PYTHONUTF8"] = "1";

            try
            {
                _process = new Process { StartInfo = info };
                _process.OutputDataReceived += OnOutput;
                _process.ErrorDataReceived += OnOutput;
                _process.Start();
                _process.BeginOutputReadLine();
                _process.BeginErrorReadLine();

                return true;
            }
            catch (Win32Exception exception)
            {
                _launchError = $"파이썬을 실행할 수 없습니다 ({exception.Message})";

                return false;
            }
        }

        /// <summary>
        /// 끝날 때까지 기다린다
        /// </summary>
        public void WaitForExit()
        {
            _process.WaitForExit();
        }

        /// <summary>
        /// 결과가 필요 없어진 실행을 멈춘다
        /// </summary>
        public void Kill()
        {
            if (!_process.HasExited)
                _process.Kill();

            _process.Dispose();
        }

        /// <summary>
        /// 실패 이유 한 줄. 성공이면 null
        /// </summary>
        public string GetError()
        {
            if (_launchError != null)
                return _launchError;

            WaitForExit();

            if (_process.ExitCode == 0)
                return null;

            string[] lines = Log.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            return lines.Length > 0 ? lines[lines.Length - 1].Trim() : $"종료 코드 {_process.ExitCode}";
        }

        //다른 스레드에서 불린다
        private void OnOutput(object sender, DataReceivedEventArgs received)
        {
            if (string.IsNullOrEmpty(received.Data))
                return;

            lock (_log)
                _log.AppendLine(received.Data);
        }
    }
}
