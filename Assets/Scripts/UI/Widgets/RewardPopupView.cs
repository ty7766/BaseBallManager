using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 받은 재화를 알리는 가운데 흰 창. 화면 아무 곳이나 누르면 닫힌다.
/// 재화는 가로 한 줄로 나란히 — 아이콘 + "x 2,000"
/// </summary>
public class RewardPopupView : BlurPopupView
{
    private const int MaxLines = 4;
    private const float WindowWidth = 900f;
    private const float WindowCornerScale = 0.5f;
    private const float TitleTop = 36f;
    private const float TitleHeight = 48f;
    private const float RowTop = TitleTop + TitleHeight + 24f;
    private const float RowHeight = 64f;
    private const float IconSize = 56f;
    private const float IconTextGap = 10f;
    private const float ItemGap = 48f;
    private const float AmountFontSize = 34f;
    private const float HintTop = RowTop + RowHeight + 22f;
    private const float HintHeight = 32f;
    private const float WindowHeight = HintTop + HintHeight + 32f;

    protected override float BackdropShade => 0.7f;
    protected override float DimAlpha => 0.25f;

    private readonly List<Image> _lineIcons = new List<Image>(MaxLines);
    private readonly List<TextMeshProUGUI> _lineAmounts = new List<TextMeshProUGUI>(MaxLines);
    //줄마다 아이콘 + 글자 폭. 글자 폭 재기는 비싸서 열 때 한 번만 잰다
    private readonly float[] _itemWidths = new float[MaxLines];

    private TextMeshProUGUI _title;

    /// <summary>
    /// 화면 위에 덮을 팝업을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static RewardPopupView Create(Transform parent)
    {
        return CreateClosed<RewardPopupView>(parent, "RewardPopup");
    }

    /// <summary>
    /// 제목과 받은 재화로 연다. 0 인 줄은 빼고 보인다
    /// </summary>
    public void Show(string title, IReadOnlyList<RewardLine> lines)
    {
        _title.text = title;
        LayoutLines(lines);

        Open();
    }

    //가운데 흰 창 [제목 · 재화 줄들 · 닫기 안내]. 창은 누름을 막지 않아 화면 전체가 닫기 버튼이다
    protected override RectTransform BuildWindow()
    {
        Image panel = UiBuilder.CreateImage(Root, "Window", UiPalette.ButtonPrimary, UiSprites.ButtonPrimary, Image.Type.Sliced);
        panel.pixelsPerUnitMultiplier = WindowCornerScale;

        RectTransform window = PlaceCenter(panel.rectTransform, WindowWidth, WindowHeight);

        _title = UiBuilder.CreateText(window, "Title", 34f, UiPalette.ButtonPrimaryText, TextAlignmentOptions.Center);
        UiBuilder.Place(_title.rectTransform, 0f, TitleTop, WindowWidth, TitleHeight);

        for (int i = 0; i < MaxLines; i++)
            BuildItem(window);

        TextMeshProUGUI hint = UiBuilder.CreateText(window, "Hint", 22f, UiPalette.Text3, TextAlignmentOptions.Center);
        UiBuilder.Place(hint.rectTransform, 0f, HintTop, WindowWidth, HintHeight);
        hint.text = "화면을 누르면 닫힙니다";

        return window;
    }

    //아이콘 · x 수량 한 묶음. 가로 위치는 열 때 글자 폭을 재서 정한다
    private void BuildItem(RectTransform window)
    {
        Image icon = UiBuilder.CreateImage(window, "Icon", Color.white);
        TextMeshProUGUI amount = UiBuilder.CreateText(window, "Amount", AmountFontSize, UiPalette.ButtonPrimaryText);

        icon.preserveAspect = true;
        UiBuilder.Place(icon.rectTransform, 0f, RowTop + (RowHeight - IconSize) * 0.5f, IconSize, IconSize);
        UiBuilder.Place(amount.rectTransform, 0f, RowTop, 0f, RowHeight);

        _lineIcons.Add(icon);
        _lineAmounts.Add(amount);
    }

    //받은 것만 왼쪽부터 나란히 놓고 묶음 전체를 창 가운데로
    private void LayoutLines(IReadOnlyList<RewardLine> lines)
    {
        int used = 0;

        if (lines != null)
        {
            for (int i = 0; i < lines.Count && used < MaxLines; i++)
            {
                RewardLine line = lines[i];

                if (line.Amount <= 0)
                    continue;

                _lineIcons[used].sprite = UiSprites.Get(line.IconPath);
                _lineAmounts[used].text = $"x {line.Amount:N0}";
                _itemWidths[used] = MeasureItemWidth(used);
                used++;
            }
        }

        float rowWidth = 0f;

        for (int i = 0; i < used; i++)
            rowWidth += _itemWidths[i] + (i > 0 ? ItemGap : 0f);

        float left = (WindowWidth - rowWidth) * 0.5f;

        for (int i = 0; i < MaxLines; i++)
        {
            bool shown = i < used;

            _lineIcons[i].gameObject.SetActive(shown);
            _lineAmounts[i].gameObject.SetActive(shown);

            if (!shown)
                continue;

            float textWidth = _itemWidths[i] - IconSize - IconTextGap;
            RectTransform iconRect = _lineIcons[i].rectTransform;
            RectTransform amountRect = _lineAmounts[i].rectTransform;

            iconRect.anchoredPosition = new Vector2(left, iconRect.anchoredPosition.y);
            amountRect.anchoredPosition = new Vector2(left + IconSize + IconTextGap, amountRect.anchoredPosition.y);
            amountRect.sizeDelta = new Vector2(textWidth, RowHeight);
            left += _itemWidths[i] + ItemGap;
        }
    }

    //아이콘 + 간격 + 글자 폭
    private float MeasureItemWidth(int index)
    {
        return IconSize + IconTextGap + _lineAmounts[index].GetPreferredValues(_lineAmounts[index].text).x;
    }
}
