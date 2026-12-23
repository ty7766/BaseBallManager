using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 팀별 시작 시그니쳐 후보 표. 팀을 고른 플레이어가 후보 중 1장을 골라 받는다
/// </summary>
[CreateAssetMenu(fileName = "StartingSignatureTable", menuName = "BaseBallManager/Starting Signature Table")]
public class StartingSignatureTable : ScriptableObject
{
    /// <summary>
    /// 팀마다 지정하는 후보 칸 수. 인스펙터 칸 수이자 선택 화면에 한 줄로 놓이는 카드 수
    /// </summary>
    public const int CandidateSlotCount = 3;

    //팀별 후보 카드. 인스펙터는 StartingSignatureTableEditor 가 10팀 × 3칸으로 그린다
    [SerializeField]
    private StartingSignatureEntry[] _entries = new StartingSignatureEntry[0];

    /// <summary>
    /// 해당 팀 후보 cardId (빈 칸 · 중복 제외, 칸 순서). 표에 없으면 빈 목록
    /// </summary>
    public IReadOnlyList<int> GetCandidateCardIds(string teamName)
    {
        List<int> candidates = new List<int>(CandidateSlotCount);

        if (string.IsNullOrEmpty(teamName) || _entries == null)
            return candidates;

        foreach (StartingSignatureEntry entry in _entries)
        {
            if (entry.TeamName != teamName)
                continue;

            AddCandidates(entry.CardIds, candidates);
            break;
        }

        return candidates;
    }

    //빈 칸 · 같은 카드를 빼고 칸 수까지만 담는다
    private static void AddCandidates(IReadOnlyList<int> cardIds, List<int> candidates)
    {
        foreach (int cardId in cardIds)
        {
            if (candidates.Count >= CandidateSlotCount)
                return;

            if (cardId != CardMasterData.NoCardId && !candidates.Contains(cardId))
                candidates.Add(cardId);
        }
    }
}
