using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 팀 1개의 시작 시그니쳐 후보 카드
/// </summary>
[Serializable]
public struct StartingSignatureEntry
{
    public string TeamName => _teamName;
    public IReadOnlyList<int> CardIds => _cardIds ?? Array.Empty<int>();

    [SerializeField, Tooltip("선택 가능한 10팀 중 하나")]
    private string _teamName;

    //타자 · 투수 어느 쪽이든 후보가 될 수 있어 포지션 필터를 걸지 않는다. 빈 칸은 0
    [CardId(PlayerTypeFilter.All)]
    [SerializeField, Tooltip("이 팀을 고른 플레이어가 1장을 고를 후보 카드")]
    private int[] _cardIds;
}
