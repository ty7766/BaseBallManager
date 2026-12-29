using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 강화 로직 - 같은 선수 카드와 강화 전용 카드로 포인트를 채우고, 단계마다 필요한 포인트가 차면 +1.
/// 한 단계를 다 채우지 못한 포인트는 카드에 남는다
/// </summary>
public class EnhanceManager : SingletonBehaviour<EnhanceManager>
{
    /// <summary>
    /// 최대 강화 레벨
    /// </summary>
    public int MaxEnhanceLevel => _settings.MaxEnhanceLevel;

    [Header("게임 설정 연결")]
    [SerializeField, Tooltip("게임 설정 > 강화")]
    private EnhanceSettings _settings;

    protected override void OnSingletonAwake()
    {
        if (_settings == null)
            Debug.LogError("[EnhanceManager] : 게임 설정 > 강화이(가) 연결되어 있지 않습니다");
    }

    /// <summary>
    /// 같은 선수 카드 여러 장과 전용 카드 여러 장을 한 번에 써서 강화 포인트를 채운다.
    /// 재료를 모두 검사한 뒤에 소모하므로 중간에 실패해 재료만 사라지는 일은 없다
    /// </summary>
    public bool Enhance(int targetInstanceId, IReadOnlyList<int> materialInstanceIds, int enhanceCardCount)
    {
        CardInstance target = InventoryManager.Instance.GetCard(targetInstanceId);

        if (target == null)
            return false;

        int materialCount = materialInstanceIds == null ? 0 : materialInstanceIds.Count;

        if (enhanceCardCount < 0 || materialCount + enhanceCardCount <= 0)
        {
            Debug.LogWarning($"[EnhanceManager] : 재료가 없습니다 (instanceId {targetInstanceId})");
            return false;
        }

        if (!CanEnhance(target))
        {
            Debug.LogWarning($"[EnhanceManager] : 이미 최대 강화입니다 (instanceId {targetInstanceId} / +{target.EnhanceLevel})");
            return false;
        }

        if (!TryGetPointRule(target, out EnhancePointRule rule) || !ValidateMaterials(target, materialInstanceIds))
            return false;

        if (enhanceCardCount > 0 && !SpendEnhanceCards(target, enhanceCardCount))
            return false;

        int addedPoint = enhanceCardCount * rule.EnhanceCardPoint;

        for (int i = 0; i < materialCount; i++)
        {
            int materialPoint = GetMaterialPoint(materialInstanceIds[i]);

            if (InventoryManager.Instance.RemoveCard(materialInstanceIds[i]))
                addedPoint += materialPoint;
            else
                Debug.LogError($"[EnhanceManager] : 검사를 통과한 재료를 지우지 못했습니다 (instanceId {materialInstanceIds[i]})");
        }

        EnhanceProgress result = rule.Advance(GetProgress(target), addedPoint, _settings.MaxEnhanceLevel);
        int gainedLevels = result.Level - target.EnhanceLevel;

        target.ApplyEnhance(result);

        if (gainedLevels > 0)
        {
            PlayRecordManager.Add(PlayRecordType.CardEnhanced, gainedLevels);
            GrowthRecorder.RecordCard(target);
        }

        return true;
    }

    /// <summary>
    /// 포인트를 더하면 될 강화 상태 (미리보기). 카드가 없으면 0단계
    /// </summary>
    public EnhanceProgress Preview(int targetInstanceId, int addedPoint)
    {
        CardInstance target = InventoryManager.Instance.GetCard(targetInstanceId);

        if (target == null || !TryGetPointRule(target, out EnhancePointRule rule))
            return default;

        return rule.Advance(GetProgress(target), addedPoint, _settings.MaxEnhanceLevel);
    }

    /// <summary>
    /// 이 카드가 level 에서 다음 단계로 오르는 데 필요한 포인트. 최대 단계면 0
    /// </summary>
    public int GetRequiredPoint(int targetInstanceId, int level)
    {
        CardInstance target = InventoryManager.Instance.GetCard(targetInstanceId);

        if (target == null || !TryGetPointRule(target, out EnhancePointRule rule))
            return 0;

        return rule.GetRequiredPoint(level, _settings.MaxEnhanceLevel);
    }

