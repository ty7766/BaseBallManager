using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 리그 시작·진행 진입점 (로스터 · 일정 · 순위표 · 진행기를 엮음)
/// </summary>
public class LeagueManager : SingletonBehaviour<LeagueManager>
{
    public LeagueSeason CurrentSeason => _runner == null ? null : _runner.Season;

    /// <summary>
    /// 현재 진행 중인 리그의 티어. 시작된 리그가 없으면 Basic1
    /// </summary>
    public LeagueTier CurrentTier => _currentTier;

    /// <summary>
    /// 다음에 치를 플레이어 경기. 시작된 리그가 없거나 시즌이 끝났으면 null
    /// </summary>
    public LeagueGame? NextPlayerGame => _runner?.Season.CurrentDay?.PlayerGame;
    public bool IsSeasonRunning => _runner != null && !_runner.Season.IsFinished;

    /// <summary>
    /// 아직 닫지 않은 정규시즌이 있는지 — 치를 경기가 남았거나 시즌 보상을 받지 않았다
    /// </summary>
    public bool HasOpenSeason => _runner != null && !(_runner.Season.IsFinished && _runner.Season.RewardsGranted);

    /// <summary>
    /// 아직 닫지 않은 포스트시즌이 있는지 — 치를 경기가 남았거나 내가 받을 보상이 남았다
    /// </summary>
    public bool HasOpenPostSeason => PostSeason != null && (!PostSeason.IsFinished || CanClaimPostSeasonRewards());

    /// <summary>
    /// 이번 시즌에 남은 내 경기 수. 시작된 리그가 없으면 0
    /// </summary>
    public int RemainingGameCount => _runner == null ? 0 : _runner.Season.TotalDayCount - _runner.Season.CurrentDayIndex;
    public PostSeasonRunner PostSeason { get; private set; }

    /// <summary>
    /// 1배속에서 타석 하나를 보여 주는 시간(초)
    /// </summary>
    public float SecondsPerAtBat => _settings.SecondsPerAtBat;

    [Header("게임 설정 연결")]
    [SerializeField, Tooltip("게임 설정 > 리그 보상 · 운영")]
    private LeagueSettings _settings;

    [SerializeField, Tooltip("게임 설정 > 리그 티어 · 난이도 (AiRosterManager 와 같은 표)")]
    private LeagueTierSettings _tierSettings;

    //티어 표. 깨어날 때 리그 티어 설정에서 읽어 둔다
    private LeagueTierTable _tierTable;
    private LeagueRunner _runner;
    private LeagueSaveService _saveService;
    private PostSeasonSaveService _postSeasonSaveService;
    private LeagueRewardService _rewardService;

    //포스트시즌 복원 시 로스터를 다시 만들기 위해 보관 (정규시즌 없이 이어하기 가능하게)
    private LeagueTier _currentTier;

    //수동 교체 모드의 인터럽트 창구. UI가 없으면 null이라 자동 진행만 한다
    private IGameInterruptHandler _interruptHandler;

    protected override void OnSingletonAwake()
    {
        ISaveStorage storage = new LocalFileStorage();

        _saveService = new LeagueSaveService(storage);
        _postSeasonSaveService = new PostSeasonSaveService(storage);

        if (_settings == null || _tierSettings == null)
        {
            Debug.LogError("[LeagueManager]: 게임 설정 > 리그 보상 · 운영 / 리그 티어 · 난이도가 연결되어 있지 않습니다");
            return;
        }

        _tierTable = _tierSettings.Table;
        _rewardService = new LeagueRewardService(_tierTable, _settings.UnlockRankThreshold,
            _settings.ChampionGoldenGloveEnhanceCard, _settings.EnhanceCardStar3Percent, _settings.EnhanceCardStar4Percent);
    }

    /// <summary>
    /// 배속 버튼을 눌렀을 때 다음 배속. 가장 빠른 단계 다음은 1배속이다
    /// </summary>
    public int GetNextPlaybackSpeed(int currentSpeed)
    {
        if (currentSpeed < _settings.FastSpeed)
            return _settings.FastSpeed;

        return currentSpeed < _settings.FastestSpeed ? _settings.FastestSpeed : PlayerDataManager.NormalPlaybackSpeed;
    }

