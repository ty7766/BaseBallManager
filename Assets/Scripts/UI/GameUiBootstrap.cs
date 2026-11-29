using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// 씬에 하나만 두는 UI 조립 진입점. 캔버스·입력·진행 드라이버를 만들어 흐름 제어기에 넘긴다
/// </summary>
public class GameUiBootstrap : MonoBehaviour
{
    /// <summary>
    /// 씬에 깔아 둔 캔버스의 이름. 에디터 도구와 런타임이 같은 이름을 본다
    /// </summary>
    public const string CanvasName = "GameCanvas";

    [SerializeField, Tooltip("씬에 미리 깔아 둔 UI 캔버스. 비워 두면 실행할 때 만든다")]
    private Canvas _sceneCanvas;

    [SerializeField, Tooltip("타석 하나를 보여주고 다음으로 넘어가기까지의 시간(초)")]
    private float _secondsPerAtBat = 1.2f;

    //캔버스 · 입력 · 진행 드라이버를 만들고 흐름 제어기에 넘긴다
    private void Start()
    {
        RectTransform canvasRoot = ResolveCanvas();

        EnsureEventSystem();

        GamePlaybackDriver driver = gameObject.AddComponent<GamePlaybackDriver>();

        driver.SetSecondsPerAtBat(_secondsPerAtBat);

        LiveGameController interruptController = gameObject.AddComponent<LiveGameController>();
        AppFlowController flow = gameObject.AddComponent<AppFlowController>();

        flow.Initialize(canvasRoot, driver, interruptController);
    }

    /// <summary>
    /// 1080×1920 기준 세로 고정 캔버스. 세로가 긴 기기는 아래로 더 보인다.
    /// 씬에 UI를 까는 에디터 도구도 같은 설정을 쓰도록 공유한다
    /// </summary>
    public static RectTransform CreateCanvas(string canvasName)
    {
        GameObject canvasObject = new GameObject(canvasName, typeof(RectTransform));
        Canvas canvas = canvasObject.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = UiBuilder.DesignSize;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0f;

        canvasObject.AddComponent<GraphicRaycaster>();

        return (RectTransform)canvasObject.transform;
    }

    //씬에 깔아 둔 캔버스를 쓰고, 없으면 그때 만든다
    private RectTransform ResolveCanvas()
    {
        if (_sceneCanvas != null)
            return (RectTransform)_sceneCanvas.transform;

        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
        {
            if (root.name != CanvasName)
                continue;

            Canvas found = root.GetComponent<Canvas>();

            if (found == null)
                continue;

            _sceneCanvas = found;

            return (RectTransform)found.transform;
        }

        return CreateCanvas(CanvasName);
    }

    //버튼 입력을 받으려면 EventSystem이 필요하다. 이 프로젝트는 새 입력 시스템을 쓴다
    private static void EnsureEventSystem()
    {
        if (EventSystem.current != null)
            return;

        GameObject eventSystemObject = new GameObject("EventSystem");

        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<InputSystemUIInputModule>();
    }
}
