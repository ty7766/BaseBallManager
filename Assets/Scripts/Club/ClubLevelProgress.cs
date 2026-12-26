/// <summary>
/// 구단 레벨과 그 레벨 안에서 쌓은 경험치
/// </summary>
public readonly struct ClubLevelProgress
{
    public int Level { get; }

    /// <summary>
    /// 이 레벨에 올라온 뒤 쌓은 경험치
    /// </summary>
    public int Exp { get; }

    /// <summary>
    /// 다음 레벨까지 필요한 경험치. 최고 레벨이면 0
    /// </summary>
    public int RequiredExp { get; }

    public bool IsMaxLevel => RequiredExp == 0;

    /// <summary>
    /// 다음 레벨까지 채운 비율 (0 ~ 1). 최고 레벨이면 1
    /// </summary>
    public float Ratio => IsMaxLevel ? 1f : (float)Exp / RequiredExp;

    public ClubLevelProgress(int level, int exp, int requiredExp)
    {
        Level = level;
        Exp = exp;
        RequiredExp = requiredExp;
    }
}
