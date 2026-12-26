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

    //이만큼(인치) 움직여야 끌기로 본다. 기본값 10픽셀은 화면이 촘촘한 폰에서 너무 짧아 누르다 살짝 흔들려도 버튼이 눌리지 않는다
    private const float DragStartInches = 0.07f;

    [SerializeField, Tooltip("씬에 미리 깔아 둔 UI 캔버스. 비워 두면 실행할 때 만든다")]
    private Canvas _sceneCanvas;

    //캔버스 · 입력 · 진행 드라이버를 만들고 흐름 제어기에 넘긴다
    private void Start()
    {
        RectTransform canvasRoot = ResolveCanvas();

        EnsureEventSystem();
        FitDragThreshold();

        GamePlaybackDriver driver = gameObject.AddComponent<GamePlaybackDriver>();
        ConsecutiveGameDriver consecutiveDriver = gameObject.AddComponent<ConsecutiveGameDriver>();
        LiveGameController interruptController = gameObject.AddComponent<LiveGameController>();
        AppFlowController flow = gameObject.AddComponent<AppFlowController>();

        flow.Initialize(canvasRoot, driver, consecutiveDriver, interruptController);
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

    //끌기로 보는 거리를 화소 밀도에 맞춘다. 밀도를 모르는 기기(0)와 PC 는 기본값 그대로다
    private static void FitDragThreshold()
    {
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem != null)
            eventSystem.pixelDragThreshold = Mathf.Max(eventSystem.pixelDragThreshold, Mathf.RoundToInt(Screen.dpi * DragStartInches));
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
