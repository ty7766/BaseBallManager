using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ④ 일시정지 화면 (명세 ④ · 중계 그래픽 B안). 공격 중이면 대타, 수비 중이면 투수를 교체한다.
/// 위 판은 상황, 그 아래 나가는 선수 → 들어오는 선수 미리보기, 아래는 실제 카드가 든 선수 목록.
/// 투수는 선발 · 중계 여섯을 두 줄로, 마무리를 한 줄 가득 세우고 그 아래에 상대 다음 타자 셋을 보여 준다
/// </summary>
public class PauseSubstitutionScreen : UiScreenBehaviour
{
    private const float SideMargin = 24f;
    private const float PanelWidth = 1032f;
    private const float HeaderTop = 24f;
    private const float HeaderHeight = 128f;
    private const float PreviewTop = HeaderTop + HeaderHeight + ColumnGap;
    private const float PreviewHeight = 336f;
    private const float ListTop = PreviewTop + PreviewHeight + ColumnGap;
    private const float ButtonHeight = 120f;
    private const float ButtonBottom = 32f;
    private const float ListBottom = ButtonBottom + ButtonHeight + 20f;
    private const float ColumnGap = 16f;
    private const float ListHeaderHeight = 60f;
    private const float ListPadding = 12f;
    private const float PitcherCellGap = 8f;
    private const float ListBottomPadding = 10f;
    private const int PitcherColumnCount = 2;
    //선발 · 중계 세 줄 + 마무리 한 줄
    private const int PitcherRowCount = SimulationContext.CloserSlot / PitcherColumnCount + 1;
    private const int UpcomingBatterCount = 3;
    //투수 판이 목록 영역에서 차지하는 몫. 상대 다음 타자와 줄 높이가 같아지도록 줄 수로 나눈다
    private const float PitcherPanelRatio = (float)PitcherRowCount / (PitcherRowCount + UpcomingBatterCount);
    //목록 판에서 줄이 아닌 부분(제목 줄 + 아래 여백) 높이
    private const float ListChromeHeight = ListHeaderHeight + ListBottomPadding;
    //타순 · 벤치를 아무것도 고르지 않은 상태
    private const int NoSelection = -1;

    //주자 조합(1루 1 · 2루 2 · 3루 4)별 문구
    private static readonly string[] RunnerTexts =
    {
        "주자 없음", "1루 주자", "2루 주자", "1루 2루 주자",
        "3루 주자", "1루 3루 주자", "2루 3루 주자", "1루 2루 3루 주자"
    };

    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _situationText;
    [SerializeField] private SubstitutionPreviewView _preview;
    [SerializeField] private RectTransform _hitterGroup;
    [SerializeField] private RectTransform _pitcherGroup;
    [SerializeField] private LineupRowView[] _orderRows;
    [SerializeField] private LineupRowView[] _benchRows;
    //투수진 배열과 같은 순서 ([0]=선발 / [1~5]=중계 / [6]=마무리)
    [SerializeField] private LineupRowView[] _pitcherRows;
    [SerializeField] private TextMeshProUGUI _closerNoticeText;
    [SerializeField] private LineupRowView[] _upcomingRows;
    [SerializeField] private Button _applyButton;

