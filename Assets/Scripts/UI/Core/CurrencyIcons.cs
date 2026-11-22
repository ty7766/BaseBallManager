/// <summary>
/// 재화 아이콘 그림 경로 (Resources/UI 기준). 재화 줄 · 비용 칩 · 보상 칩 · 강화 전용 카드 칸이 같이 쓴다
/// </summary>
public static class CurrencyIcons
{
    /// <summary>
    /// 재화 아이콘 경로. 아이콘이 없는 재화면 null
    /// </summary>
    public static string GetPath(CurrencyType type)
    {
        return type switch
        {
            CurrencyType.Gold => "Currency/currency_gold",
            CurrencyType.Point => "Currency/currency_point",
            CurrencyType.GoldenGlovePoint => "Currency/currency_goldenglove_point",
            CurrencyType.NormalTicket => "Currency/currency_normal_ticket",
            CurrencyType.SignatureTicket => "Currency/currency_signature_ticket",
            CurrencyType.TrainCard => "Currency/currency_train_card",
            CurrencyType.BreakthroughCard => "Currency/currency_breakthrough_card",
            CurrencyType.EnhanceCardStar3 => "Currency/currency_enhance_card_star3",
            CurrencyType.EnhanceCardStar4 => "Currency/currency_enhance_card_star4",
            CurrencyType.EnhanceCardStar5 => "Currency/currency_enhance_card_star5",
            CurrencyType.EnhanceCardSignature => "Currency/currency_enhance_card_signature",
            CurrencyType.EnhanceCardGoldenGlove => "Currency/currency_enhance_card_goldenglove",
            _ => null
        };
    }
}
