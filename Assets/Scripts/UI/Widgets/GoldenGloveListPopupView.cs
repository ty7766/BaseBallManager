using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 제작으로 나올 수 있는 골든글러브 카드 목록 창. 포지션 · 팀으로 거르고, 카드를 누르면 상세 보기.
/// 창 밖이나 닫기를 누르면 닫힌다
/// </summary>
public class GoldenGloveListPopupView : BlurPopupView
{
    private const float WindowWidth = 960f;
    private const float Padding = 40f;
    private const float ContentWidth = WindowWidth - Padding * 2f;
    private const float HeaderTop = 40f;
    private const int Columns = 4;
    private const float CellWidth = 208f;
    //위아래 흰 선(목록이 직접 긋는다)이 들어갈 여백을 둔다
    private const float GridTop = HeaderTop + CardFilterButtonView.ButtonHeight + 40f;
    //세 줄 반이 보이는 높이. 잘린 줄이 아래로 더 있다는 표시가 된다
    private const float GridHeight = 1040f;
    private const float ButtonTop = GridTop + GridHeight + 44f;
    private const float ButtonHeight = 108f;

    private readonly List<int> _cardIds = new List<int>(400);

    private Action<int> _onCardSelected;
    private TextMeshProUGUI _countText;
    private CardFilterButtonView _filterButton;
    private CardGridView _grid;

    /// <summary>
    /// 화면 위에 덮을 창을 만든다. 처음엔 닫혀 있다. onCardSelected 는 cardId 를 받는다
    /// </summary>
    public static GoldenGloveListPopupView Create(Transform parent, Action<int> onCardSelected)
    {
        GoldenGloveListPopupView popup = CreateClosed<GoldenGloveListPopupView>(parent, "GoldenGloveListPopup");

        popup._onCardSelected = onCardSelected;

        return popup;
    }

    /// <summary>
    /// 필터 없이 맨 위부터 연다. 카드 칸은 창이 켜져 있어야 빌릴 수 있어 연 다음에 채운다
    /// </summary>
    public void Show()
    {
        if (GoldenGloveCraftManager.Instance == null)
        {
            Debug.LogError("[GoldenGloveListPopupView]: GoldenGloveCraftManager 가 씬에 없습니다");
            return;
        }

        Open();
        Refresh();
    }

    /// <summary>
    /// 뒤로가기. 필터 창이 열려 있으면 그것부터 닫는다. 닫을 것이 있었으면 true
    /// </summary>
    public bool HandleBack()
    {
        if (!IsOpen)
            return false;

        if (!_filterButton.ClosePanel())
            Close();

        return true;
    }

    //제목 · 장수 · 필터 버튼 · 카드 목록 · 닫기
    protected override RectTransform BuildWindow()
    {
        RectTransform window = CreateCutWindow(WindowWidth, ButtonTop + ButtonHeight + Padding);

        TextMeshProUGUI title = UiBuilder.CreateText(window, "Title", 44f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, Padding, HeaderTop, 460f, CardFilterButtonView.ButtonHeight);
        title.fontStyle = FontStyles.Bold;
        title.text = "골든글러브 카드 목록";

        _countText = UiBuilder.CreateText(window, "Count", 34f, UiPalette.Text2, TextAlignmentOptions.MidlineRight);
        UiBuilder.PlaceRight(_countText.rectTransform, Padding + CardFilterButtonView.ButtonWidth + 24f, HeaderTop,
            160f, CardFilterButtonView.ButtonHeight);

        _filterButton = CardFilterButtonView.Bake(window, CardFilterSections.GoldenGlove);
        UiBuilder.PlaceRight(_filterButton.Root, Padding, HeaderTop, CardFilterButtonView.ButtonWidth, CardFilterButtonView.ButtonHeight);
        _filterButton.SetChangedHandler(OnFilterChanged);

        _grid = CardGridView.Bake(window);
        UiBuilder.Place(_grid.Root, Padding, GridTop, ContentWidth, GridHeight);
        _grid.SetLayout(Columns, CellWidth);
        _grid.SetEmptyMessage("조건에 맞는 카드가 없습니다");
        _grid.SetClickHandler(OnCardClicked);

        Button closeButton = UiBuilder.CreateButton(window, "CloseButton", "닫기", 38f, true, Close);
        BroadcastPanel.ApplyButtonStyle(closeButton, true);
        UiBuilder.Place((RectTransform)closeButton.transform, Padding, ButtonTop, ContentWidth, ButtonHeight);

        return window;
    }

    //다시 열면 필터 없이 맨 위부터
    protected override void OnClosed()
    {
        _filterButton.ResetFilter();
        _grid.ScrollToTop();
    }

    //필터를 통과한 카드와 장수를 다시 그린다
    private void Refresh()
    {
        GoldenGloveCraftManager.Instance.CollectCards(_filterButton.CurrentFilter, _cardIds);
        _grid.SetMasterCards(_cardIds);
        _countText.text = $"{_cardIds.Count}장";
    }

    //필터를 바꾸면 줄어든 목록의 맨 위부터 보인다
    private void OnFilterChanged()
    {
        Refresh();
        _grid.ScrollToTop();
    }

    //카드를 누르면 상세 보기
    private void OnCardClicked(int cardId)
    {
        _onCardSelected?.Invoke(cardId);
    }
}
