/// <summary>
/// 티어 enum을 화면 표기로 바꾼다 (Basic1 → 베이직 1). 리그 7종마다 난이도가 3단계 있다
/// </summary>
public static class LeagueTierNames
{
    /// <summary>
    /// 리그 하나에 든 난이도 수
    /// </summary>
    public const int TiersPerGroup = 3;

    /// <summary>
    /// 리그 종류 수 (베이직 ~ 레전드)
    /// </summary>
    public static int GroupCount => GroupNames.Length;

    private static readonly string[] GroupNames =
    {
        "베이직", "루키", "아마추어", "프로", "마이너", "메이저", "레전드"
    };

    //리그 엠블럼 그림 이름 (UI/League/emblem_*)
    private static readonly string[] EmblemNames =
    {
        "basic", "rookie", "amateur", "pro", "minor", "major", "legend"
    };

    private const string EmblemPrefix = "League/emblem_";

    /// <summary>
    /// "베이직 1" 꼴의 표기. 범위를 벗어나면 enum 이름을 그대로 돌려준다
    /// </summary>
    public static string Get(LeagueTier tier)
    {
        int index = (int)tier;
        int group = index / TiersPerGroup;

        if (group < 0 || group >= GroupNames.Length)
            return tier.ToString();

        return $"{GroupNames[group]} {index % TiersPerGroup + 1}";
    }

    /// <summary>
    /// 리그 이름만 ("베이직"). group 은 0 = 베이직 ~ 6 = 레전드
    /// </summary>
    public static string GetGroupName(int group)
    {
        return GroupNames[group];
    }

    /// <summary>
    /// 티어가 속한 리그 번호
    /// </summary>
    public static int GetGroup(LeagueTier tier)
    {
        return (int)tier / TiersPerGroup;
    }

    /// <summary>
    /// 리그 엠블럼 그림 경로
    /// </summary>
    public static string GetEmblemPath(int group)
    {
        return EmblemPrefix + EmblemNames[group];
    }
}
