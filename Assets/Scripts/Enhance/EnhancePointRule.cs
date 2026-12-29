using System;
using UnityEngine;

/// <summary>
/// 카드 종류 · 등급 하나의 강화 포인트 — 한 단계에 드는 양과 재료 1장이 채우는 양
/// </summary>
[Serializable]
public struct EnhancePointRule
{
    public int CardPoint => _cardPoint;
    public int EnhanceCardPoint => _enhanceCardPoint;

    [SerializeField, Min(1), Setting("1 ~ 9강 필요"), Tooltip("마지막 단계 전까지 한 단계 오르는 데 필요한 포인트")]
    private int _levelPoint;

    [SerializeField, Min(1), Setting("10강 필요"), Tooltip("최대 강화가 되는 마지막 단계에 필요한 포인트")]
    private int _finalLevelPoint;

    [SerializeField, Min(0), Setting("카드 1장"), Tooltip("이 종류 · 등급의 카드를 재료로 넣으면 채워지는 포인트")]
    private int _cardPoint;

    [SerializeField, Min(0), Setting("전용 카드 1장"), Tooltip("이 종류 · 등급의 강화 전용 카드 1장이 채우는 포인트")]
    private int _enhanceCardPoint;

    public EnhancePointRule(int levelPoint, int finalLevelPoint, int cardPoint, int enhanceCardPoint)
    {
        _levelPoint = levelPoint;
        _finalLevelPoint = finalLevelPoint;
        _cardPoint = cardPoint;
        _enhanceCardPoint = enhanceCardPoint;
    }

    /// <summary>
    /// level 에서 다음 단계로 오르는 데 필요한 포인트. 이미 최대면 0
    /// </summary>
    public int GetRequiredPoint(int level, int maxLevel)
    {
        if (level >= maxLevel)
            return 0;

        return Mathf.Max(1, level == maxLevel - 1 ? _finalLevelPoint : _levelPoint);
    }

    /// <summary>
    /// 지금 상태에 포인트를 더한 결과. 채우고 남은 포인트는 다음 단계로 넘기고, 최대 단계를 넘는 포인트는 사라진다
    /// </summary>
    public EnhanceProgress Advance(EnhanceProgress from, int addedPoint, int maxLevel)
    {
        int level = from.Level;
        int point = from.Point + addedPoint;

        while (level < maxLevel)
        {
            int required = GetRequiredPoint(level, maxLevel);

            if (point < required)
                return new EnhanceProgress(level, point);

            point -= required;
            level++;
        }

        return new EnhanceProgress(level, 0);
    }

    /// <summary>
    /// 지금 상태에서 최대 강화까지 남은 포인트
    /// </summary>
    public int GetRemainingPoint(EnhanceProgress from, int maxLevel)
    {
        int remaining = 0;

        for (int level = from.Level; level < maxLevel; level++)
            remaining += GetRequiredPoint(level, maxLevel);

        return Mathf.Max(0, remaining - from.Point);
    }
}
