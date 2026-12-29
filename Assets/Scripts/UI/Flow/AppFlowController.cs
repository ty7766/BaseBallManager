using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 앱 전체 흐름. 타이틀 → 로비를 축으로 리그 · 경기 · 수급 · 육성 화면을 전환한다.
/// 화면 조립은 GameUiBootstrap, 시뮬 진행은 GamePlaybackDriver가 맡는다
/// </summary>
public class AppFlowController : MonoBehaviour
{
    //화면이 나타난 뒤 창(구단 레벨 업 · 닉네임)을 띄우기까지의 시간. 나타나는 중에 찍으면 흐린 배경이 비어 보인다
    private const float PopupDelay = 0.35f;
    //교체 완료 안내는 예약 안내 바로 아래 줄에 뜬다
    private const float SubstitutionToastBottom = 192f;

    private UiRouter _router;
    private GamePlaybackDriver _driver;
    private ConsecutiveGameDriver _consecutiveDriver;
    private LiveGameController _interruptController;
    private RectTransform _canvasRoot;
    private ToastView _toast;
    private ToastView _substitutionToast;
    private UiEffectLayer _effectLayer;
    private AppBackdrop _backdrop;
    //재화 설명 창. 어느 화면에서 눌러도 이것 하나를 띄운다. 처음 누를 때 만든다
    private CurrencyInfoPopupView _currencyInfoPopup;
    //구단 레벨 업 창. 처음 오를 때 만든다
    private ClubLevelUpPopupView _clubLevelUpPopup;
    //닉네임 창. 처음 물을 때 만든다
    private NicknamePopupView _nicknamePopup;
    //새 게임에서 정한 닉네임. 팀을 고르다 타이틀로 돌아왔다 다시 시작해도 남아 있다
    private string _newGameNickname = string.Empty;
    //마지막으로 알린 구단 레벨. 이보다 높아졌으면 로비 · 리그 화면으로 돌아올 때 축하한다
    private int _announcedClubLevel;

    private TitleScreen _titleScreen;
    private TeamSelectScreen _teamSelectScreen;
    private StartingSignatureScreen _startingSignatureScreen;
    private LobbyScreen _lobbyScreen;
    private LeagueSelectScreen _leagueSelectScreen;
    private LeagueScreen _leagueScreen;
    private PreGameScreen _preGameScreen;
    private LiveGameScreen _liveGameScreen;
    private PauseSubstitutionScreen _pauseScreen;
    private PostGameScreen _postGameScreen;
    private ConsecutiveGameScreen _consecutiveGameScreen;
    private PostSeasonScreen _postSeasonScreen;
    private InventoryScreen _inventoryScreen;
    private GachaScreen _gachaScreen;
    private LineUpScreen _lineUpScreen;
    private EnhanceScreen _enhanceScreen;
    private TrainScreen _trainScreen;
    private CombineScreen _combineScreen;
    private DismantleScreen _dismantleScreen;
    private GoldenGloveCraftScreen _goldenGloveCraftScreen;
    private AchievementScreen _achievementScreen;
    private CardCollectionScreen _cardCollectionScreen;
    private CardPickerScreen _cardPickerScreen;
    private CardDetailScreen _cardDetailScreen;

    private GameSession _session;
    //경기 전 화면에 띄운 경기. 경기가 끝나면 비운다
    private LeagueGame? _currentGame;

    //매 프레임 UI 연출 · 토스트 시간을 흘리고 뒤로가기 키를 받는다
    private void Update()
    {
        float deltaSeconds = Time.unscaledDeltaTime;

        UiAnimator.Tick(deltaSeconds);
        _toast?.Tick(deltaSeconds);
        _substitutionToast?.Tick(deltaSeconds);

        if (WasBackKeyPressed())
            GoBack();
    }

    //드라이버 이벤트 구독을 푼다
    private void OnDestroy()
    {
        if (_driver == null)
            return;

        _driver.BatterLogAdded -= OnBatterLogAdded;
        _driver.StealLogAdded -= OnStealLogAdded;
        _driver.Paused -= OnPlaybackPaused;
        _driver.Finished -= OnPlaybackFinished;
        _consecutiveDriver.Progressed -= OnConsecutiveProgressed;
        _consecutiveDriver.Finished -= OnConsecutiveFinished;
        _interruptController.SubstitutionApplied -= OnSubstitutionCompleted;
        CurrencyInfoTrigger.Requested -= ShowCurrencyInfo;
    }

