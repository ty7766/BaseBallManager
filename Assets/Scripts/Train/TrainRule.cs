using System;
using UnityEngine;

/// <summary>
/// 카드 종류 · 등급 하나의 훈련 규칙 — 훈련 상한 · 돌파 카드 수 · 훈련 비용
/// </summary>
[Serializable]
public struct TrainRule
{
    public int MaxLevel => _maxLevel;
    public int MaxLevelAfterBreakthrough => _maxLevelAfterBreakthrough;
    public int BreakthroughCost => _breakthroughCost;

    [SerializeField, Min(1), Setting("최대 레벨"), Tooltip("돌파 전 훈련 상한. 여기에 닿으면 돌파할 수 있다")]
    private int _maxLevel;

    [SerializeField, Min(1), Setting("돌파 후 최대"), Tooltip("돌파한 뒤의 훈련 상한")]
    private int _maxLevelAfterBreakthrough;

    [SerializeField, Min(1), Setting("돌파 카드"), Tooltip("돌파할 때 드는 돌파 카드 수")]
    private int _breakthroughCost;

    [SerializeField, Min(1), Setting("포인트 ×레벨"), Tooltip("1레벨 올리는 비용 = 현재 훈련 레벨 × 이 값")]
    private int _pointPerLevel;

    [SerializeField, Min(1), Setting("훈련 카드 ×레벨"), Tooltip("1레벨 올리는 비용 = 현재 훈련 레벨 × 이 값")]
    private int _trainCardPerLevel;

    public TrainRule(int maxLevel, int maxLevelAfterBreakthrough, int breakthroughCost, int pointPerLevel, int trainCardPerLevel)
    {
        _maxLevel = maxLevel;
        _maxLevelAfterBreakthrough = maxLevelAfterBreakthrough;
        _breakthroughCost = breakthroughCost;
        _pointPerLevel = pointPerLevel;
        _trainCardPerLevel = trainCardPerLevel;
    }

    /// <summary>
    /// 돌파 여부에 따른 훈련 상한
    /// </summary>
    public int GetMaxLevel(bool breakthroughUsed)
    {
        return breakthroughUsed ? _maxLevelAfterBreakthrough : _maxLevel;
    }

    /// <summary>
    /// fromLevel 에서 levels 만큼 올리는 데 드는 전체 비용. 1레벨마다 그때의 레벨에 비례해 든다
    /// </summary>
    public (int pointCost, int trainCardCost) GetCost(int fromLevel, int levels)
    {
        int levelSum = levels * (fromLevel * 2 + levels - 1) / 2;

        return (levelSum * _pointPerLevel, levelSum * _trainCardPerLevel);
    }
}
