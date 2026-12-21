using UnityEngine;

/// <summary>
/// 카드 분해 보상 — 등급별 포인트 · 종류 배수 · 육성분 회수 · 훈련 카드 · 골글 포인트
/// </summary>
[SettingsPanel("분해", "포인트 = (등급 기본 + 강화 · 훈련 회수분) × 종류 배수. 포인트의 유일한 획득 경로다", "#FF8A5B")]
public class DismantleSettings : GameSettingsBehaviour
{
    public int BasePointStar3 => _basePointStar3;
    public int BasePointStar4 => _basePointStar4;
    public int BasePointStar5 => _basePointStar5;
    public float SignatureMultiplier => _signatureMultiplier;
    public float GoldenGloveMultiplier => _goldenGloveMultiplier;
    public int PointPerEnhanceLevel => _pointPerEnhanceLevel;
    public int PointPerTrainLevel => _pointPerTrainLevel;
    public float TrainCardDropChance => _trainCardDropChance;
    public int TrainCardDropAmount => _trainCardDropAmount;
    public int GoldenGlovePointReward => _goldenGlovePointReward;

    [Header("등급별 기본 포인트")]
    [SerializeField, Min(0), Setting("3성", "P")]
    private int _basePointStar3 = 100;

    [SerializeField, Min(0), Setting("4성", "P")]
    private int _basePointStar4 = 300;

    [SerializeField, Min(0), Setting("5성", "P")]
    private int _basePointStar5 = 800;

    [Header("카드 종류 배수")]
    [SerializeField, Min(0f), Setting("시그니쳐", "배")]
    private float _signatureMultiplier = 3f;

    [SerializeField, Min(0f), Setting("골든글러브", "배")]
    private float _goldenGloveMultiplier = 5f;

    [Header("육성분 회수")]
    [SerializeField, Min(0), Setting("강화 1레벨당", "P")]
    private int _pointPerEnhanceLevel = 100;

    [SerializeField, Min(0), Setting("훈련 1레벨당", "P")]
    private int _pointPerTrainLevel = 20;

    [Header("훈련 카드 · 골글 포인트")]
    [SerializeField, Percent, Setting("훈련 카드가 나올 확률")]
    private float _trainCardDropChance = 0.3f;

    [SerializeField, Min(0), Setting("나올 때 훈련 카드", "장")]
    private int _trainCardDropAmount = 1;

    [SerializeField, Min(0), Setting("골글 카드 분해 시 골글 포인트", "P")]
    private int _goldenGlovePointReward = 50;
}