    /// <summary>
    /// 캔버스와 진행 드라이버를 받아 모든 화면을 조립하고 타이틀을 띄운다
    /// </summary>
    public void Initialize(RectTransform canvasRoot, GamePlaybackDriver driver, ConsecutiveGameDriver consecutiveDriver,
        LiveGameController interruptController)
    {
        if (canvasRoot == null || driver == null || consecutiveDriver == null || interruptController == null)
        {
            Debug.LogError("[AppFlowController]: 초기화 인자가 비어 있습니다");
            return;
        }

        _driver = driver;
        _consecutiveDriver = consecutiveDriver;
        _interruptController = interruptController;
        _canvasRoot = canvasRoot;
        _router = new UiRouter(canvasRoot);

        _backdrop = new AppBackdrop(canvasRoot);
        BuildScreens();

        _toast = new ToastView(canvasRoot);
        _substitutionToast = new ToastView(canvasRoot, SubstitutionToastBottom);

        _effectLayer = new UiEffectLayer(canvasRoot);
        UiEffects.Layer = _effectLayer;

        _driver.BatterLogAdded += OnBatterLogAdded;
        _driver.StealLogAdded += OnStealLogAdded;
        _driver.Paused += OnPlaybackPaused;
        _driver.Finished += OnPlaybackFinished;
        _consecutiveDriver.Progressed += OnConsecutiveProgressed;
        _consecutiveDriver.Finished += OnConsecutiveFinished;
        _interruptController.SubstitutionApplied += OnSubstitutionCompleted;
        CurrencyInfoTrigger.Requested += ShowCurrencyInfo;

        ShowTitle();
    }

    //안드로이드 뒤로가기 키와 iOS 의 ESC 는 새 입력 시스템에서 escapeKey 로 들어온다
    private static bool WasBackKeyPressed()
    {
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
    }

    //구단 레벨 업 창 → 닉네임 창 → 재화 설명 창 → 덮어 띄운 화면 → 화면 안에 열린 창 순서로 먼저 닫고, 없으면 로비로. 로비·타이틀에서는 아무것도 하지 않는다
    private void GoBack()
    {
        if (_clubLevelUpPopup != null && _clubLevelUpPopup.IsOpen)
        {
            _clubLevelUpPopup.Close();
            return;
        }

        if (_nicknamePopup != null && _nicknamePopup.IsOpen)
        {
            _nicknamePopup.Close();
            return;
        }

        if (_currencyInfoPopup != null && _currencyInfoPopup.IsOpen)
        {
            _currencyInfoPopup.Close();
            return;
        }

        if (_cardDetailScreen.gameObject.activeSelf)
        {
            CloseCardDetail();
            return;
        }

        if (_cardPickerScreen.gameObject.activeSelf)
        {
            if (!_cardPickerScreen.HandleBack())
                CloseCardPicker();

            return;
        }

        if (_pauseScreen.gameObject.activeSelf)
        {
            _pauseScreen.HandleBack();
            return;
        }

        if (_router.Current != null && _router.Current.HandleBack())
            return;

        if (_router.Current == _startingSignatureScreen)
        {
            ShowTeamSelect();
            return;
        }

        if (_router.Current == _teamSelectScreen)
        {
            ShowTitle();
            return;
        }

        if (_router.Current == null
            || _router.Current == _titleScreen
            || _router.Current == _lobbyScreen
            || _router.Current == _liveGameScreen)
        {
            return;
        }

        ShowLobby();
    }

