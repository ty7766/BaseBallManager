using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 게임 시작 플로우와 플레이어 세이브의 수명 관리
/// </summary>
public class GameFlowManager : SingletonBehaviour<GameFlowManager>
{
    /// <summary>
    /// 선택 가능한 10팀
    /// </summary>
    public IReadOnlyList<string> SelectableTeamNames => LeagueTeams.Names;

    [Header("게임 설정 연결")]
    [SerializeField, Tooltip("게임 설정 > 새 게임 지급")]
    private NewGameSettings _newGameSettings;

    [SerializeField, Tooltip("게임 설정 > 시작 시그니쳐")]
    private StartingSignatureSettings _startingSignatureSettings;

    private PlayerSaveService _saveService;
    //새 게임을 시작했거나 불러온 뒤에만 자동 저장한다 (빈 상태로 세이브를 덮어쓰지 않게)
    private bool _isGameActive;

    protected override void OnSingletonAwake()
    {
        _saveService = new PlayerSaveService(new LocalFileStorage());
    }

    //백그라운드로 내려갈 때 저장한다. 모바일은 이 뒤에 예고 없이 종료될 수 있다
    private void OnApplicationPause(bool paused)
    {
        if (paused)
            AutoSave();
    }

    //정상 종료 직전 저장
    private void OnApplicationQuit()
    {
        AutoSave();
    }

    /// <summary>
    /// 이어하기 버튼을 띄울지 판단
    /// </summary>
    public bool HasSave()
    {
        return _saveService.HasSave();
    }

    /// <summary>
    /// 저장된 진행 상황 불러오기. 라인업에 빈칸이 있는 저장이면 채우고 filledSlotCount 로 알린다
    /// </summary>
    public bool ContinueGame(out int filledSlotCount)
    {
        _isGameActive = _saveService.Load();
        filledSlotCount = _isGameActive ? FillEmptyLineUpSlots(PlayerDataManager.Instance.PlayerTeamName) : 0;

        return _isGameActive;
    }

    /// <summary>
    /// 현재 진행 상황 저장
    /// </summary>
    public bool SaveGame()
    {
        return _saveService.Save();
    }

    /// <summary>
    /// 플레이어 진행과 진행 중인 정규시즌을 함께 저장한다. 게임을 시작하거나 불러오기 전이면 하지 않는다
    /// </summary>
    public bool AutoSave()
    {
        if (!_isGameActive)
            return false;

        bool saved = _saveService.Save();

        if (LeagueManager.Instance != null && LeagueManager.Instance.IsSeasonRunning)
            saved &= LeagueManager.Instance.SaveLeague();

        return saved;
    }

    /// <summary>
    /// 그 팀을 고른 플레이어에게 보여 줄 시작 시그니쳐 후보 cardId (마스터에 있는 것만, 칸 순서).
    /// 표가 없거나 후보가 없으면 빈 목록 — 그러면 카드 없이 시작한다
    /// </summary>
    public IReadOnlyList<int> GetStartingSignatureCandidates(string teamName)
    {
        List<int> candidates = new List<int>(StartingSignatureTable.CandidateSlotCount);
        StartingSignatureTable table = _startingSignatureSettings != null ? _startingSignatureSettings.Table : null;

        if (table == null)
            return candidates;

        if (CardDataManager.Instance == null)
        {
            Debug.LogError("[GameFlowManager]: CardDataManager 가 씬에 없습니다");
            return candidates;
        }

        foreach (int cardId in table.GetCandidateCardIds(teamName))
        {
            if (CardDataManager.Instance.GetCardMasterData(cardId) != null)
                candidates.Add(cardId);
            else
                Debug.LogError($"[GameFlowManager]: '{teamName}' 팀의 시작 시그니쳐 후보(cardId {cardId})가 마스터 데이터에 없습니다");
        }

        return candidates;
    }

