using System;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ③ 경기 후 화면. 최종 점수 판 · 구단 경험치 · 라인스코어 · 타자/투수 기록 (명세 ③). 이긴 경기면 잠시 뒤 MVP 창을 덮어 띄운다
/// </summary>
public class PostGameScreen : UiScreenBehaviour
{
    private static readonly string[] HitterHeaders =
    {
        "타석", "타수", "안타", "2타", "3타", "홈런", "타점", "득점", "볼넷", "삼진", "도루", "도실", "타율"
    };

    private static readonly string[] PitcherHeaders =
    {
        "이닝", "투구", "상대", "피안타", "피홈런", "실점", "볼넷", "탈삼진"
    };

    //숫자 열 폭. 타율 · 이닝("6 2/3")처럼 긴 값은 옆 칸을 건드리지 않게 넓게 잡는다
    private static readonly float[] HitterCellWidths =
    {
        88f, 88f, 88f, 88f, 88f, 88f, 88f, 88f, 88f, 88f, 88f, 88f, 148f
    };

    private static readonly float[] PitcherCellWidths =
    {
        184f, 104f, 104f, 104f, 104f, 104f, 104f, 104f
    };

    private const string AwayLabel = "AWAY";
    private const string HomeLabel = "HOME";
    private const float SideMargin = 24f;
    private const float PanelWidth = 1032f;
    private const float Gap = 16f;
    private const float ClubTop = SideMargin + FinalScoreboardView.BoardHeight + Gap;
    private const float ClubHeight = 108f;
    private const float LineScoreTop = ClubTop + ClubHeight + Gap;
    private const float TabTop = LineScoreTop + LineScoreView.TotalHeight + 24f;
    private const float TabHeight = 92f;
    private const float TabFontSize = 38f;
    private const float TabGap = 10f;
    private const float StatTabWidth = 246f;
    private const float TeamTabWidth = 246f;
    private const float TableTop = TabTop + TabHeight + 14f;
    private const float TableBottom = ButtonBottom + ButtonHeight + Gap;
    private const float TableInset = 8f;
    private const float NameColumnWidth = 300f;
    private const float ButtonHeight = 132f;
    private const float ButtonBottom = 32f;
    private const float ReturnWidth = 440f;
    private const float ClubLevelSize = 88f;
    private const float ClubTextLeft = 136f;
    private const float ClubExpSeconds = 0.9f;
    private const float ClubExpDelay = 0.4f;
    //스코어와 승리 연출을 먼저 보여 주고 MVP 창을 띄우기까지의 시간
    private const float MvpDelaySeconds = 1.1f;

    [SerializeField] private FinalScoreboardView _scoreboard;
    [SerializeField] private ClubLevelRingView _clubLevelRing;
    [SerializeField] private TextMeshProUGUI _clubExpText;
    [SerializeField] private TextMeshProUGUI _clubStateText;
    [SerializeField] private LineScoreView _lineScore;
    [SerializeField] private RectTransform _tablePanel;
    [SerializeField] private StatTableView _hitterTable;
    [SerializeField] private StatTableView _pitcherTable;
    [SerializeField] private Button _hitterTabButton;
    [SerializeField] private Button _pitcherTabButton;
    [SerializeField] private TeamSelectButtonView _awayTab;
    [SerializeField] private TeamSelectButtonView _homeTab;
    [SerializeField] private LobbyMenuTileView _returnTile;
    [SerializeField] private LobbyMenuTileView _nextGameTile;

