using System;
using System.Collections.Generic;

/// <summary>
/// 업적 표(CSV)를 읽는다. 단계마다 한 줄이고, id 가 같은 줄이 이어져 업적 1종이 된다
/// </summary>
public class AchievementCsvLoader
{
    private const string ResourcePath = "Data/Achievements";
    private const string IdColumn = "id";

    /// <summary>
    /// 업적 전체 (표에 적힌 순서). 파일을 못 읽으면 빈 배열, 줄이 잘못됐으면 예외
    /// </summary>
    public AchievementSeries[] Load()
    {
        List<AchievementRow> rows = CsvReader.Load(ResourcePath, IdColumn, ParseRow);
        List<AchievementSeries> series = new List<AchievementSeries>();
        HashSet<string> usedIds = new HashSet<string>();
        int start = 0;

        while (start < rows.Count)
        {
            int end = start + 1;

            while (end < rows.Count && rows[end].Id == rows[start].Id)
                end++;

            if (!usedIds.Add(rows[start].Id))
                throw new ArgumentException(rows[start].Source.Describe($"id '{rows[start].Id}' 의 줄이 서로 떨어져 있습니다"));

            series.Add(BuildSeries(rows, start, end));
            start = end;
        }

        return series.ToArray();
    }

    //start ~ end 앞까지의 줄을 단계로 묶는다. 이름 · 아이콘은 첫 줄 것을 쓴다
    private static AchievementSeries BuildSeries(List<AchievementRow> rows, int start, int end)
    {
        AchievementRow first = rows[start];
        AchievementStep[] steps = new AchievementStep[end - start];

        for (int i = start; i < end; i++)
        {
            AchievementRow row = rows[i];

            if (row.Record != first.Record)
                throw new ArgumentException(row.Source.Describe($"'{row.Id}' 안에서 record 가 서로 다릅니다"));

            if (i > start && row.Step.Goal <= rows[i - 1].Step.Goal)
                throw new ArgumentException(row.Source.Describe($"'{row.Id}' 의 목표는 앞 단계보다 커야 합니다"));

            steps[i - start] = row.Step;
        }

        return new AchievementSeries(first.Id, first.NameFormat, first.IconName, first.Record, steps);
    }

    //단계 1줄 파싱
    private static AchievementRow ParseRow(CsvRow row)
    {
        PlayRecordType record = row.GetEnum<PlayRecordType>("record");
        CurrencyType rewardType = row.GetEnum<CurrencyType>("rewardType");
        int goal = ParseGoal(row, record);
        int rewardAmount = row.GetInt("rewardAmount");

        if (record == PlayRecordType.None || rewardType == CurrencyType.None)
            throw new ArgumentException(row.Describe("record 와 rewardType 에 None 을 쓸 수 없습니다"));

        if (goal <= 0 || rewardAmount <= 0)
            throw new ArgumentException(row.Describe($"목표({goal})와 보상({rewardAmount})은 1 이상이어야 합니다"));

        return new AchievementRow(row, row.GetString(IdColumn), row.GetString("name"), row.GetString("icon"), record,
            new AchievementStep(goal, new CurrencyCost(rewardType, rewardAmount)));
    }

    //리그 입장만 목표를 숫자 대신 티어 이름(Rookie1)으로 적는다
    private static int ParseGoal(CsvRow row, PlayRecordType record)
    {
        return record == PlayRecordType.LeagueEntered
            ? (int)row.GetEnum<LeagueTier>("goal")
            : row.GetInt("goal");
    }

    //표 한 줄. 업적으로 묶기 전까지만 쓴다
    private readonly struct AchievementRow
    {
        public readonly CsvRow Source;
        public readonly string Id;
        public readonly string NameFormat;
        public readonly string IconName;
        public readonly PlayRecordType Record;
        public readonly AchievementStep Step;

        public AchievementRow(CsvRow source, string id, string nameFormat, string iconName, PlayRecordType record, AchievementStep step)
        {
            Source = source;
            Id = id;
            NameFormat = nameFormat;
            IconName = iconName;
            Record = record;
            Step = step;
        }
    }
}