    /// <summary>
    /// 배속이 몇 번째 단계인지 (1배속 = 1, 빠른 배속 = 2, 가장 빠른 배속 = 3). 배속 버튼의 옆세모 수다
    /// </summary>
    public int GetPlaybackSpeedStep(int speed)
    {
        if (speed < _settings.FastSpeed)
            return 1;

        return speed < _settings.FastestSpeed ? 2 : 3;
    }

    /// <summary>
    /// 티어의 정규시즌 경기 수 (리그 선택 화면이 보여 준다)
    /// </summary>
    public int GetGameCount(LeagueTier tier)
    {
        return _tierTable.GetGameCount(tier);
    }

    /// <summary>
    /// 경기 중 수동 교체 창구를 연결한다. 다음 리그·포스트시즌부터 적용된다
    /// </summary>
    public void SetInterruptHandler(IGameInterruptHandler interruptHandler)
    {
        _interruptHandler = interruptHandler;
    }

    /// <summary>
    /// 리그 1회분 시작 (일정 생성 + 순위표 초기화)
    /// </summary>
    public bool StartLeague(LeagueTier tier)
    {
        if (_tierTable == null)
        {
            Debug.LogError("[LeagueManager]: 티어 테이블이 연결되어 있지 않습니다");
            return false;
        }

        if (!HasRosterAndPlayerManagers())
            return false;

        string playerTeamName = PlayerDataManager.Instance.PlayerTeamName;

        if (string.IsNullOrEmpty(playerTeamName))
        {
            Debug.LogError("[LeagueManager]: 플레이어 팀이 선택되지 않았습니다");
            return false;
        }

        if (!PlayerDataManager.Instance.IsTierUnlocked(tier))
        {
            Debug.LogWarning($"[LeagueManager]: {tier} 리그가 아직 해금되지 않았습니다 (현재 해금 {PlayerDataManager.Instance.HighestUnlockedTier})");
            return false;
        }

        if (LineUpManager.Instance == null)
        {
            Debug.LogError("[LeagueManager]: LineUpManager가 씬에 없습니다");
            return false;
        }

        if (!LineUpManager.Instance.IsLineupComplete())
        {
            Debug.LogWarning("[LeagueManager]: 라인업이 완성되지 않아 리그에 입장할 수 없습니다 (야수 9 + 투수 11)");
            return false;
        }

        if (!AiRosterManager.Instance.BuildRosters(tier))
            return false;

        List<string> opponentNames = AiRosterManager.Instance.GetOpponentTeamNames(playerTeamName);

        LeagueSchedule schedule = LeagueScheduleGenerator.Generate(
            tier, playerTeamName, opponentNames,
            _tierTable.GetGameCount(tier), _tierTable.GetSeriesLength(tier));

        if (schedule == null)
            return false;

        List<string> allTeamNames = new List<string>(opponentNames.Count + 1) { playerTeamName };
        allTeamNames.AddRange(opponentNames);

        LeagueSeason season = new LeagueSeason(schedule, new LeagueStandings(allTeamNames));

        _runner = new LeagueRunner(season, AiRosterManager.Instance.Rosters, _settings.PitcherPullThreshold, _interruptHandler);
        _currentTier = tier;
        PostSeason = null;

        _postSeasonSaveService.Delete();
        PlayRecordManager.RaiseTo(PlayRecordType.LeagueEntered, (int)tier);

        Debug.Log($"[LeagueManager]: {tier} 리그 시작 - {schedule.PlayerGameCount}경기 / 참가 {allTeamNames.Count}팀");

        return true;
    }

    /// <summary>
    /// 정규시즌 종료 후 포스트시즌 대진표 구성 (144경기 리그만)
    /// </summary>
    public bool StartPostSeason()
    {
        if (!HasRunner())
            return false;

        PostSeason = PostSeasonRunner.Create(_runner.Season, _runner.ContextFactory, _settings.PitcherPullThreshold, _interruptHandler);

        return PostSeason != null;
    }

    /// <summary>
    /// [게임 시작] 1회 = 포스트시즌 경기 1개 진행. 더 진행할 경기가 없거나 실패하면 null
    /// </summary>
    public LeagueGameScore? SimulateNextPostSeasonGame()
    {
        if (!HasPostSeason())
            return null;

        LeagueGameScore? score = PostSeason.SimulateNextGame();

        if (score.HasValue)
            RecordPlayerGame(score.Value);

        return score;
    }

