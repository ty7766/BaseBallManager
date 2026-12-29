using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 보유 카드 목록. 정렬 · 필터 · 상세 보기 · 용량 확장을 담당한다
/// </summary>
public class InventoryScreen : UiScreenBehaviour
{
    //제목 아래 줄 오른쪽 정렬 · 필터 버튼
    private const float ToolbarTop = 112f;
    //카드 목록 칸. 위아래 흰 선(목록이 직접 긋는다)이 들어갈 여백을 둔다
    private const float GridTop = ToolbarTop + CardListToolbarView.Height + 36f;
    private const float GridBottom = 224f;

    [SerializeField] private TextMeshProUGUI _capacityText;
    [SerializeField] private CardListToolbarView _toolbar;
    [SerializeField] private CardGridView _grid;
    [SerializeField] private Button _expandButton;
    [SerializeField] private TextMeshProUGUI _expandLabel;

    private readonly List<int> _visibleInstanceIds = new List<int>(64);

    private Action _onBack;
    private Action<int> _onCardSelected;
    private Action<string, bool> _onNotify;
    //칸 확장 확인 창. 처음 누를 때 런타임에 만든다
    private ConfirmPopupView _expandConfirm;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action onBack, Action<int> onCardSelected, Action<string, bool> onNotify)
    {
        _onBack = onBack;
        _onCardSelected = onCardSelected;
        _onNotify = onNotify;
    }

    /// <summary>
    /// 목록과 용량을 다시 읽는다
    /// </summary>
    public void Refresh()
    {
        if (InventoryManager.Instance == null)
            return;

        _visibleInstanceIds.Clear();

        CardSorter.AppendOwned(InventoryManager.Instance.GetFiltered(_toolbar.CurrentFilter), _toolbar.CurrentOrder,
            _visibleInstanceIds);
        _grid.SetCards(_visibleInstanceIds);

        int count = InventoryManager.Instance.Count;
        int capacity = InventoryManager.Instance.MaxCapacity;

        _capacityText.text = $"{count} / {capacity}";
        _capacityText.color = count >= capacity ? UiPalette.StateOut : UiPalette.Text2;

        _expandLabel.text = $"칸 확장  +{InventoryManager.Instance.ExpandUnit}\n골드 {InventoryManager.Instance.ExpandGoldCost:N0}";
        _expandButton.interactable = CurrencyManager.Instance != null
            && CurrencyManager.Instance.CanAfford(CurrencyType.Gold, InventoryManager.Instance.ExpandGoldCost);
    }

    /// <summary>
    /// 확장 확인 창 → 정렬 목록 · 필터 창 순으로 열려 있는 것부터 닫는다
    /// </summary>
    public override bool HandleBack()
    {
        if (_expandConfirm != null && _expandConfirm.IsOpen)
        {
            _expandConfirm.Close();
            return true;
        }

        return _toolbar.ClosePanel();
    }

    protected override void BindEvents()
    {
        _toolbar.SetChangedHandler(OnConditionChanged);
        _grid.SetClickHandler(OnCardClicked);
        Bind(_expandButton, OnExpandClicked);
        BindButton("BackButton", OnBackClicked);
    }

    protected override void Build()
    {
        TextMeshProUGUI title = UiBuilder.CreateText(Root, "Title", 48f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, 32f, 32f, 500f, 60f);
        title.text = "인벤토리";

        _capacityText = UiBuilder.CreateText(Root, "Capacity", 36f, UiPalette.Text2, TextAlignmentOptions.Right);
        UiBuilder.PlaceRight(_capacityText.rectTransform, 32f, 40f, 320f, 48f);

        _toolbar = CardListToolbarView.Bake(Root, CardFilterSections.Owned, CardSortKeys.Owned);
        UiBuilder.PlaceRight(_toolbar.Root, 32f, ToolbarTop, CardListToolbarView.Width, CardListToolbarView.Height);
        _toolbar.SetChangedHandler(OnConditionChanged);

        _grid = CardGridView.Bake(Root);
        UiBuilder.Stretch(_grid.Root, 32f, GridTop, 32f, GridBottom);
        _grid.SetClickHandler(OnCardClicked);
        _grid.SetEmptyMessage("조건에 맞는 카드가 없습니다");

        _expandButton = UiBuilder.CreateButton(Root, "ExpandButton", string.Empty, 28f, false,
            OnExpandClicked, out _expandLabel);
        RectTransform expandRect = _expandButton.GetComponent<RectTransform>();

        expandRect.anchorMin = new Vector2(0f, 0f);
        expandRect.anchorMax = new Vector2(0.5f, 0f);
        expandRect.pivot = new Vector2(0f, 0f);
        expandRect.offsetMin = new Vector2(32f, 40f);
        expandRect.offsetMax = new Vector2(-12f, 160f);

        Button backButton = UiBuilder.CreateButton(Root, "BackButton", "로비로", 34f, true, OnBackClicked);
        RectTransform backRect = backButton.GetComponent<RectTransform>();

        backRect.anchorMin = new Vector2(0.5f, 0f);
        backRect.anchorMax = new Vector2(1f, 0f);
        backRect.pivot = new Vector2(0f, 0f);
        backRect.offsetMin = new Vector2(12f, 40f);
        backRect.offsetMax = new Vector2(-32f, 160f);
    }

    protected override void OnShown()
    {
        Refresh();
    }

    //다시 들어오면 기본 정렬 · 필터 없이 맨 위부터. 열려 있던 확장 확인 창도 닫는다
    protected override void OnHidden()
    {
        if (_expandConfirm != null)
            _expandConfirm.CloseImmediately();

        _toolbar.ResetConditions();
        _grid.ScrollToTop();
    }

    //정렬 · 필터를 바꾸면 새 목록의 맨 위부터 보인다
    private void OnConditionChanged()
    {
        Refresh();
        _grid.ScrollToTop();
    }

    //카드를 누르면 상세 보기
    private void OnCardClicked(int instanceId)
    {
        _onCardSelected?.Invoke(instanceId);
    }

    //바로 늘리지 않고 늘어날 칸 · 비용 · 보유 골드를 보여 주며 묻는다
    private void OnExpandClicked()
    {
        if (InventoryManager.Instance == null)
            return;

        if (_expandConfirm == null)
            _expandConfirm = ConfirmPopupView.Create(Root);

        string message = $"보관함 +{InventoryManager.Instance.ExpandUnit}칸\n비용 : 골드 {InventoryManager.Instance.ExpandGoldCost:N0}";
        string note = CurrencyManager.Instance != null
            ? $"보유 골드 : {CurrencyManager.Instance.GetAmount(CurrencyType.Gold):N0}"
            : null;

        _expandConfirm.Show("정말 확장하시겠습니까?", message, note, ExpandWithGold);
    }

    //확인 창에서 확인을 눌렀을 때만 골드를 내고 늘린다
    private void ExpandWithGold()
    {
        if (InventoryManager.Instance == null)
            return;

        if (!InventoryManager.Instance.TryExpandCapacityWithGold())
        {
            _onNotify?.Invoke("골드가 부족해 확장하지 못했습니다", false);
            return;
        }

        _onNotify?.Invoke($"보유 한도를 {InventoryManager.Instance.MaxCapacity}칸으로 늘렸습니다", true);
        Refresh();
    }

    //로비로
    private void OnBackClicked()
    {
        _onBack?.Invoke();
    }
}
