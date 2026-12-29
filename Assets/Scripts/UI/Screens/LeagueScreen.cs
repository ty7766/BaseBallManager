using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 리그 화면. 다음 경기 · 순위표 · 교체 모드를 보여주고 경기로 넘긴다 (명세 5장 · 중계 그래픽 B안).
/// 버튼은 로비와 같은 아이콘 칸으로 아래에 모으고, 맨 아래 줄은 경기 시작 + 연속 경기, 시즌이 끝나면 시즌 보상이 통째로 쓴다
/// </summary>
public class LeagueScreen : UiScreenBehaviour
{
    private const float SideMargin = 24f;
    private const float PanelWidth = 1032f;
    private const float Gap = 16f;
    private const float BottomMargin = 40f;
    private const float StartHeight = 168f;
    private const float StartFontSize = 46f;
    private const float ConsecutiveWidth = 360f;
    private const float ConsecutiveFontSize = 42f;
    private const float MenuHeight = 150f;
    private const float MenuFontSize = 36f;
    private const float ModeHeight = 120f;
    private const float TierEmblemSize = 108f;
    private const float TierTextLeft = 132f;
    private const float NextGameTop = 128f;
    private const float NextGameHeight = 212f;
    private const float NextGameLogoSize = 146f;
    private const float NextGameTextLeft = 200f;
    private const float MessageTextLeft = 32f;
    private const float StandingsTop = 356f;
    private const float NoticeFontSize = 28f;
    private const float SideFontSize = 36f;
    private const float OpponentFieldRatio = 0.55f;
    private const float SwitchWidth = 400f;
    private const float SwitchHeight = 84f;

    [SerializeField] private Image _tierEmblem;
    [SerializeField] private TextMeshProUGUI _tierText;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private Image _opponentField;
    [SerializeField] private Image _opponentEdgeEmblem;
    [SerializeField] private TeamEmblemView _opponentLogo;
    [SerializeField] private TextMeshProUGUI _nextLabelText;
    [SerializeField] private TextMeshProUGUI _nextGameText;
    [SerializeField] private TextMeshProUGUI _noticeText;
    [SerializeField] private StandingsTableView _standings;
    [SerializeField] private ModeSwitchView _modeSwitch;
    [SerializeField] private TextMeshProUGUI _modeHintText;
    [SerializeField] private LobbyMenuTileView _startTile;
    [SerializeField] private LobbyMenuTileView _consecutiveTile;
    [SerializeField] private LobbyMenuTileView _claimTile;
    [SerializeField] private LobbyMenuTileView _lobbyTile;
    [SerializeField] private LobbyMenuTileView _postSeasonTile;

