using System;
using UnityEngine;

/// <summary>
/// 라인업 보너스 한 단계 (조건에 맞는 카드 수 → 능력치). 팀 · 시그니쳐 · 골든글러브 · 연도 보너스가 같이 쓴다
/// </summary>
[Serializable]
public struct LineUpBonusStep
{
    public int CardCount => _cardCount;
    public int StatBonus => _statBonus;

    /// <summary>
    /// 쓰는 단계인지. 카드 수가 0 이면 쓰지 않는다
    /// </summary>
    public bool IsUsed => _cardCount > 0;

    [SerializeField, Min(0), Setting("카드 수 (장)"), Tooltip("조건에 맞는 카드가 이 수 이상이면 받는다. 0 이면 쓰지 않는 단계다")]
    private int _cardCount;

    [SerializeField, Min(0), Setting("능력치 (점)"), Tooltip("4개 능력치에 모두 더한다")]
    private int _statBonus;

    public LineUpBonusStep(int cardCount, int statBonus)
    {
        _cardCount = cardCount;
        _statBonus = statBonus;
    }
}
