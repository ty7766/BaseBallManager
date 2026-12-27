using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 라인업 화면의 보너스 버튼 하나 (카드 보너스 · 연도 보너스). 이름과 받는 능력치를 보이고, 누르면 자세한 창이 열린다
/// </summary>
public class LineUpBonusView : UiWidgetBehaviour
{
    private const float SideInset = 28f;
    private const float LabelWidth = 330f;
    private const float BonusWidth = 130f;

    public Button Button => _button;

    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _labelText;
    [SerializeField] private TextMeshProUGUI _bonusText;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점). 위치 · 크기는 호출부가 정한다
    /// </summary>
    public static LineUpBonusView Bake(Transform parent, string name)
    {
        LineUpBonusView view = CreateNode<LineUpBonusView>(parent, name);

        view.BuildWidget();

        return view;
    }

    /// <summary>
    /// 이름과 받는 능력치를 채운다. 받는 능력치가 있을 때만 숫자가 금색이다
    /// </summary>
    public void Set(string label, int statBonus)
    {
        _labelText.text = label;
        _bonusText.text = $"+{statBonus}";
        _bonusText.color = statBonus > 0 ? UiPalette.AccentGold : UiPalette.Text3;
    }

    //왼쪽에 이름, 오른쪽에 큰 능력치
    private void BuildWidget()
    {
        Image panel = UiBuilder.CreateImage(Root, "Panel", UiPalette.BgRow, UiSprites.ButtonNormalFill, Image.Type.Sliced);
        UiBuilder.Stretch(panel.rectTransform, 0f, 0f, 0f, 0f);
        panel.raycastTarget = true;

        _button = gameObject.AddComponent<Button>();
        _button.targetGraphic = panel;
        _button.transition = Selectable.Transition.None;
        gameObject.AddComponent<UiPressFeedback>();

        _labelText = UiBuilder.CreateText(Root, "Label", 34f, UiPalette.Text1);
        UiBuilder.PlaceMiddle(_labelText.rectTransform, SideInset, 0f, LabelWidth, 48f);

        _bonusText = BroadcastPanel.CreateNumber(Root, "Bonus", 48f, UiPalette.AccentGold, TextAlignmentOptions.MidlineRight);
        UiBuilder.PlaceMiddleRight(_bonusText.rectTransform, SideInset, 0f, BonusWidth, 60f);
    }
}
