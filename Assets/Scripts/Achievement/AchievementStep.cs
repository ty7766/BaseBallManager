/// <summary>
/// 업적 단계 1개 (목표 + 보상)
/// </summary>
public readonly struct AchievementStep
{
    public int Goal { get; }
    public CurrencyCost Reward { get; }

    public AchievementStep(int goal, CurrencyCost reward)
    {
        Goal = goal;
        Reward = reward;
    }
}
