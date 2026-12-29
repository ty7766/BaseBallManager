using UnityEngine;

/// <summary>
/// 강화 단계별 육각 메달 (명세 6-6). +1~3 동 · +4~6 은 · +7~9 금 · +10 홀로.
/// 숫자는 금속면에 새긴 듯 금속마다 다른 진한 색으로 쓴다
/// </summary>
public static class EnhanceBadgeStyle
{
    /// <summary>
    /// 이 단계부터 은 · 금 · 홀로 메달
    /// </summary>
    public const int SilverLevel = 4;
    public const int GoldLevel = 7;
    public const int HoloLevel = 10;

    //강화 + 기호는 숫자보다 조금 작고 조금 위로
    private const string PlusTag = "<size=80%><voffset=0.07em>+</voffset></size>";
    //미리 만들어 둘 메달 글자 수 (+0 ~ +15)
    private const int CachedLevelCount = 16;

    //카드 그리드는 스크롤마다 다시 그리므로 단계별 글자를 한 번만 만든다
    private static readonly string[] LevelTexts = new string[CachedLevelCount];
    private static readonly Color BronzeInk = UiPalette.Hex("#3A1806");
    private static readonly Color SilverInk = UiPalette.Hex("#1C2430");
    private static readonly Color GoldInk = UiPalette.Hex("#3A2404");
    private static readonly Color HoloInk = UiPalette.Hex("#1A1033");

    /// <summary>
    /// 메달 스프라이트 경로 (Resources/UI 기준)
    /// </summary>
    public static string GetSpritePath(int enhanceLevel)
    {
        if (enhanceLevel >= HoloLevel)
            return "Card/badge_enhance_holo";

        if (enhanceLevel >= GoldLevel)
            return "Card/badge_enhance_gold";

        return enhanceLevel >= SilverLevel ? "Card/badge_enhance_silver" : "Card/badge_enhance_bronze";
    }

    /// <summary>
    /// 메달 위 숫자색
    /// </summary>
    public static Color GetInkColor(int enhanceLevel)
    {
        if (enhanceLevel >= HoloLevel)
            return HoloInk;

        if (enhanceLevel >= GoldLevel)
            return GoldInk;

        return enhanceLevel >= SilverLevel ? SilverInk : BronzeInk;
    }

    /// <summary>
    /// 메달에 새기는 글자 (+3). 카드 앞면과 강화 화면이 같이 쓴다
    /// </summary>
    public static string GetLevelText(int enhanceLevel)
    {
        if (enhanceLevel < 0 || enhanceLevel >= CachedLevelCount)
            return PlusTag + enhanceLevel;

        return LevelTexts[enhanceLevel] ??= PlusTag + enhanceLevel;
    }
}
