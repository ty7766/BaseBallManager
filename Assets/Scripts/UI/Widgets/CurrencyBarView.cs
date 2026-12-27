using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 화면 상단 재화 표시 줄. 로비와 수급·육성 화면이 공유한다.
/// 화면마다 보여 줄 재화를 고른다 (로비는 뽑기권을 빼고, 뽑기 화면은 뽑기권만). 재화를 누르면 설명 창이 뜬다
/// </summary>
public class CurrencyBarView : UiWidgetBehaviour
{
    /// <summary>
    /// 줄 높이
    /// </summary>
    public const float BarHeight = 88f;

    /// <summary>
    /// 줄 너비 (좌우 여백 24)
    /// </summary>
    public const float BarWidth = 1032f;

    /// <summary>
    /// 뽑기권만 (뽑기 화면)
    /// </summary>
    public static readonly CurrencyType[] TicketsOnly =
    {
        CurrencyType.NormalTicket,
        CurrencyType.SignatureTicket
    };

    /// <summary>
    /// 뽑기권을 뺀 재화 (뽑기권은 뽑기 화면에서만 보여 준다)
    /// </summary>
    public static readonly CurrencyType[] WithoutTickets =
    {
        CurrencyType.Gold,
        CurrencyType.Point,
        CurrencyType.GoldenGlovePoint,
        CurrencyType.TrainCard
    };

    private const float DefaultIconSize = 44f;
    private const float DefaultFontSize = 28f;
    private const float IconGap = 10f;

    [SerializeField] private CurrencyType[] _shownTypes;
    [SerializeField] private Image[] _icons;
    [SerializeField] private float _iconSize;
    [SerializeField] private TextMeshProUGUI[] _amountTexts;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점). 고른 재화만 같은 너비로 나눠 놓는다. 위치 · 크기는 호출부가 정한다
    /// </summary>
    public static CurrencyBarView Bake(Transform parent, CurrencyType[] shownTypes, float width = BarWidth,
        float iconSize = DefaultIconSize, float fontSize = DefaultFontSize)
    {
        CurrencyBarView view = CreateNode<CurrencyBarView>(parent, "CurrencyBar");

        view.BuildWidget(shownTypes, width, iconSize, fontSize);

        return view;
    }

    /// <summary>
    /// 보유량을 다시 읽는다. 재화가 바뀔 수 있는 행동 뒤에 호출한다
    /// </summary>
    public void Refresh()
    {
        if (CurrencyManager.Instance == null)
            return;

        for (int i = 0; i < _shownTypes.Length; i++)
        {
            _amountTexts[i].text = FormatAmount(CurrencyManager.Instance.GetAmount(_shownTypes[i]));
            CenterContent(_icons[i].rectTransform, _amountTexts[i]);
        }
    }

    //아이콘과 숫자를 한 덩어리로 칸 가운데에 둔다. 숫자 자릿수가 달라져도 좌우 여백이 같다
    private void CenterContent(RectTransform icon, TextMeshProUGUI amountText)
    {
        float cellWidth = ((RectTransform)icon.parent).rect.width;
        float textWidth = Mathf.Min(amountText.GetPreferredValues(amountText.text).x, cellWidth - _iconSize - IconGap);
        float left = (cellWidth - _iconSize - IconGap - textWidth) * 0.5f;

        UiBuilder.PlaceMiddle(icon, left, 0f, _iconSize, _iconSize);
        UiBuilder.PlaceMiddle(amountText.rectTransform, left + _iconSize + IconGap, 0f, textWidth, _iconSize);
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget(CurrencyType[] shownTypes, float width, float iconSize, float fontSize)
    {
        _iconSize = iconSize;
        _shownTypes = (CurrencyType[])shownTypes.Clone();
        _icons = new Image[_shownTypes.Length];
        _amountTexts = new TextMeshProUGUI[_shownTypes.Length];

        Image background = UiBuilder.CreateImage(Root, "Background", UiPalette.BgLight,
            UiSprites.ButtonPrimary, Image.Type.Sliced);
        UiBuilder.Stretch(background.rectTransform, 0f, 0f, 0f, 0f);

        float cellWidth = width / _shownTypes.Length;

        for (int i = 0; i < _shownTypes.Length; i++)
        {
            RectTransform cell = UiBuilder.CreateRect(Root, "Cell");
            UiBuilder.Place(cell, i * cellWidth, 0f, cellWidth, BarHeight);
            CurrencyInfoTrigger.Attach(cell, _shownTypes[i]);

            _icons[i] = UiBuilder.CreateImage(cell, "Icon", Color.white, GetIconPath(_shownTypes[i]));
            _icons[i].preserveAspect = true;

            _amountTexts[i] = UiBuilder.CreateText(cell, "Amount", fontSize, UiPalette.ButtonPrimaryText);
            _amountTexts[i].fontStyle = FontStyles.Bold;
            CenterContent(_icons[i].rectTransform, _amountTexts[i]);
        }
    }

    //재화 아이콘 스프라이트 경로. 아이콘 없는 재화를 줄에 넣으면 베이크 때 알린다
    private static string GetIconPath(CurrencyType type)
    {
        return CurrencyIcons.GetPath(type) ?? throw new System.ArgumentException($"아이콘이 없는 재화: {type}");
    }

    //네 자리가 넘어가면 천 단위로 줄여 표기한다 (칸이 좁다)
    private static string FormatAmount(int amount)
    {
        if (amount < 10000)
            return amount.ToString();

        return (amount / 1000) + "k";
    }
}
