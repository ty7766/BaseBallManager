/// <summary>
/// 목록마다 고를 수 있는 정렬 기준. 맨 앞이 그 목록의 기본 정렬이다
/// </summary>
public static class CardSortKeys
{
    /// <summary>
    /// 보유 카드 (인벤토리 · 강화 · 훈련 · 조합 · 분해). 최근에 얻은 카드부터
    /// </summary>
    public static readonly CardSortKey[] Owned =
    {
        CardSortKey.Acquired, CardSortKey.Ovr, CardSortKey.Grade, CardSortKey.Enhance,
        CardSortKey.Train, CardSortKey.Year, CardSortKey.Team, CardSortKey.Name
    };

    /// <summary>
    /// 라인업에 넣을 카드 고르기. 센 카드부터
    /// </summary>
    public static readonly CardSortKey[] LineUp =
    {
        CardSortKey.Ovr, CardSortKey.Acquired, CardSortKey.Grade, CardSortKey.Enhance,
        CardSortKey.Train, CardSortKey.Year, CardSortKey.Team, CardSortKey.Name
    };

    /// <summary>
    /// 도감. 최근에 얻은 카드부터 나오고 얻지 못한 카드가 뒤를 잇는다
    /// </summary>
    public static readonly CardSortKey[] Collection =
    {
        CardSortKey.Acquired, CardSortKey.Ovr, CardSortKey.Grade, CardSortKey.Year,
        CardSortKey.Team, CardSortKey.Name
    };

    /// <summary>
    /// 골든글러브 카드 목록. 등급이 모두 같다
    /// </summary>
    public static readonly CardSortKey[] GoldenGlove =
    {
        CardSortKey.Ovr, CardSortKey.Year, CardSortKey.Team, CardSortKey.Name
    };
}
