/// <summary>
/// 경기 1건의 MVP. 타자 기록과 투수 기록 중 하나만 들어 있다
/// </summary>
public class GameMvp
{
    /// <summary>
    /// 내 카드의 보유 번호
    /// </summary>
    public int InstanceId => IsHitter ? Hitter.InstanceId : Pitcher.InstanceId;
    public bool IsHitter => Hitter != null;

    /// <summary>
    /// 투수 MVP 면 null
    /// </summary>
    public HitterGameStats Hitter { get; }

    /// <summary>
    /// 타자 MVP 면 null
    /// </summary>
    public PitcherGameStats Pitcher { get; }

    public GameMvp(HitterGameStats hitter)
    {
        Hitter = hitter;
    }

    public GameMvp(PitcherGameStats pitcher)
    {
        Pitcher = pitcher;
    }
}
