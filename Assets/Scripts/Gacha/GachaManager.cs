using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 뽑기 시스템 전반 로직
/// 일반 뽑기, 시그니쳐 뽑기 카운터 관리, 천장 시스템 관리, 뽑기 기록
/// 뽑기 1회마다 GachaResult 하나가 나온다
/// </summary>
public class GachaManager : SingletonBehaviour<GachaManager>
{
    /// <summary>
    /// 카드를 고르지 못했을 때 돌려주는 cardId
    /// </summary>
    public const int NoCardPicked = -1;

    /// <summary>
    /// 세이브 저장용 (천장 카운터는 세션을 넘어가도 유지)
    /// </summary>
    public int NormalPityCount => _normalPityCount;
    public int SignaturePityCount => _signaturePityCount;

    /// <summary>
    /// 천장이 발동하는 뽑기 횟수 (화면 표기용)
    /// </summary>
    public int PityLimit => _settings.PityLimit;

    /// <summary>
    /// 뽑기 기록 (오래된 순). 기록 보기 화면 · 세이브용
    /// </summary>
    public IReadOnlyList<GachaHistoryEntry> History => _history.Entries;

    [Header("게임 설정 연결")]
    [SerializeField, Tooltip("게임 설정 > 뽑기")]
    private GachaSettings _settings;

    private int _normalPityCount;
    private int _signaturePityCount;

    private readonly GachaHistory _history = new GachaHistory();

    private readonly Dictionary<(CardGrade, CardType), List<int>> _cardPools
        = new Dictionary<(CardGrade, CardType), List<int>>();

    protected override void OnSingletonAwake()
    {
        if (_settings == null)
            Debug.LogError("[GachaManager] : 게임 설정 > 뽑기가 연결되어 있지 않습니다");
    }

    /// <summary>
    /// 1연차 뽑기 (카드 데이터 1개 반환)
    /// </summary>
    public GachaResult Roll1(GachaType gachaType)
    {
        if (!CanRoll(gachaType, 1, out CurrencyType ticketType))
            return null;

        GachaResult gachaResult = RollOnce(gachaType);

        if (gachaResult == null)
            return null;

        CurrencyManager.Instance.Spend(ticketType, 1);

        int instanceId = InventoryManager.Instance.AddCard(gachaResult.CardId);

        RecordRoll(gachaResult, gachaType);

        return new GachaResult(gachaResult.CardId, gachaResult.CardGrade, gachaResult.CardType, instanceId);
    }

    /// <summary>
    /// 10연차 뽑기
    /// </summary>
    public List<GachaResult> Roll10(GachaType gachaType)
    {
        if (!CanRoll(gachaType, 10, out CurrencyType ticketType))
            return new List<GachaResult>();

        List<GachaResult> gachaResults = new List<GachaResult>(10);

        for (int i = 0; i < 10; i++)
        {
            GachaResult result = RollOnce(gachaType);

            if (result != null)
                gachaResults.Add(result);
        }

        if (gachaResults.Count == 0)
            return gachaResults;

        ApplyTenRollPity(gachaType, gachaResults);

        CurrencyManager.Instance.Spend(ticketType, gachaResults.Count);

        for (int i = 0; i < gachaResults.Count; i++)
        {
            GachaResult result = gachaResults[i];
            int instanceId = InventoryManager.Instance.AddCard(result.CardId);

            RecordRoll(result, gachaType);
            gachaResults[i] = new GachaResult(result.CardId, result.CardGrade, result.CardType, instanceId);
        }

        return gachaResults;
    }

    /// <summary>
    /// 뽑기 1회의 결과별 확률을 귀한 순서로 채운다. 등급을 정하는 계산과 같아 5성은 나머지 등급을 뺀 몫이다
    /// </summary>
    public void CollectOdds(GachaType gachaType, List<GachaOdds> odds)
    {
        odds.Clear();

        if (gachaType == GachaType.Normal)
        {
            odds.Add(new GachaOdds(CardType.Normal, CardGrade.Star5, 1f - _settings.NormalStar3Chance - _settings.NormalStar4Chance));
            odds.Add(new GachaOdds(CardType.Normal, CardGrade.Star4, _settings.NormalStar4Chance));
            odds.Add(new GachaOdds(CardType.Normal, CardGrade.Star3, _settings.NormalStar3Chance));
            return;
        }

        float star5Chance = 1f - _settings.SignatureStar4Chance;
        float signatureChance = star5Chance * _settings.SignatureCardChanceOnStar5;

        odds.Add(new GachaOdds(CardType.Signature, CardGrade.Star5, signatureChance));
        odds.Add(new GachaOdds(CardType.Normal, CardGrade.Star5, star5Chance - signatureChance));
        odds.Add(new GachaOdds(CardType.Normal, CardGrade.Star4, _settings.SignatureStar4Chance));
    }