    /// <summary>
    /// 이 카드가 최대 강화까지 더 채울 수 있는 포인트
    /// </summary>
    public int GetRemainingPoint(int targetInstanceId)
    {
        CardInstance target = InventoryManager.Instance.GetCard(targetInstanceId);

        if (target == null || !TryGetPointRule(target, out EnhancePointRule rule))
            return 0;

        return rule.GetRemainingPoint(GetProgress(target), _settings.MaxEnhanceLevel);
    }

    /// <summary>
    /// 이 카드를 재료로 넣으면 채워지는 포인트 (종류 · 등급으로 정해지고 강화 · 훈련 단계는 보지 않는다)
    /// </summary>
    public int GetMaterialPoint(int instanceId)
    {
        CardInstance material = InventoryManager.Instance.GetCard(instanceId);

        return material != null && TryGetPointRule(material, out EnhancePointRule rule) ? rule.CardPoint : 0;
    }

    /// <summary>
    /// 재료로 쓸 수 있는 동일 카드 목록을 반환한다 (잠금·라인업 편성 카드는 제외)
    /// </summary>
    public List<CardInstance> GetIdenticalCards(int targetInstanceId)
    {
        CardInstance cardInstance = InventoryManager.Instance.GetCard(targetInstanceId);
        if (cardInstance == null) return new List<CardInstance>();
        CardMasterData cardMasterData = CardDataManager.Instance.GetCardMasterData(cardInstance.CardId);
        if (cardMasterData == null) return new List<CardInstance>();

        Dictionary<int, CardInstance>.ValueCollection allCards = InventoryManager.Instance.GetAllCards();

        List<CardInstance> result = new List<CardInstance>();
        foreach (CardInstance card in allCards)
        {
            if (card.InstanceId == targetInstanceId)
                continue;
            if (card.IsLocked)
                continue;
            if (LineUpManager.Instance.IsCardAssigned(card.InstanceId))
                continue;

            CardMasterData data = CardDataManager.Instance.GetCardMasterData(card.CardId);
            if (data == null || !IsIdenticalCard(cardMasterData, data))
                continue;

            result.Add(card);
        }
        return result;
    }

    /// <summary>
    /// 이 카드에 쓰는 전용 카드 종류와 1장이 채우는 포인트. 조회 실패 시 <c>CurrencyType.None</c>
    /// </summary>
    public (CurrencyType enhanceCardType, int point) GetEnhanceCard(int targetInstanceId)
    {
        CardInstance target = InventoryManager.Instance.GetCard(targetInstanceId);

        if (target == null || !TryGetPointRule(target, out EnhancePointRule rule))
            return (CurrencyType.None, 0);

        return (GetEnhanceCardType(CardDataManager.Instance.GetCardMasterData(target.CardId)), rule.EnhanceCardPoint);
    }

    /// <summary>
    /// 해당 카드를 더 강화할 수 있는지 검사한다
    /// </summary>
    public bool CanEnhance(int targetInstanceId)
    {
        return CanEnhance(InventoryManager.Instance.GetCard(targetInstanceId));
    }

    //카드 종류·등급 -> 대응하는 강화 전용 카드 재화
    private static CurrencyType GetEnhanceCardType(CardMasterData masterData)
    {
        if (masterData.CardType == CardType.Signature)
            return CurrencyType.EnhanceCardSignature;

        if (masterData.CardType == CardType.GoldenGlove)
            return CurrencyType.EnhanceCardGoldenGlove;

        return masterData.CardGrade switch
        {
            CardGrade.Star3 => CurrencyType.EnhanceCardStar3,
            CardGrade.Star4 => CurrencyType.EnhanceCardStar4,
            CardGrade.Star5 => CurrencyType.EnhanceCardStar5,
            _ => CurrencyType.None
        };
    }

    //조회를 이미 끝낸 호출부용
    private bool CanEnhance(CardInstance cardInstance)
    {
        return cardInstance != null && cardInstance.EnhanceLevel < _settings.MaxEnhanceLevel;
    }

    //카드의 지금 강화 단계 · 모은 포인트
    private static EnhanceProgress GetProgress(CardInstance card)
    {
        return new EnhanceProgress(card.EnhanceLevel, card.EnhancePoint);
    }