    //화면 프리팹을 깔고 콜백을 꽂는다. 프리팹이 없으면 코드로 조립된다
    private void BuildScreens()
    {
        _titleScreen = _router.Create<TitleScreen>("TitleScreen");
        _teamSelectScreen = _router.Create<TeamSelectScreen>("TeamSelectScreen");
        _startingSignatureScreen = _router.Create<StartingSignatureScreen>("StartingSignatureScreen");
        _lobbyScreen = _router.Create<LobbyScreen>("LobbyScreen");
        _leagueSelectScreen = _router.Create<LeagueSelectScreen>("LeagueSelectScreen");
        _leagueScreen = _router.Create<LeagueScreen>("LeagueScreen");
        _preGameScreen = _router.Create<PreGameScreen>("PreGameScreen");
        _liveGameScreen = _router.Create<LiveGameScreen>("LiveGameScreen");
        _postGameScreen = _router.Create<PostGameScreen>("PostGameScreen");
        _consecutiveGameScreen = _router.Create<ConsecutiveGameScreen>("ConsecutiveGameScreen");
        _postSeasonScreen = _router.Create<PostSeasonScreen>("PostSeasonScreen");
        _inventoryScreen = _router.Create<InventoryScreen>("InventoryScreen");
        _gachaScreen = _router.Create<GachaScreen>("GachaScreen");
        _lineUpScreen = _router.Create<LineUpScreen>("LineUpScreen");
        _enhanceScreen = _router.Create<EnhanceScreen>("EnhanceScreen");
        _trainScreen = _router.Create<TrainScreen>("TrainScreen");
        _combineScreen = _router.Create<CombineScreen>("CombineScreen");
        _dismantleScreen = _router.Create<DismantleScreen>("DismantleScreen");
        _goldenGloveCraftScreen = _router.Create<GoldenGloveCraftScreen>("GoldenGloveCraftScreen");
        _achievementScreen = _router.Create<AchievementScreen>("AchievementScreen");
        _cardCollectionScreen = _router.Create<CardCollectionScreen>("CardCollectionScreen");
        _pauseScreen = _router.Create<PauseSubstitutionScreen>("PauseSubstitutionScreen");
        _cardPickerScreen = _router.Create<CardPickerScreen>("CardPickerScreen");
        _cardDetailScreen = _router.Create<CardDetailScreen>("CardDetailScreen");

        _titleScreen.Initialize(OnNewGameRequested, OnContinueRequested);
        _teamSelectScreen.Initialize(OnTeamConfirmed);
        _startingSignatureScreen.Initialize(StartNewGame, ShowTeamSelect);

        _lobbyScreen.Initialize(new Action[]
        {
            EnterLeague,
            () => ShowScreen(_lineUpScreen),
            () => ShowScreen(_gachaScreen),
            () => ShowScreen(_inventoryScreen),
            () => ShowScreen(_enhanceScreen),
            () => ShowScreen(_trainScreen),
            () => ShowScreen(_combineScreen),
            () => ShowScreen(_dismantleScreen),
            () => ShowScreen(_goldenGloveCraftScreen),
            () => ShowScreen(_achievementScreen),
            () => ShowScreen(_cardCollectionScreen)
        });

        _leagueSelectScreen.Initialize(StartLeague, ShowLobby);
        _leagueScreen.Initialize(OnStartGameRequested, OnConsecutiveGamesRequested, OnToggleSubstitutionMode,
            OnClaimSeasonRewards, ShowLobby, () => ShowScreen(_postSeasonScreen));
        _preGameScreen.Initialize(OnPreGameStart, ShowLobby, OpenPlayerCardDetail);
        _liveGameScreen.Initialize(OnPauseRequested, OnSpeedRequested, OnSkipRequested);
        _pauseScreen.Initialize(OnSubstitutionReserved, ClosePauseScreen);
        _postGameScreen.Initialize(ShowLeague, OnStartGameRequested);
        _consecutiveGameScreen.Initialize(ShowLeague);
        _postSeasonScreen.Initialize(ShowLobby, ShowToast, AnnounceClubLevelUp);

        _inventoryScreen.Initialize(ShowLobby, OpenCardDetail, ShowToast);
        _gachaScreen.Initialize(ShowLobby, OpenCardDetail, ShowToast, covered => _backdrop.SetVisible(!covered));
        _lineUpScreen.Initialize(ShowLobby, OpenCardPicker, ShowToast, OpenCardDetail);
        _enhanceScreen.Initialize(ShowLobby, ShowToast, OpenCardDetail);
        _trainScreen.Initialize(ShowLobby, ShowToast, OpenCardDetail);
        _combineScreen.Initialize(ShowLobby, ShowToast, OpenCardDetail);
        _dismantleScreen.Initialize(ShowLobby, ShowToast, OpenCardDetail);
        _goldenGloveCraftScreen.Initialize(ShowLobby, ShowToast, OpenCardDetail, OpenMasterCardDetail);
        _achievementScreen.Initialize(ShowLobby);
        _cardCollectionScreen.Initialize(ShowLobby, OpenCollectionCardDetail);

        _cardPickerScreen.Initialize(CloseCardPicker);
        _cardDetailScreen.Initialize(CloseCardDetail, ShowToast);
    }

