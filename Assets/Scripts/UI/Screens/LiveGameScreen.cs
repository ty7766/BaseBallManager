using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// ② 경기 중 화면. 타석 결과가 한 줄씩 흐르고 조작은 건너뛰기 · 배속 · 일시정지뿐이다 (명세 ② · 6-5 · 중계 그래픽 B안)
/// </summary>
public class LiveGameScreen : UiScreenBehaviour
{
    private const float SideMargin = 24f;
    private const float PanelGap = 16f;
    private const float MatchupGap = 12f;
    private const float DiamondPanelWidth = 200f;
    private const float OutsTop = 56f;
    private const float DiamondTop = 134f;
    private const float FooterHeight = 120f;
    private const float DiamondSize = 176f;
    private const float FooterButtonTop = 8f;
    private const float FooterButtonHeight = 104f;
    private const float FooterButtonGap = 16f;
    private const float IconButtonWidth = 150f;
    private const float SkipButtonWidth = 220f;
    private const float IconHeight = 60f;
    private const float SpeedIconWidth = 90f;
    private const float SpinnerSize = 52f;
    //왼쪽 안내 글자가 건너뛰기 버튼과 겹치지 않는 폭
    private const float HintWidth = 460f;
    //1배속 단계 (옆세모 하나)
    private const int FirstSpeedStep = 1;

    [SerializeField] private ScoreboardView _scoreboard;
    [SerializeField] private OutCountView _outs;
    [SerializeField] private BaseDiamondView _diamond;
    [SerializeField] private MatchupSideView _awaySide;
    [SerializeField] private MatchupSideView _homeSide;
    [SerializeField] private PlayLogView _playLog;
    [SerializeField] private Button _pauseButton;
    [SerializeField] private Image _pauseIcon;
    [SerializeField] private Image _pauseSpinner;
    [SerializeField] private TextMeshProUGUI _pauseHintText;
    [SerializeField] private TextMeshProUGUI _modeText;
    [SerializeField] private Button _speedButton;
    [SerializeField] private Image _speedIcon;
    [SerializeField] private Button _skipButton;