    //카드 종류 · 등급에 맞는 강화 포인트. 마스터 데이터나 설정에 없으면 오류를 남긴다
    private bool TryGetPointRule(CardInstance card, out EnhancePointRule rule)
    {
        rule = default;

        CardMasterData masterData = CardDataManager.Instance.GetCardMasterData(card.CardId);

        if (masterData == null)
        {
            Debug.LogError($"[EnhanceManager] : 마스터 데이터를 찾지 못했습니다 (cardId {card.CardId})");
            return false;
        }

        if (_settings.TryGetPointRule(masterData.CardType, masterData.CardGrade, out rule))
            return true;

        Debug.LogError($"[EnhanceManager] : 강화 포인트가 없는 카드 등급입니다 (cardId {card.CardId} / {masterData.CardGrade})");
        return false;
    }

    //대상에 맞는 전용 카드를 count 장 소모한다. 모자라면 소모하지 않고 false
    private bool SpendEnhanceCards(CardInstance target, int count)
    {
        if (CurrencyManager.Instance == null)
        {
            Debug.LogError("[EnhanceManager] : CurrencyManager가 씬에 없습니다");
            return false;
        }

        CurrencyType enhanceCardType = GetEnhanceCard(target.InstanceId).enhanceCardType;

        if (enhanceCardType == CurrencyType.None)
            return false;

        if (!CurrencyManager.Instance.CanAfford(enhanceCardType, count))
        {
            Debug.LogWarning($"[EnhanceManager] : 전용 카드가 부족합니다 ({enhanceCardType} {count}장 필요)");
            return false;
        }

        return CurrencyManager.Instance.Spend(enhanceCardType, count);
    }

    //재료 목록 전체를 소모 전에 검사 - 대상 자신 · 중복 지정 · 없는 카드 · 조건 불일치
    private bool ValidateMaterials(CardInstance target, IReadOnlyList<int> materialInstanceIds)
    {
        if (materialInstanceIds == null || materialInstanceIds.Count == 0)
            return true;

        HashSet<int> seen = new HashSet<int>();

        for (int i = 0; i < materialInstanceIds.Count; i++)
        {
            int materialInstanceId = materialInstanceIds[i];

            if (materialInstanceId == target.InstanceId)
            {
                Debug.LogWarning($"[EnhanceManager] : 대상 카드를 재료로 지정할 수 없습니다 (instanceId {materialInstanceId})");
                return false;
            }

            if (!seen.Add(materialInstanceId))
            {
                Debug.LogWarning($"[EnhanceManager] : 같은 재료를 두 번 지정했습니다 (instanceId {materialInstanceId})");
                return false;
            }

            CardInstance material = InventoryManager.Instance.GetCard(materialInstanceId);

            if (material == null || !ValidateMaterial(target, material))
                return false;
        }

        return true;
    }

    //재료 카드가 강화 조건을 만족하는지 검사
    private bool ValidateMaterial(CardInstance target, CardInstance material)
    {
        if (material.IsLocked)
        {
            Debug.LogWarning($"[EnhanceManager] : 잠금된 카드는 재료로 쓸 수 없습니다 (instanceId {material.InstanceId})");
            return false;
        }

        if (LineUpManager.Instance.IsCardAssigned(material.InstanceId))
        {
            Debug.LogWarning($"[EnhanceManager] : 라인업에 편성된 카드는 재료로 쓸 수 없습니다 (instanceId {material.InstanceId})");
            return false;
        }

        CardMasterData targetData = CardDataManager.Instance.GetCardMasterData(target.CardId);
        CardMasterData materialData = CardDataManager.Instance.GetCardMasterData(material.CardId);

        if (targetData == null || materialData == null)
        {
            Debug.LogError($"[EnhanceManager] : 마스터 데이터를 찾지 못했습니다 (cardId {target.CardId} / {material.CardId})");
            return false;
        }

        if (!IsIdenticalCard(targetData, materialData))
        {
            Debug.LogWarning($"[EnhanceManager] : 동일 카드가 아닙니다 (instanceId {material.InstanceId})");
            return false;
        }

        return true;
    }

    //동일 카드 판정 - 종류·이름·팀이 같으면 년도가 달라도 동일 카드
    private static bool IsIdenticalCard(CardMasterData a, CardMasterData b)
    {
        return a.CardType == b.CardType && a.Name == b.Name && a.TeamName == b.TeamName;
    }
}