    //타이틀. 저장이 있으면 이어하기를 켠다
    private void ShowTitle()
    {
        bool hasSave = GameFlowManager.Instance != null && GameFlowManager.Instance.HasSave();
        string notice = hasSave
            ? "저장된 진행이 있습니다"
            : "새 게임을 시작하면 닉네임과 팀을 정하고 선수단과 뽑기권을 받습니다";

        _titleScreen.SetSaveAvailable(hasSave, notice);
        _backdrop.ResetBrushColor();
        _router.Show(_titleScreen);
    }

    //새 게임 → 닉네임
    private void OnNewGameRequested()
    {
        AskNickname(_newGameNickname, "취소", OnNewGameNicknameConfirmed);
    }

    //닉네임 → 팀 선택
    private void OnNewGameNicknameConfirmed(string nickname)
    {
        if (GameFlowManager.Instance == null)
            return;

        _newGameNickname = nickname;
        _teamSelectScreen.SetTeams(GameFlowManager.Instance.SelectableTeamNames);
        ShowTeamSelect();
    }

    //닉네임 창을 지금 화면 위에 띄운다
    private void AskNickname(string initial, string cancelLabel, Action<string> onConfirm)
    {
        if (_nicknamePopup == null)
            _nicknamePopup = NicknamePopupView.Create(_canvasRoot);

        _nicknamePopup.Show(initial, cancelLabel, onConfirm);
    }

    //팀 선택으로 (시작 시그니쳐 화면에서 돌아올 때는 고르던 팀이 그대로 남는다)
    private void ShowTeamSelect()
    {
        _backdrop.ResetBrushColor();
        _router.Show(_teamSelectScreen);
    }

    //이어하기. 플레이어 · 리그 · 포스트시즌 저장을 불러오고 로비로
    private void OnContinueRequested()
    {
        int filledSlotCount = 0;

        if (GameFlowManager.Instance == null || !GameFlowManager.Instance.ContinueGame(out filledSlotCount))
        {
            ShowToast("저장된 진행을 불러오지 못했습니다", false);
            return;
        }

        if (LeagueManager.Instance != null)
        {
            LeagueManager.Instance.SetInterruptHandler(_interruptController);

            if (LeagueManager.Instance.HasSavedLeague())
                LeagueManager.Instance.LoadLeague();

            if (LeagueManager.Instance.HasSavedPostSeason())
                LeagueManager.Instance.LoadPostSeason();
        }

        if (PlayerDataManager.Instance != null)
            _backdrop.SetTeam(PlayerDataManager.Instance.PlayerTeamName);

        _announcedClubLevel = GetClubLevel();
        ShowToast(filledSlotCount > 0 ? $"비어 있던 라인업 {filledSlotCount}칸을 채웠습니다" : "이어하기", true);
        ShowLobby();
        AskMissingNickname();
    }

    //닉네임이 생기기 전 저장을 이어하면 로비에서 한 번 묻는다. 나중에를 누르면 다음 이어하기 때 다시 묻는다
    private void AskMissingNickname()
    {
        PlayerDataManager player = PlayerDataManager.Instance;

        if (player == null || player.Nickname.Length > 0)
            return;

        UiAnimator.Play(PopupDelay, null, () => AskNickname(string.Empty, "나중에", nickname =>
        {
            player.SetNickname(nickname);
            AutoSave();
        }), UiEase.Linear);
    }