    /// <summary>
    /// 세이브 복원용 천장 카운터 주입
    /// </summary>
    public void RestorePityCounts(int normalPityCount, int signaturePityCount)
    {
        if (normalPityCount < 0 || signaturePityCount < 0)
        {
            Debug.LogError($"[GachaManager] : 복원할 천장 카운터가 음수입니다 (일반 {normalPityCount} / 시그 {signaturePityCount})");
            return;
        }

        _normalPityCount = normalPityCount;
        _signaturePityCount = signaturePityCount;
    }

    /// <summary>
    /// 세이브 복원용 뽑기 기록 주입 (오래된 순)
    /// </summary>
    public void RestoreHistory(IReadOnlyList<GachaHistoryEntry> entries)
    {
        _history.Restore(entries, _settings.HistoryLimit);
    }

    //뽑기 종류 -> 소모 뽑기권
    private static CurrencyType GetTicketType(GachaType gachaType)
    {
        return gachaType switch
        {
            GachaType.Normal => CurrencyType.NormalTicket,
            GachaType.Signature => CurrencyType.SignatureTicket,
            _ => CurrencyType.None
        };
    }

    //뽑기 가능 여부 확인 + 소모할 뽑기권 종류 반환
    private bool CanRoll(GachaType gachaType, int count, out CurrencyType ticketType)
    {
        ticketType = GetTicketType(gachaType);

        if (InventoryManager.Instance == null || CurrencyManager.Instance == null)
        {
            Debug.LogError("[GachaManager] : InventoryManager 또는 CurrencyManager가 씬에 없습니다");
            return false;
        }

        if (InventoryManager.Instance.Count + count > InventoryManager.Instance.MaxCapacity)
        {
            Debug.LogWarning($"[GachaManager] : 인벤토리에 {count}장을 넣을 공간이 없습니다");
            return false;
        }

        if (!CurrencyManager.Instance.CanAfford(ticketType, count))
        {
            Debug.LogWarning($"[GachaManager] : 뽑기권이 부족합니다 (보유 {CurrencyManager.Instance.GetAmount(ticketType)} / 필요 {count})");
            return false;
        }

        return true;
    }

    //1회 뽑기 - 천장 확인 후 일반 뽑기
    private GachaResult RollOnce(GachaType gachaType)
    {
        if (IsPityReached(gachaType))
        {
            int confirmedId = PickTeamConfirmedCard(gachaType);

            if (confirmedId != NoCardPicked)
            {
                GachaResult confirmed = BuildResult(confirmedId, CardGrade.Star5);

                if (confirmed != null)
                {
                    GetPityCounter(gachaType) = 0;
                    return confirmed;
                }
            }

            Debug.LogWarning($"[GachaManager] : 천장 확정 카드를 찾지 못했습니다 ({gachaType}). 천장을 유지합니다");
        }

        CardGrade grade = DecideGrade(gachaType);
        int cardId = PickCardFromPool(gachaType, grade);

        if (cardId == NoCardPicked)
            return null;

        if (!IsPityReached(gachaType))
            GetPityCounter(gachaType)++;

        return BuildResult(cardId, grade);
    }

    //10연 천장 - 4성 이상이 하나도 없으면 마지막 결과를 교체
    private void ApplyTenRollPity(GachaType gachaType, List<GachaResult> gachaResults)
    {
        foreach (GachaResult result in gachaResults)
        {
            if (result.CardGrade >= CardGrade.Star4)
                return;
        }

        bool isNormal = gachaType == GachaType.Normal;
        float star4 = isNormal ? _settings.NormalStar4Chance : _settings.SignatureStar4Chance;
        float star5 = isNormal ? _settings.NormalStar5Chance : _settings.SignatureStar5Chance;

        float gradeSum = star4 + star5;

        CardGrade forcedGrade = gradeSum <= 0f || Random.value < star4 / gradeSum
            ? CardGrade.Star4
            : CardGrade.Star5;

        int forcedId = PickCardFromPool(gachaType, forcedGrade);

        if (forcedId == NoCardPicked)
            return;

        GachaResult forced = BuildResult(forcedId, forcedGrade);

        if (forced == null)
            return;

        gachaResults[gachaResults.Count - 1] = forced;
    }

    //카드 id로 마스터 데이터를 찾아 뽑기 결과 생성
    private GachaResult BuildResult(int cardId, CardGrade grade)
    {
        CardMasterData masterData = CardDataManager.Instance.GetCardMasterData(cardId);

        if (masterData == null)
        {
            Debug.LogError($"[GachaManager] : 뽑은 카드의 마스터 데이터를 찾지 못했습니다 (cardId {cardId})");
            return null;
        }

        return new GachaResult(cardId, grade, masterData.CardType);
    }