    private Action _onApply;
    private Action _onResume;
    private LiveGameController _controller;
    private GameSession _session;
    //정지 중에는 경기가 흐르지 않으므로 Open 때 내 팀 · 상대 명단을 한 번 잡아 둔다
    private HitterSnapshot[] _lineup;
    private HitterSnapshot[] _bench;
    private PitcherSnapshot[] _pitchers;
    private HitterSnapshot[] _opponentLineup;
    private bool _isPlayerHome;
    private bool _isPlayerAttacking;
    private int _selectedBenchIndex = NoSelection;
    private int _selectedOrderIndex = NoSelection;
    private int _selectedPitcherSlot = LiveGameController.NoPitcherSubstitution;
    //마무리 투수로 바꿀 때 묻는 창. 처음 물을 때 만든다
    private ConfirmPopupView _confirmPopup;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action onApply, Action onResume)
    {
        _onApply = onApply;
        _onResume = onResume;
    }

    /// <summary>
    /// 정지 시점의 경기 상태로 화면을 구성한다. 공수에 따라 보여주는 목록이 다르다
    /// </summary>
    public void Open(GameSession session, LiveGameController controller, bool isPlayerHome)
    {
        if (session == null || controller == null)
        {
            Debug.LogError("[PauseSubstitutionScreen]: 경기 또는 교체 창구가 없습니다");
            return;
        }

        _session = session;
        _controller = controller;
        _isPlayerHome = isPlayerHome;

        GameState state = session.State;

        _isPlayerAttacking = state.IsTopInning != isPlayerHome;
        CacheRosters(session.Context);

        _selectedBenchIndex = NoSelection;
        _selectedOrderIndex = NoSelection;
        _selectedPitcherSlot = LiveGameController.NoPitcherSubstitution;

        _titleText.text = "교체";
        _situationText.text = BuildSituationText(state);

        RefreshLists();
        UpdateApplyState();
    }

    /// <summary>
    /// 열려 있는 확인 창을 먼저 닫는다
    /// </summary>
    public override bool HandleBack()
    {
        if (_confirmPopup == null || !_confirmPopup.IsOpen)
            return false;

        _confirmPopup.Close();

        return true;
    }

    protected override void OnHidden()
    {
        if (_confirmPopup != null)
            _confirmPopup.CloseImmediately();
    }

    protected override void BindEvents()
    {
        for (int i = 0; i < _orderRows.Length; i++)
        {
            int orderIndex = i;

            _orderRows[i].SetClickHandler(() => OnOrderSelected(orderIndex));
        }

        for (int i = 0; i < _benchRows.Length; i++)
        {
            int benchIndex = i;

            _benchRows[i].SetClickHandler(() => OnBenchSelected(benchIndex));
        }

        for (int i = 0; i < _pitcherRows.Length; i++)
        {
            int pitcherSlot = i;

            _pitcherRows[i].SetClickHandler(() => OnPitcherSelected(pitcherSlot));
        }

        Bind(_applyButton, OnApplyClicked);
        BindButton("ResumeButton", OnResumeClicked);
    }

    protected override void Build()
    {
        Image dim = UiBuilder.CreateImage(Root, "Dim", UiPalette.WithAlpha(UiPalette.BgApp, 0.9f));
        UiBuilder.Stretch(dim.rectTransform, 0f, 0f, 0f, 0f);
        dim.raycastTarget = true;

        RectTransform header = BroadcastPanel.Create(Root, "Header").rectTransform;
        UiBuilder.Place(header, SideMargin, HeaderTop, PanelWidth, HeaderHeight);

        _titleText = UiBuilder.CreateText(header, "Title", 50f, UiPalette.Text1);
        UiBuilder.Place(_titleText.rectTransform, 32f, 16f, 600f, 60f);
        _titleText.fontStyle = FontStyles.Bold;

        _situationText = UiBuilder.CreateText(header, "Situation", 30f, UiPalette.Text2);
        UiBuilder.Place(_situationText.rectTransform, 32f, 80f, PanelWidth - 64f, 40f);

        _preview = SubstitutionPreviewView.Bake(Root, PanelWidth, PreviewHeight);
        UiBuilder.Place(_preview.Root, SideMargin, PreviewTop, PanelWidth, PreviewHeight);

        RectTransform listArea = UiBuilder.CreateRect(Root, "ListArea");
        UiBuilder.Stretch(listArea, SideMargin, ListTop, SideMargin, ListBottom);

        BuildHitterLists(listArea);
        BuildPitcherList(listArea);

        _applyButton = UiBuilder.CreateButton(Root, "ApplyButton", "교체 적용", 42f, true, OnApplyClicked);
        BroadcastPanel.ApplyButtonStyle(_applyButton, true);
        PlaceBottomButton(_applyButton, 0f, 0.5f, SideMargin, -ColumnGap * 0.5f);

        Button resumeButton = UiBuilder.CreateButton(Root, "ResumeButton", "재개", 42f, false, OnResumeClicked);
        BroadcastPanel.ApplyButtonStyle(resumeButton, false);
        PlaceBottomButton(resumeButton, 0.5f, 1f, ColumnGap * 0.5f, -SideMargin);
    }

    //대타: 왼쪽 현재 타순 · 오른쪽 벤치. 두 판 모두 타순 9칸 높이로 줄을 나눈다
    private void BuildHitterLists(RectTransform listArea)
    {
        _hitterGroup = UiBuilder.CreateRect(listArea, "HitterGroup");
        UiBuilder.Stretch(_hitterGroup, 0f, 0f, 0f, 0f);

        RectTransform orderPanel = CreateListPanel(_hitterGroup, "OrderPanel", "현재 타순", out RectTransform orderRowArea);
        orderPanel.anchorMin = new Vector2(0f, 0f);
        orderPanel.anchorMax = new Vector2(0.5f, 1f);
        orderPanel.offsetMin = Vector2.zero;
        orderPanel.offsetMax = new Vector2(-ColumnGap * 0.5f, 0f);

        RectTransform benchPanel = CreateListPanel(_hitterGroup, "BenchPanel", "벤치", out RectTransform benchRowArea);
        benchPanel.anchorMin = new Vector2(0.5f, 0f);
        benchPanel.anchorMax = new Vector2(1f, 1f);
        benchPanel.offsetMin = new Vector2(ColumnGap * 0.5f, 0f);
        benchPanel.offsetMax = Vector2.zero;

        _orderRows = new LineupRowView[SimulationContext.LineupSize];

        for (int i = 0; i < _orderRows.Length; i++)
        {
            int orderIndex = i;

            _orderRows[i] = LineupRowView.Bake(orderRowArea, i, SimulationContext.LineupSize, true);
            _orderRows[i].SetClickHandler(() => OnOrderSelected(orderIndex));
        }

        _benchRows = new LineupRowView[SimulationContext.MaxBenchSize];

        for (int i = 0; i < _benchRows.Length; i++)
        {
            int benchIndex = i;

            _benchRows[i] = LineupRowView.Bake(benchRowArea, i, SimulationContext.LineupSize, false);
            _benchRows[i].SetClickHandler(() => OnBenchSelected(benchIndex));
        }
    }

    //투수: 위 판은 내 투수진, 남은 아래 판은 상대 다음 타자
    private void BuildPitcherList(RectTransform listArea)
    {
        _pitcherGroup = UiBuilder.CreateRect(listArea, "PitcherGroup");
        UiBuilder.Stretch(_pitcherGroup, 0f, 0f, 0f, 0f);

        CreatePanelForPitchers(out RectTransform rowArea);
        CreatePanelForUpcoming(out RectTransform upcomingArea);

        _upcomingRows = new LineupRowView[UpcomingBatterCount];

        for (int i = 0; i < _upcomingRows.Length; i++)
            _upcomingRows[i] = LineupRowView.Bake(upcomingArea, i, UpcomingBatterCount, true);

        _pitcherRows = new LineupRowView[SimulationContext.PitcherSlotCount];

        for (int i = 0; i < _pitcherRows.Length; i++)
        {
            int pitcherSlot = i;

            _pitcherRows[i] = LineupRowView.Bake(rowArea, i / PitcherColumnCount, PitcherRowCount, false);
            _pitcherRows[i].SetClickHandler(() => OnPitcherSelected(pitcherSlot));

            if (i != SimulationContext.CloserSlot)
                NarrowToColumn(_pitcherRows[i].Root, i % PitcherColumnCount);
        }
    }

    //한 줄을 가득 채운 칸을 왼쪽(0) · 오른쪽(1) 절반으로 줄인다
    private static void NarrowToColumn(RectTransform rect, int column)
    {
        float halfGap = PitcherCellGap * 0.5f;

        rect.anchorMin = new Vector2(column * 0.5f, rect.anchorMin.y);
        rect.anchorMax = new Vector2((column + 1) * 0.5f, rect.anchorMax.y);
        rect.offsetMin = new Vector2(column == 0 ? 0f : halfGap, 0f);
        rect.offsetMax = new Vector2(column == 0 ? -halfGap : 0f, 0f);
    }

    //내 투수진 판. 마무리가 오른 뒤에는 제목 줄 오른쪽에 더 바꿀 수 없다고 알린다
    private void CreatePanelForPitchers(out RectTransform rowArea)
    {
        RectTransform panel = CreateListPanel(_pitcherGroup, "PitcherPanel", "투수진", out rowArea);

        panel.anchorMin = new Vector2(0f, 1f - PitcherPanelRatio);
        panel.anchorMax = new Vector2(1f, 1f);
        panel.offsetMin = new Vector2(0f, -ListChromeHeight * (1f - PitcherPanelRatio));
        panel.offsetMax = Vector2.zero;

        _closerNoticeText = UiBuilder.CreateLabel(panel, "CloserNotice", "마무리 투수가 올라 더 이상 교체할 수 없습니다", 26f,
            UiPalette.StateReserved, TextAlignmentOptions.MidlineRight);
        UiBuilder.PlaceRight(_closerNoticeText.rectTransform, ListPadding + 12f, 14f, 640f, 36f);
        _closerNoticeText.enabled = false;
    }

    //상대 다음 타자 판. 투수진 판 아래 남은 자리를 채운다
    private void CreatePanelForUpcoming(out RectTransform rowArea)
    {
        RectTransform panel = CreateListPanel(_pitcherGroup, "UpcomingPanel", "상대 다음 타자", out rowArea);

        panel.anchorMin = new Vector2(0f, 0f);
        panel.anchorMax = new Vector2(1f, 1f - PitcherPanelRatio);
        panel.offsetMin = Vector2.zero;
        panel.offsetMax = new Vector2(0f, -ListChromeHeight * (1f - PitcherPanelRatio) - ColumnGap);
    }

    //제목 줄이 있는 목록 판. 줄은 rowArea 안에 깐다
    private static RectTransform CreateListPanel(RectTransform parent, string name, string title, out RectTransform rowArea)
    {
        RectTransform panel = BroadcastPanel.Create(parent, name).rectTransform;

        TextMeshProUGUI header = UiBuilder.CreateLabel(panel, "Header", title, 26f, UiPalette.Text2);
        UiBuilder.Place(header.rectTransform, ListPadding + 12f, 14f, 400f, 36f);
        header.fontStyle = FontStyles.Bold;

        rowArea = UiBuilder.CreateRect(panel, "Rows");
        UiBuilder.Stretch(rowArea, ListPadding, ListHeaderHeight, ListPadding, ListBottomPadding);

        return panel;
    }

    //화면 아래 가로 절반 버튼
    private static void PlaceBottomButton(Button button, float anchorLeft, float anchorRight, float left, float right)
    {
        RectTransform rect = button.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(anchorLeft, 0f);
        rect.anchorMax = new Vector2(anchorRight, 0f);
        rect.pivot = new Vector2(0f, 0f);
        rect.offsetMin = new Vector2(left, ButtonBottom);
        rect.offsetMax = new Vector2(right, ButtonBottom + ButtonHeight);
    }

    //내 팀 타순 · 벤치 · 투수진과 상대 타순을 잡아 둔다
    private void CacheRosters(SimulationContext context)
    {
        _lineup = _isPlayerHome ? context.HomeLineup : context.AwayLineup;
        _bench = _isPlayerHome ? context.HomeBench : context.AwayBench;
        _pitchers = _isPlayerHome ? context.HomePitchers : context.AwayPitchers;
        _opponentLineup = _isPlayerHome ? context.AwayLineup : context.HomeLineup;
    }

    //지금 마운드에 있는 내 팀 투수
    private PitcherState GetCurrentPitcher()
    {
        GameState state = _session.State;

        return _isPlayerHome ? state.HomePitcherState : state.AwayPitcherState;
    }

    //마무리 투수가 올라 있는지. 그 뒤로는 투수를 바꿀 수 없다
    private bool IsCloserPitching()
    {
        PitcherState currentPitcher = GetCurrentPitcher();

        return currentPitcher != null && currentPitcher.PitcherSlotIndex == SimulationContext.CloserSlot;
    }

    //공수에 따라 좌우 목록을 다시 채운다
    private void RefreshLists()
    {
        GameState state = _session.State;

        _hitterGroup.gameObject.SetActive(_isPlayerAttacking);
        _pitcherGroup.gameObject.SetActive(!_isPlayerAttacking);

        for (int i = 0; i < _orderRows.Length; i++)
        {
            bool shown = _isPlayerAttacking && i < _lineup.Length;

            _orderRows[i].SetVisible(shown);

            if (!shown)
                continue;

            _orderRows[i].SetHitter(i + 1, _lineup[i], true);
            _orderRows[i].SetState(i == _selectedOrderIndex ? UiRowState.Selected : UiRowState.Normal);
        }

        for (int i = 0; i < _benchRows.Length; i++)
        {
            _benchRows[i].SetVisible(_isPlayerAttacking);

            if (!_isPlayerAttacking)
                continue;

            if (i >= _bench.Length)
            {
                _benchRows[i].SetEmpty("빈 슬롯");
                continue;
            }

            _benchRows[i].SetHitter(0, _bench[i], true);

            if (state.IsBenchUsed(_isPlayerHome, i))
                _benchRows[i].SetState(UiRowState.Used);
            else
                _benchRows[i].SetState(i == _selectedBenchIndex ? UiRowState.Selected : UiRowState.Normal);
        }

        PitcherState currentPitcher = GetCurrentPitcher();
        int currentSlot = currentPitcher == null ? -1 : currentPitcher.PitcherSlotIndex;
        bool isLocked = IsCloserPitching();

        _closerNoticeText.enabled = isLocked;

        for (int slot = 0; slot < _pitcherRows.Length; slot++)
        {
            bool shown = !_isPlayerAttacking && slot < _pitchers.Length;

            _pitcherRows[slot].SetVisible(shown);

            if (!shown)
                continue;

            _pitcherRows[slot].SetPitcher(_pitchers[slot], true);

            if (slot == currentSlot)
                _pitcherRows[slot].SetState(UiRowState.Pitching);
            else if (state.IsPitcherUsed(_isPlayerHome, slot))
                _pitcherRows[slot].SetState(UiRowState.Used);
            else if (isLocked)
                _pitcherRows[slot].SetState(UiRowState.Locked);
            else
                _pitcherRows[slot].SetState(slot == _selectedPitcherSlot ? UiRowState.Selected : UiRowState.Normal);
        }

        if (!_isPlayerAttacking)
            FillUpcomingBatters(state);
    }

    //수비 중일 때 상대 타순에서 지금 타자부터 셋
    private void FillUpcomingBatters(GameState state)
    {
        int battingIndex = _isPlayerHome ? state.AwayBattingIndex : state.HomeBattingIndex;

        for (int i = 0; i < _upcomingRows.Length; i++)
        {
            int order = (Mathf.Max(0, battingIndex) + i) % _opponentLineup.Length;

            _upcomingRows[i].SetHitter(order + 1, _opponentLineup[order], false);
        }
    }

    //벤치 줄. 이미 쓴 선수 · 빈 칸은 고를 수 없고 같은 줄을 다시 누르면 선택을 푼다
    private void OnBenchSelected(int benchIndex)
    {
        if (!_isPlayerAttacking)
            return;

        if (benchIndex >= _bench.Length || _session.State.IsBenchUsed(_isPlayerHome, benchIndex))
            return;

        _selectedBenchIndex = _selectedBenchIndex == benchIndex ? NoSelection : benchIndex;

        RefreshLists();
        UpdateApplyState();
    }

    //타순 줄. 같은 줄을 다시 누르면 선택을 푼다
    private void OnOrderSelected(int orderIndex)
    {
        if (!_isPlayerAttacking)
            return;

        _selectedOrderIndex = _selectedOrderIndex == orderIndex ? NoSelection : orderIndex;

        RefreshLists();
        UpdateApplyState();
    }

    //투수 칸. 등판 중이거나 이미 던진 투수는 고를 수 없고, 마무리가 오른 뒤에는 아무도 고를 수 없다
    private void OnPitcherSelected(int pitcherSlot)
    {
        if (_isPlayerAttacking || IsCloserPitching())
            return;

        PitcherState currentPitcher = GetCurrentPitcher();

        if (currentPitcher != null && currentPitcher.PitcherSlotIndex == pitcherSlot)
            return;

        if (_session.State.IsPitcherUsed(_isPlayerHome, pitcherSlot))
            return;

        _selectedPitcherSlot = _selectedPitcherSlot == pitcherSlot
            ? LiveGameController.NoPitcherSubstitution
            : pitcherSlot;

        RefreshLists();
        UpdateApplyState();
    }

    //교체 가능 여부와 나가는 선수 → 들어오는 선수 미리보기를 갱신한다
    private void UpdateApplyState()
    {
        if (_isPlayerAttacking)
        {
            _applyButton.interactable = _selectedBenchIndex != NoSelection && _selectedOrderIndex != NoSelection;
            ShowHitterPreview();
            return;
        }

        _applyButton.interactable = _selectedPitcherSlot != LiveGameController.NoPitcherSubstitution;
        ShowPitcherPreview();
    }

    //대타 미리보기. 고른 타순 선수가 나가고 고른 벤치 선수가 들어온다
    private void ShowHitterPreview()
    {
        if (_selectedOrderIndex != NoSelection)
        {
            HitterSnapshot outgoing = _lineup[_selectedOrderIndex];

            _preview.SetPlayer(true, outgoing.InstanceId, outgoing.Name,
                $"{_selectedOrderIndex + 1}번 · {outgoing.Position} · OVR {outgoing.OVR}");
        }
        else
        {
            _preview.SetEmpty(true);
        }

        if (_selectedBenchIndex != NoSelection)
        {
            HitterSnapshot incoming = _bench[_selectedBenchIndex];

            _preview.SetPlayer(false, incoming.InstanceId, incoming.Name,
                $"{incoming.Position} · OVR {incoming.OVR}");
            return;
        }

        _preview.SetEmpty(false);
    }

    //투수 미리보기. 등판 중인 투수가 나가고 고른 대기 투수가 들어온다
    private void ShowPitcherPreview()
    {
        PitcherState currentPitcher = GetCurrentPitcher();

        if (currentPitcher != null)
        {
            PitcherSnapshot outgoing = currentPitcher.Snapshot;

            _preview.SetPlayer(true, outgoing.InstanceId, outgoing.Name,
                $"{outgoing.Position} · OVR {outgoing.OVR}");
        }
        else
        {
            _preview.SetEmpty(true);
        }

        if (_selectedPitcherSlot != LiveGameController.NoPitcherSubstitution)
        {
            PitcherSnapshot incoming = _pitchers[_selectedPitcherSlot];

            _preview.SetPlayer(false, incoming.InstanceId, incoming.Name,
                $"{incoming.Position} · OVR {incoming.OVR}");
            return;
        }

        _preview.SetEmpty(false);
    }

    //교체 적용. 마무리 투수로 바꾸는 것은 되돌릴 수 없어 먼저 묻는다
    private void OnApplyClicked()
    {
        if (_isPlayerAttacking || _selectedPitcherSlot != SimulationContext.CloserSlot)
        {
            ApplySelection();
            return;
        }

        if (_confirmPopup == null)
            _confirmPopup = ConfirmPopupView.Create(Root);

        _confirmPopup.Show("마무리 투수 교체", "마무리 투수로 교체하면\n더 이상 투수를 교체할 수 없습니다", "교체하시겠습니까?", ApplySelection);
    }

    //고른 교체를 예약한다. 예약이 받아들여졌을 때만 화면을 닫는다
    private void ApplySelection()
    {
        bool isReserved = _isPlayerAttacking
            ? _controller.ReserveHitterSubstitution(_selectedOrderIndex, _selectedBenchIndex)
            : _controller.ReservePitcherSubstitution(_selectedPitcherSlot);

        if (isReserved)
            _onApply?.Invoke();
    }

    //재개. 고르던 예약을 지우고 경기로 돌아간다
    private void OnResumeClicked()
    {
        _controller.ClearReservations();
        _onResume?.Invoke();
    }

    //머리 판 상황 줄 (이닝 · 아웃 · 점수 · 주자)
    private static string BuildSituationText(GameState state)
    {
        string inning = PlayLogTextProvider.GetInningChipText(state.Inning, state.IsTopInning);

        return $"{inning}  {state.OutCount}아웃  ·  {state.AwayScore} - {state.HomeScore}  ·  {GetRunnerText(state)}";
    }

    //1 · 2 · 3루 점유를 비트로 묶어 문구 표에서 꺼낸다
    private static string GetRunnerText(GameState state)
    {
        int occupied = (state.FirstBase != GameState.NoRunner ? 1 : 0)
                     | (state.SecondBase != GameState.NoRunner ? 2 : 0)
                     | (state.ThirdBase != GameState.NoRunner ? 4 : 0);

        return RunnerTexts[occupied];
    }
}