    //팀 확정 → 그 팀 시작 시그니쳐 후보 중 1장 고르기. 후보가 없는 팀은 카드 없이 바로 시작한다
    private void OnTeamConfirmed(string teamName)
    {
        if (GameFlowManager.Instance == null)
            return;

        IReadOnlyList<int> candidates = GameFlowManager.Instance.GetStartingSignatureCandidates(teamName);

        if (candidates.Count == 0)
        {
            StartNewGame(teamName, CardMasterData.NoCardId);
            return;
        }

        _startingSignatureScreen.SetCandidates(teamName, candidates);
        _backdrop.SetTeam(teamName);
        _router.Show(_startingSignatureScreen);
    }

    //팀 · 시작 카드로 새 게임(라인업이 찬 선수단)을 만들고 튜토리얼 뽑기권을 준 뒤 로비로
    private void StartNewGame(string teamName, int startingCardId)
    {
        if (GameFlowManager.Instance == null || !GameFlowManager.Instance.StartNewGame(_newGameNickname, teamName, startingCardId))
        {
            ShowToast("새 게임을 시작하지 못했습니다", false);
            return;
        }

        GameFlowManager.Instance.CompleteTutorial();
        _backdrop.SetTeam(teamName);
        _announcedClubLevel = GetClubLevel();

        ShowToast("시작 선수단과 뽑기권을 받았습니다", true);
        ShowLobby();
    }

    //로비로 올 때마다 자동 저장하고 올려 둔 선수 사진을 내린 뒤, 카드 화면 첫 페이지에 쓸 그림 · 글자를 미리 준비한다
    private void ShowLobby()
    {
        AutoSave();
        _router.Show(_lobbyScreen);
        PlayerPhotoProvider.UnloadAll();
        CardScreenPreloader.Preload();
        CardTextWarmer.WarmOnce(this);
        AnnounceClubLevelUp();
    }

    //지난번에 알린 뒤로 구단 레벨이 올랐으면 잠시 뒤 축하 창을 띄운다
    private void AnnounceClubLevelUp()
    {
        int previousLevel = _announcedClubLevel;

        _announcedClubLevel = GetClubLevel();

        if (_announcedClubLevel <= previousLevel)
            return;

        if (_clubLevelUpPopup == null)
            _clubLevelUpPopup = ClubLevelUpPopupView.Create(_canvasRoot);

        UiAnimator.Play(PopupDelay, null, () => _clubLevelUpPopup.Show(previousLevel), UiEase.Linear);
    }

    //지금 구단 레벨
    private static int GetClubLevel()
    {
        return ClubLevelManager.Instance == null ? ClubLevelManager.FirstLevel : ClubLevelManager.Instance.Progress.Level;
    }

    //로비 메뉴에서 여는 화면
    private void ShowScreen(UiScreenBehaviour screen)
    {
        _router.Show(screen);
    }

    //누른 재화의 설명 창을 지금 화면 위에 띄운다
    private void ShowCurrencyInfo(CurrencyType type)
    {
        if (_currencyInfoPopup == null)
            _currencyInfoPopup = CurrencyInfoPopupView.Create(_canvasRoot);

        _currencyInfoPopup.Show(type);
    }

    //카드 · 재화를 바꾸는 화면은 모두 로비에서 들어가고 로비로 나오므로 로비 복귀가 저장 시점이다
    private static void AutoSave()
    {
        if (GameFlowManager.Instance != null)
            GameFlowManager.Instance.AutoSave();
    }

    //리그 입장. 라인업에 문제가 있으면 까닭을 알리고 막는다. 닫지 않은 시즌 · 포스트시즌이 있으면 그 화면으로, 없으면 난이도를 고르러 간다
    private void EnterLeague()
    {
        LeagueManager league = LeagueManager.Instance;

        if (league == null || PlayerDataManager.Instance == null)
            return;

        string problem = LineUpProblem.Describe();

        if (problem.Length > 0)
        {
            ShowToast($"리그 입장 불가 · {problem}", false);
            return;
        }

        league.SetInterruptHandler(_interruptController);

        if (league.HasOpenSeason)
        {
            ShowLeague();
            return;
        }

        if (league.HasOpenPostSeason)
        {
            ShowScreen(_postSeasonScreen);
            return;
        }

        _leagueSelectScreen.Refresh(PlayerDataManager.Instance.HighestUnlockedTier, league.GetGameCount);
        _router.Show(_leagueSelectScreen);
    }

