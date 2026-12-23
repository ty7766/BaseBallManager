using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// GameSession을 타석 단위로 자동 전진시켜 실시간 관전을 만든다.
/// 일시정지는 예약이라 진행 중인 타석이 끝난 뒤에 멈춘다
/// </summary>
public class GamePlaybackDriver : MonoBehaviour
{
    /// <summary>
    /// 타석 로그 1건 추가. 같은 타석의 도루 로그보다 뒤에 온다
    /// </summary>
    public event Action<SimulationBatterLog> BatterLogAdded;

    /// <summary>
    /// 도루 로그 1건 추가. 타석 로그보다 먼저 온다
    /// </summary>
    public event Action<SimulationStealLog> StealLogAdded;

    /// <summary>
    /// 예약한 일시정지가 실제로 걸렸다. 교체 화면을 여는 시점이다
    /// </summary>
    public event Action Paused;

    /// <summary>
    /// 경기 종료. 박스스코어로 넘어가는 시점이다
    /// </summary>
    public event Action Finished;

    public GameSession Session { get; private set; }

    public bool IsPlaying => _loop != null;
    public bool IsPaused { get; private set; }

    /// <summary>
    /// 일시정지를 눌렀지만 아직 타석이 끝나지 않은 상태. 버튼의 중간 표시에 쓴다
    /// </summary>
    public bool IsPauseRequested { get; private set; }

    /// <summary>
    /// 지금 배속. 경기가 끝나도 유지된다
    /// </summary>
    public int SpeedMultiplier { get; private set; } = 1;

    //1배속에서 타석 하나를 보여 주는 시간(초)
    private float _secondsPerAtBat = 1.2f;
    private Coroutine _loop;

    /// <summary>
    /// 1배속 타석 간격을 바꾼다. 타석을 기다리는 중이어도 바로 적용된다
    /// </summary>
    public void SetSecondsPerAtBat(float seconds)
    {
        _secondsPerAtBat = Mathf.Max(0f, seconds);
    }

    /// <summary>
    /// 배속을 바꾼다. 타석을 기다리는 중이어도 바로 적용된다
    /// </summary>
    public bool SetSpeedMultiplier(int multiplier)
    {
        if (multiplier < 1)
        {
            Debug.LogWarning($"[GamePlaybackDriver]: 배속은 1 이상이어야 합니다 ({multiplier})");
            return false;
        }

        SpeedMultiplier = multiplier;
        return true;
    }

    /// <summary>
    /// 관전 시작. 이미 진행 중이거나 끝난 경기면 거절한다
    /// </summary>
    public bool Play(GameSession session)
    {
        if (session == null)
        {
            Debug.LogError("[GamePlaybackDriver]: 진행할 경기가 없습니다");
            return false;
        }

        if (IsPlaying)
        {
            Debug.LogWarning("[GamePlaybackDriver]: 이미 관전 중입니다");
            return false;
        }

        if (session.IsGameOver)
        {
            Debug.LogWarning("[GamePlaybackDriver]: 이미 끝난 경기입니다");
            return false;
        }

        Session = session;
        IsPaused = false;
        IsPauseRequested = false;
        _loop = StartCoroutine(PlayLoop());

        return true;
    }

    /// <summary>
    /// 일시정지 예약. 즉시 멈추지 않고 진행 중인 타석이 끝난 뒤에 멈춘다
    /// </summary>
    public bool RequestPause()
    {
        if (!IsPlaying || IsPaused || IsPauseRequested)
            return false;

        IsPauseRequested = true;
        return true;
    }

    /// <summary>
    /// 일시정지 해제
    /// </summary>
    public bool Resume()
    {
        if (!IsPaused)
            return false;

        IsPaused = false;
        return true;
    }

    /// <summary>
    /// 남은 타석을 화면에 흘리지 않고 끝까지 진행한 뒤 바로 경기 종료를 알린다. 예약한 일시정지는 버린다
    /// </summary>
    public bool SkipToEnd()
    {
        if (!IsPlaying || IsPaused)
            return false;

        StopCoroutine(_loop);

        while (Session.StepAtBat())
        {
        }

        EndPlayback();
        return true;
    }

    /// <summary>
    /// 관전만 중단한다. 경기 상태는 그대로 남아 이어서 재생할 수 있다
    /// </summary>
    public void Stop()
    {
        if (_loop != null)
            StopCoroutine(_loop);

        _loop = null;
        IsPaused = false;
        IsPauseRequested = false;
    }

    //타석을 하나씩 전진시키며 로그를 흘린다. 도중에 바뀐 배속이 바로 먹도록 보여 준 시간을 직접 잰다.
    //간격이 0이어도 타석마다 한 프레임은 쉰다 (경기가 Play 안에서 끝나 버리지 않게)
    private IEnumerator PlayLoop()
    {
        while (!Session.IsGameOver)
        {
            if (IsPaused)
            {
                yield return null;
                continue;
            }

            if (!Session.StepAtBat())
                break;

            PublishLastStep();

            float shownSeconds = 0f;

            do
            {
                yield return null;
                shownSeconds += Time.deltaTime * SpeedMultiplier;
            }
            while (shownSeconds < _secondsPerAtBat);

            ApplyPauseRequest();
        }

        EndPlayback();
    }

    //관전 상태를 비우고 경기 종료를 알린다
    private void EndPlayback()
    {
        _loop = null;
        IsPaused = false;
        IsPauseRequested = false;

        Finished?.Invoke();
    }

    //이번 타석에서 새로 생긴 로그를 화면 순서대로 내보낸다
    private void PublishLastStep()
    {
        IReadOnlyList<SimulationStealLog> stealLogs = Session.LastStepStealLogs;

        for (int i = 0; i < stealLogs.Count; i++)
            StealLogAdded?.Invoke(stealLogs[i]);

        if (Session.LastStepBatterLog != null)
            BatterLogAdded?.Invoke(Session.LastStepBatterLog);
    }

    //타석 경계에서만 실제로 멈춘다
    private void ApplyPauseRequest()
    {
        if (!IsPauseRequested)
            return;

        IsPauseRequested = false;
        IsPaused = true;

        Paused?.Invoke();
    }
}