    //뽑은 카드를 뽑기 기록과 누적 기록에 남긴다. 시각은 UTC 로 두고 보여줄 때 현지 시간으로 바꾼다
    private void RecordRoll(GachaResult result, GachaType gachaType)
    {
        _history.Add(new GachaHistoryEntry(result.CardId, gachaType, System.DateTime.UtcNow.Ticks), _settings.HistoryLimit);
        PlayRecordManager.Add(PlayRecordType.CardRolled);

        if (result.CardType == CardType.Signature)
            PlayRecordManager.Add(PlayRecordType.SignatureCardRolled);
    }

    //뽑기 종류에 맞는 천장 카운터를 참조로 반환
    private ref int GetPityCounter(GachaType gachaType)
    {
        if (gachaType == GachaType.Normal)
            return ref _normalPityCount;

        return ref _signaturePityCount;
    }

    //이번 뽑기가 천장 회차인지 확인 (카운터는 직전까지의 횟수)
    private bool IsPityReached(GachaType gachaType)
    {
        if (_settings.PityLimit <= 0)
            return false;

        return GetPityCounter(gachaType) + 1 >= _settings.PityLimit;
    }

    //천장 시 자팀 5성 확정 카드 id를 반환
    private int PickTeamConfirmedCard(GachaType gachaType)
    {
        string teamName = PlayerDataManager.Instance.PlayerTeamName;

        if (string.IsNullOrEmpty(teamName))
        {
            Debug.LogWarning("[GachaManager] : 플레이어 팀 이름이 설정되지 않았습니다");
            return NoCardPicked;
        }

        CardType targetType = gachaType == GachaType.Normal ? CardType.Normal : CardType.Signature;

        CardDataManager dataManager = CardDataManager.Instance;
        List<int> teamPool = new List<int>();

        foreach (int cardId in GetCardPool(CardGrade.Star5, targetType))
        {
            CardMasterData masterData = dataManager.GetCardMasterData(cardId);

            if (masterData != null && masterData.TeamName == teamName)
                teamPool.Add(cardId);
        }

        if (teamPool.Count == 0)
        {
            Debug.LogWarning($"[GachaManager] : {teamName}의 {targetType} 5성 카드가 없습니다");
            return NoCardPicked;
        }

        return teamPool[Random.Range(0, teamPool.Count)];
    }

    //확률 기반으로 등급 결정
    private CardGrade DecideGrade(GachaType gachaType)
    {
        float roll = Random.value;

        if (gachaType == GachaType.Normal)
        {
            if (roll < _settings.NormalStar3Chance)
                return CardGrade.Star3;

            if (roll < _settings.NormalStar3Chance + _settings.NormalStar4Chance)
                return CardGrade.Star4;

            return CardGrade.Star5;
        }

        if (roll < _settings.SignatureStar4Chance)
            return CardGrade.Star4;

        return CardGrade.Star5;
    }

    //GachaType에 맞는 랜덤 카드 id를 반환
    private int PickCardFromPool(GachaType gachaType, CardGrade grade)
    {
        CardType targetType = CardType.Normal;

        if (gachaType == GachaType.Signature && grade == CardGrade.Star5)
            targetType = Random.value < _settings.SignatureCardChanceOnStar5 ? CardType.Signature : CardType.Normal;

        List<int> pool = GetCardPool(grade, targetType);

        if (pool.Count == 0)
        {
            Debug.LogWarning($"[GachaManager] : {grade} {targetType} 카드 풀이 비어 있습니다");
            return NoCardPicked;
        }

        return pool[Random.Range(0, pool.Count)];
    }

    //등급·카드종류 조합별 카드 id 풀 반환 (없으면 생성 후 캐시)
    private List<int> GetCardPool(CardGrade grade, CardType cardType)
    {
        if (_cardPools.TryGetValue((grade, cardType), out List<int> cached))
            return cached;

        CardDataManager dataManager = CardDataManager.Instance;
        List<int> pool = new List<int>();

        foreach (HitterMasterData hitter in dataManager.GetAllHitters())
        {
            if (hitter.CardGrade == grade && hitter.CardType == cardType)
                pool.Add(hitter.CardId);
        }

        foreach (PitcherMasterData pitcher in dataManager.GetAllPitchers())
        {
            if (pitcher.CardGrade == grade && pitcher.CardType == cardType)
                pool.Add(pitcher.CardId);
        }

        _cardPools[(grade, cardType)] = pool;

        return pool;
    }
}
