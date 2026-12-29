using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 1레벨당 스탯 분배 · 종류와 등급별 훈련 상한 · 돌파 카드 수 · 훈련 비용
/// </summary>
[SettingsPanel("훈련 · 돌파", "훈련 비용은 현재 훈련 레벨에 비례한다. 등급이 높을수록 상한이 높고 비용도 크다. 돌파하면 상한이 늘어난다", "#4FD1C5")]
public class TrainSettings : GameSettingsBehaviour
{
    public int StatPointPerTrain => _statPointPerTrain;

    [Header("훈련 효과")]
    [SerializeField, Min(1), Setting("1레벨당 스탯 분배", "점"), Tooltip("4개 스탯에 무작위로 1점씩 나눠 준다")]
    private int _statPointPerTrain = 2;

    [Header("종류 · 등급별 훈련 상한 · 돌파 카드 · 비용 (비용은 현재 훈련 레벨 × 값)")]
    [SerializeField, Setting("일반 3성")]
    private TrainRule _star3 = new TrainRule(20, 30, 5, 500, 1);

    [SerializeField, Setting("일반 4성")]
    private TrainRule _star4 = new TrainRule(30, 40, 10, 750, 2);

    [SerializeField, Setting("일반 5성")]
    private TrainRule _star5 = new TrainRule(50, 60, 30, 1000, 2);

    [SerializeField, Setting("시그니쳐")]
    private TrainRule _signature = new TrainRule(50, 80, 50, 1500, 3);

    [SerializeField, Setting("골든글러브")]
    private TrainRule _goldenGlove = new TrainRule(50, 100, 100, 2000, 4);

    /// <summary>
    /// 카드 종류 · 등급에 맞는 훈련 규칙. 시그니쳐 · 골든글러브는 등급을 보지 않는다. 없는 조합이면 false
    /// </summary>
    public bool TryGetRule(CardType cardType, CardGrade cardGrade, out TrainRule rule)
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

    /// <summary>
    /// 돌파 후 상한이 돌파 전보다 높지 않은 종류를 알린다
    /// </summary>
    public override void CollectWarnings(List<string> warnings)
    {
        CheckLimit("일반 3성", _star3, warnings);
        CheckLimit("일반 4성", _star4, warnings);
        CheckLimit("일반 5성", _star5, warnings);
        CheckLimit("시그니쳐", _signature, warnings);
        CheckLimit("골든글러브", _goldenGlove, warnings);
    }

    //돌파해도 상한이 늘지 않으면 돌파 카드만 사라진다
    private static void CheckLimit(string label, TrainRule rule, List<string> warnings)
    {
        if (rule.MaxLevelAfterBreakthrough <= rule.MaxLevel)
            warnings.Add($"{label} : 돌파 후 최대 레벨({rule.MaxLevelAfterBreakthrough})이 돌파 전({rule.MaxLevel})보다 높아야 합니다");
    }
}
