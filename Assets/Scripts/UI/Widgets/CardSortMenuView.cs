using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 정렬 기준 목록. 정렬 버튼 바로 아래에 펼쳐지고, 하나를 누르면 바로 적용하고 닫힌다. 바깥을 누르면 그냥 닫힌다
/// </summary>
public class CardSortMenuView : UiWidgetBehaviour
{
    private const float RowHeight = 80f;
    private const float Padding = 8f;
    private const float AnchorGap = 8f;
    private const float LabelLeft = 32f;
    private const float DimAlpha = 0.45f;

    private static readonly Vector3[] Corners = new Vector3[4];

    private readonly List<Row> _rows = new List<Row>(8);

    private CanvasGroup _fade;
    private RectTransform _panel;
    private Action<CardSortKey> _onSelected;

    /// <summary>
    /// 화면 위에 덮을 목록을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static CardSortMenuView Create(Transform parent, IReadOnlyList<CardSortKey> keys, Action<CardSortKey> onSelected)
    {
        CardSortMenuView menu = CreateNode<CardSortMenuView>(parent, "CardSortMenu");

        menu._onSelected = onSelected;
        menu.BuildMenu(keys);
        menu.SetVisible(false);

        return menu;
    }

    /// <summary>
    /// anchor(정렬 버튼) 바로 아래에 펼친다. 지금 기준은 밝게 칠한다
    /// </summary>
    public void Open(RectTransform anchor, CardSortKey current)
    {
        Root.SetAsLastSibling();
        SetVisible(true);

        foreach (Row row in _rows)
            PaintRow(row, row.Key == current);

        anchor.GetWorldCorners(Corners);
        _panel.position = Corners[0];
        _panel.anchoredPosition += new Vector2(0f, -AnchorGap);

        UiEffects.FadeIn(_fade, 0.12f);
    }

    /// <summary>
    /// 고르지 않고 닫는다
    /// </summary>
    public void Close()
    {
        SetVisible(false);
    }

    //Dim(누르면 닫힘) > Panel > 기준마다 한 줄
    private void BuildMenu(IReadOnlyList<CardSortKey> keys)
    {
        UiBuilder.Stretch(Root, 0f, 0f, 0f, 0f);
        _fade = gameObject.AddComponent<CanvasGroup>();

        Image dim = UiBuilder.CreateImage(Root, "Dim", UiPalette.WithAlpha(UiPalette.BgApp, DimAlpha));
        UiBuilder.Stretch(dim.rectTransform, 0f, 0f, 0f, 0f);
        dim.raycastTarget = true;

        Button dimButton = dim.gameObject.AddComponent<Button>();
        dimButton.transition = Selectable.Transition.None;
        dimButton.onClick.AddListener(Close);

        Image panel = UiBuilder.CreateImage(Root, "Panel", UiPalette.BgPanel, UiSprites.PanelLarge, Image.Type.Sliced);
        panel.raycastTarget = true;
        _panel = UiBuilder.Place(panel.rectTransform, 0f, 0f, CardSortButtonView.ButtonWidth,
            keys.Count * RowHeight + Padding * 2f);

        for (int i = 0; i < keys.Count; i++)
            AddRow(keys[i], Padding + i * RowHeight);
    }

    //기준 한 줄. 누르면 닫고 고른 기준을 넘긴다
    private void AddRow(CardSortKey key, float top)
    {
        Button button = UiBuilder.CreateButton(_panel, "SortOption", CardSortButtonView.GetLabel(key), 32f, true,
            () => Select(key), out TextMeshProUGUI label);

        UiBuilder.Place((RectTransform)button.transform, Padding, top, CardSortButtonView.ButtonWidth - Padding * 2f, RowHeight);
        UiBuilder.Stretch(label.rectTransform, LabelLeft, 0f, 0f, 0f);
        label.alignment = TextAlignmentOptions.MidlineLeft;
        _rows.Add(new Row(key, button.targetGraphic, label));
    }

    //고른 줄만 흰 바탕에 진한 글자. 나머지는 바탕 없이 글자만
    private static void PaintRow(Row row, bool selected)
    {
        row.Background.color = selected ? UiPalette.ButtonPrimary : UiPalette.WithAlpha(UiPalette.ButtonPrimary, 0f);
        row.Label.color = selected ? UiPalette.ButtonPrimaryText : UiPalette.Text1;
        row.Label.fontStyle = selected ? FontStyles.Bold : FontStyles.Normal;
    }

    //닫은 뒤에 넘긴다. 목록을 다시 그리는 동안 메뉴가 남아 보이지 않게
    private void Select(CardSortKey key)
    {
        Close();
        _onSelected?.Invoke(key);
    }

    //기준 한 줄의 바탕 · 글자
    private readonly struct Row
    {
        public readonly CardSortKey Key;
        public readonly Graphic Background;
        public readonly TextMeshProUGUI Label;

        public Row(CardSortKey key, Graphic background, TextMeshProUGUI label)
        {
            Key = key;
            Background = background;
            Label = label;
        }
    }
}
