using UnityEngine;

/// <summary>
/// 카드 분해
/// </summary>
public class DismantleManager : SingletonBehaviour<DismantleManager>
{
    /// <summary>
    /// 카드 1장 분해 때 훈련 카드가 나올 확률과 나오는 장수 (미리보기 안내용)
    /// </summary>
    public float TrainCardDropChance => _settings.TrainCardDropChance;
    public int TrainCardDropAmount => _settings.TrainCardDropAmount;

    [Header("게임 설정 연결")]
    [SerializeField, Tooltip("게임 설정 > 분해")]
    private DismantleSettings _settings;

    protected override void OnSingletonAwake()
    {
        if (_settings == null)
            Debug.LogError("[DismantleManager] : 게임 설정 > 분해이(가) 연결되어 있지 않습니다");
    }

    /// <summary>
    /// 해당 카드를 분해할 수 있는지 (잠금·라인업 편성 카드는 불가)
    /// </summary>
    public bool CanDismantle(int instanceId)
    {
        return CanDismantle(InventoryManager.Instance.GetCard(instanceId));
    }

    //조회를 이미 끝낸 호출부용
    private static bool CanDismantle(CardInstance card)
    {
        if (card == null)
            return false;

        int instanceId = card.InstanceId;

        if (card.IsLocked)
        {
            Debug.LogWarning("[DismantleManager] : 잠금된 카드는 분해할 수 없습니다");
            return false;
        }

        if (LineUpManager.Instance.IsCardAssigned(instanceId))
        {
            Debug.LogWarning("[DismantleManager] : 라인업에 편성된 카드는 분해할 수 없습니다");
            return false;
        }

        return true;
    }

    /// <summary>
    /// 분해했을 때 받을 확정 보상 (훈련 카드는 확률이라 제외). 실패 시 null
    /// </summary>
    public DismantleResult GetPreview(int instanceId)
    {
        CardInstance card = InventoryManager.Instance.GetCard(instanceId);

        if (card == null)
            return null;

        CardMasterData masterData = CardDataManager.Instance.GetCardMasterData(card.CardId);

        if (masterData == null)
        {
            Debug.LogError($"[DismantleManager] : 마스터 데이터를 찾지 못했습니다 (cardId {card.CardId})");
            return null;
        }

        return new DismantleResult(CalculatePoint(masterData, card), 0, GetGoldenGlovePoint(masterData));
    }

    /// <summary>
    /// 카드 분해. 성공하면 보상을 지급하고 카드를 소멸시킨다. 실패 시 null
    /// </summary>
    public DismantleResult Dismantle(int instanceId)
    {
        CardInstance card = InventoryManager.Instance.GetCard(instanceId);

        if (!CanDismantle(card))
            return null;

        if (CurrencyManager.Instance == null)
        {
            Debug.LogError("[DismantleManager] : CurrencyManager가 씬에 없습니다");
            return null;
        }

        CardMasterData masterData = CardDataManager.Instance.GetCardMasterData(card.CardId);

        if (masterData == null)
        {
            Debug.LogError($"[DismantleManager] : 마스터 데이터를 찾지 못했습니다 (cardId {card.CardId})");
            return null;
        }

        int point = CalculatePoint(masterData, card);
        int goldenGlovePoint = GetGoldenGlovePoint(masterData);
        int trainCard = Random.value < _settings.TrainCardDropChance ? _settings.TrainCardDropAmount : 0;

        if (!InventoryManager.Instance.RemoveCard(instanceId))
            return null;

        CurrencyManager.Instance.Add(CurrencyType.Point, point);

        if (trainCard > 0)
            CurrencyManager.Instance.Add(CurrencyType.TrainCard, trainCard);

        if (goldenGlovePoint > 0)
            CurrencyManager.Instance.Add(CurrencyType.GoldenGlovePoint, goldenGlovePoint);

        PlayRecordManager.Add(PlayRecordType.CardDismantled);

        return new DismantleResult(point, trainCard, goldenGlovePoint);
    }

    //등급 기본값 x 종류 배수 + 강화·훈련 투자분
    private int CalculatePoint(CardMasterData masterData, CardInstance card)
    {
        int basePoint = masterData.CardGrade switch
        {
            CardGrade.Star3 => _settings.BasePointStar3,
            CardGrade.Star4 => _settings.BasePointStar4,
            CardGrade.Star5 => _settings.BasePointStar5,
            _ => UnknownGradeBasePoint(masterData)
        };

        float typeMultiplier = masterData.CardType switch
        {
            CardType.Signature => _settings.SignatureMultiplier,
            CardType.GoldenGlove => _settings.GoldenGloveMultiplier,
            _ => 1f
        };

        int growthPoint = card.EnhanceLevel * _settings.PointPerEnhanceLevel + (card.TrainLevel - 1) * _settings.PointPerTrainLevel;

        return Mathf.RoundToInt(basePoint * typeMultiplier) + growthPoint;
    }

    //등급을 모르는 카드는 데이터 이상이다. 유저가 손해 보지 않도록 3성 기준으로 준다
    private int UnknownGradeBasePoint(CardMasterData masterData)
    {
        Debug.LogError($"[DismantleManager] : 등급을 알 수 없는 카드입니다 (cardId {masterData.CardId} / {masterData.CardGrade})");

        return _settings.BasePointStar3;
    }

    //골든글러브 카드만 골글 포인트를 준다
    private int GetGoldenGlovePoint(CardMasterData masterData)
    {
        return masterData.CardType == CardType.GoldenGlove ? _settings.GoldenGlovePointReward : 0;
    }
}
