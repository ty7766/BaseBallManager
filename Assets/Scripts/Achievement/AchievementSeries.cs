using System.Collections.Generic;

/// <summary>
/// 업적 1종 (예: 훈련 N회 하기). 표에서 한 번 만들고 바뀌지 않는다
/// </summary>
public class AchievementSeries
{
    /// <summary>
    /// 세이브가 수령 기록을 찾는 이름표. 한 번 정하면 바꾸거나 다른 업적에 다시 쓰지 않는다
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// 화면에 적는 이름. {0} 자리에 단계 목표가 들어간다
    /// </summary>
    public string NameFormat { get; }

    public string IconName { get; }

    /// <summary>
    /// 목표와 견줄 누적 기록
    /// </summary>
    public PlayRecordType Record { get; }

    /// <summary>
    /// 단계 목록. 목표가 작은 것부터
    /// </summary>
    public IReadOnlyList<AchievementStep> Steps => _steps;

    private readonly AchievementStep[] _steps;

    public AchievementSeries(string id, string nameFormat, string iconName, PlayRecordType record, AchievementStep[] steps)
    {
        Id = id;
        NameFormat = nameFormat;
        IconName = iconName;
        Record = record;
        _steps = steps;
    }

    /// <summary>
    /// 이 재화를 주는 단계가 하나라도 있는지
    /// </summary>
    public bool HasReward(CurrencyType type)
    {
        foreach (AchievementStep step in _steps)
        {
            if (step.Reward.Type == type)
                return true;
        }

        return false;
    }
}