    /// <summary>
    /// 새 게임 시작 - 이전 리그 저장 삭제 + 닉네임 · 팀 지정 + 고른 시작 시그니쳐 1장 + 라인업을 채울 시작 선수단 지급.
    /// startingCardId 는 그 팀 후보 중 하나여야 하고, 후보가 없는 팀만 NoCardId 로 시작할 수 있다
    /// </summary>
    public bool StartNewGame(string nickname, string teamName, int startingCardId)
    {
        if (PlayerDataManager.Instance == null || InventoryManager.Instance == null
            || CardDataManager.Instance == null || LineUpManager.Instance == null)
        {
            Debug.LogError("[GameFlowManager]: 필요한 매니저가 씬에 없습니다 (Player / Inventory / CardData / LineUp)");
            return false;
        }

        if (!IsSelectableTeam(teamName))
        {
            Debug.LogError($"[GameFlowManager]: 선택할 수 없는 팀입니다 - '{teamName}'");
            return false;
        }

        if (!IsStartingCandidate(teamName, startingCardId))
            return false;

        if (!PlayerDataManager.Instance.SetNickname(nickname) || !PlayerDataManager.Instance.SetPlayerTeam(teamName))
            return false;

        if (LeagueManager.Instance != null)
            LeagueManager.Instance.DeleteSavedLeague();

        GrantStartingSignatureCard(teamName, startingCardId);
        FillEmptyLineUpSlots(teamName);
        LineUpAutoFill.Fill();
        GrowthRecorder.RecordAll();
        _isGameActive = true;

        return true;
    }

    /// <summary>
    /// 튜토리얼 완료 보상 - 새 게임 지급량(뽑기권 · 재화 · 육성 재료)을 한 번 준다
    /// </summary>
    public bool CompleteTutorial()
    {
        if (PlayerDataManager.Instance == null || CurrencyManager.Instance == null)
        {
            Debug.LogError("[GameFlowManager]: 필요한 매니저가 씬에 없습니다 (Player / Currency)");
            return false;
        }

        if (_newGameSettings == null)
        {
            Debug.LogError("[GameFlowManager]: 게임 설정 > 새 게임 지급이 연결되어 있지 않습니다");
            return false;
        }

        if (!PlayerDataManager.Instance.CompleteTutorial())
        {
            Debug.LogWarning("[GameFlowManager]: 튜토리얼 보상은 이미 지급되었습니다");
            return false;
        }

        GrantStartingCurrencies();

        return true;
    }

    //재화마다 새 게임 지급량을 준다. 0 인 재화는 건너뛴다
    private void GrantStartingCurrencies()
    {
        foreach (CurrencyType type in System.Enum.GetValues(typeof(CurrencyType)))
        {
            int amount = _newGameSettings.GetStartingAmount(type);

            if (type != CurrencyType.None && amount > 0)
                CurrencyManager.Instance.Add(type, amount);
        }
    }

    /// <summary>
    /// 선택 가능한 팀인지
    /// </summary>
    public bool IsSelectableTeam(string teamName)
    {
        if (string.IsNullOrEmpty(teamName))
            return false;

        foreach (string name in LeagueTeams.Names)
        {
            if (name == teamName)
                return true;
        }

        return false;
    }

    //빈 라인업 칸을 가진 카드로, 없으면 다른 구단의 무작위 카드로 채운다. 채운 칸 수를 돌려준다
    private int FillEmptyLineUpSlots(string teamName)
    {
        if (_newGameSettings == null)
        {
            Debug.LogError("[GameFlowManager]: 게임 설정 > 새 게임 지급이 연결되어 있지 않습니다");
            return 0;
        }

        return LineUpGapFiller.Fill(teamName, _newGameSettings.StartingRosterGrade);
    }

    //고른 카드가 그 팀 후보인지. 후보가 없는 팀은 카드 없이(NoCardId) 시작하는 것만 맞다
    private bool IsStartingCandidate(string teamName, int startingCardId)
    {
        IReadOnlyList<int> candidates = GetStartingSignatureCandidates(teamName);

        if (candidates.Count == 0 && startingCardId == CardMasterData.NoCardId)
            return true;

        foreach (int candidateCardId in candidates)
        {
            if (candidateCardId == startingCardId)
                return true;
        }

        Debug.LogError($"[GameFlowManager]: cardId {startingCardId} 는 '{teamName}' 팀의 시작 시그니쳐 후보가 아닙니다");
        return false;
    }

    //고른 시작 시그니쳐 1장 지급. 후보가 없던 팀(NoCardId)은 알리고 건너뛴다
    private void GrantStartingSignatureCard(string teamName, int startingCardId)
    {
        if (startingCardId == CardMasterData.NoCardId)
        {
            Debug.LogWarning($"[GameFlowManager]: '{teamName}' 팀은 시작 시그니쳐 후보가 없어 카드 없이 시작합니다 (게임 설정 > 시작 시그니쳐 확인)");
            return;
        }

        if (InventoryManager.Instance.AddCard(startingCardId) == InventoryManager.InvalidInstanceId)
            Debug.LogError($"[GameFlowManager]: '{teamName}' 팀의 시작 카드를 지급하지 못했습니다 (cardId {startingCardId})");
    }
}
