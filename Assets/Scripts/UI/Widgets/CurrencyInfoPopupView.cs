using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 재화 설명 창. 아이콘 · 이름 · 보유량 아래에 쓰임새와 획득처를 적는다. 화면 아무 곳이나 누르면 닫힌다
/// </summary>
public class CurrencyInfoPopupView : BlurPopupView
{
    private const float WindowWidth = 880f;
    private const float Padding = 56f;
    private const float ContentWidth = WindowWidth - Padding * 2f;
    private const float IconTop = 52f;
    private const float IconSize = 128f;
    private const float NameLeft = Padding + IconSize + 36f;
    private const float NameWidth = WindowWidth - NameLeft - Padding;
    private const float NameHeight = 60f;
    private const float OwnedHeight = 44f;
    private const float DescriptionTop = IconTop + IconSize + 36f;
    private const float SectionGap = 32f;
    private const float DividerHeight = 3f;
    private const float LabelHeight = 40f;
    private const float LabelGap = 14f;
    private const float HintGap = 36f;
    private const float HintHeight = 34f;
    private const float HintBottom = 34f;
    private const float BodyFontSize = 32f;
    private const float SourceLineSpacing = 18f;

    private RectTransform _panel;
    private Image _icon;
    private TextMeshProUGUI _nameText;
    private TextMeshProUGUI _ownedText;
    private TextMeshProUGUI _descriptionText;
    private RectTransform _divider;
    private TextMeshProUGUI _sourceLabel;
    private TextMeshProUGUI _sourceText;
    private TextMeshProUGUI _hintText;

    /// <summary>
    /// 화면 위에 덮을 창을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static CurrencyInfoPopupView Create(Transform parent)
    {
        return CreateClosed<CurrencyInfoPopupView>(parent, "CurrencyInfoPopup");
    }

    /// <summary>
    /// 재화 하나의 설명을 채워 연다
    /// </summary>
    public void Show(CurrencyType type)
    {
        int owned = CurrencyManager.Instance == null ? 0 : CurrencyManager.Instance.GetAmount(type);

        _icon.sprite = UiSprites.Get(CurrencyIcons.GetPath(type));
        _nameText.text = CurrencyNames.Get(type);
        _ownedText.text = $"보유 {owned:N0}";
        _descriptionText.text = CurrencyGuide.GetDescription(type);
        _sourceText.text = CurrencyGuide.GetSources(type);

        LayoutBody();
        Open();
    }

    //창도 누름을 막지 않아 화면 전체가 닫기 버튼이다
    protected override RectTransform BuildWindow()
    {
        _panel = CreateCutWindow(WindowWidth, WindowWidth);
        _panel.GetComponent<Image>().raycastTarget = false;

        _icon = UiBuilder.CreateImage(_panel, "Icon", Color.white);
        _icon.preserveAspect = true;
        UiBuilder.Place(_icon.rectTransform, Padding, IconTop, IconSize, IconSize);

        _nameText = UiBuilder.CreateText(_panel, "Name", 46f, UiPalette.Text1);
        _nameText.fontStyle = FontStyles.Bold;
        UiBuilder.Place(_nameText.rectTransform, NameLeft, IconTop + 10f, NameWidth, NameHeight);

        _ownedText = UiBuilder.CreateText(_panel, "Owned", 32f, UiPalette.Text2);
        UiBuilder.Place(_ownedText.rectTransform, NameLeft, IconTop + 74f, NameWidth, OwnedHeight);

        _descriptionText = CreateBody("Description", UiPalette.Text1);

        Image divider = UiBuilder.CreateDivider(_panel, Padding, 0f, ContentWidth);
        divider.color = UiPalette.LineBorder;
        _divider = divider.rectTransform;
        _divider.sizeDelta = new Vector2(ContentWidth, DividerHeight);

        _sourceLabel = UiBuilder.CreateText(_panel, "SourceLabel", 30f, UiPalette.AccentGold);
        _sourceLabel.fontStyle = FontStyles.Bold;
        _sourceLabel.text = "획득처";

        _sourceText = CreateBody("Sources", UiPalette.Text1);
        _sourceText.lineSpacing = SourceLineSpacing;

        _hintText = UiBuilder.CreateText(_panel, "Hint", 24f, UiPalette.Text3, TextAlignmentOptions.Center);
        _hintText.text = "화면을 누르면 닫힙니다";

        return _panel;
    }

    //폭 안에서 줄을 바꾸는 본문 글자. 높이는 채운 뒤에 잰다
    private TextMeshProUGUI CreateBody(string name, Color color)
    {
        TextMeshProUGUI text = UiBuilder.CreateText(_panel, name, BodyFontSize, color, TextAlignmentOptions.TopLeft);

        text.textWrappingMode = TextWrappingModes.Normal;

        return text;
    }

    //글 길이에 맞춰 위에서부터 차례로 놓고 창 높이를 정한다
    private void LayoutBody()
    {
        float y = DescriptionTop;

        y += PlaceBody(_descriptionText, y) + SectionGap;
        _divider.anchoredPosition = new Vector2(_divider.anchoredPosition.x, -y);
        y += SectionGap;

        UiBuilder.Place(_sourceLabel.rectTransform, Padding, y, ContentWidth, LabelHeight);
        y += LabelHeight + LabelGap;
        y += PlaceBody(_sourceText, y) + HintGap;

        UiBuilder.Place(_hintText.rectTransform, Padding, y, ContentWidth, HintHeight);
        _panel.sizeDelta = new Vector2(WindowWidth, y + HintHeight + HintBottom);
    }

    //본문 하나를 놓고 차지한 높이를 돌려준다
    private static float PlaceBody(TextMeshProUGUI text, float y)
    {
        float height = Mathf.Ceil(text.GetPreferredValues(text.text, ContentWidth, float.PositiveInfinity).y);

        UiBuilder.Place(text.rectTransform, Padding, y, ContentWidth, height);

        return height;
    }
}
