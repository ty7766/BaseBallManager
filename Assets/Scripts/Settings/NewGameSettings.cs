using UnityEngine;

/// <summary>
/// 새 게임 지급량. 튜토리얼을 마치면 재화마다 이 수량을 한 번 준다
/// </summary>
[SettingsPanel("새 게임 지급", "튜토리얼을 마치면 한 번 주는 뽑기권 · 재화 · 육성 재료. 0 이면 주지 않는다", "#F2C14E")]
public class NewGameSettings : GameSettingsBehaviour
{
    [Header("뽑기권")]
    [SerializeField, Min(0), Setting("일반 뽑기권", "장"), Tooltip("라인업 20칸을 채울 만큼 줘야 리그에 들어갈 수 있다 (120장 97% 완성)")]
    private int _normalTicket = 150;

    [SerializeField, Min(0), Setting("시그니쳐 뽑기권", "장")]
    private int _signatureTicket = 200;

    [Header("재화")]
    [SerializeField, Min(0), Setting("골드", "골드"), Tooltip("카드 보유 한도 확장에 쓴다")]
    private int _gold = 999999;

    [SerializeField, Min(0), Setting("포인트", "P"), Tooltip("훈련 · 골든글러브 제작에 쓴다")]
    private int _point = 999999;

    [SerializeField, Min(0), Setting("골든글러브 포인트", "P"), Tooltip("골든글러브 제작에 쓴다")]
    private int _goldenGlovePoint = 999999;

    [Header("육성 재료")]
    [SerializeField, Min(0), Setting("훈련 카드", "장")]
    private int _trainCard = 999999;

    [SerializeField, Min(0), Setting("훈련돌파 카드", "장")]
    private int _breakthroughCard = 999999;

    [SerializeField, Min(0), Setting("강화 전용 카드 · 3성", "장")]
    private int _enhanceCardStar3 = 999999;

    [SerializeField, Min(0), Setting("강화 전용 카드 · 4성", "장")]
    private int _enhanceCardStar4 = 999999;

    [SerializeField, Min(0), Setting("강화 전용 카드 · 5성", "장")]
    private int _enhanceCardStar5 = 999999;

    [SerializeField, Min(0), Setting("강화 전용 카드 · 시그니쳐", "장")]
    private int _enhanceCardSignature = 999999;

    [SerializeField, Min(0), Setting("강화 전용 카드 · 골든글러브", "장")]
    private int _enhanceCardGoldenGlove = 999999;

    /// <summary>
    /// 그 재화의 새 게임 지급량. 0 이면 주지 않는다
    /// </summary>
    public int GetStartingAmount(CurrencyType type)
    {
        return type switch
        {
            CurrencyType.NormalTicket => _normalTicket,
            CurrencyType.SignatureTicket => _signatureTicket,
            CurrencyType.Gold => _gold,
            CurrencyType.Point => _point,
            CurrencyType.GoldenGlovePoint => _goldenGlovePoint,
            CurrencyType.TrainCard => _trainCard,
            CurrencyType.BreakthroughCard => _breakthroughCard,
            CurrencyType.EnhanceCardStar3 => _enhanceCardStar3,
            CurrencyType.EnhanceCardStar4 => _enhanceCardStar4,
            CurrencyType.EnhanceCardStar5 => _enhanceCardStar5,
            CurrencyType.EnhanceCardSignature => _enhanceCardSignature,
            CurrencyType.EnhanceCardGoldenGlove => _enhanceCardGoldenGlove,
            _ => 0
        };
    }
}
