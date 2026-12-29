using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 큰 아이콘 + 숫자 + 이름 한 칸 (연속 경기의 승 · 패 · 무). 칸 높이가 늘어나도 내용은 세로 가운데에 머문다
/// </summary>
public class ResultCountTileView : UiWidgetBehaviour
{
    private const float IconLeft = 36f;
    private const float IconSize = 104f;
    private const float TextLeft = IconLeft + IconSize + 28f;
    private const float TextWidth = 150f;
    private const float CountSeconds = 0.6f;

    [SerializeField] private TextMeshProUGUI _countText;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점). 위치 · 크기는 호출부가 정한다
    /// </summary>
    public static ResultCountTileView Bake(Transform parent, string name, string label, string iconPath, Color iconColor)
    {
        ResultCountTileView view = CreateNode<ResultCountTileView>(parent, name);

        view.BuildWidget(label, iconPath, iconColor);

        return view;
    }

    /// <summary>
    /// 0 에서 count 까지 세며 채운다
    /// </summary>
    public void PlayCount(int count, float delay)
    {
        _countText.text = NumberTexts.Get(0);
        UiEffects.CountUp(_countText, 0, count, NumberTexts.Get, CountSeconds, delay);
    }

    //깎인 판 · 왼쪽 아이콘 · 오른쪽 숫자와 이름
    private void BuildWidget(string label, string iconPath, Color iconColor)
    {
        Image panel = BroadcastPanel.Create(Root, "Panel");
        UiBuilder.Stretch(panel.rectTransform, 0f, 0f, 0f, 0f);

        Image icon = UiBuilder.CreateImage(Root, "Icon", iconColor, iconPath);
        icon.preserveAspect = true;
        UiBuilder.PlaceMiddle(icon.rectTransform, IconLeft, 0f, IconSize, IconSize);

        _countText = BroadcastPanel.CreateNumber(Root, "Count", 76f, UiPalette.Text1, TextAlignmentOptions.MidlineLeft);
        UiBuilder.PlaceMiddle(_countText.rectTransform, TextLeft, 22f, TextWidth, 84f);

        TextMeshProUGUI labelText = UiBuilder.CreateText(Root, "Label", 34f, UiPalette.Text2);
        UiBuilder.PlaceMiddle(labelText.rectTransform, TextLeft, -42f, TextWidth, 44f);
        labelText.text = label;
    }
}
