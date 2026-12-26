using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 라인업 화면의 보너스 칸 하나 (팀 보너스 · 연도 보너스). 조건에 맞는 카드 수와 다음 단계까지 남은 장수, 받는 능력치를 보인다
/// </summary>
public class LineUpBonusView : UiWidgetBehaviour
{
    private const float SideInset = 24f;
    private const float TextWidth = 360f;
    private const float BonusWidth = 120f;

    /// <summary>
    /// 칸의 버튼. 누를 수 없는 칸이면 null
    /// </summary>
    public Button Button => _button;

    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _countText;
    [SerializeField] private TextMeshProUGUI _nextText;
    [SerializeField] private TextMeshProUGUI _bonusText;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점). 누를 수 있는 칸은 버튼처럼 밝게 깐다. 위치 · 크기는 호출부가 정한다
    /// </summary>
    public static LineUpBonusView Bake(Transform parent, string name, bool clickable)
    {
        LineUpBonusView view = CreateNode<LineUpBonusView>(parent, name);

        view.BuildWidget(clickable);

        return view;
    }

    /// <summary>
    /// 이름 · 카드 수 · 받는 능력치 · 다음 단계를 채운다
    /// </summary>
    public void SetStatus(string label, LineUpBonusStatus status)
    {
        _countText.text = $"{label} {status.CardCount}장";
        _nextText.text = DescribeNext(status);
        SetBonus(status.StatBonus);
    }

    /// <summary>
    /// 아직 아무것도 고르지 않은 칸으로 비운다
    /// </summary>
    public void SetEmpty(string label, string guide)
    {
        _countText.text = label;
        _nextText.text = guide;
        SetBonus(0);
    }

    /// <summary>
    /// "2장 더 넣으면 +3". 마지막 단계면 "가장 높은 단계"
    /// </summary>
    public static string DescribeNext(LineUpBonusStatus status)
    {
        return status.HasNextStep
            ? $"{status.NextStep.CardCount - status.CardCount}장 더 넣으면 +{status.NextStep.StatBonus}"
            : "가장 높은 단계";
    }

    //받는 능력치가 있을 때만 금색
    private void SetBonus(int statBonus)
    {
        _bonusText.text = $"+{statBonus}";
        _bonusText.color = statBonus > 0 ? UiPalette.AccentGold : UiPalette.Text3;
    }

    //왼쪽 두 줄(장수 · 다음 단계), 오른쪽에 큰 능력치
    private void BuildWidget(bool clickable)
    {
        Image panel = UiBuilder.CreateImage(Root, "Panel", clickable ? UiPalette.BgRow : UiPalette.BgPanel,
            UiSprites.ButtonNormalFill, Image.Type.Sliced);
        UiBuilder.Stretch(panel.rectTransform, 0f, 0f, 0f, 0f);

        if (clickable)
        {
            panel.raycastTarget = true;
            _button = gameObject.AddComponent<Button>();
            _button.targetGraphic = panel;
            _button.transition = Selectable.Transition.None;
            gameObject.AddComponent<UiPressFeedback>();
        }

        _countText = UiBuilder.CreateText(Root, "Count", 32f, UiPalette.Text1, TextAlignmentOptions.MidlineLeft);
        UiBuilder.PlaceMiddle(_countText.rectTransform, SideInset, 18f, TextWidth, 42f);

        _nextText = UiBuilder.CreateText(Root, "Next", 25f, UiPalette.Text2, TextAlignmentOptions.MidlineLeft);
        UiBuilder.PlaceMiddle(_nextText.rectTransform, SideInset, -20f, TextWidth, 34f);

        _bonusText = UiBuilder.CreateText(Root, "Bonus", 46f, UiPalette.AccentGold, TextAlignmentOptions.MidlineRight);
        _bonusText.fontStyle = FontStyles.Bold;
        UiBuilder.PlaceMiddleRight(_bonusText.rectTransform, SideInset, 0f, BonusWidth, 60f);
    }
}
