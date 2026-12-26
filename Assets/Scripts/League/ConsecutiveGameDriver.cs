using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 리그 경기를 여러 개 이어서 시뮬한다. 화면이 멈추지 않게 프레임마다 정해진 시간만큼만 돌리고 진행률을 알린다
/// </summary>
public class ConsecutiveGameDriver : MonoBehaviour
{
    //한 프레임에 시뮬에 쓰는 시간. 60프레임(16.6ms)에서 화면을 그릴 몫을 남긴다
    private const float FrameBudgetSeconds = 0.009f;
    //경기가 적어도 진행 고리가 한 바퀴 도는 것이 보이도록 두는 최소 시간
    private const float MinPlaySeconds = 1.4f;

    /// <summary>
    /// 끝낸 경기 수와 진행률(0~1). 진행률은 경기가 적어도 매 프레임 부드럽게 오른다
    /// </summary>
    public event Action<int, float> Progressed;

    /// <summary>
    /// 정한 경기를 모두 치렀다. 한 경기도 치르지 못했으면 null
    /// </summary>
    public event Action<ConsecutiveGameResult> Finished;

    public bool IsPlaying => _loop != null;

    //시작할 때 가진 재화. 끝난 뒤와 비교해 받은 보상을 구한다
    private readonly Dictionary<CurrencyType, int> _startAmounts = new Dictionary<CurrencyType, int>();
    private Coroutine _loop;

    /// <summary>
    /// 연속 경기 시작. 남은 경기보다 많거나 이미 진행 중이면 거절한다
    /// </summary>
    public bool Play(int gameCount)
    {
        if (IsPlaying)
        {
            Debug.LogWarning("[ConsecutiveGameDriver]: 이미 연속 경기를 진행 중입니다");
            return false;
        }

        if (LeagueManager.Instance == null || CurrencyManager.Instance == null || ClubLevelManager.Instance == null)
        {
            Debug.LogError("[ConsecutiveGameDriver]: 필요한 매니저가 씬에 없습니다 (League / Currency / ClubLevel)");
            return false;
        }

        if (gameCount < 1 || gameCount > LeagueManager.Instance.RemainingGameCount)
        {
            Debug.LogWarning($"[ConsecutiveGameDriver]: 진행할 수 없는 경기 수입니다 ({gameCount} / 남은 경기 {LeagueManager.Instance.RemainingGameCount})");
            return false;
        }

        _loop = StartCoroutine(PlayLoop(gameCount));

        return true;
    }

    //경기 수에 맞춘 속도(최소 시간)와 프레임당 시간 한도 중 느린 쪽에 맞춰 경기를 치른다
    private IEnumerator PlayLoop(int gameCount)
    {
        LeagueManager league = LeagueManager.Instance;
        ConsecutiveGameResult result = new ConsecutiveGameResult(league.CurrentSeason.PlayerTeamName, league.GetPlayerRank());
        int startClubExp = ClubLevelManager.Instance.TotalExp;

        CaptureCurrencies();

        int played = 0;
        float elapsedSeconds = 0f;

        while (played < gameCount)
        {
            yield return null;

            elapsedSeconds += Time.unscaledDeltaTime;

            float pace = Mathf.Clamp01(elapsedSeconds / MinPlaySeconds);
            int target = Mathf.FloorToInt(gameCount * pace);
            float frameEnd = Time.realtimeSinceStartup + FrameBudgetSeconds;
            bool failed = false;

            while (played < target && !failed && Time.realtimeSinceStartup < frameEnd)
            {
                failed = !TryPlayOne(league, result);

                if (!failed)
                    played++;
            }

            if (failed)
                break;

            Progressed?.Invoke(played, Mathf.Min(pace, (played + 1f) / gameCount));
        }

        CollectGains(result);
        result.SetClubExp(ClubLevelManager.Instance.GetGainSince(startClubExp));
        result.SetRankAfter(league.GetPlayerRank());
        _loop = null;

        Finished?.Invoke(played > 0 ? result : null);
    }

    //경기 1건을 치러 성적에 더한다. 시뮬에 실패하면 false
    private static bool TryPlayOne(LeagueManager league, ConsecutiveGameResult result)
    {
        LeagueDayResult dayResult = league.SimulateNextGame();

        if (dayResult == null)
        {
            Debug.LogError("[ConsecutiveGameDriver]: 경기를 진행하지 못해 연속 경기를 멈춥니다");
            return false;
        }

        result.AddGame(dayResult.Scores[LeagueGameDay.PlayerGameIndex]);

        return true;
    }

    //지금 가진 재화를 적어 둔다
    private void CaptureCurrencies()
    {
        _startAmounts.Clear();

        foreach (KeyValuePair<CurrencyType, int> pair in CurrencyManager.Instance.Amounts)
            _startAmounts[pair.Key] = pair.Value;
    }

    //시작할 때보다 늘어난 재화를 재화 종류 순서대로 결과에 담는다
    private void CollectGains(ConsecutiveGameResult result)
    {
        foreach (CurrencyType type in Enum.GetValues(typeof(CurrencyType)))
        {
            if (!CurrencyManager.Instance.Amounts.TryGetValue(type, out int after))
                continue;

            _startAmounts.TryGetValue(type, out int before);
            result.AddGain(type, after - before);
        }
    }
}
