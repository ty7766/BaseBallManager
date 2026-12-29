using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 도감 진행도. 왼쪽에 얻은 장수 / 전체 장수, 오른쪽에 비율, 그 아래 막대
/// </summary>
public class CollectionProgressView : UiWidgetBehaviour
{
    /// <summary>
    /// 글자 줄까지 포함한 전체 높이
    /// </summary>
    public const float Height = TextHeight + TextGap + BarHeight;

    private const float TextHeight = 44f;
    private const float TextGap = 8f;
    private const float BarHeight = 20f;
    private const float FontSize = 34f;
    private const float PercentWidth = 130f;
    private const string TotalColorTag = "<color=#A9B4C5>";

    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _countText;
    [SerializeField] private TextMeshProUGUI _percentText;
    [SerializeField] private float _width;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static CollectionProgressView Bake(Transform parent, float width)
    {
        CollectionProgressView view = CreateNode<CollectionProgressView>(parent, "CollectionProgress");

        view.BuildWidget(width);

        return view;
    }

    /// <summary>
    /// 전체 total 장 중 collected 장을 얻었다. 비율은 다 모으기 전에 100% 로 보이지 않게 버림한다
    /// </summary>
    public void Show(int collected, int total)
    {
        float ratio = total > 0 ? (float)collected / total : 0f;
        string count = UiFontProvider.WrapCardFont($"{collected:N0} {TotalColorTag}/ {total:N0}</color>");

        _countText.text = $"획득 {count}";
        _percentText.text = UiFontProvider.WrapCardFont($"{Mathf.Floor(ratio * 1000f) * 0.1f:0.#}%");
        _fill.rectTransform.sizeDelta = new Vector2(_width * ratio, BarHeight);
    }

    //글자 줄 아래에 어두운 홈 → 흰 막대
    private void BuildWidget(float width)
    {
        _width = width;

        _countText = UiBuilder.CreateText(Root, "Count", FontSize, UiPalette.Text1);
        UiBuilder.Place(_countText.rectTransform, 0f, 0f, width - PercentWidth, TextHeight);

        _percentText = UiBuilder.CreateText(Root, "Percent", FontSize, UiPalette.AccentGold, TextAlignmentOptions.MidlineRight);
        UiBuilder.Place(_percentText.rectTransform, width - PercentWidth, 0f, PercentWidth, TextHeight);

        Image track = UiBuilder.CreateImage(Root, "Track", UiPalette.WithAlpha(UiPalette.Text1, 0.12f),
            UiSprites.ScrollHandle, Image.Type.Sliced);
        UiBuilder.Place(track.rectTransform, 0f, TextHeight + TextGap, width, BarHeight);

        _fill = UiBuilder.CreateImage(track.transform, "Fill", UiPalette.WithAlpha(UiPalette.Text1, 0.95f),
            UiSprites.ScrollHandle, Image.Type.Sliced);
        UiBuilder.Place(_fill.rectTransform, 0f, 0f, 0f, BarHeight);
    }
}
