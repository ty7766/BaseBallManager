/// <summary>
/// 라인업 한 칸의 자리. 야수는 수비 포지션, 벤치는 번호, 투수는 보직과 번호로 가리킨다
/// </summary>
public readonly struct LineUpSlot
{
    public LineUpSlotKind Kind { get; }
    public HitterPosition HitterPosition { get; }
    public PitcherPosition PitcherPosition { get; }
    public int Index { get; }

    /// <summary>
    /// 타자 칸인지 투수 칸인지
    /// </summary>
    public LineUpRole Role => Kind == LineUpSlotKind.Pitcher ? LineUpRole.Pitcher : LineUpRole.Hitter;

    /// <summary>
    /// 화면에 적는 자리 이름 ("1B" · "벤치 2" · "SP 3" · "CP")
    /// </summary>
    public string Label => Kind switch
    {
        LineUpSlotKind.Fielder => GetFielderLabel(HitterPosition),
        LineUpSlotKind.Bench => $"벤치 {Index + 1}",
        _ => PitcherPosition == PitcherPosition.CP ? "CP" : $"{PitcherPosition} {Index + 1}"
    };

    private LineUpSlot(LineUpSlotKind kind, HitterPosition hitterPosition, PitcherPosition pitcherPosition, int index)
    {
        Kind = kind;
        HitterPosition = hitterPosition;
        PitcherPosition = pitcherPosition;
        Index = index;
    }

    /// <summary>
    /// 야수 자리 (지명타자 포함)
    /// </summary>
    public static LineUpSlot ForFielder(HitterPosition position)
    {
        return new LineUpSlot(LineUpSlotKind.Fielder, position, default, 0);
    }

    /// <summary>
    /// 벤치 자리
    /// </summary>
    public static LineUpSlot ForBench(int index)
    {
        return new LineUpSlot(LineUpSlotKind.Bench, default, default, index);
    }

    /// <summary>
    /// 투수 자리
    /// </summary>
    public static LineUpSlot ForPitcher(PitcherPosition position, int index)
    {
        return new LineUpSlot(LineUpSlotKind.Pitcher, default, position, index);
    }

    /// <summary>
    /// 이 자리에 설 수 있는 카드인지. 지명타자와 벤치는 아무 야수나 되고 나머지는 포지션이 같아야 한다
    /// </summary>
    public bool Accepts(CardMasterData card)
    {
        return Kind switch
        {
            LineUpSlotKind.Fielder => card is HitterMasterData && (HitterPosition == HitterPosition.DH
                || (HitterPositionParser.TryParse(card.Position, out HitterPosition hitter) && hitter == HitterPosition)),
            LineUpSlotKind.Bench => card is HitterMasterData,
            _ => card is PitcherMasterData
                && PitcherPositionParser.TryParse(card.Position, out PitcherPosition pitcher) && pitcher == PitcherPosition
        };
    }

    //1 · 2 · 3루수는 enum 이름이 숫자로 시작할 수 없어 따로 적는다
    private static string GetFielderLabel(HitterPosition position)
    {
        return position switch
        {
            HitterPosition.FB => "1B",
            HitterPosition.SB => "2B",
            HitterPosition.TB => "3B",
            _ => position.ToString()
        };
    }
}