    //고른 난이도로 새 리그를 연다
    private void StartLeague(LeagueTier tier)
    {
        if (LeagueManager.Instance == null || !LeagueManager.Instance.StartLeague(tier))
        {
            ShowToast("리그를 시작하지 못했습니다", false);
            return;
        }

        AutoSave();
        ShowLeague();
    }

    //리그 화면을 지금 시즌 상태로 채워 띄운다
    private void ShowLeague()
    {
        LeagueManager league = LeagueManager.Instance;

        if (league == null || PlayerDataManager.Instance == null)
            return;

        _leagueScreen.Refresh(league.CurrentSeason, league.GetRanking(), league.NextPlayerGame,
            PlayerDataManager.Instance.PlayerTeamName, PlayerDataManager.Instance.CurrentSubstitutionMode,
            league.PostSeason != null);

        _router.Show(_leagueScreen);
        AnnounceClubLevelUp();
    }

    //다음 경기 → 경기 전 화면
    private void OnStartGameRequested()
    {
        LeagueManager league = LeagueManager.Instance;

        if (league == null || !league.NextPlayerGame.HasValue)
            return;

        SimulationContext context = league.PeekNextPlayerGameContext();

        if (context == null)
        {
            ShowToast("경기 정보를 만들지 못했습니다", false);
            return;
        }

        _currentGame = league.NextPlayerGame;

        _preGameScreen.SetGame(league.CurrentSeason, _currentGame.Value, context,
            PlayerDataManager.Instance.PlayerTeamName);

        _router.Show(_preGameScreen);
    }

    //고른 수만큼 이어서 치른다. 남아 있던 교체 예약이 첫 경기에 끼어들지 않게 비운다
    private void OnConsecutiveGamesRequested(int gameCount)
    {
        if (LeagueManager.Instance == null)
            return;

        _interruptController.ClearReservations();

        if (!_consecutiveDriver.Play(gameCount))
        {
            ShowToast("연속 경기를 시작하지 못했습니다", false);
            return;
        }

        _consecutiveGameScreen.BeginProgress(LeagueTierNames.Get(LeagueManager.Instance.CurrentSeason.Tier), gameCount);
        _router.Show(_consecutiveGameScreen);
    }

    //연속 경기 진행률
    private void OnConsecutiveProgressed(int playedCount, float ratio)
    {
        _consecutiveGameScreen.SetProgress(playedCount, ratio);
    }

    //연속 경기 끝. 저장하고 결과를 보인다. 한 경기도 치르지 못했으면 리그 화면으로 돌아간다
    private void OnConsecutiveFinished(ConsecutiveGameResult result)
    {
        if (result == null)
        {
            ShowToast("경기를 진행하지 못했습니다", false);
            ShowLeague();
            return;
        }

        SaveLeagueProgress();
        _consecutiveGameScreen.ShowResult(result);
    }

    //교체 모드 수동 ↔ 자동
    private void OnToggleSubstitutionMode()
    {
        if (PlayerDataManager.Instance == null)
            return;

        SubstitutionMode next = PlayerDataManager.Instance.CurrentSubstitutionMode == SubstitutionMode.Manual
            ? SubstitutionMode.Auto
            : SubstitutionMode.Manual;

        PlayerDataManager.Instance.SetSubstitutionMode(next);
        _leagueScreen.RefreshMode(next);
    }

    //시즌 보상을 받고 다음 단계로 넘긴다 (144경기 리그는 가을야구로)
    private void OnClaimSeasonRewards()
    {
        if (LeagueManager.Instance == null)
            return;

        LeagueRewardResult result = LeagueManager.Instance.ClaimSeasonRewards();

        if (result != null)
        {
            string unlocked = result.TierUnlocked
                ? $" · {LeagueTierNames.Get(result.UnlockedTier)} 해금"
                : string.Empty;

            ShowToast($"{result.Rank}위 — 골드 {result.Gold} · 시그권 {result.SignatureTicket}{unlocked}", true);
        }

        if (LeagueManager.Instance.StartPostSeason())
        {
            LeagueManager.Instance.SavePostSeason();
            GameFlowManager.Instance.SaveGame();
            ShowScreen(_postSeasonScreen);
            return;
        }

        LeagueManager.Instance.DeleteSavedLeague();

        if (result == null)
            ShowToast("다음 리그를 시작할 수 있습니다", true);

        ShowLobby();
    }

