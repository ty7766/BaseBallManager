using System.Text;

/// <summary>
/// 재화 설명 창에 적는 글 — 어디에 쓰는 재화인지와 획득처.
/// 획득처의 업적은 업적 표에서 찾으므로 표를 고치면 따라 바뀐다
/// </summary>
public static class CurrencyGuide
{
    private const string LineStart = "·  ";

    /// <summary>
    /// 어디에 쓰는 재화인지 한두 줄
    /// </summary>
    public static string GetDescription(CurrencyType type)
    {
        return type switch
        {
            CurrencyType.Gold => "보관함 칸을 늘릴 때 씁니다.",
            CurrencyType.Point => "카드를 훈련하거나 골든글러브 카드를 제작할 때 씁니다.",
            CurrencyType.GoldenGlovePoint => "골든글러브 카드를 제작할 때 씁니다.",
            CurrencyType.NormalTicket => "일반 뽑기에 한 장씩 씁니다.",
            CurrencyType.SignatureTicket => "시그니쳐 뽑기에 한 장씩 씁니다.",
            CurrencyType.TrainCard => "카드를 훈련하거나 골든글러브 카드를 제작할 때 씁니다.",
            CurrencyType.BreakthroughCard => "훈련을 끝까지 마친 카드를 돌파해 훈련 상한을 올릴 때 씁니다.",
            CurrencyType.EnhanceCardStar3 => "3성 일반 카드를 강화할 때 같은 카드 대신 씁니다.",
            CurrencyType.EnhanceCardStar4 => "4성 일반 카드를 강화할 때 같은 카드 대신 씁니다.",
            CurrencyType.EnhanceCardStar5 => "5성 일반 카드를 강화할 때 같은 카드 대신 씁니다.",
            CurrencyType.EnhanceCardSignature => "시그니쳐 카드를 강화할 때 같은 카드 대신 씁니다.",
            CurrencyType.EnhanceCardGoldenGlove => "골든글러브 카드를 강화할 때 같은 카드 대신 씁니다.",
            _ => string.Empty
        };
    }

    /// <summary>
    /// 획득처. 한 곳에 한 줄씩
    /// </summary>
    public static string GetSources(CurrencyType type)
    {
        StringBuilder builder = new StringBuilder();

        foreach (string source in GetPlaySources(type))
            AppendLine(builder, source);

        AppendAchievements(builder, type);

        return builder.ToString();
    }

    //업적 말고 게임을 하며 얻는 곳
    private static string[] GetPlaySources(CurrencyType type)
    {
        return type switch
        {
            CurrencyType.Gold => new[] { "정규시즌 종료 보상", "포스트시즌 보상" },
            CurrencyType.Point => new[] { "카드 분해" },
            CurrencyType.GoldenGlovePoint => new[] { "정규시즌 종료 보상", "포스트시즌 보상", "골든글러브 카드 분해" },
            CurrencyType.SignatureTicket => new[] { "정규시즌 종료 보상", "포스트시즌 보상" },
            CurrencyType.TrainCard => new[] { "카드 분해 (확률)" },
            CurrencyType.BreakthroughCard => new[] { "정규시즌 경기 (확률)" },
            CurrencyType.EnhanceCardStar3 => new[] { "정규시즌 경기 (확률)" },
            CurrencyType.EnhanceCardStar4 => new[] { "정규시즌 경기 (확률)" },
            CurrencyType.EnhanceCardStar5 => new[] { "정규시즌 경기 (확률)" },
            CurrencyType.EnhanceCardGoldenGlove => new[] { "정규시즌 1위", "한국시리즈 진출" },
            _ => System.Array.Empty<string>()
        };
    }

    //이 재화를 주는 업적 이름을 한 줄로 잇는다
    private static void AppendAchievements(StringBuilder builder, CurrencyType type)
    {
        if (AchievementManager.Instance == null)
            return;

        bool found = false;

        foreach (AchievementSeries series in AchievementManager.Instance.Series)
        {
            if (!series.HasReward(type))
                continue;

            string title = AchievementTexts.GetGeneralTitle(series);

            if (found)
                builder.Append(", ").Append(title);
            else
                AppendLine(builder, "업적 — " + title);

            found = true;
        }
    }

    //줄을 바꿔 한 줄 더한다
    private static void AppendLine(StringBuilder builder, string text)
    {
        if (builder.Length > 0)
            builder.Append('\n');

        builder.Append(LineStart).Append(text);
    }
}
