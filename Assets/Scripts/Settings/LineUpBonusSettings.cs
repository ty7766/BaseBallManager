using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 라인업 보너스 단계표의 공통 틀. 타자와 투수를 따로 세고, 받는 능력치도 타자는 타자에게 투수는 투수에게만 더한다
/// </summary>
public abstract class LineUpBonusSettings : GameSettingsBehaviour
{
    private const int StepCount = 5;

    [Header("타자 (수비 9명 + 벤치 5명, 모두 14장)")]
    [SerializeField, Setting("1단계")]
    private LineUpBonusStep _hitterStep1;

    [SerializeField, Setting("2단계")]
    private LineUpBonusStep _hitterStep2;

    [SerializeField, Setting("3단계")]
    private LineUpBonusStep _hitterStep3;

    [SerializeField, Setting("4단계")]
    private LineUpBonusStep _hitterStep4;

    [SerializeField, Setting("5단계")]
    private LineUpBonusStep _hitterStep5;

    [Header("투수 (선발 5명 + 중계 5명 + 마무리 1명, 모두 11장)")]
    [SerializeField, Setting("1단계")]
    private LineUpBonusStep _pitcherStep1;

    [SerializeField, Setting("2단계")]
    private LineUpBonusStep _pitcherStep2;

    [SerializeField, Setting("3단계")]
    private LineUpBonusStep _pitcherStep3;

    [SerializeField, Setting("4단계")]
    private LineUpBonusStep _pitcherStep4;

    [SerializeField, Setting("5단계")]
    private LineUpBonusStep _pitcherStep5;

    /// <summary>
    /// 카드 수에 맞는 능력치. 채운 단계 중 카드 수가 가장 많은 단계를 받는다
    /// </summary>
    public int GetStatBonus(LineUpRole role, int cardCount)
    {
        LineUpBonusStep reached = default;

        for (int i = 0; i < StepCount; i++)
        {
            LineUpBonusStep step = GetStep(role, i);

            if (step.IsUsed && step.CardCount <= cardCount && step.CardCount > reached.CardCount)
                reached = step;
        }

        return reached.StatBonus;
    }

    /// <summary>
    /// 칸 수보다 많은 카드 수, 앞 단계보다 적은 카드 수 · 능력치를 알린다
    /// </summary>
    public override void CollectWarnings(List<string> warnings)
    {
        CollectWarnings(LineUpRole.Hitter, "타자", warnings);
        CollectWarnings(LineUpRole.Pitcher, "투수", warnings);
    }

    /// <summary>
    /// 단계별 능력치로 표를 채운다. 카드 수는 타자 3 · 6 · 9 · 12 · 14장, 투수 2 · 4 · 6 · 9 · 11장이다
    /// </summary>
    protected void SetDefaultSteps(int stat1, int stat2, int stat3, int stat4, int stat5)
    {
        SetSteps(LineUpRole.Hitter, new LineUpBonusStep(3, stat1), new LineUpBonusStep(6, stat2), new LineUpBonusStep(9, stat3),
            new LineUpBonusStep(12, stat4), new LineUpBonusStep(14, stat5));
        SetSteps(LineUpRole.Pitcher, new LineUpBonusStep(2, stat1), new LineUpBonusStep(4, stat2), new LineUpBonusStep(6, stat3),
            new LineUpBonusStep(9, stat4), new LineUpBonusStep(11, stat5));
    }

    /// <summary>
    /// 타자표 또는 투수표 하나를 채운다
    /// </summary>
    protected void SetSteps(LineUpRole role, LineUpBonusStep step1, LineUpBonusStep step2, LineUpBonusStep step3,
        LineUpBonusStep step4, LineUpBonusStep step5)
    {
        if (role == LineUpRole.Hitter)
            (_hitterStep1, _hitterStep2, _hitterStep3, _hitterStep4, _hitterStep5) = (step1, step2, step3, step4, step5);
        else
            (_pitcherStep1, _pitcherStep2, _pitcherStep3, _pitcherStep4, _pitcherStep5) = (step1, step2, step3, step4, step5);
    }

    //단계 하나 (0 부터 StepCount - 1)
    private LineUpBonusStep GetStep(LineUpRole role, int index)
    {
        bool isHitter = role == LineUpRole.Hitter;

        return index switch
        {
            0 => isHitter ? _hitterStep1 : _pitcherStep1,
            1 => isHitter ? _hitterStep2 : _pitcherStep2,
            2 => isHitter ? _hitterStep3 : _pitcherStep3,
            3 => isHitter ? _hitterStep4 : _pitcherStep4,
            _ => isHitter ? _hitterStep5 : _pitcherStep5
        };
    }

    //타자표 · 투수표 하나씩 검사한다
    private void CollectWarnings(LineUpRole role, string roleName, List<string> warnings)
    {
        int slotCount = LineUpManager.GetSlotCount(role);
        LineUpBonusStep previous = default;

        for (int i = 0; i < StepCount; i++)
        {
            LineUpBonusStep step = GetStep(role, i);

            if (!step.IsUsed)
                continue;

            if (step.CardCount > slotCount)
                warnings.Add($"{roleName} {i + 1}단계의 카드 수({step.CardCount})가 {roleName} {slotCount}칸보다 많아 받을 수 없습니다");

            if (previous.IsUsed && step.CardCount <= previous.CardCount)
                warnings.Add($"{roleName} {i + 1}단계의 카드 수({step.CardCount})가 앞 단계({previous.CardCount})보다 많지 않습니다");

            if (previous.IsUsed && step.StatBonus < previous.StatBonus)
                warnings.Add($"{roleName} {i + 1}단계의 능력치(+{step.StatBonus})가 앞 단계(+{previous.StatBonus})보다 낮습니다");

            previous = step;
        }
    }
}
