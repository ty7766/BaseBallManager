using UnityEngine;

/// <summary>
/// 훈련 전반 설정. 재화를 내고 훈련 레벨을 올리며, 상한과 비용은 카드 종류 · 등급마다 다르다
/// </summary>
public class TrainManager : SingletonBehaviour<TrainManager>
{
    /// <summary>
    /// 1레벨마다 4개 스탯에 무작위로 나눠 주는 점수
    /// </summary>
    public int StatPointPerTrain => _settings.StatPointPerTrain;

    [Header("게임 설정 연결")]
    [SerializeField, Tooltip("게임 설정 > 훈련 · 돌파")]
    private TrainSettings _settings;

    protected override void OnSingletonAwake()
    {
        if (_settings == null)
            Debug.LogError("[TrainManager] : 게임 설정 > 훈련 · 돌파이(가) 연결되어 있지 않습니다");
    }

    /// <summary>
    /// 해당 카드를 더 훈련할 수 있는지 검사한다
    /// </summary>
    public bool CanTrain(int instanceId)
    {
        return GetRemainingLevels(instanceId) > 0;
    }

    /// <summary>
    /// 카드 종류 · 등급 · 돌파 여부에 따른 훈련 상한. 규칙이 없으면 0
    /// </summary>
    public int GetMaxTrainLevel(CardType cardType, CardGrade cardGrade, bool breakthroughUsed)
    {
        return _settings.TryGetRule(cardType, cardGrade, out TrainRule rule) ? rule.GetMaxLevel(breakthroughUsed) : 0;
    }

    /// <summary>
    /// 지금 상한까지 남은 훈련 레벨 수. 더 훈련할 수 없으면 0
    /// </summary>
    public int GetRemainingLevels(int instanceId)
    {
        CardInstance card = InventoryManager.Instance.GetCard(instanceId);

        return TryGetRule(card, out TrainRule rule) ? GetRemainingLevels(card, rule) : 0;
    }

    /// <summary>
    /// 지금 가진 재화로 한 번에 올릴 수 있는 훈련 레벨 수 (상한까지)
    /// </summary>
    public int GetAffordableLevels(int instanceId)
    {
        CardInstance card = InventoryManager.Instance.GetCard(instanceId);

        if (CurrencyManager.Instance == null || !TryGetRule(card, out TrainRule rule))
            return 0;

        int ownedPoint = CurrencyManager.Instance.GetAmount(CurrencyType.Point);
        int ownedTrainCard = CurrencyManager.Instance.GetAmount(CurrencyType.TrainCard);
        int remaining = GetRemainingLevels(card, rule);
        int levels = 0;

        while (levels < remaining)
        {
            (int pointCost, int trainCardCost) = rule.GetCost(card.TrainLevel, levels + 1);

            if (pointCost > ownedPoint || trainCardCost > ownedTrainCard)
                break;

            levels++;
        }

        return levels;
    }

    /// <summary>
    /// 해당 카드를 levels 만큼 올리는 데 드는 포인트와 훈련 카드 수
    /// </summary>
    public (int pointCost, int trainCardCost) GetTrainCost(int instanceId, int levels)
    {
        CardInstance card = InventoryManager.Instance.GetCard(instanceId);

        return TryGetRule(card, out TrainRule rule) ? rule.GetCost(card.TrainLevel, levels) : (0, 0);
    }

    /// <summary>
    /// 재화를 소모해 훈련 레벨을 levels 만큼 올리고, 오른 만큼 4개 스탯에 랜덤 분배한다
    /// </summary>
    public bool Train(int instanceId, int levels)
    {
        CardInstance card = InventoryManager.Instance.GetCard(instanceId);

        if (!TryGetRule(card, out TrainRule rule))
            return false;

        if (levels <= 0 || levels > GetRemainingLevels(card, rule))
        {
            Debug.LogWarning($"[TrainManager] : {levels}레벨을 더 훈련할 수 없는 카드입니다 (instanceId {instanceId})");
            return false;
        }

        if (CurrencyManager.Instance == null)
        {
            Debug.LogError("[TrainManager] : CurrencyManager가 씬에 없습니다");
            return false;
        }

        (int pointCost, int trainCardCost) = rule.GetCost(card.TrainLevel, levels);

        CurrencyCost[] costs =
        {
            new CurrencyCost(CurrencyType.Point, pointCost),
            new CurrencyCost(CurrencyType.TrainCard, trainCardCost)
        };

        if (!CurrencyManager.Instance.SpendAll(costs))
            return false;

        if (!card.ApplyTrain(RollTrainDelta(levels), levels))
        {
            Debug.LogError($"[TrainManager] : 훈련 분배 적용에 실패해 재화만 소모되었습니다 (instanceId {instanceId})");
            return false;
        }

        PlayRecordManager.Add(PlayRecordType.CardTrained, levels);
        GrowthRecorder.RecordCard(card);

        return true;
    }

    /// <summary>
    /// 카드에 맞는 훈련 규칙(상한 · 돌파 카드 수 · 비용)을 구한다. 카드나 규칙이 없으면 false
    /// </summary>
    public bool TryGetRule(CardInstance card, out TrainRule rule)
    {
        rule = default;

        if (card == null)
            return false;

        CardMasterData masterData = CardDataManager.Instance.GetCardMasterData(card.CardId);

        if (masterData != null && _settings.TryGetRule(masterData.CardType, masterData.CardGrade, out rule))
            return true;

        Debug.LogError($"[TrainManager] : 훈련 규칙을 찾지 못했습니다 (cardId {card.CardId})");
        return false;
    }

    //지금 상한까지 남은 레벨. 상한이 낮아져 이미 넘은 카드는 0
    private static int GetRemainingLevels(CardInstance card, TrainRule rule)
    {
        return Mathf.Max(0, rule.GetMaxLevel(card.BreakthroughUsed) - card.TrainLevel);
    }

    //levels 만큼의 상승분을 4개 스탯에 랜덤 분배
    private int[] RollTrainDelta(int levels)
    {
        int[] delta = new int[CardInstance.TrainStatCount];
        int statPoint = levels * _settings.StatPointPerTrain;

        for (int i = 0; i < statPoint; i++)
            delta[Random.Range(0, CardInstance.TrainStatCount)]++;

        return delta;
    }
}
