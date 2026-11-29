using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 시작 시그니쳐 선택 화면. 팀을 고른 뒤 그 팀 후보 카드(최대 3장) 중 1장을 고르면 새 게임이 시작된다
/// </summary>
public class StartingSignatureScreen : UiScreenBehaviour
{
    private const float CardGap = 18f;
    private const float CardRowOffsetY = 80f;
    private const float SummaryHeight = 56f;
    private const float SummaryGap = 36f;
    private const float BottomInset = 60f;
    private const float BottomButtonHeight = 128f;
    private const float SideMargin = 40f;
    //두 버튼 경계 (화면 폭 비율). 왼쪽이 팀 다시 고르기, 오른쪽이 시작
    private const float ButtonSplit = 0.38f;

    [SerializeField] private TextMeshProUGUI _guideText;
    [SerializeField] private RectTransform _cardRow;
    [SerializeField] private TextMeshProUGUI _summaryText;
    [SerializeField] private Button _backButton;
    [SerializeField] private Button _confirmButton;

    private Action<string, int> _onConfirm;
    private Action _onBack;
    private readonly List<int> _candidateCardIds = new List<int>(StartingSignatureTable.CandidateSlotCount);
    //화면이 보이는 동안만 공용 풀에서 빌려 온 칸
    private readonly List<CardCellView> _cells = new List<CardCellView>(StartingSignatureTable.CandidateSlotCount);
    private string _teamName;
    private int _selectedIndex = -1;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. onConfirm 은 (팀, 고른 cardId), onBack 은 팀 다시 고르기
    /// </summary>
    public void Initialize(Action<string, int> onConfirm, Action onBack)
    {
        _onConfirm = onConfirm;
        _onBack = onBack;
    }

    /// <summary>
    /// 고른 팀과 후보 카드를 넘긴다. 화면을 띄우기 전에 호출한다
    /// </summary>
    public void SetCandidates(string teamName, IReadOnlyList<int> candidateCardIds)
    {
        _teamName = teamName;
        _candidateCardIds.Clear();

        if (candidateCardIds == null)
            return;

        for (int i = 0; i < candidateCardIds.Count && i < StartingSignatureTable.CandidateSlotCount; i++)
            _candidateCardIds.Add(candidateCardIds[i]);
    }

    protected override void BindEvents()
    {
        Bind(_backButton, OnBackClicked);
        Bind(_confirmButton, OnConfirmClicked);
    }

    protected override void Build()
    {
        TextMeshProUGUI title = UiBuilder.CreateText(Root, "Title", 56f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, 40f, 60f, 800f, 70f);
        title.text = "시작 시그니쳐";

        _guideText = UiBuilder.CreateText(Root, "Guide", 32f, UiPalette.Text3);
        UiBuilder.Place(_guideText.rectTransform, 40f, 140f, 1000f, 44f);

        _cardRow = UiBuilder.CreateRect(Root, "CardRow");
        PlaceCentered(_cardRow, CardRowOffsetY, CardCellView.CellHeight);

        _summaryText = UiBuilder.CreateText(Root, "Summary", 40f, UiPalette.AccentGold, TextAlignmentOptions.Center);
        PlaceCentered(_summaryText.rectTransform,
            CardRowOffsetY - (CardCellView.CellHeight + SummaryHeight) * 0.5f - SummaryGap, SummaryHeight);

        _backButton = UiBuilder.CreateButton(Root, "BackButton", "팀 다시 고르기", 36f, false, OnBackClicked);
        PlaceBottomButton(_backButton, 0f, ButtonSplit);

        _confirmButton = UiBuilder.CreateButton(Root, "ConfirmButton", "이 카드로 시작", 42f, true, OnConfirmClicked);
        PlaceBottomButton(_confirmButton, ButtonSplit, 1f);
    }

    protected override void OnShown()
    {
        RentCells();

        _selectedIndex = _candidateCardIds.Count == 1 ? 0 : -1;
        _guideText.text = $"{_teamName} 시그니쳐 {_candidateCardIds.Count}장 중 1장을 받습니다";

        RefreshSelection();
    }

