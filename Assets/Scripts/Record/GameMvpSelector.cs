using System.Collections.Generic;

/// <summary>
/// 박스스코어에서 이긴 내 팀의 MVP 를 고른다. 지거나 비긴 경기에는 MVP 가 없다
/// </summary>
public static class GameMvpSelector
{
    /// <summary>
    /// 점수가 가장 높은 내 선수. 이기지 못했으면 null. 점수가 같으면 타자, 그다음은 먼저 나온 선수다
    /// </summary>
    public static GameMvp Select(BoxScore boxScore, bool isPlayerHome, MvpScoreWeights weights)
    {
        if (boxScore == null || weights == null)
            return null;

        int playerRuns = isPlayerHome ? boxScore.HomeRuns : boxScore.AwayRuns;
        int opponentRuns = isPlayerHome ? boxScore.AwayRuns : boxScore.HomeRuns;

        if (playerRuns <= opponentRuns)
            return null;

        IReadOnlyList<HitterGameStats> hitters = isPlayerHome ? boxScore.HomeHitters : boxScore.AwayHitters;
        IReadOnlyList<PitcherGameStats> pitchers = isPlayerHome ? boxScore.HomePitchers : boxScore.AwayPitchers;

        HitterGameStats bestHitter = null;
        PitcherGameStats bestPitcher = null;
        int bestScore = int.MinValue;

        foreach (HitterGameStats hitter in hitters)
        {
            int score = weights.Score(hitter);

            if (score <= bestScore)
                continue;

            bestScore = score;
            bestHitter = hitter;
        }

        foreach (PitcherGameStats pitcher in pitchers)
        {
            int score = weights.Score(pitcher);

            if (score <= bestScore)
                continue;

            bestScore = score;
            bestPitcher = pitcher;
        }

        if (bestPitcher != null)
            return new GameMvp(bestPitcher);

        return bestHitter == null ? null : new GameMvp(bestHitter);
    }
}
