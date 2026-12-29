using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 카드를 골라 조작하는 화면의 공통 틀 (강화 · 훈련 · 조합 …). 위 절반은 작업 칸(화면마다 다름), 아래 절반은 카드 목록.
/// 아래 버튼 · 뒤로가기(정렬 목록 · 필터 창 → 고른 것 비우기 → 로비) · 떠나면 초기화 · 연출 중 입력 막기를 함께 쓴다
/// </summary>
public abstract class CardWorkScreen : UiScreenBehaviour
{
    /// <summary>
    /// 위 작업 칸 규격 (화면 왼쪽 위 기준). 높이는 대상 카드(폭 340) 한 장 높이
    /// </summary>
    protected const float SideMargin = 32f;
    protected const float WorkTop = 120f;
    protected const float WorkHeight = 340f * CardView.BaseHeight / CardView.BaseWidth;

    //재료로 쓸 수 없는 카드 위에 덮는 사유
    private const string LockedReason = "잠금";
    private const string LineUpReason = "라인업";

    //아래 카드 목록 — 머리 줄(왼쪽 이름 · 오른쪽 정렬과 필터) 아래로
    private const float ListRowTop = WorkTop + WorkHeight + 24f;
    private const float GridTop = ListRowTop + CardListToolbarView.Height + 36f;
    private const float GridBottom = 224f;
    //아래 버튼 윗변 · 버튼과 그 위 조작 줄 사이
    private const float ButtonTop = 160f;
    private const float FooterGap = 24f;
    private const float ListLabelWidth = 1080f - SideMargin * 2f - CardListToolbarView.Width - 24f;
    private const string OwnedListLabel = "보유 카드";
    //빈 칸 — 버튼과 같은 모서리(왼쪽 위 · 오른쪽 아래 직각)의 실선 칸 + 가운데 표시
    private const float EmptySlotCornerScale = 0.6f;
    private const float EmptySlotLineAlpha = 0.4f;

    /// <summary>
    /// 화면 제목 · 실행 버튼 글자. 베이크 시점에 쓰이므로 상수 문자열로 둔다
    /// </summary>
    protected abstract string Title { get; }
    protected abstract string ActionLabel { get; }

    /// <summary>
    /// 고른 것이 있는가. 아래 버튼(로비로 / 뒤로 + 실행)과 뒤로가기가 이것을 본다
    /// </summary>
    protected abstract bool HasWork { get; }

    /// <summary>
    /// 목록 머리 줄 이름 · 정렬과 필터를 보일지 · 빈 목록 문구(null 이면 기본)
    /// </summary>
    protected virtual string ListLabel => OwnedListLabel;
    protected virtual bool ShowsToolbar => true;
    protected virtual string ListEmptyMessage => null;

    /// <summary>
    /// 목록과 아래 버튼 사이에 끼울 조작 줄 높이. 0 이면 줄이 없다
    /// </summary>
    protected virtual float WorkFooterHeight => 0f;

    /// <summary>
    /// 목록에서 체크로 보일 카드
    /// </summary>
    protected abstract IReadOnlyCollection<int> ListSelection { get; }

    /// <summary>
    /// 연출이 도는 중 (입력이 막혀 있다)
    /// </summary>
    protected bool IsPlaying => _playRoutine != null;

    /// <summary>
    /// 위 작업 칸 루트 (화면 폭 · 목록 머리 줄 위까지) · 아래 카드 목록
    /// </summary>
    protected RectTransform WorkArea => _workArea;
    protected CardGridView Grid => _grid;

    /// <summary>
    /// 목록과 아래 버튼 사이 조작 줄 루트. 고른 것이 있을 때만 보이고 그동안 목록이 그만큼 짧아진다
    /// </summary>
    protected RectTransform WorkFooter => _workFooter;

    [SerializeField] private RectTransform _workArea;
    [SerializeField] private RectTransform _workFooter;
    [SerializeField] private TextMeshProUGUI _listLabel;
    [SerializeField] private CardListToolbarView _toolbar;
    [SerializeField] private CardGridView _grid;
    [SerializeField] private Button _lobbyButton;
    [SerializeField] private Button _stepBackButton;
    [SerializeField] private Button _actionButton;
    [SerializeField] private TextMeshProUGUI _actionLabel;
    [SerializeField] private CanvasGroup _actionGroup;
    [SerializeField] private Image _inputBlocker;

