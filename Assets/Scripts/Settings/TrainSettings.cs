using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 훈련 최대 레벨 · 비용 · 스탯 분배와 훈련돌파 카드 소모량
/// </summary>
[SettingsPanel("훈련 · 돌파", "훈련 비용은 현재 훈련 레벨에 비례한다. 훈련돌파로 최대 레벨이 늘어난다", "#4FD1C5")]
public class TrainSettings : GameSettingsBehaviour
{
    public int MaxTrainLevel => _maxTrainLevel;
    public int MaxTrainLevelAfterBreakthrough => _maxTrainLevelAfterBreakthrough;
    public int PointCostPerLevel => _pointCostPerLevel;
    public int TrainCardCostPerLevel => _trainCardCostPerLevel;
    public int StatPointPerTrain => _statPointPerTrain;
    public int GoldenGloveBreakthroughCost => _goldenGloveBreakthroughCost;
    public int SignatureBreakthroughCost => _signatureBreakthroughCost;
    public int NormalStar5BreakthroughCost => _normalStar5BreakthroughCost;
    public int NormalStar4BreakthroughCost => _normalStar4BreakthroughCost;
    public int NormalStar3BreakthroughCost => _normalStar3BreakthroughCost;

    [Header("훈련 레벨")]
    [SerializeField, Min(1), Setting("최대 훈련 레벨", "레벨")]
    private int _maxTrainLevel = 30;

    [SerializeField, Min(1), Setting("돌파 후 최대 훈련 레벨", "레벨")]
    private int _maxTrainLevelAfterBreakthrough = 50;

    [Header("훈련 비용 (× 현재 훈련 레벨)")]
    [SerializeField, Min(0), Setting("포인트", "P"), Tooltip("실제 비용 = 현재 훈련 레벨 × 이 값")]
    private int _pointCostPerLevel = 100;

    [SerializeField, Min(0), Setting("훈련 카드", "장"), Tooltip("실제 비용 = 현재 훈련 레벨 × 이 값")]
    private int _trainCardCostPerLevel = 1;

    [SerializeField, Min(1), Setting("1레벨당 스탯 분배", "점"), Tooltip("4개 스탯에 무작위로 1점씩 나눠 준다")]
    private int _statPointPerTrain = 2;

    [Header("훈련돌파 카드 소모")]
    [SerializeField, Min(0), Setting("골든글러브", "장")]
    private int _goldenGloveBreakthroughCost = 50;

    [SerializeField, Min(0), Setting("시그니쳐", "장")]
    private int _signatureBreakthroughCost = 20;

    [SerializeField, Min(0), Setting("노말 5성", "장")]
    private int _normalStar5BreakthroughCost = 10;

    [SerializeField, Min(0), Setting("노말 4성", "장")]
    private int _normalStar4BreakthroughCost = 5;

    [SerializeField, Min(0), Setting("노말 3성", "장")]
    private int _normalStar3BreakthroughCost = 3;

    /// <summary>
    /// 돌파 후 최대 레벨이 돌파 전보다 낮으면 알린다
    /// </summary>
    public override void CollectWarnings(List<string> warnings)
    {
        if (_maxTrainLevelAfterBreakthrough < _maxTrainLevel)
            warnings.Add($"돌파 후 최대 훈련 레벨({_maxTrainLevelAfterBreakthrough})이 돌파 전({_maxTrainLevel})보다 낮습니다");
    }
}