    /// <summary>
    /// 저장된 포스트시즌이 있는지 (이어하기 버튼 노출 판단용)
    /// </summary>
    public bool HasSavedPostSeason()
    {
        return _postSeasonSaveService.HasSave();
    }

    /// <summary>
    /// 포스트시즌 진행도 저장. 경기 1건이 끝날 때마다 호출하면 된다
    /// </summary>
    public bool SavePostSeason()
    {
        if (!HasPostSeason())
            return false;

        return _postSeasonSaveService.Save(PostSeason, _currentTier, PlayerDataManager.Instance == null
            ? null
            : PlayerDataManager.Instance.PlayerTeamName);
    }

    /// <summary>
    /// 저장된 포스트시즌 이어하기
    /// </summary>
    public bool LoadPostSeason()
    {
        if (!HasRosterAndPlayerManagers())
            return false;

        PostSeasonSaveData saveData = _postSeasonSaveService.Load();

        if (saveData == null || !IsPlayerTeamSave(saveData.PlayerTeamName))
            return false;

        LeagueTier tier = (LeagueTier)saveData.Tier;

        if (!AiRosterManager.Instance.BuildRosters(tier))
            return false;

        LeagueGameContextFactory contextFactory =
            new LeagueGameContextFactory(AiRosterManager.Instance.Rosters, saveData.PlayerTeamName);

        PostSeason = PostSeasonRunner.Restore(saveData, contextFactory, _settings.PitcherPullThreshold, _interruptHandler);

        if (PostSeason == null)
            return false;

        _currentTier = tier;

        Debug.Log($"[LeagueManager]: {tier} 포스트시즌 이어하기 - {saveData.CurrentSeriesIndex + 1}번째 시리즈");

        return true;
    }

    /// <summary>
    /// 저장된 포스트시즌 삭제
    /// </summary>
    public bool DeleteSavedPostSeason()
    {
        return _postSeasonSaveService.Delete();
    }

    /// <summary>
    /// [게임 시작] 1회 = 경기 1개 진행.
    /// 내 경기 1건 + 같은 날 AI끼리 4경기가 함께 시뮬되어 순위표에 반영된다
    /// </summary>
    public LeagueDayResult SimulateNextGame()
    {
        if (!HasRunner())
            return null;

        LeagueDayResult result = _runner.SimulateNextGame();

        if (result != null)
            OnPlayerGameFinished(result);

        return result;
    }

    /// <summary>
    /// 다음 내 경기의 시뮬 입력만 미리 받는다 (경기 전 화면이 라인업을 그릴 때 쓴다)
    /// </summary>
    public SimulationContext PeekNextPlayerGameContext()
    {
        if (!HasRunner())
            return null;

        return _runner.BuildNextPlayerGameContext();
    }

    /// <summary>
    /// 내 경기를 관전 모드로 연다. 끝난 뒤 CommitPlayerGame으로 확정해야 하루가 넘어간다
    /// </summary>
    public GameSession BeginPlayerGame()
    {
        if (!HasRunner())
            return null;

        return _runner.BeginPlayerGame();
    }

    /// <summary>
    /// 관전한 내 경기 결과를 확정한다. 같은 날 AI 경기와 경기당 보상까지 함께 처리된다
    /// </summary>
    public LeagueDayResult CommitPlayerGame(GameResult playerGameResult)
    {
        if (!HasRunner())
            return null;

        LeagueDayResult result = _runner.CommitPlayerGame(playerGameResult);

        if (result != null)
            OnPlayerGameFinished(result);

        return result;
    }

    /// <summary>
    /// 이긴 내 경기의 MVP. 지거나 비긴 경기면 null
    /// </summary>
    public GameMvp SelectMvp(BoxScore boxScore, bool isPlayerHome)
    {
        return GameMvpSelector.Select(boxScore, isPlayerHome, _settings.MvpWeights);
    }

    /// <summary>
    /// 저장된 리그가 있는지 (이어하기 버튼 노출 판단용)
    /// </summary>
    public bool HasSavedLeague()
    {
        return _saveService.HasSave();
    }

    /// <summary>
    /// 정규시즌 진행도 저장
    /// </summary>
    public bool SaveLeague()
    {
        if (!HasRunner())
            return false;

        return _saveService.Save(_runner.Season);
    }

