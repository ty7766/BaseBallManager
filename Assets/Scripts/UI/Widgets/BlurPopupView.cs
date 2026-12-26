using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 뒤 화면을 흐리게(ScreenBlur) 깔고 뜨는 팝업의 공통 부모. 열기 · 닫기 연출과 흐린 화면 텍스처 수명을 맡는다.
/// 창 밖 · 뒤로가기는 아무 일 없이 닫는다. 프리팹에 굽지 않고 런타임에만 만든다
/// </summary>
public abstract class BlurPopupView : UiWidgetBehaviour
{
    private const float FadeSeconds = 0.18f;

    /// <summary>
    /// 열려 있는가 (뒤로가기가 먼저 닫는다). 닫히는 중이면 false
    /// </summary>
    public bool IsOpen => gameObject.activeSelf && _group.blocksRaycasts;

    /// <summary>
    /// 흐린 뒤 화면의 밝기 (1 = 그대로)
    /// </summary>
    protected virtual float BackdropShade => 0.6f;

    /// <summary>
    /// 흐린 화면 위에 덧칠할 바탕색의 짙기
    /// </summary>
    protected virtual float DimAlpha => 0.4f;

    private CanvasGroup _group;
    private RawImage _backdrop;
    private RectTransform _window;
    private RenderTexture _blurTexture;
    private Coroutine _openRoutine;
    //나타나거나 사라지는 연출. 그 사이 다시 열면 끊어야 끝난 연출이 새로 연 창을 닫지 않는다
    private UiTween _fadeTween;

    private void OnDestroy()
    {
        ScreenBlur.Release(_blurTexture);
    }

    /// <summary>
    /// 흐리게 사라지며 닫는다
    /// </summary>
    public void Close()
    {
        if (!IsOpen)
            return;

        _group.blocksRaycasts = false;

        if (_openRoutine != null)
        {
            CloseImmediately();
            return;
        }

        UiAnimator.Cancel(_fadeTween);
        _fadeTween = UiAnimator.Play(FadeSeconds, t => _group.alpha = 1f - t, CloseImmediately, UiEase.Linear);
    }

    /// <summary>
    /// 바로 닫고 흐린 화면 텍스처를 돌려준다 (화면을 떠날 때)
    /// </summary>
    public void CloseImmediately()
    {
        if (_openRoutine != null)
        {
            StopCoroutine(_openRoutine);
            _openRoutine = null;
        }

        UiAnimator.Cancel(_fadeTween);
        _fadeTween = null;
        _backdrop.texture = null;
        ScreenBlur.Release(_blurTexture);
        _blurTexture = null;
        SetVisible(false);
        OnClosed();
    }

    /// <summary>
    /// 화면 위에 덮을 팝업을 만든다. 처음엔 닫혀 있다
    /// </summary>
    protected static T CreateClosed<T>(Transform parent, string name) where T : BlurPopupView
    {
        T popup = CreateNode<T>(parent, name);

        popup.BuildBackdrop();
        popup._window = popup.BuildWindow();
        popup.SetVisible(false);

        return popup;
    }

    /// <summary>
    /// 내용을 채운 뒤 부른다. 지금 화면을 찍고 나서 나타난다
    /// </summary>
    protected void Open()
    {
        UiAnimator.Cancel(_fadeTween);
        _fadeTween = null;

        Root.SetAsLastSibling();
        SetVisible(true);
        _group.alpha = 0f;
        _group.blocksRaycasts = true;

        if (_openRoutine != null)
            StopCoroutine(_openRoutine);

        _openRoutine = StartCoroutine(OpenAfterCapture());
    }

    /// <summary>
    /// 창 하나를 조립해 돌려준다 (흐린 배경은 이미 깔려 있다)
    /// </summary>
    protected abstract RectTransform BuildWindow();

    /// <summary>
    /// 창이 나타나는 연출
    /// </summary>
    protected virtual void PlayOpenEffect(RectTransform window)
    {
        UiEffects.Pop(window, 0.9f, 0.24f);
    }

    /// <summary>
    /// 완전히 닫힌 뒤 넘겨받은 동작 · 연출을 비우는 자리
    /// </summary>
    protected virtual void OnClosed()
    {
    }

    /// <summary>
    /// 화면 가운데에 두는 깎인 어두운 판 + 옅은 테두리
    /// </summary>
    protected RectTransform CreateCutWindow(float width, float height)
    {
        Image panel = BroadcastPanel.Create(Root, "Window");
        panel.raycastTarget = true;

        RectTransform window = PlaceCenter(panel.rectTransform, width, height);
        Image frame = UiBuilder.CreateImage(window, "Frame", UiPalette.LineBorder, UiSprites.CutOutline, Image.Type.Sliced);
        UiBuilder.Stretch(frame.rectTransform, 0f, 0f, 0f, 0f);

        return window;
    }

    /// <summary>
    /// 화면 한가운데에 놓는다
    /// </summary>
    protected static RectTransform PlaceCenter(RectTransform rect, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(width, height);

        return rect;
    }

    /// <summary>
    /// 창 위쪽 가운데 기준 배치. 피벗이 가운데라 크기 연출이 가운데를 축으로 일어난다
    /// </summary>
    protected static void PlaceTopCenter(RectTransform rect, float top, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, -(top + height * 0.5f));
        rect.sizeDelta = new Vector2(width, height);
    }

    /// <summary>
    /// 창 폭을 채우는 가운데 글자 한 줄
    /// </summary>
    protected static TextMeshProUGUI CreateCenterLine(RectTransform window, string name, float fontSize, Color color, float top, float height)
    {
        TextMeshProUGUI line = UiBuilder.CreateText(window, name, fontSize, color, TextAlignmentOptions.Center);
        PlaceTopCenter(line.rectTransform, top, window.sizeDelta.x, height);

        return line;
    }

    //이 프레임 화면에는 팝업이 투명하게 그려지므로 찍힌 그림엔 없다. 찍은 뒤 나타난다
    private IEnumerator OpenAfterCapture()
    {
        yield return new WaitForEndOfFrame();

        ScreenBlur.Release(_blurTexture);
        _blurTexture = ScreenBlur.Capture();
        _backdrop.texture = _blurTexture;
        _openRoutine = null;

        _fadeTween = UiEffects.FadeIn(_group, FadeSeconds);
        PlayOpenEffect(_window);
    }

    //흐린 화면 → 어둡게. 어두운 면 전체가 닫기 버튼이다
    private void BuildBackdrop()
    {
        UiBuilder.Stretch(Root, 0f, 0f, 0f, 0f);
        _group = gameObject.AddComponent<CanvasGroup>();

        RectTransform backdropRect = UiBuilder.CreateRect(Root, "Backdrop");
        UiBuilder.Stretch(backdropRect, 0f, 0f, 0f, 0f);
        _backdrop = backdropRect.gameObject.AddComponent<RawImage>();
        _backdrop.color = new Color(BackdropShade, BackdropShade, BackdropShade, 1f);
        _backdrop.raycastTarget = false;

        Image dim = UiBuilder.CreateImage(Root, "Dim", UiPalette.WithAlpha(UiPalette.BgApp, DimAlpha));
        UiBuilder.Stretch(dim.rectTransform, 0f, 0f, 0f, 0f);
        dim.raycastTarget = true;

        Button closeArea = dim.gameObject.AddComponent<Button>();
        closeArea.transition = Selectable.Transition.None;
        closeArea.onClick.AddListener(Close);
    }
}
