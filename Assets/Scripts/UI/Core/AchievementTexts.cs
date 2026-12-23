/// <summary>
/// 업적 단계를 화면 글자로 바꾼다 (훈련 {0}회 하기 → 훈련 10회 하기)
/// </summary>
public static class AchievementTexts
{
    /// <summary>
    /// 단계 목표를 넣은 업적 이름
    /// </summary>
    public static string GetTitle(AchievementSeries series, int stepIndex)
    {
        return string.Format(series.NameFormat, GetValueText(series.Record, series.Steps[stepIndex].Goal));
    }

    /// <summary>
    /// 단계를 가리지 않는 업적 이름 (훈련 N회 하기 · 새 리그 입장)
    /// </summary>
    public static string GetGeneralTitle(AchievementSeries series)
    {
        return string.Format(series.NameFormat, series.Record == PlayRecordType.LeagueEntered ? "새" : "N");
    }

    /// <summary>
    /// 진행 상황 ("37 / 50"). 리그 입장은 지금까지 입장한 가장 높은 리그 이름, 이미 입장했으면 "입장 완료"
    /// </summary>
    public static string GetProgress(AchievementSeries series, int stepIndex, int value)
    {
        int goal = series.Steps[stepIndex].Goal;
        bool reached = value >= goal;

        if (series.Record == PlayRecordType.LeagueEntered)
            return reached ? "입장 완료" : $"현재 {GetValueText(series.Record, value)}";

        return $"{(reached ? goal : value):N0} / {goal:N0}";
    }

    //리그 입장 기록만 값이 횟수가 아니라 티어 번호다
    private static string GetValueText(PlayRecordType record, int value)
    {
        return record == PlayRecordType.LeagueEntered ? LeagueTierNames.Get((LeagueTier)value) : value.ToString("N0");
    }
}
