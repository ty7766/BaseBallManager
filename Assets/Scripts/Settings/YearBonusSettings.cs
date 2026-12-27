/// <summary>
/// 연도 보너스. 고른 연도의 카드 수에 따라 능력치가 오른다. 타자 · 투수가 연도를 따로 고른다
/// </summary>
[SettingsPanel("연도 보너스", "라인업 화면에서 고른 연도의 카드를 정한 수만큼 넣으면 4개 능력치가 오른다. 타자와 투수가 연도를 따로 고르고 따로 받는다. 카드 보너스(팀 · 시그니쳐 · 골든글러브)와 더해진다", "#6FC3FF")]
public class YearBonusSettings : LineUpBonusSettings
{
    //컴포넌트를 처음 붙일 때 · 인스펙터의 Reset 을 눌렀을 때의 기본값
    private void Reset()
    {
        SetDefaultSteps(1, 2, 3, 4, 5);
    }
}
