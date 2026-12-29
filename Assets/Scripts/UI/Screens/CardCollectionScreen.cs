using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 도감. 게임에 있는 모든 카드를 깔고 한 번이라도 얻은 카드는 제 색으로, 얻지 못한 카드는 흑백으로 보인다.
/// 정렬 · 필터로 골라 보고, 카드를 누르면 상세 보기
/// </summary>
public class CardCollectionScreen : UiScreenBehaviour
{
    private const float SideMargin = 32f;
    //제목 아래 줄 — 왼쪽 진행도 · 오른쪽 정렬과 필터
    private const float ToolbarTop = 112f;
    private const float ProgressWidth = 1080f - SideMargin * 2f - CardListToolbarView.Width - 32f;
    //카드 목록 칸. 위아래 흰 선(목록이 직접 긋는다)이 들어갈 여백을 둔다
    private const float GridTop = ToolbarTop + CardListToolbarView.Height + 36f;
    private const float GridBottom = 224f;

    [SerializeField] private CollectionProgressView _progress;
    [SerializeField] private CardListToolbarView _toolbar;
    [SerializeField] private CardGridView _grid;

    private readonly List<int> _cardIds = new List<int>();

    private Action _onBack;
    private Action<int, bool> _onCardSelected;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다. onCardSelected 는 cardId 와 얻은 카드인지를 받는다
    /// </summary>
    public void Initialize(Action onBack, Action<int, bool> onCardSelected)
    {
        _onBack = onBack;
        _onCardSelected = onCardSelected;
    }

    /// <summary>
    /// 정렬 목록이나 필터 창이 열려 있으면 그것부터 닫는다
    /// </summary>
    public override bool HandleBack()
    {
        return _toolbar.ClosePanel();
    }

    protected override void BindEvents()
    {
        WireWidgets();
        BindButton("BackButton", OnBackClicked);
    }

    //제목 · 진행도 · 정렬과 필터 버튼 · 카드 목록 · 로비로
    protected override void Build()
    {
        TextMeshProUGUI title = UiBuilder.CreateText(Root, "Title", 48f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, SideMargin, 32f, 500f, 60f);
        title.text = "도감";

        _progress = CollectionProgressView.Bake(Root, ProgressWidth);
        UiBuilder.Place(_progress.Root, SideMargin, ToolbarTop + (CardListToolbarView.Height - CollectionProgressView.Height) * 0.5f,
            ProgressWidth, CollectionProgressView.Height);

        _toolbar = CardListToolbarView.Bake(Root, CardFilterSections.Collection, CardSortKeys.Collection);
        UiBuilder.PlaceRight(_toolbar.Root, SideMargin, ToolbarTop, CardListToolbarView.Width, CardListToolbarView.Height);

        _grid = CardGridView.Bake(Root);
        UiBuilder.Stretch(_grid.Root, SideMargin, GridTop, SideMargin, GridBottom);
        _grid.SetEmptyMessage("조건에 맞는 카드가 없습니다");

        Button backButton = UiBuilder.CreateButton(Root, "BackButton", "로비로", 34f, true, OnBackClicked);
        RectTransform backRect = (RectTransform)backButton.transform;

        backRect.anchorMin = Vector2.zero;
        backRect.anchorMax = new Vector2(1f, 0f);
        backRect.pivot = new Vector2(0.5f, 0f);
        backRect.offsetMin = new Vector2(SideMargin, 40f);
        backRect.offsetMax = new Vector2(-SideMargin, 160f);

        WireWidgets();
    }

    protected override void OnShown()
    {
        PlayerPhotoProvider.LimitsThumbs = true;
        Refresh();
    }

    //다시 들어오면 기본 정렬 · 필터 없이 맨 위부터
    protected override void OnHidden()
    {
        PlayerPhotoProvider.LimitsThumbs = false;
        _toolbar.ResetConditions();
        _grid.ScrollToTop();
    }

    //프리팹에 저장되지 않는 위젯 콜백. 베이크 경로와 코드 조립 경로가 함께 쓴다
    private void WireWidgets()
    {
        _toolbar.SetChangedHandler(OnConditionChanged);
        _grid.SetClickHandler(OnCardClicked);
        _grid.SetGrayscaleRule(info => !IsCollected(info.CardId));
    }

    //조건에 맞는 카드와 그중 얻은 장수를 다시 그린다
    private void Refresh()
    {
        if (CardCollectionManager.Instance == null)
        {
            Debug.LogError("[CardCollectionScreen]: CardCollectionManager 가 씬에 없습니다");
            return;
        }

        int collected = CardCollectionManager.Instance.CollectCards(_toolbar.CurrentFilter, _toolbar.CurrentOrder, _cardIds);

        _grid.SetMasterCards(_cardIds);
        _progress.Show(collected, _cardIds.Count);
    }

    //정렬 · 필터를 바꾸면 새 목록의 맨 위부터 보인다
    private void OnConditionChanged()
    {
        Refresh();
        _grid.ScrollToTop();
    }

    //카드를 누르면 상세 보기. 얻지 못한 카드는 상세에서도 흑백이다
    private void OnCardClicked(int cardId)
    {
        _onCardSelected?.Invoke(cardId, IsCollected(cardId));
    }

    //한 번이라도 얻은 카드인지
    private static bool IsCollected(int cardId)
    {
        return CardCollectionManager.Instance.IsCollected(cardId);
    }

    //로비로
    private void OnBackClicked()
    {
        _onBack?.Invoke();
    }
}
