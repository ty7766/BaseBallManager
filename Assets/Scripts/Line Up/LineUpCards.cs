using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 라인업에 놓인 카드를 모아 본다. 카드 · 연도 보너스에 들어가는 카드와 팀 평균 OVR 을 구할 때 쓴다
/// </summary>
public static class LineUpCards
{
    /// <summary>
    /// 타자(벤치 포함) 또는 투수 칸에 놓인 카드 중 조건에 맞는 것으로 results 를 새로 채운다
    /// </summary>
    public static void Collect(LineUpRole role, Predicate<CardMasterData> isCounted, List<CardInstance> results)
    {
        results.Clear();

        if (!HasManagers())
            return;

        foreach (LineUpSlot slot in LineUpManager.Slots)
        {
            if (slot.Role == role && TryGetCard(slot, out CardInstance card, out CardMasterData masterData) && isCounted(masterData))
                results.Add(card);
        }
    }

    /// <summary>
    /// 벤치까지 라인업 전체의 평균 OVR. 카드에 적힌 값의 평균이라 카드 · 연도 보너스는 빠져 있다. 놓인 카드가 없으면 0
    /// </summary>
    public static float GetAverageOvr()
    {
        if (!HasManagers())
            return 0f;

        int total = 0;
        int count = 0;

        foreach (LineUpSlot slot in LineUpManager.Slots)
        {
            if (!TryGetCard(slot, out CardInstance card, out CardMasterData masterData))
                continue;

            total += CardStatsCalculator.CalculateFinalOVR(masterData.OVR, card.EnhanceLevel, card.TrainDelta);
            count++;
        }

        return count == 0 ? 0f : (float)total / count;
    }

    //라인업 · 인벤토리 · 카드 데이터가 모두 있어야 읽을 수 있다
    private static bool HasManagers()
    {
        if (LineUpManager.Instance != null && InventoryManager.Instance != null && CardDataManager.Instance != null)
            return true;

        Debug.LogError("[LineUpCards]: 필요한 매니저가 씬에 없습니다 (LineUp / Inventory / CardData)");
        return false;
    }

    //칸에 놓인 카드와 마스터 데이터. 빈칸이면 false
    private static bool TryGetCard(LineUpSlot slot, out CardInstance card, out CardMasterData masterData)
    {
        int instanceId = LineUpManager.Instance.GetInstanceId(slot);

        card = instanceId == LineUpManager.EmptySlot ? null : InventoryManager.Instance.GetCard(instanceId);
        masterData = card == null ? null : CardDataManager.Instance.GetCardMasterData(card.CardId);

        return masterData != null;
    }
}
