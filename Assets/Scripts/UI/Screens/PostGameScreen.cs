using System;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ③ 경기 후 화면. FINAL · 라인스코어 · 타자/투수 기록 (명세 ③). 이긴 경기면 잠시 뒤 MVP 창을 덮어 띄운다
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

    private const float SideMargin = 24f;
    private const float PanelWidth = 1032f;
    private const float LineScoreTop = 350f;
    private const float TabTop = 606f;
    private const float TableTop = 690f;
    private const float TableBottom = 176f;
    private const float TableInset = 8f;
    private const float NameColumnWidth = 300f;
    private const float ReturnHeight = 120f;
    private const float ReturnBottom = 32f;
    //왼쪽 위 구단 레벨 배지와 그 아래 글자 두 줄. 글자는 배지 가운데에 맞춘다
    private const float ClubLevelLeft = 64f;
    private const float ClubLevelTop = 56f;
    private const float ClubLevelSize = 140f;
    private const float ClubTextWidth = 260f;
    private const float ClubTextLeft = ClubLevelLeft + (ClubLevelSize - ClubTextWidth) * 0.5f;
    private const float ClubExpSeconds = 0.9f;
    private const float ClubExpDelay = 0.4f;
    //스코어와 승리 연출을 먼저 보여 주고 MVP 창을 띄우기까지의 시간
    private const float MvpDelaySeconds = 1.1f;

    [SerializeField] private TextMeshProUGUI _resultText;
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _detailText;
    [SerializeField] private ClubLevelRingView _clubLevelRing;
    [SerializeField] private TextMeshProUGUI _clubExpText;
    [SerializeField] private TextMeshProUGUI _clubStateText;
    [SerializeField] private LineScoreView _lineScore;
    [SerializeField] private StatTableView _hitterTable;
    [SerializeField] private StatTableView _pitcherTable;
    [SerializeField] private Button _hitterTabButton;
    [SerializeField] private Button _pitcherTabButton;
    [SerializeField] private Button _awayTabButton;
    [SerializeField] private Button _homeTabButton;

    private Action _onReturn;
    private BoxScore _boxScore;
    private string _awayTeamName = string.Empty;
    private string _homeTeamName = string.Empty;
    private bool _showPitchers;
    private bool _showHome;
    //MVP 창. 처음 이긴 경기에서 만든다
    private GameMvpPopupView _mvpPopup;
    private UiTween _mvpDelayTween;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action onReturn)
    {
        _onReturn = onReturn;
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
        _awayTeamName = awayTeamName;
        _homeTeamName = homeTeamName;
        _showHome = isPlayerHome;

        int playerRuns = isPlayerHome ? boxScore.HomeRuns : boxScore.AwayRuns;
        int opponentRuns = isPlayerHome ? boxScore.AwayRuns : boxScore.HomeRuns;

        _resultText.text = GetResultLabel(playerRuns, opponentRuns);
        _resultText.color = GetResultColor(playerRuns, opponentRuns);
        _scoreText.text = $"{boxScore.AwayRuns} - {boxScore.HomeRuns}";
        _detailText.text = $"{awayTeamName}  vs  {homeTeamName}";

        _lineScore.SetBoxScore(boxScore, awayTeamName, homeTeamName);

        RefreshTables();
        PlayResultEffect(playerRuns, opponentRuns);
    }

    /// <summary>
    /// 이 경기로 얻은 구단 경험치를 왼쪽 위에 보이고 고리를 그만큼 채운다
    /// </summary>
    public void ShowClubExp(ClubExpGain gain)
    {
        _clubLevelRing.PlayGain(gain, ClubExpSeconds, ClubExpDelay);
        _clubExpText.text = $"경험치 +{gain.Exp}";
        _clubStateText.text = GetClubState(gain);
        _clubStateText.color = gain.IsLevelUp ? UiPalette.AccentGold : UiPalette.Text3;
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
        Bind(_awayTabButton, ShowAway);
        Bind(_homeTabButton, ShowHome);
        BindButton("ReturnButton", OnReturnClicked);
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
        TextMeshProUGUI finalLabel = UiBuilder.CreateLabel(Root, "FinalLabel", "FINAL", 34f,
            UiPalette.Text3, TextAlignmentOptions.Center);
        UiBuilder.Place(finalLabel.rectTransform, 340f, 40f, 400f, 40f);

        _resultText = UiBuilder.CreateLabel(Root, "Result", "WIN", 72f, UiPalette.Text1,
            TextAlignmentOptions.Center);
        UiBuilder.Place(_resultText.rectTransform, 340f, 84f, 400f, 84f);

        _scoreText = BroadcastPanel.CreateNumber(Root, "Score", 100f, UiPalette.Text1);
        UiBuilder.Place(_scoreText.rectTransform, 290f, 172f, 500f, 110f);

        _detailText = UiBuilder.CreateText(Root, "Detail", 34f, UiPalette.Text2, TextAlignmentOptions.Center);
        UiBuilder.Place(_detailText.rectTransform, 290f, 288f, 500f, 44f);

        _clubLevelRing = ClubLevelRingView.Bake(Root, ClubLevelSize);
        UiBuilder.Place(_clubLevelRing.Root, ClubLevelLeft, ClubLevelTop, ClubLevelSize, ClubLevelSize);

        _clubExpText = UiBuilder.CreateText(Root, "ClubExp", 30f, UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Place(_clubExpText.rectTransform, ClubTextLeft, 220f, ClubTextWidth, 42f);

        _clubStateText = UiBuilder.CreateText(Root, "ClubState", 26f, UiPalette.Text3, TextAlignmentOptions.Center);
        UiBuilder.Place(_clubStateText.rectTransform, ClubTextLeft, 262f, ClubTextWidth, 36f);

        _lineScore = LineScoreView.Bake(Root);
        UiBuilder.Place(_lineScore.Root, SideMargin, LineScoreTop, PanelWidth, LineScoreView.TotalHeight);

        _hitterTabButton = UiBuilder.CreateButton(Root, "HitterTab", "타자 기록", 32f, true, ShowHitters);
        UiBuilder.Place(_hitterTabButton.GetComponent<RectTransform>(), 24f, TabTop, 250f, 64f);

        _pitcherTabButton = UiBuilder.CreateButton(Root, "PitcherTab", "투수 기록", 32f, false, ShowPitchers);
        UiBuilder.Place(_pitcherTabButton.GetComponent<RectTransform>(), 284f, TabTop, 250f, 64f);

        _awayTabButton = UiBuilder.CreateButton(Root, "AwayTab", "AWAY", 30f, false, ShowAway);
        UiBuilder.Place(_awayTabButton.GetComponent<RectTransform>(), 596f, TabTop, 220f, 64f);

        _homeTabButton = UiBuilder.CreateButton(Root, "HomeTab", "HOME", 30f, false, ShowHome);
        UiBuilder.Place(_homeTabButton.GetComponent<RectTransform>(), 826f, TabTop, 220f, 64f);

        Image tablePanel = BroadcastPanel.Create(Root, "TablePanel");
        UiBuilder.Stretch(tablePanel.rectTransform, SideMargin, TableTop, SideMargin, TableBottom);

        _hitterTable = StatTableView.Bake(tablePanel.transform, HitterHeaders, NameColumnWidth, 92f);
        UiBuilder.Stretch(_hitterTable.Root, TableInset, TableInset, TableInset, TableInset);

        _pitcherTable = StatTableView.Bake(tablePanel.transform, PitcherHeaders, NameColumnWidth, 112f);
        UiBuilder.Stretch(_pitcherTable.Root, TableInset, TableInset, TableInset, TableInset);

        LobbyMenuTileView returnTile = LobbyMenuTileView.Create(Root, "ReturnButton", "리그로 돌아가기", "postseason",
            new Vector2(PanelWidth, ReturnHeight), 42f, true, OnReturnClicked, true);
        RectTransform returnRect = returnTile.Root;

        returnRect.anchorMin = returnRect.anchorMax = new Vector2(0.5f, 0f);
        returnRect.pivot = new Vector2(0.5f, 0f);
        returnRect.anchoredPosition = new Vector2(0f, ReturnBottom);
    }

    //경험치 아래 한 줄 — 레벨이 올랐으면 알리고, 아니면 다음 레벨까지 쌓은 양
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
        UiTabStyle.Apply(_awayTabButton, !_showHome);
        UiTabStyle.Apply(_homeTabButton, _showHome);

        if (_showPitchers)
        {
            FillPitcherTable(_showHome ? _boxScore.HomePitchers : _boxScore.AwayPitchers);
            return;
        }

        FillHitterTable(_showHome ? _boxScore.HomeHitters : _boxScore.AwayHitters);
    }

    //타자 기록 표
    private void FillHitterTable(IReadOnlyList<HitterGameStats> hitters)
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

        _hitterTable.SetRows(names, cells);
    }

    //투수 기록 표
    private void FillPitcherTable(IReadOnlyList<PitcherGameStats> pitchers)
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

        _pitcherTable.SetRows(names, cells);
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

    //결과 글자가 튀어오르고, 이겼으면 파티클이 터진다
    private void PlayResultEffect(int playerRuns, int opponentRuns)
    {
        UiEffects.Pop(_resultText.transform, 0.5f, 0.42f);
        UiEffects.Pop(_scoreText.transform, 0.78f, 0.36f, 0.1f);

        if (playerRuns <= opponentRuns)
            return;

        UiEffects.Flash(_resultText, UiPalette.Text1, 0.8f);
        UiEffects.Burst(_resultText.rectTransform, UiEffectKind.HomeRun);
    }

    //내 팀 기준 승 · 패 · 무 글자
    private static string GetResultLabel(int playerRuns, int opponentRuns)
    {
        if (playerRuns > opponentRuns)
            return "WIN";

        return playerRuns < opponentRuns ? "LOSE" : "DRAW";
    }

    //승은 금색, 패는 흐린 색
    private static Color GetResultColor(int playerRuns, int opponentRuns)
    {
        if (playerRuns > opponentRuns)
            return UiPalette.AccentGold;

        return playerRuns < opponentRuns ? UiPalette.Text3 : UiPalette.Text2;
    }

    //타율은 소수점 앞 0을 떼고 세 자리로 표기한다 (.270 · 1.000). 기기 언어와 상관없이 점을 쓴다
    private static string FormatAverage(float average)
    {
        return average.ToString(".000", CultureInfo.InvariantCulture);
    }
}