    private Action _onPauseRequested;
    private Action _onSpeedRequested;
    private Action _onSkipRequested;
    private UiTween _pauseSpinTween;
    private GameSession _session;
    private bool _isPlayerHome;
    //공격할 때 루를 채울 두 팀 색
    private Color _awayColor;
    private Color _homeColor;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action onPauseRequested, Action onSpeedRequested, Action onSkipRequested)
    {
        _onPauseRequested = onPauseRequested;
        _onSpeedRequested = onSpeedRequested;
        _onSkipRequested = onSkipRequested;
    }

    /// <summary>
    /// 관전할 경기를 연결하고 중계를 비운다
    /// </summary>
    public void BeginGame(GameSession session, string awayTeamName, string homeTeamName, bool isPlayerHome)
    {
        if (session == null)
        {
            Debug.LogError("[LiveGameScreen]: 관전할 경기가 없습니다");
            return;
        }

        _session = session;
        _isPlayerHome = isPlayerHome;
        _awayColor = UiPalette.GetTeamColorOnDark(awayTeamName);
        _homeColor = UiPalette.GetTeamColorOnDark(homeTeamName);

        _scoreboard.SetTeams(awayTeamName, homeTeamName, isPlayerHome);
        _playLog.SetTeams(awayTeamName, homeTeamName);
        _playLog.Clear();

        Refresh();
    }

    /// <summary>
    /// 스코어보드 · 아웃 · 주자 · 현재 대결을 현재 상태로 갱신한다
    /// </summary>
    public void Refresh()
    {
        if (_session == null)
            return;

        GameState state = _session.State;
        SimulationContext context = _session.Context;

        _scoreboard.Refresh(state);
        _outs.SetOutCount(state.OutCount);
        _diamond.Refresh(state, state.IsTopInning ? _awayColor : _homeColor);

        bool isAwayAttacking = state.IsTopInning;
        bool batterIsPlayerCard = isAwayAttacking != _isPlayerHome;
        MatchupSideView battingSide = isAwayAttacking ? _awaySide : _homeSide;
        MatchupSideView pitchingSide = isAwayAttacking ? _homeSide : _awaySide;

        HitterSnapshot[] battingLineup = isAwayAttacking ? context.AwayLineup : context.HomeLineup;
        int battingIndex = isAwayAttacking ? state.AwayBattingIndex : state.HomeBattingIndex;

        if (battingIndex >= 0 && battingIndex < battingLineup.Length)
        {
            HitterSnapshot nextBatter = battingLineup[(battingIndex + 1) % battingLineup.Length];

            battingSide.ShowBatting(battingLineup[battingIndex], battingIndex + 1, nextBatter, batterIsPlayerCard);
        }

        pitchingSide.ShowPitching(isAwayAttacking ? state.HomePitcherState : state.AwayPitcherState, !batterIsPlayerCard);
    }

    /// <summary>
    /// 타석 로그 1건을 중계에 추가한다
    /// </summary>
    public void AppendBatterLog(SimulationBatterLog log)
    {
        _playLog.AppendBatterLog(log);
    }

    /// <summary>
    /// 도루 로그 1건을 중계에 추가한다
    /// </summary>
    public void AppendStealLog(SimulationStealLog log)
    {
        _playLog.AppendStealLog(log);

        if (log != null)
            _diamond.PlaySteal(log.FromBase, log.IsSuccess);
    }

    /// <summary>
    /// 일시정지 버튼 3상태 (명세 6-4). 자동 모드면 흐린 아이콘으로 비활성, 예약되면 아이콘 대신 스피너가 돈다
    /// </summary>
    public void SetPauseState(bool isManualMode, bool isPauseRequested)
    {
        _pauseButton.interactable = isManualMode && !isPauseRequested;
        _modeText.text = isManualMode ? "수동 교체" : "자동 교체";

        UiAnimator.Cancel(_pauseSpinTween);
        _pauseSpinTween = null;
        _pauseIcon.gameObject.SetActive(!isPauseRequested);
        _pauseIcon.color = isManualMode ? UiPalette.Text1 : UiPalette.TextOff;
        _pauseSpinner.gameObject.SetActive(isPauseRequested);

        if (isPauseRequested)
            _pauseSpinTween = UiEffects.SpinForever(_pauseSpinner, "Common/spinner_");

        _pauseHintText.text = GetPauseHint(isManualMode, isPauseRequested);
        _pauseHintText.color = isManualMode ? UiPalette.StateReserved : UiPalette.TextOff;
    }

    /// <summary>
    /// 배속 버튼 아이콘. 단계만큼 옆세모가 늘고, 1배속보다 빠르면 금색으로 켜진다
    /// </summary>
    public void SetPlaybackSpeedStep(int step)
    {
        _speedIcon.sprite = UiSprites.Get(UiSprites.IconSpeedPrefix + step);
        _speedIcon.color = step > FirstSpeedStep ? UiPalette.AccentGold : UiPalette.Text1;
    }

    /// <summary>
    /// 아직 움직이는 연출을 끊는다 (교체 화면이 덮을 때 · 화면을 떠날 때)
    /// </summary>
    public void StopRunningEffects()
    {
        _diamond.StopSteal();
    }

    protected override void OnHidden()
    {
        StopRunningEffects();
    }

    protected override void BindEvents()
    {
        Bind(_pauseButton, OnPauseClicked);
        Bind(_speedButton, OnSpeedClicked);
        Bind(_skipButton, OnSkipClicked);
    }

    protected override void Build()
    {
        float matchupTop = SideMargin + ScoreboardView.BoardHeight + PanelGap;
        float logTop = matchupTop + MatchupSideView.PanelHeight + PanelGap;

        _scoreboard = ScoreboardView.Bake(Root);
        UiBuilder.Place(_scoreboard.Root, SideMargin, SideMargin, ScoreboardView.BoardWidth, ScoreboardView.BoardHeight);

        BuildMatchup(matchupTop);

        _playLog = PlayLogView.Bake(Root);
        UiBuilder.Stretch(_playLog.Root, SideMargin, logTop, SideMargin, FooterHeight + SideMargin + PanelGap);

        RectTransform footer = UiBuilder.CreateRect(Root, "Footer");
        footer.anchorMin = new Vector2(0f, 0f);
        footer.anchorMax = new Vector2(1f, 0f);
        footer.pivot = new Vector2(0.5f, 0f);
        footer.offsetMin = new Vector2(SideMargin, 16f);
        footer.offsetMax = new Vector2(-SideMargin, 16f + FooterHeight);

        _modeText = UiBuilder.CreateText(footer, "Mode", 30f, UiPalette.Text2);
        UiBuilder.Place(_modeText.rectTransform, 8f, 10f, 300f, 40f);
        _modeText.fontStyle = FontStyles.Bold;

        _pauseHintText = UiBuilder.CreateText(footer, "PauseHint", 26f, UiPalette.StateReserved);
        UiBuilder.Place(_pauseHintText.rectTransform, 8f, 54f, HintWidth, 36f);

        _pauseButton = CreateFooterButton(footer, "PauseButton", string.Empty, 0f, IconButtonWidth, OnPauseClicked);
        _pauseIcon = CreateButtonIcon(_pauseButton, "PauseIcon", UiSprites.IconPause, UiPalette.Text1, IconHeight, IconHeight);
        _pauseSpinner = CreateButtonIcon(_pauseButton, "PauseSpinner", UiSprites.Spinner, UiPalette.StateReserved, SpinnerSize, SpinnerSize);
        _pauseSpinner.gameObject.SetActive(false);

        _speedButton = CreateFooterButton(footer, "SpeedButton", string.Empty, IconButtonWidth + FooterButtonGap, IconButtonWidth, OnSpeedClicked);
        _speedIcon = CreateButtonIcon(_speedButton, "SpeedIcon", UiSprites.IconSpeedPrefix + FirstSpeedStep, UiPalette.Text1, SpeedIconWidth, IconHeight);

        _skipButton = CreateFooterButton(footer, "SkipButton", "건너뛰기", (IconButtonWidth + FooterButtonGap) * 2f, SkipButtonWidth, OnSkipClicked);
    }

    //아래 줄 버튼 하나. right 는 줄 오른쪽 끝에서 안쪽으로
    private static Button CreateFooterButton(RectTransform footer, string name, string label, float right, float width, UnityAction onClick)
    {
        Button button = UiBuilder.CreateButton(footer, name, label, 38f, false, onClick);

        BroadcastPanel.ApplyButtonStyle(button, false);
        UiBuilder.PlaceRight(button.GetComponent<RectTransform>(), right, FooterButtonTop, width, FooterButtonHeight);

        return button;
    }

    //버튼 한가운데 아이콘
    private static Image CreateButtonIcon(Button button, string name, string spritePath, Color color, float width, float height)
    {
        Image icon = UiBuilder.CreateImage(button.transform, name, color, spritePath);
        RectTransform rect = icon.rectTransform;

        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(width, height);

        return icon;
    }

    //원정 선수 판 · 아웃과 루 판 · 홈 선수 판을 떼어 둔다. 자리는 위 스코어보드의 팀 자리와 같다
    private void BuildMatchup(float top)
    {
        float height = MatchupSideView.PanelHeight;
        float sideWidth = (ScoreboardView.BoardWidth - DiamondPanelWidth - MatchupGap * 2f) * 0.5f;

        _awaySide = MatchupSideView.Bake(Root, "AwaySide", sideWidth, false);
        UiBuilder.Place(_awaySide.Root, SideMargin, top, sideWidth, height);

        RectTransform diamondPanel = BroadcastPanel.Create(Root, "DiamondPanel").rectTransform;
        UiBuilder.Place(diamondPanel, SideMargin + sideWidth + MatchupGap, top, DiamondPanelWidth, height);

        _outs = OutCountView.Bake(diamondPanel);
        UiBuilder.Place(_outs.Root, (DiamondPanelWidth - OutCountView.Width) * 0.5f, OutsTop, OutCountView.Width, OutCountView.Height);

        _diamond = BaseDiamondView.Bake(diamondPanel, DiamondSize);
        UiBuilder.Place(_diamond.Root, (DiamondPanelWidth - DiamondSize) * 0.5f, DiamondTop, DiamondSize, DiamondSize);

        _homeSide = MatchupSideView.Bake(Root, "HomeSide", sideWidth, true);
        UiBuilder.PlaceRight(_homeSide.Root, SideMargin, top, sideWidth, height);
    }

    //왼쪽 아래 안내 글자. 평소에는 비워 둔다
    private static string GetPauseHint(bool isManualMode, bool isPauseRequested)
    {
        if (!isManualMode)
            return "자동 교체 모드에서는 멈출 수 없습니다";

        return isPauseRequested ? "진행 중인 타석이 끝나면 멈춥니다" : string.Empty;
    }

    //일시정지 버튼
    private void OnPauseClicked()
    {
        _onPauseRequested?.Invoke();
    }

    //배속 버튼
    private void OnSpeedClicked()
    {
        _onSpeedRequested?.Invoke();
    }

    //건너뛰기 버튼
    private void OnSkipClicked()
    {
        _onSkipRequested?.Invoke();
    }
}
