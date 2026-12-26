/// <summary>
/// 팀 보너스. 라인업에 넣은 내 구단 카드 수에 따라 능력치가 오른다. 타자 · 투수를 따로 센다
/// </summary>
[SettingsPanel("팀 보너스", "내 구단 카드를 정한 수만큼 넣으면 4개 능력치가 오른다. 타자 카드는 타자 전원, 투수 카드는 투수 전원에게 (다른 구단 카드도 받는다)", "#FF9F5A")]
public class TeamBonusSettings : LineUpBonusSettings
{
    //컴포넌트를 처음 붙일 때 · 인스펙터의 Reset 을 눌렀을 때의 기본값
    private void Reset()
    {
        SetDefaultSteps(1, 2, 3, 5, 7);
    }
}
