using UnityEngine;

/// <summary>
/// 강화 최대 레벨 · 종류와 등급별 강화 포인트
/// </summary>
[SettingsPanel("강화", "같은 선수 카드나 강화 전용 카드로 포인트를 채워 카드 레벨을 올린다. 확률 없이 채운 만큼 오른다", "#2FD06A")]
public class EnhanceSettings : GameSettingsBehaviour
{
    public int MaxEnhanceLevel => _maxEnhanceLevel;

    [Header("강화")]
    [SerializeField, Min(1), Setting("최대 강화 레벨", "레벨")]
    private int _maxEnhanceLevel = 10;

    [Header("강화 포인트 — 한 단계에 드는 양 · 재료 1장이 채우는 양")]
    [SerializeField, Setting("일반 3성")]
    private EnhancePointRule _star3 = new EnhancePointRule(1000, 2000, 1000, 1000);

    [SerializeField, Setting("일반 4성")]
    private EnhancePointRule _star4 = new EnhancePointRule(1500, 3000, 1500, 1500);

    [SerializeField, Setting("일반 5성")]
    private EnhancePointRule _star5 = new EnhancePointRule(2000, 4000, 2000, 2000);

    [SerializeField, Setting("시그니쳐")]
    private EnhancePointRule _signature = new EnhancePointRule(3000, 6000, 3000, 3000);

    [SerializeField, Setting("골든글러브")]
    private EnhancePointRule _goldenGlove = new EnhancePointRule(4000, 8000, 4000, 4000);

    /// <summary>
    /// 카드 종류 · 등급에 맞는 강화 포인트. 시그니쳐 · 골든글러브는 등급을 보지 않는다. 없는 조합이면 false
    /// </summary>
    public bool TryGetPointRule(CardType cardType, CardGrade cardGrade, out EnhancePointRule rule)
    {
        switch (cardType)
        {
            case CardType.Signature:
                rule = _signature;
                return true;
            case CardType.GoldenGlove:
                rule = _goldenGlove;
                return true;
        }

        switch (cardGrade)
        {
            case CardGrade.Star3:
                rule = _star3;
                return true;
            case CardGrade.Star4:
                rule = _star4;
                return true;
            case CardGrade.Star5:
                rule = _star5;
                return true;
        }

        rule = default;
        return false;
    }
}
