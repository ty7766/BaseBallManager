using System.Collections.Generic;

/// <summary>
/// 연속 경기 한 묶음의 성적 (승 · 패 · 무 + 득실 + 연승 + 순위 변화 + 받은 재화). 진행 중에만 값이 변한다
/// </summary>
public class ConsecutiveGameResult
{
    /// <summary>
    /// 순위를 매길 수 없을 때의 값 (시즌 첫 경기 전)
    /// </summary>
    public const int NoRank = 0;

    /// <summary>
    /// 이번 묶음만의 성적. 승률 계산 규칙은 순위표와 같다
    /// </summary>
    public TeamRecord Record { get; }

    public int BestWinStreak { get; private set; }

    /// <summary>
    /// 시작 전 순위. 시즌 첫 경기부터 시작했으면 NoRank
    /// </summary>
    public int RankBefore { get; }
    public int RankAfter { get; private set; }

    /// <summary>
    /// 이번 묶음에서 늘어난 재화 (경기당 보상). 없으면 빈 목록
    /// </summary>
    public IReadOnlyList<CurrencyCost> Gains => _gains;

    /// <summary>
    /// 이번 묶음에서 얻은 구단 경험치와 레벨 변화
    /// </summary>
    public ClubExpGain ClubExp { get; private set; }

    private readonly List<CurrencyCost> _gains = new List<CurrencyCost>(4);
    private int _currentWinStreak;

    public ConsecutiveGameResult(string playerTeamName, int rankBefore)
    {
        Record = new TeamRecord(playerTeamName);
        RankBefore = rankBefore;
    }

    /// <summary>
    /// 내 경기 1건을 더한다
    /// </summary>
    public void AddGame(LeagueGameScore score)
    {
        bool isPlayerHome = score.Game.HomeTeamName == Record.TeamName;
        int runsScored = isPlayerHome ? score.HomeScore : score.AwayScore;
        int runsAllowed = isPlayerHome ? score.AwayScore : score.HomeScore;

        Record.AddResult(score.Game.GetOpponent(Record.TeamName), runsScored, runsAllowed);

        _currentWinStreak = runsScored > runsAllowed ? _currentWinStreak + 1 : 0;

        if (_currentWinStreak > BestWinStreak)
            BestWinStreak = _currentWinStreak;
    }

    /// <summary>
    /// 늘어난 재화 1종을 더한다
    /// </summary>
    public void AddGain(CurrencyType type, int amount)
    {
        if (amount > 0)
            _gains.Add(new CurrencyCost(type, amount));
    }

    /// <summary>
    /// 얻은 구단 경험치를 적는다
    /// </summary>
    public void SetClubExp(ClubExpGain clubExp)
    {
        ClubExp = clubExp;
    }

    /// <summary>
    /// 끝난 뒤 순위를 적는다
    /// </summary>
    public void SetRankAfter(int rank)
    {
        RankAfter = rank;
    }
}
