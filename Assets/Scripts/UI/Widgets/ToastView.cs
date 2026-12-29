using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 성공·실패를 알리는 짧은 안내. 매니저가 bool만 돌려주므로 결과를 화면에 알릴 창구가 필요하다
/// </summary>
public class ToastView
{
    private const float ShowSeconds = 2.2f;
    //화면 아래에서 띄워 두는 기본 높이
    private const float DefaultBottom = 300f;

    //뒤에 무엇이 있어도 글자가 읽히게 비치지 않는 붉은 바탕
    private static readonly Color FailureBackground = Color.Lerp(UiPalette.BgPanel, UiPalette.StateOut, 0.45f);

    private readonly RectTransform _root;
    private readonly float _restBottom;
    private readonly CanvasGroup _group;
    private readonly Image _background;
    private readonly TextMeshProUGUI _messageText;

    //진행 중인 등장 · 퇴장 연출. 새 안내가 오면 끊어야 사라지는 연출이 새 안내까지 끄지 않는다
    private UiTween _tween;
    private float _remainingSeconds;
    private bool _hiding;

    public ToastView(Transform parent, float restBottom = DefaultBottom)
    {
        _restBottom = restBottom;
        _root = UiBuilder.CreateRect(parent, "Toast");

        _root.anchorMin = new Vector2(0.5f, 0f);
        _root.anchorMax = new Vector2(0.5f, 0f);
        _root.pivot = new Vector2(0.5f, 0f);
        _root.anchoredPosition = new Vector2(0f, _restBottom);
        _root.sizeDelta = new Vector2(900f, 96f);

        _group = _root.gameObject.AddComponent<CanvasGroup>();

        _background = UiBuilder.CreateImage(_root, "Background", UiPalette.BgSelected,
            UiSprites.PanelSmall, Image.Type.Sliced);
        UiBuilder.Stretch(_background.rectTransform, 0f, 0f, 0f, 0f);

        _messageText = UiBuilder.CreateText(_root, "Message", 32f, UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Stretch(_messageText.rectTransform, 24f, 0f, 24f, 0f);

        _root.gameObject.SetActive(false);
    }

    /// <summary>
    /// 안내를 띄운다. 실패는 붉은 바탕으로 구분한다
    /// </summary>
    public void Show(string message, bool success = true)
    {
        if (string.IsNullOrEmpty(message))
            return;

        _messageText.text = message;
        _background.color = success ? UiPalette.BgSelected : FailureBackground;

        _remainingSeconds = ShowSeconds;
        _hiding = false;
        _root.gameObject.SetActive(true);
        _root.SetAsLastSibling();

        UiAnimator.Cancel(_tween);
        _root.anchoredPosition = new Vector2(0f, _restBottom);
        _tween = UiEffects.SlideUp(_root, _group, 40f, 0.24f);
    }

    /// <summary>
    /// 표시 시간을 깎는다. 흐름 제어기의 Update에서 매 프레임 호출한다
    /// </summary>
    public void Tick(float deltaSeconds)
    {
        if (_remainingSeconds <= 0f || _hiding)
            return;

        _remainingSeconds -= deltaSeconds;

        if (_remainingSeconds > 0f)
            return;

        _hiding = true;
        _tween = UiEffects.FadeOutAndHide(_group);
    }
}
