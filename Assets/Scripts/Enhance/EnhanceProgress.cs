/// <summary>
/// 카드 1장의 강화 진행 상태 — 지금 단계와 다음 단계로 가려고 모은 포인트
/// </summary>
public readonly struct EnhanceProgress
{
    public int Level { get; }
    public int Point { get; }

    public EnhanceProgress(int level, int point)
    {
        Level = level;
        Point = point;
    }
}
