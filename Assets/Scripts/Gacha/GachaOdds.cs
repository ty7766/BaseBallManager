/// <summary>
/// 뽑기 1회에 나올 수 있는 결과 하나와 그 확률 (0 ~ 1)
/// </summary>
public readonly struct GachaOdds
{
    public CardType CardType { get; }
    public CardGrade CardGrade { get; }
    public float Chance { get; }

    public GachaOdds(CardType cardType, CardGrade cardGrade, float chance)
    {
        CardType = cardType;
        CardGrade = cardGrade;
        Chance = chance;
    }
}