    //경기 전 화면의 시작. 경기를 만들고 중계를 돌린다
    private void OnPreGameStart()
    {
        if (LeagueManager.Instance == null || !_currentGame.HasValue)
            return;

        _session = LeagueManager.Instance.BeginPlayerGame();

        if (_session == null)
        {
            ShowToast("경기를 시작하지 못했습니다", false);
            return;
        }

        LeagueGame game = _currentGame.Value;

        _liveGameScreen.BeginGame(_session, game.AwayTeamName, game.HomeTeamName,
            _session.Context.IsPlayerHome);
        _liveGameScreen.SetPauseState(IsManualMode(), false);

        _driver.SetSecondsPerAtBat(LeagueManager.Instance.SecondsPerAtBat);
        ApplyPlaybackSpeed();

        _router.Show(_liveGameScreen);

        _driver.Play(_session);
    }

    //타석이 끝날 때마다 중계 줄과 전광판을 갱신한다
    private void OnBatterLogAdded(SimulationBatterLog log)
    {
        _liveGameScreen.AppendBatterLog(log);
        _liveGameScreen.Refresh();
    }

    //도루 로그는 타석 로그보다 먼저 들어온다
    private void OnStealLogAdded(SimulationStealLog log)
    {
        _liveGameScreen.AppendStealLog(log);
    }

    //일시정지를 요청한다. 실제로 멈추면 OnPlaybackPaused 가 온다
    private void OnPauseRequested()
    {
        if (_driver.RequestPause())
            _liveGameScreen.SetPauseState(IsManualMode(), true);
    }

    //배속 버튼. 다음 단계로 넘기고 지금 보여 주는 타석부터 적용한다
    private void OnSpeedRequested()
    {
        if (PlayerDataManager.Instance == null || LeagueManager.Instance == null)
            return;

        int next = LeagueManager.Instance.GetNextPlaybackSpeed(PlayerDataManager.Instance.PlaybackSpeed);

        PlayerDataManager.Instance.SetPlaybackSpeed(next);
        ApplyPlaybackSpeed();
    }

    //건너뛰기 버튼. 남은 타석을 한 번에 돌리면 OnPlaybackFinished 가 바로 온다
    private void OnSkipRequested()
    {
        _driver.SkipToEnd();
    }

    //고른 배속을 진행 드라이버와 버튼 아이콘에 맞춘다
    private void ApplyPlaybackSpeed()
    {
        int speed = PlayerDataManager.Instance == null
            ? PlayerDataManager.NormalPlaybackSpeed
            : PlayerDataManager.Instance.PlaybackSpeed;

        _driver.SetSpeedMultiplier(speed);
        _liveGameScreen.SetPlaybackSpeedStep(LeagueManager.Instance.GetPlaybackSpeedStep(speed));
    }

    //멈췄을 때 교체 화면을 덮어 띄운다
    private void OnPlaybackPaused()
    {
        _liveGameScreen.StopRunningEffects();
        _pauseScreen.Open(_session, _interruptController, _session.Context.IsPlayerHome);
        _router.ShowOverlay(_pauseScreen);
    }

    //교체 예약 후 재개
    private void OnSubstitutionReserved()
    {
        ClosePauseScreen();
        ShowToast("교체를 예약했습니다", true);
    }

    //예약한 교체가 경기에 들어갔다. 빠르게 이어지면 예약 안내가 아직 떠 있어 그 아래에 띄운다
    private void OnSubstitutionCompleted()
    {
        _substitutionToast.Show("교체가 완료되었습니다", true);
    }

    //교체 화면을 닫고 경기를 이어 간다
    private void ClosePauseScreen()
    {
        _router.HideOverlay(_pauseScreen);
        _driver.Resume();
        _liveGameScreen.SetPauseState(IsManualMode(), false);
    }

