/// <summary>
/// 경기를 치러 얻은 구단 경험치와 그 앞뒤의 레벨
/// </summary>
public readonly struct ClubExpGain
{
    public int Exp { get; }
    public ClubLevelProgress Before { get; }
    public ClubLevelProgress After { get; }
    public bool IsLevelUp => After.Level > Before.Level;

    public ClubExpGain(int exp, ClubLevelProgress before, ClubLevelProgress after)
    {
        Exp = exp;
        Before = before;
        After = after;
    }
}
