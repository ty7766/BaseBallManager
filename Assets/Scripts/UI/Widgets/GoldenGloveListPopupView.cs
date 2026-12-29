using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 제작으로 나올 수 있는 골든글러브 카드 목록 창. 정렬하고 포지션 · 팀으로 거르고, 카드를 누르면 상세 보기.
/// 창 밖이나 닫기를 누르면 닫힌다
/// </summary>
public class GoldenGloveListPopupView : BlurPopupView
{
    private const float WindowWidth = 960f;
    private const float Padding = 40f;
    private const float ContentWidth = WindowWidth - Padding * 2f;
    private const float HeaderTop = 40f;
    private const float HeaderHeight = 56f;
    //제목 아래 줄 — 왼쪽 장수 · 오른쪽 정렬과 필터
    private const float ToolbarTop = HeaderTop + HeaderHeight + 24f;
    private const int Columns = 4;
    private const float CellWidth = 208f;
    //위아래 흰 선(목록이 직접 긋는다)이 들어갈 여백을 둔다
    private const float GridTop = ToolbarTop + CardListToolbarView.Height + 40f;
    //세 줄 남짓 보이는 높이. 잘린 줄이 아래로 더 있다는 표시가 된다
    private const float GridHeight = 1010f;
    private const float ButtonTop = GridTop + GridHeight + 44f;
    private const float ButtonHeight = 108f;

    private readonly List<int> _cardIds = new List<int>(400);

    private Action<int> _onCardSelected;
    private TextMeshProUGUI _countText;
    private CardListToolbarView _toolbar;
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
    /// 기본 정렬 · 필터 없이 맨 위부터 연다. 카드 칸은 창이 켜져 있어야 빌릴 수 있어 연 다음에 채운다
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
    /// 뒤로가기. 정렬 목록이나 필터 창이 열려 있으면 그것부터 닫는다. 닫을 것이 있었으면 true
    /// </summary>
    public bool HandleBack()
    {
        if (!IsOpen)
            return false;

        if (!_toolbar.ClosePanel())
            Close();

        return true;
    }

    //제목 · 장수 · 정렬과 필터 버튼 · 카드 목록 · 닫기
    protected override RectTransform BuildWindow()
    {
        RectTransform window = CreateCutWindow(WindowWidth, ButtonTop + ButtonHeight + Padding);

        TextMeshProUGUI title = UiBuilder.CreateText(window, "Title", 44f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, Padding, HeaderTop, ContentWidth, HeaderHeight);
        title.fontStyle = FontStyles.Bold;
        title.text = "골든글러브 카드 목록";

        _countText = UiBuilder.CreateText(window, "Count", 34f, UiPalette.Text2);
        UiBuilder.Place(_countText.rectTransform, Padding, ToolbarTop, 200f, CardListToolbarView.Height);

        _toolbar = CardListToolbarView.Bake(window, CardFilterSections.GoldenGlove, CardSortKeys.GoldenGlove);
        UiBuilder.PlaceRight(_toolbar.Root, Padding, ToolbarTop, CardListToolbarView.Width, CardListToolbarView.Height);
        _toolbar.SetChangedHandler(OnConditionChanged);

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

    //다시 열면 기본 정렬 · 필터 없이 맨 위부터
    protected override void OnClosed()
    {
        _toolbar.ResetConditions();
        _grid.ScrollToTop();
    }

    //필터를 통과한 카드와 장수를 다시 그린다
    private void Refresh()
    {
        GoldenGloveCraftManager.Instance.CollectCards(_toolbar.CurrentFilter, _toolbar.CurrentOrder, _cardIds);
        _grid.SetMasterCards(_cardIds);
        _countText.text = $"{_cardIds.Count}장";
    }

    //정렬 · 필터를 바꾸면 새 목록의 맨 위부터 보인다
    private void OnConditionChanged()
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