    /// <summary>
    /// 저장된 리그 이어하기. 로스터는 저장하지 않고 티어 기준으로 다시 만든다
    /// </summary>
    public bool LoadLeague()
    {
        if (!HasRosterAndPlayerManagers())
            return false;

        LeagueSeason season = _saveService.Load();

        if (season == null || !IsPlayerTeamSave(season.PlayerTeamName))
            return false;

        if (!AiRosterManager.Instance.BuildRosters(season.Tier))
            return false;

        _runner = new LeagueRunner(season, AiRosterManager.Instance.Rosters, _settings.PitcherPullThreshold, _interruptHandler);
        _currentTier = season.Tier;
        PostSeason = null;
        PlayRecordManager.RaiseTo(PlayRecordType.LeagueEntered, (int)season.Tier);

        Debug.Log($"[LeagueManager]: {season.Tier} 리그 이어하기 - {season.CurrentDayIndex}/{season.TotalDayCount}경기");

        return true;
    }

    /// <summary>
    /// 저장된 리그 삭제 (재도전으로 새로 시작할 때. 재도전 무제한).
    /// 포스트시즌은 정규시즌에 딸린 것이라 함께 지운다. 남겨두면 다음 시즌의 진출 여부와 무관하게 이어하기가 뜬다
    /// </summary>
    public bool DeleteSavedLeague()
    {
        bool postSeasonDeleted = _postSeasonSaveService.Delete();
        bool leagueDeleted = _saveService.Delete();

        return leagueDeleted && postSeasonDeleted;
    }

    /// <summary>
    /// 정규시즌 종료 보상 수령 + 다음 티어 해금. 실패하거나 이미 받았으면 null
    /// </summary>
    public LeagueRewardResult ClaimSeasonRewards()
    {
        if (!HasRunner())
            return null;

        LeagueRewardResult result = _rewardService.Grant(_runner.Season);

        if (result != null && result.Rank == 1)
            PlayRecordManager.Add(PlayRecordType.RegularSeasonWon);

        return result;
    }

    /// <summary>
    /// 포스트시즌 종료 보상 수령. 실패하거나 이미 받았으면 null
    /// </summary>
    public PostSeasonRewardResult ClaimPostSeasonRewards()
    {
        if (!HasPostSeason())
            return null;

        if (PlayerDataManager.Instance == null)
        {
            Debug.LogError("[LeagueManager]: PlayerDataManager가 씬에 없습니다");
            return null;
        }

        string playerTeamName = PlayerDataManager.Instance.PlayerTeamName;

        if (!PostSeason.TryGetReachedRound(playerTeamName, out PostSeasonRound reachedRound))
        {
            Debug.LogWarning($"[LeagueManager]: '{playerTeamName}'은(는) 가을야구에 진출하지 않았습니다");
            return null;
        }

        bool isChampion = PostSeason.ChampionTeamName == playerTeamName;

        PostSeasonRewardResult result =
            _rewardService.GrantPostSeason(PostSeason, playerTeamName, GetPostSeasonReward(reachedRound, isChampion));

        if (result != null && result.IsChampion)
            PlayRecordManager.Add(PlayRecordType.ChampionshipWon);

        return result;
    }

    /// <summary>
    /// 현재 순위표
    /// </summary>
    public LeagueStandingRow[] GetRanking()
    {
        if (!HasRunner())
            return System.Array.Empty<LeagueStandingRow>();

        return _runner.Season.Standings.GetRanking();
    }

    /// <summary>
    /// 지금 내 순위. 아직 한 경기도 치르지 않았으면 ConsecutiveGameResult.NoRank
    /// </summary>
    public int GetPlayerRank()
    {
        if (!HasRunner() || _runner.Season.CurrentDayIndex == 0)
            return ConsecutiveGameResult.NoRank;

        foreach (LeagueStandingRow row in _runner.Season.Standings.GetRanking())
        {
            if (row.Record.TeamName == _runner.Season.PlayerTeamName)
                return row.Rank;
        }

        return ConsecutiveGameResult.NoRank;
    }

