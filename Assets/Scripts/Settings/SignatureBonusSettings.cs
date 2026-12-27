/// <summary>
/// 시그니쳐 보너스. 라인업에 넣은 시그니쳐 카드 수에 따라 능력치가 오른다. 타자 · 투수를 따로 센다
/// </summary>
[SettingsPanel("시그니쳐 보너스", "시그니쳐 카드를 정한 수만큼 라인업(벤치 포함)에 넣으면 4개 능력치가 오른다. 구단은 가리지 않는다. 팀 · 골든글러브 · 연도 보너스와 더해진다", "#FF6FA0")]
public class SignatureBonusSettings : LineUpBonusSettings
{
    //컴포넌트를 처음 붙일 때 · 인스펙터의 Reset 을 눌렀을 때의 기본값
    private void Reset()
    {
        SetSteps(LineUpRole.Hitter, new LineUpBonusStep(1, 1), new LineUpBonusStep(3, 3), new LineUpBonusStep(5, 5),
            new LineUpBonusStep(8, 8), new LineUpBonusStep(12, 12));
        SetSteps(LineUpRole.Pitcher, new LineUpBonusStep(1, 1), new LineUpBonusStep(2, 3), new LineUpBonusStep(4, 5),
            new LineUpBonusStep(6, 8), new LineUpBonusStep(9, 12));
    }
}
