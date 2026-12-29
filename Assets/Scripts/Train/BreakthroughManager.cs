using UnityEngine;

/// <summary>
/// 훈련돌파 - 훈련 만렙 카드의 훈련 레벨 상한을 여는 1회성 처리
/// </summary>
public class BreakthroughManager : SingletonBehaviour<BreakthroughManager>
{
    /// <summary>
    /// 해당 카드를 돌파할 수 있는지 검사한다 (미돌파 + 훈련 만렙)
    /// </summary>
    public bool CanBreakthrough(int instanceId)
    {
        CardInstance card = InventoryManager.Instance.GetCard(instanceId);

        return TryGetRule(card, out TrainRule rule) && CanBreakthrough(card, rule);
    }

    /// <summary>
    /// 돌파에 필요한 돌파 카드 수. 조회 실패 시 0
    /// </summary>
    public int GetBreakthroughCost(int instanceId)
    {
        return TryGetRule(InventoryManager.Instance.GetCard(instanceId), out TrainRule rule) ? rule.BreakthroughCost : 0;
    }

    /// <summary>
    /// 돌파하면 열리는 훈련 상한. 조회 실패 시 0
    /// </summary>
    public int GetOpenedLevel(int instanceId)
    {
        return TryGetRule(InventoryManager.Instance.GetCard(instanceId), out TrainRule rule) ? rule.MaxLevelAfterBreakthrough : 0;
    }

    /// <summary>
    /// 훈련돌파 카드를 소모해 훈련 레벨 상한을 연다
    /// </summary>
    public bool Breakthrough(int instanceId)
    {
        CardInstance card = InventoryManager.Instance.GetCard(instanceId);

        if (!TryGetRule(card, out TrainRule rule))
            return false;

        if (!CanBreakthrough(card, rule))
        {
            Debug.LogWarning($"[BreakthroughManager] : 돌파할 수 없는 카드입니다 (instanceId {instanceId})");
            return false;
        }

        if (CurrencyManager.Instance == null)
        {
            Debug.LogError("[BreakthroughManager] : CurrencyManager가 씬에 없습니다");
            return false;
        }

        if (!CurrencyManager.Instance.Spend(CurrencyType.BreakthroughCard, rule.BreakthroughCost))
            return false;

        card.ApplyBreakthrough();
        PlayRecordManager.Add(PlayRecordType.CardBrokenThrough);

        return true;
    }

    //아직 돌파하지 않았고 돌파 전 상한에 닿은 카드
    private static bool CanBreakthrough(CardInstance card, TrainRule rule)
    {
        return !card.BreakthroughUsed && card.TrainLevel >= rule.MaxLevel;
    }

    //카드에 맞는 훈련 규칙. 카드나 규칙이 없으면 false
    private static bool TryGetRule(CardInstance card, out TrainRule rule)
    {
        if (TrainManager.Instance != null)
            return TrainManager.Instance.TryGetRule(card, out rule);

        Debug.LogError("[BreakthroughManager] : TrainManager가 씬에 없습니다");
        rule = default;
        return false;
    }
}