    //경기 끝. 결과를 리그에 반영 · 저장하고 경기 후 화면으로
    private void OnPlaybackFinished()
    {
        if (_session == null || !_currentGame.HasValue || LeagueManager.Instance == null)
            return;

        GameResult result = _session.BuildResult();

        if (result == null)
            return;

        int startClubExp = ClubLevelManager.Instance == null ? 0 : ClubLevelManager.Instance.TotalExp;

        LeagueManager.Instance.CommitPlayerGame(result);

        BoxScore boxScore = BoxScoreBuilder.Build(result.BatterLogs, result.StealLogs);

        LeagueGame game = _currentGame.Value;
        bool isPlayerHome = _session.Context.IsPlayerHome;

        _router.Show(_postGameScreen);
        _postGameScreen.SetResult(boxScore, game.AwayTeamName, game.HomeTeamName, isPlayerHome);

        if (ClubLevelManager.Instance != null)
            _postGameScreen.ShowClubExp(ClubLevelManager.Instance.GetGainSince(startClubExp));

        _postGameScreen.SetNextGameAvailable(LeagueManager.Instance.NextPlayerGame.HasValue);
        _postGameScreen.ShowMvp(LeagueManager.Instance.SelectMvp(boxScore, isPlayerHome));

        SaveLeagueProgress();

        _session = null;
        _currentGame = null;
    }

    //치른 경기와 경기당 보상을 함께 저장한다. 시즌 마지막 경기 뒤에도 저장해야 해서 자동 저장을 쓰지 않는다
    private static void SaveLeagueProgress()
    {
        LeagueManager.Instance.SaveLeague();
        GameFlowManager.Instance.SaveGame();
    }

    //카드 선택 모달. 선택이 끝나면 모달을 닫고 콜백을 넘긴다
    private void OpenCardPicker(string title, int count, Func<CardDisplayInfo, bool> canSelect,
        Func<CardDisplayInfo, string> getNote, Action<List<int>> onPicked)
    {
        _cardPickerScreen.Open(title, count, canSelect, getNote, ids =>
        {
            _router.HideOverlay(_cardPickerScreen);
            onPicked?.Invoke(ids);
        });

        _router.ShowOverlay(_cardPickerScreen);
    }

    //카드 선택 모달을 닫는다
    private void CloseCardPicker()
    {
        _router.HideOverlay(_cardPickerScreen);
    }

    //카드 상세를 덮어 띄운다
    private void OpenCardDetail(int instanceId)
    {
        _cardDetailScreen.Open(instanceId);
        _router.ShowOverlay(_cardDetailScreen);
    }

    //보유하지 않은 카드의 상세를 덮어 띄운다
    private void OpenMasterCardDetail(int cardId)
    {
        _cardDetailScreen.OpenFromMaster(cardId);
        _router.ShowOverlay(_cardDetailScreen);
    }

    //도감에서 누른 카드의 상세. 얻지 못한 카드는 흑백으로 띄운다
    private void OpenCollectionCardDetail(int cardId, bool collected)
    {
        _cardDetailScreen.OpenFromMaster(cardId, !collected);
        _router.ShowOverlay(_cardDetailScreen);
    }

    //경기 화면에서 누른 선수의 상세. 내 카드는 보유 번호, 상대 카드는 카드 번호로 연다
    private void OpenPlayerCardDetail(int snapshotId, bool isPlayerCard)
    {
        if (isPlayerCard)
            OpenCardDetail(snapshotId);
        else
            OpenMasterCardDetail(snapshotId);
    }

    //상세에서 잠금을 바꿨을 수 있어 아래 화면을 다시 그린다. 사진은 아래 카드가 같이 쓰고 있어 로비로 갈 때 내린다
    private void CloseCardDetail()
    {
        _router.HideOverlay(_cardDetailScreen);

        if (_inventoryScreen.gameObject.activeSelf)
            _inventoryScreen.Refresh();

        if (_router.Current is CardWorkScreen workScreen)
            workScreen.Refresh();
    }

    //화면 아래 알림
    private void ShowToast(string message, bool success)
    {
        _toast?.Show(message, success);
    }

    //교체 모드가 수동인지. 수동일 때만 일시정지 버튼을 쓴다
    private static bool IsManualMode()
    {
        return PlayerDataManager.Instance != null
            && PlayerDataManager.Instance.CurrentSubstitutionMode == SubstitutionMode.Manual;
    }
}
