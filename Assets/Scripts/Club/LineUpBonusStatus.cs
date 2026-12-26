/// <summary>
/// 지금 라인업이 받는 보너스 하나. 조건에 맞는 카드 수 · 받는 능력치 · 다음 단계
/// </summary>
public readonly struct LineUpBonusStatus
{
    public int CardCount { get; }
    public int StatBonus { get; }
    public LineUpBonusStep NextStep { get; }

    /// <summary>
    /// 더 올라갈 단계가 있는지
    /// </summary>
    public bool HasNextStep => NextStep.IsUsed;

    public LineUpBonusStatus(int cardCount, int statBonus, LineUpBonusStep nextStep)
    {
        CardCount = cardCount;
        StatBonus = statBonus;
        NextStep = nextStep;
    }
}