    //정규시즌 내 경기 1건을 마쳤을 때 (관전 · 연속 경기 공통). 하루 결과의 0번이 내 경기다
    private void OnPlayerGameFinished(LeagueDayResult result)
    {
        _rewardService.GrantPerGameRewards(_currentTier);
        RecordPlayerGame(result.Scores[0]);
    }

    //내 팀이 낀 경기만 누적 기록과 구단 경험치에 더한다 (포스트시즌에는 AI 끼리의 경기도 있다)
    private void RecordPlayerGame(LeagueGameScore score)
    {
        if (PlayerDataManager.Instance == null)
            return;

        string playerTeamName = PlayerDataManager.Instance.PlayerTeamName;
        bool isPlayerHome = score.Game.HomeTeamName == playerTeamName;

        if (!isPlayerHome && score.Game.AwayTeamName != playerTeamName)
            return;

        int runsScored = isPlayerHome ? score.HomeScore : score.AwayScore;
        int runsAllowed = isPlayerHome ? score.AwayScore : score.HomeScore;
        bool isWin = runsScored > runsAllowed;

        PlayRecordManager.Add(PlayRecordType.GamePlayed);
        PlayRecordManager.RaiseTo(PlayRecordType.GameRunsReached, runsScored);

        if (isWin)
            RecordWin(runsAllowed);
        else
            PlayRecordManager.Clear(PlayRecordType.CurrentWinStreak);

        if (ClubLevelManager.Instance != null)
            ClubLevelManager.Instance.AddGameExp(_currentTier, isWin);
    }

    //이긴 경기의 누적 기록 — 승수 · 이어지는 연승 · 무실점 승리
    private static void RecordWin(int runsAllowed)
    {
        PlayRecordManager.Add(PlayRecordType.GameWon);
        PlayRecordManager.Add(PlayRecordType.CurrentWinStreak);
        PlayRecordManager.RaiseTo(PlayRecordType.WinStreakReached, PlayRecordManager.Get(PlayRecordType.CurrentWinStreak));

        if (runsAllowed == 0)
            PlayRecordManager.Add(PlayRecordType.ShutoutWon);
    }

    //도달 단계별 보상 수량. 우승은 한국시리즈 진출 보상을 대체한다
    private PostSeasonReward GetPostSeasonReward(PostSeasonRound reachedRound, bool isChampion)
    {
        if (isChampion)
            return _settings.ChampionReward;

        return reachedRound switch
        {
            PostSeasonRound.WildCard => _settings.WildCardReward,
            PostSeasonRound.SemiPlayOff => _settings.SemiPlayOffReward,
            PostSeasonRound.PlayOff => _settings.PlayOffReward,
            PostSeasonRound.KoreanSeries => _settings.KoreanSeriesReward,
            _ => default
        };
    }

    //포스트시즌에 나간 내 팀이 아직 보상을 받지 않았는지
    private bool CanClaimPostSeasonRewards()
    {
        return !PostSeason.RewardsGranted
            && PlayerDataManager.Instance != null
            && PostSeason.TryGetReachedRound(PlayerDataManager.Instance.PlayerTeamName, out _);
    }

    //시작된 리그가 있는지
    private bool HasRunner()
    {
        if (_runner != null)
            return true;

        Debug.LogError("[LeagueManager]: 시작된 리그가 없습니다");
        return false;
    }
    
    //시작된 포스트시즌이 있는지
    private bool HasPostSeason()
    {
        if (PostSeason != null)
            return true;

        Debug.LogError("[LeagueManager]: 시작된 포스트시즌이 없습니다");
        return false;
    }

    //지금 플레이어 구단의 저장인지. 다른 구단이면 이전 게임이 남긴 것이라 불러오지 않는다
    private static bool IsPlayerTeamSave(string savedTeamName)
    {
        if (savedTeamName == PlayerDataManager.Instance.PlayerTeamName)
            return true;

        Debug.LogWarning($"[LeagueManager]: 이전 게임({savedTeamName})의 리그 저장이라 불러오지 않습니다");
        return false;
    }

    //리그를 꾸리는데 필요한 두 매니저가 있는지
    private static bool HasRosterAndPlayerManagers()
    {
        if (AiRosterManager.Instance != null && PlayerDataManager.Instance != null)
            return true;

        Debug.LogError("[LeagueManager]: AiRosterManager 또는 PlayerDataManager가 씬에 없습니다");
        return false;
    }
}
