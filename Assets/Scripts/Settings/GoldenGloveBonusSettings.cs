/// <summary>
/// 골든글러브 보너스. 라인업에 넣은 골든글러브 카드 수에 따라 능력치가 오른다. 타자 · 투수를 따로 센다
/// </summary>
[SettingsPanel("골든글러브 보너스", "골든글러브 카드를 정한 수만큼 라인업(벤치 포함)에 넣으면 4개 능력치가 오른다. 구단은 가리지 않는다. 팀 · 시그니쳐 · 연도 보너스와 더해진다", "#F2C14E")]
public class GoldenGloveBonusSettings : LineUpBonusSettings
{
    //컴포넌트를 처음 붙일 때 · 인스펙터의 Reset 을 눌렀을 때의 기본값
    private void Reset()
    {
        SetSteps(LineUpRole.Hitter, new LineUpBonusStep(1, 2), new LineUpBonusStep(2, 4), new LineUpBonusStep(4, 7),
            new LineUpBonusStep(6, 10), new LineUpBonusStep(9, 15));
        SetSteps(LineUpRole.Pitcher, new LineUpBonusStep(1, 2), new LineUpBonusStep(2, 4), new LineUpBonusStep(3, 7),
            new LineUpBonusStep(4, 10), new LineUpBonusStep(5, 15));
    }
}
