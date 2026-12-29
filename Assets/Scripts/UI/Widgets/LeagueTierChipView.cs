using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 리그 선택 줄의 난이도 칸 하나. 난이도 숫자 아래에 경기 수를 쓰고, 잠겼으면 둘 대신 자물쇠를 보인다. 고른 칸은 흰 채움
/// </summary>
public class LeagueTierChipView : UiWidgetBehaviour
{
    private const float NumberFontSize = 64f;
    private const float CountFontSize = 26f;
    private const float LockSize = 60f;
    private const float FillAlpha = 0.92f;
    private const float LockedFillAlpha = 0.55f;

    /// <summary>
    /// 누르는 버튼. 프리팹에서 깨어난 화면이 핸들러를 다시 걸 때 쓴다
    /// </summary>
    public Button Button => _button;

    [SerializeField] private Button _button;
    [SerializeField] private Image _fill;
    [SerializeField] private Image _frame;
    [SerializeField] private Image _lock;
    [SerializeField] private TextMeshProUGUI _numberText;
    [SerializeField] private TextMeshProUGUI _countText;

    private bool _unlocked;

    /// <summary>
    /// 위젯을 조립한다. 위치 · 크기는 호출부가 정한다 (프리팹 베이크 시점)
    /// </summary>
    public static LeagueTierChipView Bake(Transform parent, int number, UnityAction onClick)
    {
        LeagueTierChipView view = CreateNode<LeagueTierChipView>(parent, "TierChip");

        view.BuildWidget(number, onClick);

        return view;
    }

    /// <summary>
    /// 경기 수와 잠김을 채운다. 잠긴 칸은 누를 수 없다
    /// </summary>
    public void Set(int gameCount, bool unlocked)
    {
        _unlocked = unlocked;
        _countText.text = $"{gameCount}경기";
        _button.interactable = unlocked;
        _lock.enabled = !unlocked;
        _numberText.enabled = unlocked;
        _countText.enabled = unlocked;

        SetSelected(false);
    }

    /// <summary>
    /// 고른 칸 표시
    /// </summary>
    public void SetSelected(bool selected)
    {
        _fill.color = selected
            ? UiPalette.ButtonPrimary
            : UiPalette.WithAlpha(_unlocked ? UiPalette.BgRow : UiPalette.BgApp, _unlocked ? FillAlpha : LockedFillAlpha);
        _frame.enabled = !selected;
        _numberText.color = selected ? UiPalette.ButtonPrimaryText : UiPalette.Text1;
        _countText.color = selected ? UiPalette.ButtonPrimaryText : UiPalette.Text2;
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget(int number, UnityAction onClick)
    {
        _fill = UiBuilder.CreateImage(Root, "Fill", UiPalette.BgRow, UiSprites.CutFill, Image.Type.Sliced);
        UiBuilder.Stretch(_fill.rectTransform, 0f, 0f, 0f, 0f);
        _fill.raycastTarget = true;

        _frame = UiBuilder.CreateImage(Root, "Frame", UiPalette.LineBorder, UiSprites.CutOutline, Image.Type.Sliced);
        UiBuilder.Stretch(_frame.rectTransform, 0f, 0f, 0f, 0f);

        _numberText = BroadcastPanel.CreateNumber(Root, "Number", NumberFontSize, UiPalette.Text1);
        PlaceCenter(_numberText.rectTransform, 18f, 76f);
        _numberText.text = NumberTexts.Get(number);

        _countText = UiBuilder.CreateText(Root, "GameCount", CountFontSize, UiPalette.Text2, TextAlignmentOptions.Center);
        PlaceCenter(_countText.rectTransform, -42f, 36f);

        _lock = UiBuilder.CreateImage(Root, "Lock", UiPalette.Text3, UiSprites.LockClosed);
        _lock.preserveAspect = true;
        PlaceCenter(_lock.rectTransform, 0f, LockSize);
        _lock.enabled = false;

        _button = gameObject.AddComponent<Button>();
        _button.targetGraphic = _fill;
        _button.transition = Selectable.Transition.None;
        gameObject.AddComponent<UiPressFeedback>();

        if (onClick != null)
            _button.onClick.AddListener(onClick);
    }

    //칸 폭을 채우고 세로 가운데에서 offsetY 만큼 올린 자리
    private static void PlaceCenter(RectTransform rect, float offsetY, float height)
    {
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, offsetY);
        rect.sizeDelta = new Vector2(0f, height);
    }
}