    private readonly List<int> _listIds = new List<int>(64);
    private readonly List<RectTransform> _leadingTiles = new List<RectTransform>(1);

    private Action _onBack;
    private Action<string, bool> _onNotify;
    private Action<int> _onShowCardDetail;
    private Coroutine _playRoutine;
    private ConfirmPopupView _confirmPopup;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action onBack, Action<string, bool> onNotify, Action<int> onShowCardDetail)
    {
        _onBack = onBack;
        _onNotify = onNotify;
        _onShowCardDetail = onShowCardDetail;
    }

    /// <summary>
    /// 위 칸과 목록을 다시 그린다 (재화 · 잠금이 바뀌었을 때)
    /// </summary>
    public void Refresh()
    {
        if (InventoryManager.Instance == null)
            return;

        ValidateWork();
        RefreshChrome();
        RefreshList();
        RefreshWork(false);
    }

    /// <summary>
    /// 확인 창 → 정렬 목록 · 필터 창 → 고른 것 순으로 한 단계씩 물러난다. 연출 중에는 막는다
    /// </summary>
    public override bool HandleBack()
    {
        if (IsPlaying)
            return true;

        if (_confirmPopup != null && _confirmPopup.IsOpen)
        {
            _confirmPopup.Close();
            return true;
        }

        if (_toolbar.ClosePanel())
            return true;

        if (!HasWork)
            return false;

        ReturnToStart();

        return true;
    }

    protected override void BindEvents()
    {
        WireWidgets();
        Bind(_lobbyButton, OnLobbyClicked);
        Bind(_stepBackButton, ReturnToStart);
        Bind(_actionButton, OnActionButtonClicked);
    }

    //제목 · 목록 머리 줄 · 목록 · 작업 칸 · 아래 버튼 · 연출 중 입력 막이
    protected sealed override void Build()
    {
        TextMeshProUGUI title = UiBuilder.CreateText(Root, "Title", 48f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, SideMargin, 32f, 500f, 60f);
        title.text = Title;

        _listLabel = UiBuilder.CreateText(Root, "ListLabel", 32f, UiPalette.Text2);
        UiBuilder.Place(_listLabel.rectTransform, SideMargin, ListRowTop, ListLabelWidth, CardListToolbarView.Height);

        _toolbar = CardListToolbarView.Bake(Root, CardFilterSections.Owned, CardSortKeys.Owned);
        UiBuilder.PlaceRight(_toolbar.Root, SideMargin, ListRowTop, CardListToolbarView.Width, CardListToolbarView.Height);

        _grid = CardGridView.Bake(Root);
        UiBuilder.Stretch(_grid.Root, SideMargin, GridTop, SideMargin, GridBottom);

        _workArea = UiBuilder.CreateRect(Root, "WorkArea");
        UiBuilder.PlaceRow(_workArea, 0f, ListRowTop);

        if (WorkFooterHeight > 0f)
            BuildWorkFooter();

        BuildWork();

        _lobbyButton = UiBuilder.CreateButton(Root, "BackButton", "로비로", 34f, true, OnLobbyClicked);
        PlaceBottomButton(_lobbyButton, 0f, 1f);

        _stepBackButton = UiBuilder.CreateButton(Root, "StepBackButton", "뒤로", 34f, false, ReturnToStart);
        PlaceBottomButton(_stepBackButton, 0f, 0.5f);

        _actionButton = UiBuilder.CreateButton(Root, "ActionButton", ActionLabel, 36f, true, OnActionButtonClicked,
            out _actionLabel);
        PlaceBottomButton(_actionButton, 0.5f, 1f);
        _actionGroup = _actionButton.gameObject.AddComponent<CanvasGroup>();

        _inputBlocker = UiBuilder.CreateImage(Root, "InputBlocker", UiPalette.WithAlpha(Color.black, 0f));
        UiBuilder.Stretch(_inputBlocker.rectTransform, 0f, 0f, 0f, 0f);
        _inputBlocker.raycastTarget = true;
        _inputBlocker.gameObject.SetActive(false);

        WireWidgets();
        SetBottomButtons(false);
        SetWorkFooter(false);
    }

    protected override void OnShown()
    {
        OnWorkShown();
        Refresh();
    }

    //다시 들어오면 고른 것 없이, 기본 정렬 · 필터 없이 맨 위에서
    protected override void OnHidden()
    {
        _playRoutine = null;
        _inputBlocker.gameObject.SetActive(false);

        if (_confirmPopup != null)
            _confirmPopup.CloseImmediately();

        ClearWork();
        _toolbar.ResetConditions();
        _grid.ScrollToTop();
    }

    /// <summary>
    /// 위 작업 칸(WorkArea 안, 화면 왼쪽 위 기준 좌표)을 조립한다. 베이크 시점에 한 번
    /// </summary>
    protected abstract void BuildWork();

    /// <summary>
    /// 위 작업 칸을 지금 고른 것에 맞춰 갱신한다. 실행 버튼 상태도 여기서 SetAction 으로 정한다
    /// </summary>
    protected abstract void RefreshWork(bool animate);

    /// <summary>
    /// 목록의 카드를 눌렀다
    /// </summary>
    protected abstract void OnListCardClicked(int instanceId);

    /// <summary>
    /// 고른 것을 모두 비운다 (뒤로 · 화면을 떠날 때)
    /// </summary>
    protected abstract void ClearWork();

    /// <summary>
    /// 실행 버튼(강화 · 훈련 · 조합 …)을 눌렀다
    /// </summary>
    protected abstract void OnActionClicked();

    /// <summary>
    /// 다시 그리기 전에 고른 것 중 사라진 카드 등을 정리한다
    /// </summary>
    protected virtual void ValidateWork()
    {
    }

    /// <summary>
    /// 화면이 보일 때마다 (런타임에만 입힐 수 있는 글꼴 등)
    /// </summary>
    protected virtual void OnWorkShown()
    {
    }

    /// <summary>
    /// 목록을 채운다. 기본은 정렬 · 필터를 거친 보유 카드. 카드가 아닌 칸은 leadingTiles 로 앞에 끼운다
    /// </summary>
    protected virtual void CollectListCards(List<int> instanceIds, List<RectTransform> leadingTiles)
    {
        CollectOwnedCards(instanceIds);
    }

    /// <summary>
    /// 목록에서 고를 수 없는 사유 (흐리게 덮고 글자로 보인다)
    /// </summary>
    protected virtual string GetBlockedReason(CardDisplayInfo info)
    {
        return null;
    }

    /// <summary>
    /// 위 칸 위젯의 콜백 (프리팹에 저장되지 않는 것). 베이크 경로와 코드 조립 경로가 함께 부른다
    /// </summary>
    protected virtual void WireWork()
    {
    }

    /// <summary>
    /// 정렬 · 필터를 거친 보유 카드
    /// </summary>
    protected void CollectOwnedCards(List<int> instanceIds)
    {
        CardSorter.AppendOwned(InventoryManager.Instance.GetFiltered(_toolbar.CurrentFilter), _toolbar.CurrentOrder, instanceIds);
    }

    /// <summary>
    /// 실행 버튼 상태와 글자. highlight 면 금색 버튼 (돌파처럼 한 단계 넘어서는 실행)
    /// </summary>
    protected void SetAction(bool enabled, string label, bool highlight = false)
    {
        _actionButton.interactable = enabled;
        _actionGroup.alpha = enabled ? 1f : 0.4f;
        _actionLabel.text = label;
        _actionButton.targetGraphic.color = highlight ? UiPalette.AccentGold : UiPalette.ButtonPrimary;
    }

    /// <summary>
    /// 아래 버튼 · 목록 머리 줄을 고른 것에 맞춘다
    /// </summary>
    protected void RefreshChrome()
    {
        SetBottomButtons(HasWork);
        SetWorkFooter(HasWork);
        _listLabel.text = ListLabel;
        _toolbar.gameObject.SetActive(ShowsToolbar);
    }

    /// <summary>
    /// 목록을 다시 깐다 (내용이 바뀌거나 재료가 소모됐을 때)
    /// </summary>
    protected void RefreshList()
    {
        _listIds.Clear();
        _leadingTiles.Clear();
        CollectListCards(_listIds, _leadingTiles);

        _grid.SetLeadingTiles(_leadingTiles);
        _grid.SetEmptyMessage(ListEmptyMessage
            ?? (_toolbar.CurrentFilter.SelectedCount > 0 ? "조건에 맞는 카드가 없습니다" : "카드가 없습니다"));
        _grid.SetSelection(ListSelection);
        _grid.SetCards(_listIds);
    }

    /// <summary>
    /// 고른 것이 바뀌었다 — 체크 표시와 막힌 칸만 다시 칠한다
    /// </summary>
    protected void RefreshListSelection()
    {
        _grid.SetSelection(ListSelection);
        _grid.RefreshBlocked();
    }

    /// <summary>
    /// 고른 것을 비우고 처음 상태로 (아래 "뒤로" 버튼 · 뒤로가기)
    /// </summary>
    protected void ReturnToStart()
    {
        if (IsPlaying)
            return;

        string listLabel = ListLabel;

        ClearWork();
        Refresh();

        if (listLabel != ListLabel)
            _grid.ScrollToTop();
    }

    /// <summary>
    /// 연출을 돌리는 동안 입력을 막는다. 끝나면 풀린다
    /// </summary>
    protected void PlaySequence(IEnumerator sequence)
    {
        _playRoutine = StartCoroutine(RunSequence(sequence));
    }

    /// <summary>
    /// 성공 · 실패 안내
    /// </summary>
    protected void Notify(string message, bool success)
    {
        _onNotify?.Invoke(message, success);
    }

    /// <summary>
    /// 실행 전에 한 번 더 묻는 창. 뒤로가기는 이 창부터 닫고, 화면을 떠나면 같이 닫힌다
    /// </summary>
    protected void AskConfirm(string title, string message, string note, Action onConfirm)
    {
        if (_confirmPopup == null)
            _confirmPopup = ConfirmPopupView.Create(Root);

        _confirmPopup.Show(title, message, note, onConfirm);
    }

    /// <summary>
    /// 강화 · 훈련한 카드가 재료에 섞여 있으면 한 번 더 묻고, 없으면 바로 실행한다 (강화 · 조합)
    /// </summary>
    protected void ConfirmGrownMaterials(IReadOnlyCollection<int> materialIds, Action onConfirm)
    {
        if (!TryDescribeGrownCards(materialIds, out string growth, out string cards))
        {
            onConfirm();
            return;
        }

        AskConfirm($"{growth}된 카드가 포함되어 있습니다", $"{cards}\n재료로 쓰시겠습니까?",
            "재료로 쓴 카드는 사라지고 되돌릴 수 없습니다", onConfirm);
    }

    /// <summary>
    /// 카드 상세를 덮어 띄운다 (길게 누르기)
    /// </summary>
    protected void ShowCardDetail(int instanceId)
    {
        _onShowCardDetail?.Invoke(instanceId);
    }

    /// <summary>
    /// 빈 칸 하나 — 채운 바탕 + 버튼 모서리 실선 테두리 + 가운데 표시(+ 아이콘 또는 글자). 큰 칸이라 모서리를 버튼보다 크게 잡는다
    /// </summary>
    protected static Image CreateEmptySlot(Transform parent, string name, float left, float top, float width, float height)
    {
        Color lineColor = GetEmptySlotLineColor();
        Image slot = UiBuilder.CreateImage(parent, name, UiPalette.BgPanel, UiSprites.ButtonPrimary, Image.Type.Sliced);

        UiBuilder.Place(slot.rectTransform, left, top, width, height);
        slot.pixelsPerUnitMultiplier = EmptySlotCornerScale;

        Image frame = UiBuilder.CreateImage(slot.transform, "Frame", lineColor, UiSprites.ButtonNormal, Image.Type.Sliced);
        UiBuilder.Stretch(frame.rectTransform, 0f, 0f, 0f, 0f);
        frame.pixelsPerUnitMultiplier = EmptySlotCornerScale;

        return slot;
    }

    /// <summary>
    /// 빈 칸 테두리 · 가운데 표시 색
    /// </summary>
    protected static Color GetEmptySlotLineColor()
    {
        return UiPalette.WithAlpha(UiPalette.Text1, EmptySlotLineAlpha);
    }

    /// <summary>
    /// 잠금 · 라인업 카드는 재료로 쓸 수 없다 (조합 · 분해). 쓸 수 있으면 null
    /// </summary>
    protected static string GetUnusableReason(CardDisplayInfo info)
    {
        if (info.IsLocked)
            return LockedReason;

        return LineUpManager.Instance != null && LineUpManager.Instance.IsCardAssigned(info.InstanceId) ? LineUpReason : null;
    }

    //카드 중 강화 · 훈련한 것이 있는지. growth 는 "강화 · 훈련", cards 는 첫 카드와 나머지 장수
    private static bool TryDescribeGrownCards(IReadOnlyCollection<int> instanceIds, out string growth, out string cards)
    {
        int count = 0;
        bool enhanced = false;
        bool trained = false;

        cards = null;

        foreach (int instanceId in instanceIds)
        {
            if (!CardDisplayInfo.TryCreate(instanceId, out CardDisplayInfo info))
                continue;

            bool cardEnhanced = info.EnhanceLevel > 0 || info.EnhancePoint > 0;
            bool cardTrained = info.TrainLevel > 1 || info.BreakthroughUsed;

            if (!cardEnhanced && !cardTrained)
                continue;

            cards ??= $"{PlayerLabelFormat.NameWithYear(info.Name, info.Year)}  +{info.EnhanceLevel} · 훈련 Lv.{info.TrainLevel}";
            enhanced |= cardEnhanced;
            trained |= cardTrained;
            count++;
        }

        if (count > 1)
            cards += $" 외 {count - 1}장";

        growth = enhanced && trained ? "강화 · 훈련" : enhanced ? "강화" : "훈련";

        return count > 0;
    }

    //연출이 끝날 때까지 입력 막이를 켜 둔다
    private IEnumerator RunSequence(IEnumerator sequence)
    {
        _inputBlocker.gameObject.SetActive(true);

        yield return sequence;

        _playRoutine = null;
        _inputBlocker.gameObject.SetActive(false);
    }

    //아래 버튼. 화면 끝 쪽은 여백, 가운데 쪽은 좁게 띄운다
    private void PlaceBottomButton(Button button, float anchorLeft, float anchorRight)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        float leftInset = anchorLeft > 0f ? 12f : SideMargin;
        float rightInset = anchorRight < 1f ? 12f : SideMargin;

        rect.anchorMin = new Vector2(anchorLeft, 0f);
        rect.anchorMax = new Vector2(anchorRight, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.offsetMin = new Vector2(leftInset, 40f);
        rect.offsetMax = new Vector2(-rightInset, ButtonTop);
    }

    //아래 버튼 바로 위, 화면 여백 안을 채우는 줄
    private void BuildWorkFooter()
    {
        _workFooter = UiBuilder.CreateRect(Root, "WorkFooter");
        _workFooter.anchorMin = Vector2.zero;
        _workFooter.anchorMax = new Vector2(1f, 0f);
        _workFooter.pivot = new Vector2(0.5f, 0f);
        _workFooter.offsetMin = new Vector2(SideMargin, ButtonTop + FooterGap);
        _workFooter.offsetMax = new Vector2(-SideMargin, ButtonTop + FooterGap + WorkFooterHeight);
    }

    //조작 줄이 보이는 동안 목록 아래 끝을 그만큼 올린다
    private void SetWorkFooter(bool shown)
    {
        if (_workFooter == null)
            return;

        _workFooter.gameObject.SetActive(shown);
        _grid.Root.offsetMin = new Vector2(SideMargin, shown ? GridBottom + WorkFooterHeight + FooterGap : GridBottom);
    }

    //고른 것이 없으면 로비로 하나, 있으면 뒤로 + 실행
    private void SetBottomButtons(bool hasWork)
    {
        _lobbyButton.gameObject.SetActive(!hasWork);
        _stepBackButton.gameObject.SetActive(hasWork);
        _actionButton.gameObject.SetActive(hasWork);
    }

    //프리팹에 저장되지 않는 위젯 콜백. 베이크 경로와 코드 조립 경로가 함께 쓴다
    private void WireWidgets()
    {
        _toolbar.SetChangedHandler(OnConditionChanged);
        _grid.SetClickHandler(OnGridClicked);
        _grid.SetLongPressHandler(ShowCardDetail);
        _grid.SetBlockedReason(GetBlockedReason);
        _grid.SetCheckSelection(true);
        WireWork();
    }

    //정렬 · 필터를 바꾸면 목록을 다시 깔고 맨 위부터 보인다 (재료 목록일 때는 버튼이 숨어 있다)
    private void OnConditionChanged()
    {
        if (!ShowsToolbar)
            return;

        RefreshList();
        _grid.ScrollToTop();
    }

    //연출 중이 아닐 때만 목록 카드 누름을 화면에 넘긴다
    private void OnGridClicked(int instanceId)
    {
        if (!IsPlaying)
            OnListCardClicked(instanceId);
    }

    //실행 버튼
    private void OnActionButtonClicked()
    {
        if (!IsPlaying && HasWork)
            OnActionClicked();
    }

    //로비로
    private void OnLobbyClicked()
    {
        _onBack?.Invoke();
    }
}
