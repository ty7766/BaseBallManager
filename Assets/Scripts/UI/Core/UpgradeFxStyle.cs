using UnityEngine;

/// <summary>
/// 강화 · 훈련 연출의 빛 색. 안쪽(카드에 가까운 쪽) 색과 끝으로 갈수록 물드는 색 한 쌍이다
/// </summary>
public readonly struct UpgradeFxStyle
{
    //메달 금속색을 따른다 (EnhanceBadgeStyle 과 같은 단계 구분)
    private static readonly UpgradeFxStyle Bronze = new UpgradeFxStyle(new Color(1f, 0.6f, 0.3f), new Color(1f, 0.28f, 0.1f));
    private static readonly UpgradeFxStyle Silver = new UpgradeFxStyle(new Color(0.75f, 0.88f, 1f), new Color(0.3f, 0.55f, 1f));
    private static readonly UpgradeFxStyle Gold = new UpgradeFxStyle(new Color(1f, 0.77f, 0.3f), new Color(1f, 0.4f, 0.08f));
    private static readonly UpgradeFxStyle Holo = new UpgradeFxStyle(new Color(0.4f, 0.92f, 1f), new Color(1f, 0.3f, 0.86f));

    /// <summary>
    /// 훈련은 포인트 결정과 같은 하늘색, 돌파는 돌파 버튼과 같은 금색
    /// </summary>
    public static UpgradeFxStyle Train { get; } = new UpgradeFxStyle(new Color(0.5f, 0.9f, 1f), new Color(0.18f, 0.45f, 1f));
    public static UpgradeFxStyle Breakthrough => Gold;

    /// <summary>
    /// 안쪽 색 · 끝 색
    /// </summary>
    public Color Core { get; }
    public Color Tip { get; }

    private UpgradeFxStyle(Color core, Color tip)
    {
        Core = core;
        Tip = tip;
    }

    /// <summary>
    /// 오른 강화 단계의 메달 색 (동 · 은 · 금 · 홀로)
    /// </summary>
    public static UpgradeFxStyle ForEnhance(int enhanceLevel)
    {
        if (enhanceLevel >= EnhanceBadgeStyle.HoloLevel)
            return Holo;

        if (enhanceLevel >= EnhanceBadgeStyle.GoldLevel)
            return Gold;

        return enhanceLevel >= EnhanceBadgeStyle.SilverLevel ? Silver : Bronze;
    }
}
