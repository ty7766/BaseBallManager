using System;
using UnityEngine;

/// <summary>
/// MVP 를 뽑을 때 기록 하나에 매기는 점수. 합이 가장 높은 선수가 MVP 다
/// </summary>
[Serializable]
public class MvpScoreWeights
{
    [SerializeField, Setting("1루타", "점")]
    private int _single = 5;

    [SerializeField, Setting("2루타", "점")]
    private int _double = 8;

    [SerializeField, Setting("3루타", "점")]
    private int _triple = 11;

    [SerializeField, Setting("홈런", "점")]
    private int _homeRun = 14;

    [SerializeField, Setting("볼넷", "점")]
    private int _walk = 3;

    [SerializeField, Setting("타점", "점")]
    private int _runBattedIn = 3;

    [SerializeField, Setting("득점", "점")]
    private int _run = 2;

    [SerializeField, Setting("도루", "점")]
    private int _stolenBase = 2;

    [SerializeField, Setting("타자 아웃", "점"), Tooltip("안타 없이 물러난 타수 1개. 보통 음수")]
    private int _batterOut = -3;

    [SerializeField, Setting("잡은 아웃", "점"), Tooltip("투수가 잡은 아웃 1개 (1이닝 = 3개)")]
    private int _pitcherOut = 2;

    [SerializeField, Setting("탈삼진", "점"), Tooltip("잡은 아웃 점수에 더해 준다")]
    private int _pitcherStrikeOut = 1;

    [SerializeField, Setting("피안타 · 볼넷", "점"), Tooltip("투수가 내보낸 주자 1명. 보통 음수")]
    private int _baseRunnerAllowed = -1;

    [SerializeField, Setting("실점", "점"), Tooltip("투수가 내준 점수 1점. 보통 음수")]
    private int _runAllowed = -7;

    /// <summary>
    /// 타자 1명의 경기 점수
    /// </summary>
    public int Score(HitterGameStats stats)
    {
        int singles = stats.Hits - stats.Doubles - stats.Triples - stats.HomeRuns;

        return singles * _single
            + stats.Doubles * _double
            + stats.Triples * _triple
            + stats.HomeRuns * _homeRun
            + stats.Walks * _walk
            + stats.RunsBattedIn * _runBattedIn
            + stats.Runs * _run
            + stats.StolenBases * _stolenBase
            + (stats.AtBats - stats.Hits) * _batterOut;
    }

    /// <summary>
    /// 투수 1명의 경기 점수
    /// </summary>
    public int Score(PitcherGameStats stats)
    {
        return stats.OutsRecorded * _pitcherOut
            + stats.StrikeOuts * _pitcherStrikeOut
            + (stats.HitsAllowed + stats.Walks) * _baseRunnerAllowed
            + stats.RunsAllowed * _runAllowed;
    }
}