    private Action _onStartGame;
    private Action<int> _onStartConsecutive;
    private Action _onToggleMode;
    private Action _onClaimRewards;
    private Action _onBackToLobby;
    private Action _onOpenPostSeason;
    //연속 경기 수를 고르는 창. 처음 열 때 만든다
    private ConsecutiveGamePopupView _consecutivePopup;
    private int _remainingGameCount;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action onStartGame, Action<int> onStartConsecutive, Action onToggleMode,
        Action onClaimRewards, Action onBackToLobby, Action onOpenPostSeason)
    {
        _onStartGame = onStartGame;
        _onStartConsecutive = onStartConsecutive;
        _onToggleMode = onToggleMode;
        _onClaimRewards = onClaimRewards;
        _onBackToLobby = onBackToLobby;
        _onOpenPostSeason = onOpenPostSeason;
    }

    /// <summary>
    /// 다음 경기 · 순위표 · 모드를 현재 상태로 갱신한다
    /// </summary>
    public void Refresh(LeagueSeason season, LeagueStandingRow[] ranking, LeagueGame? nextGame,
        string playerTeamName, SubstitutionMode substitutionMode, bool hasPostSeason)
    {
        _postSeasonTile.SetInteractable(hasPostSeason);
        RefreshMode(substitutionMode);
        _standings.Fill(ranking, playerTeamName);

        _remainingGameCount = season == null ? 0 : season.TotalDayCount - season.CurrentDayIndex;

        _tierEmblem.enabled = season != null;

        if (season == null)
        {
            _tierText.text = "리그";
            _progressText.text = string.Empty;
            ShowNextGameMessage("리그", "진행 중인 리그가 없습니다", string.Empty);
            ShowPlayTiles(true, false);
            return;
        }

        _tierEmblem.sprite = UiSprites.Get(LeagueTierNames.GetEmblemPath(LeagueTierNames.GetGroup(season.Tier)));
        _tierText.text = $"{LeagueTierNames.Get(season.Tier)} 리그";
        _progressText.text = $"{season.CurrentDayIndex} / {season.TotalDayCount} 경기";

        bool finished = season.IsFinished;

        ShowPlayTiles(!finished, true);

        if (finished)
        {
            string notice = season.RewardsGranted
                ? "보상을 받았습니다. 다음 리그로 넘어갈 수 있습니다"
                : "시즌 보상을 받으세요";

            ShowNextGameMessage("이번 시즌", "시즌 종료", notice);
        }
        else if (nextGame.HasValue)
        {
            ShowNextGame(nextGame.Value, playerTeamName);
        }
    }

    /// <summary>
    /// 교체 모드 스위치 위치와 설명 문구만 바꾼다 (화면 전체는 다시 그리지 않는다)
    /// </summary>
    public void RefreshMode(SubstitutionMode substitutionMode)
    {
        bool isManual = substitutionMode == SubstitutionMode.Manual;

        _modeSwitch.SetMode(isManual);
        _modeHintText.text = isManual
            ? "자동 교체에 더해 경기 중 일시정지로 직접 교체"
            : "자동 교체만 · 경기 중에는 멈출 수 없음";
    }

    /// <summary>
    /// 열려 있는 경기 수 창을 먼저 닫는다
    /// </summary>
    public override bool HandleBack()
    {
        if (_consecutivePopup == null || !_consecutivePopup.IsOpen)
            return false;

        _consecutivePopup.Close();

        return true;
    }

    protected override void OnHidden()
    {
        if (_consecutivePopup != null)
            _consecutivePopup.CloseImmediately();
    }

    protected override void BindEvents()
    {
        Bind(_startTile.Button, OnStartClicked);
        Bind(_consecutiveTile.Button, OnConsecutiveClicked);
        Bind(_claimTile.Button, OnClaimClicked);
        Bind(_lobbyTile.Button, OnBackClicked);
        Bind(_postSeasonTile.Button, OnPostSeasonClicked);
        _modeSwitch.SetToggleHandler(OnToggleModeClicked);
    }

    protected override void Build()
    {
        _tierEmblem = UiBuilder.CreateImage(Root, "TierEmblem", Color.white);
        _tierEmblem.preserveAspect = true;
        UiBuilder.Place(_tierEmblem.rectTransform, 18f, 10f, TierEmblemSize, TierEmblemSize);

        _tierText = UiBuilder.CreateText(Root, "Tier", 48f, UiPalette.Text1);
        UiBuilder.Place(_tierText.rectTransform, TierTextLeft, 36f, 560f, 56f);
        _tierText.fontStyle = FontStyles.Bold;

        _progressText = BroadcastPanel.CreateNumber(Root, "Progress", 34f, UiPalette.Text2, TextAlignmentOptions.Right);
        UiBuilder.PlaceRight(_progressText.rectTransform, 32f, 44f, 360f, 44f);

        BuildNextGamePanel();

        float startBottom = BottomMargin;
        float menuBottom = startBottom + StartHeight + Gap;
        float modeBottom = menuBottom + MenuHeight + Gap;
        float standingsBottom = modeBottom + ModeHeight + Gap;

        _standings = StandingsTableView.Bake(Root, PanelWidth);
        UiBuilder.Stretch(_standings.Root, SideMargin, StandingsTop, SideMargin, standingsBottom);

        BuildModePanel(modeBottom);

        float menuWidth = (PanelWidth - Gap) / 2f;

        _lobbyTile = CreateTile("LobbyButton", "로비로", "lobby", 0, menuWidth, menuBottom, OnBackClicked);
        _postSeasonTile = CreateTile("PostSeasonButton", "포스트시즌", "postseason", 1, menuWidth, menuBottom, OnPostSeasonClicked);

        float startWidth = PanelWidth - ConsecutiveWidth - Gap;

        _startTile = LobbyMenuTileView.Create(Root, "StartButton", "경기 시작", "league",
            new Vector2(startWidth, StartHeight), StartFontSize, true, OnStartClicked, true);
        PlaceBottom(_startTile.Root, SideMargin, startBottom, startWidth, StartHeight);

        _consecutiveTile = LobbyMenuTileView.Create(Root, "ConsecutiveButton", "연속 경기", "consecutive",
            new Vector2(ConsecutiveWidth, StartHeight), ConsecutiveFontSize, false, OnConsecutiveClicked, true);
        PlaceBottom(_consecutiveTile.Root, SideMargin + startWidth + Gap, startBottom, ConsecutiveWidth, StartHeight);

        _claimTile = LobbyMenuTileView.Create(Root, "ClaimButton", "시즌 보상 받기", "goldenglove",
            new Vector2(PanelWidth, StartHeight), StartFontSize, true, OnClaimClicked, true);
        PlaceBottom(_claimTile.Root, SideMargin, startBottom, PanelWidth, StartHeight);
        _claimTile.SetVisible(false);
    }

    //다음 경기 판: 상대 팀 색 면 · 걸친 엠블럼 · 로고 + "다음 경기" · 상대 · 안내
    private void BuildNextGamePanel()
    {
        Image panel = BroadcastPanel.Create(Root, "NextGamePanel", true);
        RectTransform rect = panel.rectTransform;

        UiBuilder.Place(rect, SideMargin, NextGameTop, PanelWidth, NextGameHeight);

        _opponentField = BroadcastPanel.CreateTeamField(rect, "OpponentField", false, OpponentFieldRatio);
        _opponentEdgeEmblem = BroadcastPanel.CreateEdgeEmblem(rect, "OpponentEdgeEmblem");

        _opponentLogo = TeamEmblemView.Bake(rect, NextGameLogoSize);
        UiBuilder.PlaceMiddle(_opponentLogo.Root, 28f, 0f, NextGameLogoSize, NextGameLogoSize);

        _nextLabelText = UiBuilder.CreateText(rect, "NextLabel", 32f, UiPalette.Text2);
        UiBuilder.Place(_nextLabelText.rectTransform, NextGameTextLeft, 26f, 400f, 42f);
        _nextLabelText.characterSpacing = 2f;

        _nextGameText = UiBuilder.CreateText(rect, "NextGame", 48f, UiPalette.Text1);
        UiBuilder.Place(_nextGameText.rectTransform, NextGameTextLeft, 72f, 600f, 60f);
        _nextGameText.fontStyle = FontStyles.Bold;

        _noticeText = UiBuilder.CreateText(rect, "Notice", NoticeFontSize, UiPalette.Text2);
        UiBuilder.Place(_noticeText.rectTransform, NextGameTextLeft, 142f, 800f, 44f);
    }

    //교체 모드 판: 왼쪽 "교체 모드" + 설명, 오른쪽 수동 · 자동 슬라이드 스위치
    private void BuildModePanel(float bottom)
    {
        Image panel = BroadcastPanel.Create(Root, "ModePanel");
        PlaceBottom(panel.rectTransform, SideMargin, bottom, PanelWidth, ModeHeight);

        TextMeshProUGUI title = UiBuilder.CreateText(panel.transform, "ModeTitle", 36f, UiPalette.Text1);
        UiBuilder.PlaceMiddle(title.rectTransform, 32f, 18f, 400f, 46f);
        title.text = "교체 모드";
        title.fontStyle = FontStyles.Bold;

        _modeHintText = UiBuilder.CreateText(panel.transform, "ModeHint", 24f, UiPalette.Text3);
        UiBuilder.PlaceMiddle(_modeHintText.rectTransform, 32f, -24f, 560f, 32f);

        _modeSwitch = ModeSwitchView.Bake(panel.transform, SwitchWidth, SwitchHeight, 32f);
        UiBuilder.PlaceMiddleRight(_modeSwitch.Root, 18f, 0f, SwitchWidth, SwitchHeight);
    }

    //로비로, 포스트시즌 메뉴
    private LobbyMenuTileView CreateTile(string name, string label, string icon, int column, float width,
        float bottom, UnityEngine.Events.UnityAction onClick)
    {
        LobbyMenuTileView tile = LobbyMenuTileView.Create(Root, name, label, icon,
            new Vector2(width, MenuHeight), MenuFontSize, false, onClick, true);

        PlaceBottom(tile.Root, SideMargin + column * (width + Gap), bottom, width, MenuHeight);

        return tile;
    }

    //화면 아래 기준 배치 (세로가 긴 기기에서도 버튼은 아래에 붙는다)
    private static void PlaceBottom(RectTransform rect, float x, float bottom, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 0f);
        rect.pivot = new Vector2(0f, 0f);
        rect.anchoredPosition = new Vector2(x, bottom);
        rect.sizeDelta = new Vector2(width, height);
    }

    //맨 아래 줄: 경기 시작 · 연속 경기를 보이거나, 그 자리에 시즌 보상을 보인다
    private void ShowPlayTiles(bool playVisible, bool interactable)
    {
        _startTile.SetVisible(playVisible);
        _startTile.SetInteractable(interactable);
        _consecutiveTile.SetVisible(playVisible);
        _consecutiveTile.SetInteractable(interactable);
        _claimTile.SetVisible(!playVisible);
    }

    //다음 경기 판에 상대 팀 로고,색,홈/원정을 채운다
    private void ShowNextGame(LeagueGame game, string playerTeamName)
    {
        bool isPlayerHome = game.HomeTeamName == playerTeamName;
        string opponent = game.GetOpponent(playerTeamName);

        _nextLabelText.text = "다음 경기";
        _nextGameText.text = $"vs {opponent}";
        _noticeText.text = isPlayerHome ? "HOME" : "AWAY";
        _noticeText.fontSize = SideFontSize;

        MoveNextGameTexts(NextGameTextLeft);
        _opponentLogo.SetVisible(true);
        _opponentLogo.SetTeam(opponent);
        BroadcastPanel.PaintTeamField(_opponentField, opponent);
        BroadcastPanel.PlaceEdgeEmblem(_opponentEdgeEmblem, opponent, false);
    }

    //상대가 없는 상태(시즌 종료 · 리그 없음): 로고 · 팀 색 없이 글자만
    private void ShowNextGameMessage(string label, string title, string notice)
    {
        _nextLabelText.text = label;
        _nextGameText.text = title;
        _noticeText.text = notice;
        _noticeText.fontSize = NoticeFontSize;

        MoveNextGameTexts(MessageTextLeft);
        _opponentLogo.SetVisible(false);
        _opponentField.color = Color.clear;
        _opponentEdgeEmblem.enabled = false;
    }

    //다음 경기 판의 글자 세 줄을 옮긴다. 로고가 없을 때는 왼쪽 끝에 붙인다
    private void MoveNextGameTexts(float left)
    {
        MoveTextLeft(_nextLabelText.rectTransform, left);
        MoveTextLeft(_nextGameText.rectTransform, left);
        MoveTextLeft(_noticeText.rectTransform, left);
    }

    //높이는 두고 왼쪽 위치만 바꾼다
    private static void MoveTextLeft(RectTransform rect, float left)
    {
        rect.anchoredPosition = new Vector2(left, rect.anchoredPosition.y);
    }

    //경기 시작 칸
    private void OnStartClicked()
    {
        _onStartGame?.Invoke();
    }

    //연속 경기 칸. 몇 경기를 치를지 먼저 고른다
    private void OnConsecutiveClicked()
    {
        if (_consecutivePopup == null)
            _consecutivePopup = ConsecutiveGamePopupView.Create(Root);

        _consecutivePopup.Show(_remainingGameCount, count => _onStartConsecutive?.Invoke(count));
    }

    //교체 모드 스위치
    private void OnToggleModeClicked()
    {
        _onToggleMode?.Invoke();
    }

    //시즌 보상 받기 칸
    private void OnClaimClicked()
    {
        _onClaimRewards?.Invoke();
    }

    //로비로 칸
    private void OnBackClicked()
    {
        _onBackToLobby?.Invoke();
    }

    //포스트시즌 칸
    private void OnPostSeasonClicked()
    {
        _onOpenPostSeason?.Invoke();
    }
}
