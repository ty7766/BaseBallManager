using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 골든글러브 제작
/// </summary>
public class GoldenGloveCraftManager : SingletonBehaviour<GoldenGloveCraftManager>
{
    [Header("게임 설정 연결")]
    [SerializeField, Tooltip("게임 설정 > 골든글러브 제작")]
    private GoldenGloveCraftSettings _settings;

    //제작 때마다 새 List를 만들지 않도록 재사용하는 후보 버퍼
    private readonly List<int> _candidateBuffer = new List<int>(64);
    //카드 목록을 정렬할 때 재사용하는 버퍼
    private readonly List<CardMasterData> _listBuffer = new List<CardMasterData>(400);

    protected override void OnSingletonAwake()
    {
        if (_settings == null)
            Debug.LogError("[GoldenGloveCraftManager] : 게임 설정 > 골든글러브 제작이(가) 연결되어 있지 않습니다");
    }

    /// <summary>
    /// 제작 1회 비용 (UI 표기용)
    /// </summary>
    public CurrencyCost[] GetCost(GoldenGloveCraftType craftType)
    {
        if (craftType == GoldenGloveCraftType.TeamSelect)
        {
            return new[]
            {
                new CurrencyCost(CurrencyType.GoldenGlovePoint, _settings.TeamSelectGoldenGlovePoint),
                new CurrencyCost(CurrencyType.Point, _settings.TeamSelectPoint),
                new CurrencyCost(CurrencyType.TrainCard, _settings.TeamSelectTrainCard)
            };
        }

        return new[]
        {
            new CurrencyCost(CurrencyType.GoldenGlovePoint, _settings.RandomGoldenGlovePoint),
            new CurrencyCost(CurrencyType.Point, _settings.RandomPoint),
            new CurrencyCost(CurrencyType.TrainCard, _settings.RandomTrainCard)
        };
    }

    /// <summary>
    /// 제작으로 나올 수 있는 카드 중 필터를 통과한 카드 번호를 OVR 높은 순으로 cardIds 에 채운다
    /// </summary>
    public void CollectCards(CardFilter filter, List<int> cardIds)
    {
        _listBuffer.Clear();
        cardIds.Clear();

        foreach (HitterMasterData hitter in CardDataManager.Instance.GetAllHitters())
        {
            if (IsCandidate(hitter, null) && filter.Matches(hitter))
                _listBuffer.Add(hitter);
        }

        foreach (PitcherMasterData pitcher in CardDataManager.Instance.GetAllPitchers())
        {
            if (IsCandidate(pitcher, null) && filter.Matches(pitcher))
                _listBuffer.Add(pitcher);
        }

        _listBuffer.Sort(CompareByOvr);

        foreach (CardMasterData card in _listBuffer)
            cardIds.Add(card.CardId);
    }

    /// <summary>
    /// 일반 제작 - 전체 골글 풀에서 무작위 1장. 실패 시 null
    /// </summary>
    public GoldenGloveCraftResult CraftRandom()
    {
        return Craft(GoldenGloveCraftType.Random, null);
    }

    /// <summary>
    /// 팀 선택 제작 - 지정한 팀의 골글 중 무작위 1장 (포지션은 지정 불가). 실패 시 null
    /// </summary>
    public GoldenGloveCraftResult CraftForTeam(string teamName)
    {
        if (string.IsNullOrEmpty(teamName))
        {
            Debug.LogError("[GoldenGloveCraftManager] : 제작할 팀명이 비어 있습니다");
            return null;
        }

        return Craft(GoldenGloveCraftType.TeamSelect, teamName);
    }

    //제작 공통 흐름 (풀 확인 -> 인벤 공간 -> 재화 차감 -> 카드 지급)
    private GoldenGloveCraftResult Craft(GoldenGloveCraftType craftType, string teamName)
    {
        if (CurrencyManager.Instance == null)
        {
            Debug.LogError("[GoldenGloveCraftManager] : CurrencyManager가 씬에 없습니다");
            return null;
        }

        if (InventoryManager.Instance.IsFull)
        {
            Debug.LogWarning("[GoldenGloveCraftManager] : 인벤토리가 꽉 차서 제작할 수 없습니다");
            return null;
        }

        CollectCandidates(teamName);

        if (_candidateBuffer.Count == 0)
        {
            if (teamName == null)
                Debug.LogWarning("[GoldenGloveCraftManager] : 제작 가능한 골든글러브 카드가 없습니다 (마스터 데이터 미입력)");
            else
                Debug.LogWarning($"[GoldenGloveCraftManager] : '{teamName}' 팀의 골든글러브 카드가 없습니다");

            return null;
        }

        if (!CurrencyManager.Instance.SpendAll(GetCost(craftType)))
            return null;

        int cardId = _candidateBuffer[Random.Range(0, _candidateBuffer.Count)];
        int instanceId = InventoryManager.Instance.AddCard(cardId);

        if (instanceId == InventoryManager.InvalidInstanceId)
        {
            Debug.LogError($"[GoldenGloveCraftManager] : 재화를 차감했으나 카드 지급에 실패했습니다 (cardId {cardId})");
            return null;
        }

        InventoryManager.Instance.SetLocked(instanceId, true);
        PlayRecordManager.Add(PlayRecordType.GoldenGloveCrafted);

        CardMasterData masterData = CardDataManager.Instance.GetCardMasterData(cardId);

        if (masterData == null)
        {
            Debug.LogError($"[GoldenGloveCraftManager] : 지급한 카드의 마스터 데이터를 찾지 못했습니다 (cardId {cardId})");
            return null;
        }

        return new GoldenGloveCraftResult(cardId, instanceId, masterData.Name, masterData.TeamName);
    }

    //골든글러브 카드 후보 수집. teamName이 null이면 전체 풀
    private void CollectCandidates(string teamName)
    {
        _candidateBuffer.Clear();

        foreach (HitterMasterData hitter in CardDataManager.Instance.GetAllHitters())
        {
            if (IsCandidate(hitter, teamName))
                _candidateBuffer.Add(hitter.CardId);
        }

        foreach (PitcherMasterData pitcher in CardDataManager.Instance.GetAllPitchers())
        {
            if (IsCandidate(pitcher, teamName))
                _candidateBuffer.Add(pitcher.CardId);
        }
    }

    //OVR 높은 순. 같으면 카드 번호 순이라 열 때마다 순서가 같다
    private static int CompareByOvr(CardMasterData left, CardMasterData right)
    {
        int byOvr = right.OVR.CompareTo(left.OVR);

        return byOvr != 0 ? byOvr : left.CardId.CompareTo(right.CardId);
    }

    //골든글러브 카드이면서 (팀 지정이 있으면) 그 팀 소속인지
    private static bool IsCandidate(CardMasterData masterData, string teamName)
    {
        if (masterData.CardType != CardType.GoldenGlove)
            return false;

        return teamName == null || masterData.TeamName == teamName;
    }
}
