/// <summary>
/// 화면에 적는 재화 이름. 아이콘만으로 구분하기 어려운 자리(등급별 강화 카드)에 쓴다
/// </summary>
public static class CurrencyNames
{
    /// <summary>
    /// 재화 이름. 정해 두지 않은 재화면 enum 이름을 그대로 돌려준다
    /// </summary>
    public static string Get(CurrencyType type)
    {
        return type switch
        {
            CurrencyType.Gold => "골드",
            CurrencyType.Point => "포인트",
            CurrencyType.GoldenGlovePoint => "골글 포인트",
            CurrencyType.NormalTicket => "일반 뽑기권",
            CurrencyType.SignatureTicket => "시그 뽑기권",
            CurrencyType.TrainCard => "훈련 카드",
            CurrencyType.BreakthroughCard => "돌파 카드",
            CurrencyType.EnhanceCardStar3 => "3성 강화 카드",
            CurrencyType.EnhanceCardStar4 => "4성 강화 카드",
            CurrencyType.EnhanceCardStar5 => "5성 강화 카드",
            CurrencyType.EnhanceCardSignature => "시그 강화 카드",
            CurrencyType.EnhanceCardGoldenGlove => "골글 강화 카드",
            _ => type.ToString()
        };
    }
}