    protected override void OnHidden()
    {
        foreach (CardCellView cell in _cells)
            CardCellPool.Return(cell);

        _cells.Clear();
        _selectedIndex = -1;
    }

    //그릴 수 없는 후보를 빼고, 남은 수만큼 칸을 빌려 가운데 한 줄로 놓는다 (칸 순서 = 후보 순서)
    private void RentCells()
    {
        _candidateCardIds.RemoveAll(cardId => !CardDisplayInfo.TryCreateFromMaster(cardId, out _));

        float rowWidth = _candidateCardIds.Count * CardCellView.CellWidth + (_candidateCardIds.Count - 1) * CardGap;
        float left = (UiBuilder.DesignSize.x - rowWidth) * 0.5f;

        for (int i = 0; i < _candidateCardIds.Count; i++)
        {
            CardDisplayInfo.TryCreateFromMaster(_candidateCardIds[i], out CardDisplayInfo info);

            int index = i;
            CardCellView cell = CardCellPool.Rent(_cardRow);

            cell.SetCard(info);
            cell.SetCheckStyle(false);
            cell.SetLongPressHandler(null);
            cell.SetClickHandler(_ => OnCardClicked(index));
            cell.SetGridPosition(i, 0, CardGap, 0f, CardCellView.CellWidth, left, 0f);
            cell.SetVisible(true);

            _cells.Add(cell);
        }
    }

    //카드를 누르면 그 카드를 고른다
    private void OnCardClicked(int index)
    {
        if (index < 0 || index >= _candidateCardIds.Count)
            return;

        _selectedIndex = index;
        RefreshSelection();
    }

    //선택 테두리 · 고르지 않은 카드 흐리게 · 고른 카드 요약 · 시작 버튼을 맞춘다
    private void RefreshSelection()
    {
        bool hasSelection = _selectedIndex >= 0;

        for (int i = 0; i < _cells.Count; i++)
        {
            _cells[i].SetSelected(i == _selectedIndex);
            _cells[i].SetDimmed(hasSelection && i != _selectedIndex);
        }

        _confirmButton.interactable = hasSelection;
        _summaryText.text = hasSelection ? BuildSummary(_candidateCardIds[_selectedIndex]) : "카드를 눌러 고르세요";
    }

    //고른 카드 한 줄 요약 (이름 · 포지션 · OVR)
    private static string BuildSummary(int cardId)
    {
        CardMasterData master = CardDataManager.Instance != null ? CardDataManager.Instance.GetCardMasterData(cardId) : null;

        return master == null ? string.Empty : $"{master.Name} · {master.Position} · OVR {master.OVR}";
    }

    //팀 다시 고르기
    private void OnBackClicked()
    {
        _onBack?.Invoke();
    }

    //이 카드로 시작
    private void OnConfirmClicked()
    {
        if (_selectedIndex < 0 || _selectedIndex >= _candidateCardIds.Count)
            return;

        _onConfirm?.Invoke(_teamName, _candidateCardIds[_selectedIndex]);
    }

    //화면 세로 가운데를 기준으로 가로 가득 놓는다. 긴 기기에서도 카드 줄이 가운데에 머문다
    private static void PlaceCentered(RectTransform rect, float offsetY, float height)
    {
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, offsetY);
        rect.sizeDelta = new Vector2(0f, height);
    }

    //아래 버튼 줄. 가운데 경계 쪽은 좁게 띄운다
    private static void PlaceBottomButton(Button button, float anchorLeft, float anchorRight)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        float leftInset = anchorLeft > 0f ? 12f : SideMargin;
        float rightInset = anchorRight < 1f ? 12f : SideMargin;

        rect.anchorMin = new Vector2(anchorLeft, 0f);
        rect.anchorMax = new Vector2(anchorRight, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.offsetMin = new Vector2(leftInset, BottomInset);
        rect.offsetMax = new Vector2(-rightInset, BottomInset + BottomButtonHeight);
    }
}
