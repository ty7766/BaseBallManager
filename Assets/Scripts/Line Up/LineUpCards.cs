using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 라인업에 놓인 카드의 마스터 데이터를 모은다. 팀 · 연도 보너스가 카드 수를 셀 때 쓴다
/// </summary>
public static class LineUpCards
{
    /// <summary>
    /// 타자(벤치 포함) 또는 투수 칸에 놓인 카드로 results 를 새로 채운다. 빈칸은 건너뛴다
    /// </summary>
    public static void Collect(LineUpRole role, List<CardMasterData> results)
    {
        results.Clear();

        if (LineUpManager.Instance == null || InventoryManager.Instance == null || CardDataManager.Instance == null)
        {
            Debug.LogError("[LineUpCards]: 필요한 매니저가 씬에 없습니다 (LineUp / Inventory / CardData)");
            return;
        }

        foreach (LineUpSlot slot in LineUpManager.Slots)
        {
            if (slot.Role != role)
                continue;

            int instanceId = LineUpManager.Instance.GetInstanceId(slot);

            if (instanceId == LineUpManager.EmptySlot)
                continue;

            CardInstance card = InventoryManager.Instance.GetCard(instanceId);
            CardMasterData masterData = card == null ? null : CardDataManager.Instance.GetCardMasterData(card.CardId);

            if (masterData != null)
                results.Add(masterData);
        }
    }
}
