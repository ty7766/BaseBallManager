using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 비어 있는 라인업 칸을 채운다. 가진 카드를 먼저 넣고, 없으면 다른 구단의 일반 카드를 무작위로 지급해 넣는다.
/// 새 게임의 시작 선수단과, 빈칸이 있는 예전 저장을 불러올 때 쓴다
/// </summary>
public static class LineUpGapFiller
{
    /// <summary>
    /// 빈칸을 모두 채운다. playerTeamName 구단은 지급에서 뺀다. 채운 칸 수를 돌려준다
    /// </summary>
    public static int Fill(string playerTeamName, CardGrade grantGrade)
    {
        if (InventoryManager.Instance == null || CardDataManager.Instance == null || LineUpManager.Instance == null)
        {
            Debug.LogError("[LineUpGapFiller]: 필요한 매니저가 씬에 없습니다 (Inventory / CardData / LineUp)");
            return 0;
        }

        if (!LineUpManager.Instance.HasEmptySlot())
            return 0;

        int filledCount = FillFromOwned();

        if (LineUpManager.Instance.HasEmptySlot())
            filledCount += FillFromGrants(CollectGrantPool(playerTeamName, grantGrade));

        return filledCount;
    }

    //가진 카드 중 그 자리에 설 수 있는 가장 좋은 카드로 채운다
    private static int FillFromOwned()
    {
        int filledCount = 0;

        foreach (LineUpSlot slot in LineUpManager.Slots)
        {
            if (LineUpManager.Instance.GetInstanceId(slot) != LineUpManager.EmptySlot)
                continue;

            int instanceId = FindBestOwned(slot);

            if (instanceId != InventoryManager.InvalidInstanceId && LineUpManager.Instance.Place(slot, instanceId))
                filledCount++;
        }

        return filledCount;
    }

    //남은 칸마다 후보 중 1장을 무작위로 지급해 채운다. 같은 선수는 두 번 고르지 않는다
    private static int FillFromGrants(List<CardMasterData> grantPool)
    {
        List<CardMasterData> candidates = new List<CardMasterData>(grantPool.Count);
        int filledCount = 0;

        foreach (LineUpSlot slot in LineUpManager.Slots)
        {
            if (LineUpManager.Instance.GetInstanceId(slot) != LineUpManager.EmptySlot)
                continue;

            candidates.Clear();

            foreach (CardMasterData card in grantPool)
            {
                if (slot.Accepts(card) && !LineUpManager.Instance.IsPlayerAssigned(card))
                    candidates.Add(card);
            }

            if (candidates.Count == 0)
            {
                Debug.LogError($"[LineUpGapFiller]: {slot.Label} 자리에 지급할 카드가 마스터 데이터에 없습니다");
                continue;
            }

            int instanceId = InventoryManager.Instance.AddCard(candidates[Random.Range(0, candidates.Count)].CardId);

            if (instanceId != InventoryManager.InvalidInstanceId && LineUpManager.Instance.Place(slot, instanceId))
                filledCount++;
        }

        return filledCount;
    }

    //아직 라인업에 없는 카드 중 그 자리에 놓을 수 있는 OVR 최고 카드
    private static int FindBestOwned(LineUpSlot slot)
    {
        int bestInstanceId = InventoryManager.InvalidInstanceId;
        int bestOvr = int.MinValue;

        foreach (CardInstance card in InventoryManager.Instance.GetAllCards())
        {
            CardMasterData masterData = CardDataManager.Instance.GetCardMasterData(card.CardId);

            if (masterData == null || masterData.OVR <= bestOvr || !LineUpManager.Instance.CanPlace(slot, card.InstanceId))
                continue;

            bestInstanceId = card.InstanceId;
            bestOvr = masterData.OVR;
        }

        return bestInstanceId;
    }

    //지급 후보 — 플레이어 구단을 뺀 그 등급의 일반 카드
    private static List<CardMasterData> CollectGrantPool(string playerTeamName, CardGrade grade)
    {
        List<CardMasterData> pool = new List<CardMasterData>(512);

        foreach (HitterMasterData hitter in CardDataManager.Instance.GetAllHitters())
        {
            if (IsGrantable(hitter, playerTeamName, grade))
                pool.Add(hitter);
        }

        foreach (PitcherMasterData pitcher in CardDataManager.Instance.GetAllPitchers())
        {
            if (IsGrantable(pitcher, playerTeamName, grade))
                pool.Add(pitcher);
        }

        return pool;
    }

    //다른 구단의 그 등급 일반 카드인지
    private static bool IsGrantable(CardMasterData card, string playerTeamName, CardGrade grade)
    {
        return card.CardType == CardType.Normal && card.CardGrade == grade && card.TeamName != playerTeamName;
    }
}
