using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 받은 재화를 알리는 가운데 흰 창. 화면 아무 곳이나 누르면 닫힌다.
/// 재화는 가로로 나란히 — 아이콘 + "x 2,000". 한 줄에 다 못 들어가면 다음 줄로 넘기고 창이 길어진다
/// </summary>
public class RewardPopupView : BlurPopupView
{
    private const int MaxLines = 12;
    private const float WindowWidth = 980f;
    private const float MaxRowWidth = WindowWidth - 32f;
    private const float WindowCornerScale = 0.5f;
    private const float TitleFontSize = 48f;
    private const float HintFontSize = 30f;
    private const float TitleTop = 48f;
    private const float TitleHeight = 64f;
    private const float RowTop = TitleTop + TitleHeight + 34f;
    private const float RowHeight = 84f;
    private const float IconSize = 76f;
    private const float IconTextGap = 14f;
    private const float ItemGap = 48f;
    private const float AmountFontSize = 48f;
    private const float RowGap = 12f;
    private const float HintGap = 34f;
    private const float HintHeight = 40f;
    private const float HintBottom = 40f;

    protected override float BackdropShade => 0.7f;
    protected override float DimAlpha => 0.25f;

    private readonly List<Image> _lineIcons = new List<Image>(MaxLines);
    private readonly List<TextMeshProUGUI> _lineAmounts = new List<TextMeshProUGUI>(MaxLines);
    //줄마다 아이콘 + 글자 폭. 글자 폭 재기는 비싸서 열 때 한 번만 잰다
    private readonly float[] _itemWidths = new float[MaxLines];

    private RectTransform _panel;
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

        RectTransform window = PlaceCenter(panel.rectTransform, WindowWidth, GetWindowHeight(1));
        _panel = window;

        _title = UiBuilder.CreateText(window, "Title", TitleFontSize, UiPalette.ButtonPrimaryText, TextAlignmentOptions.Center);
        _title.fontStyle = FontStyles.Bold;
        UiBuilder.Place(_title.rectTransform, 0f, TitleTop, WindowWidth, TitleHeight);

        for (int i = 0; i < MaxLines; i++)
            BuildItem(window);

        TextMeshProUGUI hint = UiBuilder.CreateText(window, "Hint", HintFontSize, UiPalette.TextOff, TextAlignmentOptions.Center);
        hint.rectTransform.anchorMin = hint.rectTransform.anchorMax = hint.rectTransform.pivot = new Vector2(0.5f, 0f);
        hint.rectTransform.anchoredPosition = new Vector2(0f, HintBottom);
        hint.rectTransform.sizeDelta = new Vector2(WindowWidth, HintHeight);
        hint.fontStyle = FontStyles.Bold;
        hint.text = "화면을 누르면 닫힙니다";

        return window;
    }

    //아이콘 · x 수량 한 묶음. 자리는 열 때 글자 폭을 재서 정한다
    private void BuildItem(RectTransform window)
    {
        Image icon = UiBuilder.CreateImage(window, "Icon", Color.white);
        TextMeshProUGUI amount = UiBuilder.CreateText(window, "Amount", AmountFontSize, UiPalette.ButtonPrimaryText);

        icon.preserveAspect = true;
        amount.fontStyle = FontStyles.Bold;

        _lineIcons.Add(icon);
        _lineAmounts.Add(amount);
    }

    //받은 것만 차례로 채우고, 줄 수에 맞춰 창 높이를 정한다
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

        for (int i = 0; i < MaxLines; i++)
        {
            _lineIcons[i].gameObject.SetActive(i < used);
            _lineAmounts[i].gameObject.SetActive(i < used);
        }

        int rowCount = 0;

        for (int start = 0; start < used; rowCount++)
            start = LayoutRow(rowCount, start, used);

        _panel.sizeDelta = new Vector2(WindowWidth, GetWindowHeight(Mathf.Max(1, rowCount)));
    }

    //start 부터 한 줄에 들어가는 만큼 나란히 놓고 묶음 전체를 창 가운데로. 다음 줄이 시작할 자리를 돌려준다
    private int LayoutRow(int row, int start, int used)
    {
        float rowWidth = _itemWidths[start];
        int end = start + 1;

        while (end < used && rowWidth + ItemGap + _itemWidths[end] <= MaxRowWidth)
        {
            rowWidth += ItemGap + _itemWidths[end];
            end++;
        }

        float left = (WindowWidth - rowWidth) * 0.5f;
        float top = RowTop + row * (RowHeight + RowGap);

        for (int i = start; i < end; i++)
        {
            float textWidth = _itemWidths[i] - IconSize - IconTextGap;

            UiBuilder.Place(_lineIcons[i].rectTransform, left, top + (RowHeight - IconSize) * 0.5f, IconSize, IconSize);
            UiBuilder.Place(_lineAmounts[i].rectTransform, left + IconSize + IconTextGap, top, textWidth, RowHeight);
            left += _itemWidths[i] + ItemGap;
        }

        return end;
    }

    //제목 · 재화 줄 · 닫기 안내를 담는 창 높이
    private static float GetWindowHeight(int rowCount)
    {
        return RowTop + rowCount * RowHeight + (rowCount - 1) * RowGap + HintGap + HintHeight + HintBottom;
    }

    //아이콘 + 간격 + 글자 폭
    private float MeasureItemWidth(int index)
    {
        return IconSize + IconTextGap + _lineAmounts[index].GetPreferredValues(_lineAmounts[index].text).x;
    }
}