    private Action _onReturn;
    private Action _onNextGame;
    private BoxScore _boxScore;
    private bool _showPitchers;
    private bool _showHome;
    //MVP 창. 처음 이긴 경기에서 만든다
    private GameMvpPopupView _mvpPopup;
    private UiTween _mvpDelayTween;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action onReturn, Action onNextGame)
    {
        _onReturn = onReturn;
        _onNextGame = onNextGame;
    }

    /// <summary>
    /// 끝난 경기의 박스스코어를 채운다
    /// </summary>
    public void SetResult(BoxScore boxScore, string awayTeamName, string homeTeamName, bool isPlayerHome)
    {
        if (boxScore == null)
        {
            Debug.LogError("[PostGameScreen]: 박스스코어가 없어 결과를 표시할 수 없습니다");
            return;
        }

        _boxScore = boxScore;
        _showHome = isPlayerHome;

        _scoreboard.SetResult(boxScore, awayTeamName, homeTeamName, isPlayerHome);
        _lineScore.SetBoxScore(boxScore, awayTeamName, homeTeamName);
        _awayTab.SetTeam(awayTeamName, AwayLabel);
        _homeTab.SetTeam(homeTeamName, HomeLabel);

        RefreshTables();
    }

    /// <summary>
    /// 이어서 치를 경기가 있으면 한번 더 하기 칸을 보이고, 없으면 돌아가기 칸이 줄을 채운다
    /// </summary>
    public void SetNextGameAvailable(bool available)
    {
        _nextGameTile.SetVisible(available);
        _returnTile.Root.sizeDelta = new Vector2(available ? ReturnWidth : PanelWidth, ButtonHeight);
    }

    /// <summary>
    /// 이 경기로 얻은 구단 경험치를 보이고 고리를 그만큼 채운다
    /// </summary>
    public void ShowClubExp(ClubExpGain gain)
    {
        _clubLevelRing.PlayGain(gain, ClubExpSeconds, ClubExpDelay);
        _clubExpText.text = $"구단 경험치 +{gain.Exp}";
        _clubStateText.text = GetClubState(gain);
        _clubStateText.color = gain.IsLevelUp ? UiPalette.AccentGold : UiPalette.Text2;
    }

    /// <summary>
    /// 잠시 뒤 MVP 창을 띄운다. null(지거나 비긴 경기)이면 아무것도 하지 않는다
    /// </summary>
    public void ShowMvp(GameMvp mvp)
    {
        if (mvp == null)
            return;

        if (_mvpPopup == null)
            _mvpPopup = GameMvpPopupView.Create(Root);

        UiAnimator.Cancel(_mvpDelayTween);
        _mvpDelayTween = UiAnimator.Play(MvpDelaySeconds, null, () => _mvpPopup.Show(mvp), UiEase.Linear);
    }

    /// <summary>
    /// 열려 있는 MVP 창을 먼저 닫는다
    /// </summary>
    public override bool HandleBack()
    {
        if (_mvpPopup == null || !_mvpPopup.IsOpen)
            return false;

        _mvpPopup.Close();

        return true;
    }

    protected override void BindEvents()
    {
        Bind(_hitterTabButton, ShowHitters);
        Bind(_pitcherTabButton, ShowPitchers);
        Bind(_awayTab.Button, ShowAway);
        Bind(_homeTab.Button, ShowHome);
        Bind(_returnTile.Button, OnReturnClicked);
        Bind(_nextGameTile.Button, OnNextGameClicked);
    }

    protected override void OnHidden()
    {
        _showPitchers = false;
        _hitterTable.ResetScroll();
        _pitcherTable.ResetScroll();
        _clubLevelRing.Stop();

        UiAnimator.Cancel(_mvpDelayTween);
        _mvpDelayTween = null;

        if (_mvpPopup != null)
            _mvpPopup.CloseImmediately();
    }

    protected override void Build()
    {
        _scoreboard = FinalScoreboardView.Bake(Root);
        UiBuilder.Place(_scoreboard.Root, SideMargin, SideMargin, PanelWidth, FinalScoreboardView.BoardHeight);

        BuildClubLevel();

        _lineScore = LineScoreView.Bake(Root);
        UiBuilder.Place(_lineScore.Root, SideMargin, LineScoreTop, PanelWidth, LineScoreView.TotalHeight);

        BuildTabs();
        BuildTables();

        _returnTile = LobbyMenuTileView.Create(Root, "ReturnButton", "리그로 돌아가기", "postseason",
            new Vector2(ReturnWidth, ButtonHeight), 42f, false, OnReturnClicked, true);
        PlaceBottom(_returnTile.Root, SideMargin);

        _nextGameTile = LobbyMenuTileView.Create(Root, "NextGameButton", "한번 더 하기", "league",
            new Vector2(PanelWidth - ReturnWidth - Gap, ButtonHeight), 46f, true, OnNextGameClicked, true);
        PlaceBottom(_nextGameTile.Root, SideMargin + ReturnWidth + Gap);
    }

    //구단 레벨 줄: 왼쪽 레벨 고리 · 얻은 경험치, 오른쪽 다음 레벨까지 쌓은 양
    private void BuildClubLevel()
    {
        RectTransform panel = BroadcastPanel.Create(Root, "ClubLevelPanel").rectTransform;
        UiBuilder.Place(panel, SideMargin, ClubTop, PanelWidth, ClubHeight);

        _clubLevelRing = ClubLevelRingView.Bake(panel, ClubLevelSize);
        UiBuilder.PlaceMiddle(_clubLevelRing.Root, 28f, 0f, ClubLevelSize, ClubLevelSize);

        _clubExpText = UiBuilder.CreateText(panel, "ClubExp", 34f, UiPalette.Text1);
        UiBuilder.PlaceMiddle(_clubExpText.rectTransform, ClubTextLeft, 0f, 420f, 46f);

        _clubStateText = UiBuilder.CreateText(panel, "ClubState", 32f, UiPalette.Text2, TextAlignmentOptions.MidlineRight);
        UiBuilder.PlaceMiddleRight(_clubStateText.rectTransform, 30f, 0f, 360f, 46f);
    }

    //기록 종류 탭 둘과, 팀 로고 · 팀 색이 깔린 AWAY · HOME 탭
    private void BuildTabs()
    {
        _hitterTabButton = UiBuilder.CreateButton(Root, "HitterTab", "타자 기록", TabFontSize, true, ShowHitters);
        UiBuilder.Place(_hitterTabButton.GetComponent<RectTransform>(), SideMargin, TabTop, StatTabWidth, TabHeight);

        _pitcherTabButton = UiBuilder.CreateButton(Root, "PitcherTab", "투수 기록", TabFontSize, false, ShowPitchers);
        UiBuilder.Place(_pitcherTabButton.GetComponent<RectTransform>(), SideMargin + StatTabWidth + TabGap, TabTop, StatTabWidth, TabHeight);

        _awayTab = TeamSelectButtonView.Create(Root, TabHeight, TabFontSize, ShowAway);
        UiBuilder.PlaceRight(_awayTab.Root, SideMargin + TeamTabWidth + TabGap, TabTop, TeamTabWidth, TabHeight);

        _homeTab = TeamSelectButtonView.Create(Root, TabHeight, TabFontSize, ShowHome);
        UiBuilder.PlaceRight(_homeTab.Root, SideMargin, TabTop, TeamTabWidth, TabHeight);
    }

    //타자 · 투수 표가 겹쳐 놓인 판. 높이는 행 수에 맞춰 RefreshTables 가 정한다
    private void BuildTables()
    {
        _tablePanel = BroadcastPanel.Create(Root, "TablePanel").rectTransform;
        UiBuilder.Place(_tablePanel, SideMargin, TableTop, PanelWidth, UiBuilder.DesignSize.y - TableTop - TableBottom);

        _hitterTable = StatTableView.Bake(_tablePanel, HitterHeaders, HitterCellWidths, NameColumnWidth);
        UiBuilder.Stretch(_hitterTable.Root, TableInset, TableInset, TableInset, TableInset);

        _pitcherTable = StatTableView.Bake(_tablePanel, PitcherHeaders, PitcherCellWidths, NameColumnWidth);
        UiBuilder.Stretch(_pitcherTable.Root, TableInset, TableInset, TableInset, TableInset);
    }

    //화면 아래 기준 배치. 크기는 칸이 이미 들고 있다
    private static void PlaceBottom(RectTransform rect, float x)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
        rect.anchoredPosition = new Vector2(x, ButtonBottom);
    }

    //구단 레벨 줄 오른쪽 글자 — 레벨이 올랐으면 알리고, 아니면 다음 레벨까지 쌓은 양
    private static string GetClubState(ClubExpGain gain)
    {
        if (gain.IsLevelUp)
            return "레벨 업!";

        return gain.After.IsMaxLevel ? "최고 레벨" : $"{gain.After.Exp:N0} / {gain.After.RequiredExp:N0}";
    }

    //탭 상태에 맞는 표만 보여준다
    private void RefreshTables()
    {
        if (_boxScore == null)
            return;

        _hitterTable.Root.gameObject.SetActive(!_showPitchers);
        _pitcherTable.Root.gameObject.SetActive(_showPitchers);

        UiTabStyle.Apply(_hitterTabButton, !_showPitchers);
        UiTabStyle.Apply(_pitcherTabButton, _showPitchers);
        _awayTab.SetSelected(!_showHome);
        _homeTab.SetSelected(_showHome);

        float maxHeight = Root.rect.height - TableTop - TableBottom - TableInset * 2f;
        float height = _showPitchers
            ? FillPitcherTable(_showHome ? _boxScore.HomePitchers : _boxScore.AwayPitchers, maxHeight)
            : FillHitterTable(_showHome ? _boxScore.HomeHitters : _boxScore.AwayHitters, maxHeight);

        _tablePanel.sizeDelta = new Vector2(PanelWidth, height + TableInset * 2f);
    }

    //타자 기록 표를 채우고 높이를 돌려준다
    private float FillHitterTable(IReadOnlyList<HitterGameStats> hitters, float maxHeight)
    {
        List<string> names = new List<string>(hitters.Count);
        List<string[]> cells = new List<string[]>(hitters.Count);

        for (int i = 0; i < hitters.Count; i++)
        {
            HitterGameStats stats = hitters[i];

            names.Add(stats.Name);
            cells.Add(new[]
            {
                stats.PlateAppearances.ToString(),
                stats.AtBats.ToString(),
                stats.Hits.ToString(),
                stats.Doubles.ToString(),
                stats.Triples.ToString(),
                stats.HomeRuns.ToString(),
                stats.RunsBattedIn.ToString(),
                stats.Runs.ToString(),
                stats.Walks.ToString(),
                stats.StrikeOuts.ToString(),
                stats.StolenBases.ToString(),
                stats.CaughtStealing.ToString(),
                FormatAverage(stats.Average)
            });
        }

        return _hitterTable.SetRows(names, cells, maxHeight);
    }

    //투수 기록 표를 채우고 높이를 돌려준다
    private float FillPitcherTable(IReadOnlyList<PitcherGameStats> pitchers, float maxHeight)
    {
        List<string> names = new List<string>(pitchers.Count);
        List<string[]> cells = new List<string[]>(pitchers.Count);

        for (int i = 0; i < pitchers.Count; i++)
        {
            PitcherGameStats stats = pitchers[i];

            names.Add(stats.Name);
            cells.Add(new[]
            {
                stats.GetInningsPitchedText(),
                stats.PitchCount.ToString(),
                stats.BattersFaced.ToString(),
                stats.HitsAllowed.ToString(),
                stats.HomeRunsAllowed.ToString(),
                stats.RunsAllowed.ToString(),
                stats.Walks.ToString(),
                stats.StrikeOuts.ToString()
            });
        }

        return _pitcherTable.SetRows(names, cells, maxHeight);
    }

    //타자 기록 탭
    private void ShowHitters()
    {
        _showPitchers = false;
        RefreshTables();
    }

    //투수 기록 탭
    private void ShowPitchers()
    {
        _showPitchers = true;
        RefreshTables();
    }

    //원정 팀 탭
    private void ShowAway()
    {
        _showHome = false;
        RefreshTables();
    }

    //홈 팀 탭
    private void ShowHome()
    {
        _showHome = true;
        RefreshTables();
    }

    //리그로 돌아가기
    private void OnReturnClicked()
    {
        _onReturn?.Invoke();
    }

    //한번 더 하기. 다음 경기의 경기 전 화면으로 넘어간다
    private void OnNextGameClicked()
    {
        _onNextGame?.Invoke();
    }

    //타율은 소수점 앞 0을 떼고 세 자리로 표기한다 (.270 · 1.000). 기기 언어와 상관없이 점을 쓴다
    private static string FormatAverage(float average)
    {
        return average.ToString(".000", CultureInfo.InvariantCulture);
    }
}
