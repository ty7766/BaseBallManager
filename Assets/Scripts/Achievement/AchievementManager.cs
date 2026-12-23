using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 업적 달성 판정과 보상 수령. 달성 여부는 저장하지 않고 누적 기록과 표를 견주어 그때그때 구한다
/// </summary>
public class AchievementManager : SingletonBehaviour<AchievementManager>
{
    /// <summary>
    /// 업적 전체 (표에 적힌 순서). 아래 index 는 모두 이 목록의 자리 번호다
    /// </summary>
    public IReadOnlyList<AchievementSeries> Series => _series;

    private AchievementSeries[] _series = Array.Empty<AchievementSeries>();
    //업적마다 받은 단계 수. _series 와 같은 순서
    private int[] _claimedSteps = Array.Empty<int>();
    //지금 표에 없는 업적의 수령 기록. 그대로 다시 저장해, 뺐던 업적이 돌아와도 보상을 두 번 주지 않는다
    private readonly Dictionary<string, int> _unlistedClaims = new Dictionary<string, int>();

    protected override void OnSingletonAwake()
    {
        _series = new AchievementCsvLoader().Load();
        _claimedSteps = new int[_series.Length];
    }

    /// <summary>
    /// 지금까지 받은 단계 수. 다음에 받을 단계의 자리 번호이기도 하다
    /// </summary>
    public int GetClaimedStepCount(int index)
    {
        return IsValidIndex(index) ? _claimedSteps[index] : 0;
    }

    /// <summary>
    /// 다음 단계를 달성해 보상을 받을 수 있는지. 목표가 오름차순이라 다음 단계 하나만 보면 된다
    /// </summary>
    public bool CanClaim(int index)
    {
        if (!IsValidIndex(index))
            return false;

        AchievementSeries series = _series[index];
        int nextStep = _claimedSteps[index];

        return nextStep < series.Steps.Count && PlayRecordManager.Get(series.Record) >= series.Steps[nextStep].Goal;
    }

    /// <summary>
    /// 받을 보상이 하나라도 있는지 (로비 알림 점 · 모두 받기 버튼)
    /// </summary>
    public bool HasClaimable()
    {
        for (int i = 0; i < _series.Length; i++)
        {
            if (CanClaim(i))
                return true;
        }

        return false;
    }

    /// <summary>
    /// 다음 단계 보상 1개를 받는다. 받을 수 없으면 null
    /// </summary>
    public CurrencyCost? Claim(int index)
    {
        if (!CanClaim(index))
        {
            Debug.LogWarning($"[AchievementManager]: 받을 수 있는 보상이 없습니다 ({index}번 업적)");
            return null;
        }

        if (CurrencyManager.Instance == null)
        {
            Debug.LogError("[AchievementManager]: CurrencyManager가 씬에 없습니다");
            return null;
        }

        CurrencyCost reward = _series[index].Steps[_claimedSteps[index]].Reward;

        if (!CurrencyManager.Instance.Add(reward.Type, reward.Amount))
            return null;

        _claimedSteps[index]++;

        return reward;
    }

    /// <summary>
    /// 받을 수 있는 보상을 모두 받는다. 받은 재화를 종류별로 합쳐 돌려주고, 없으면 빈 목록
    /// </summary>
    public List<CurrencyCost> ClaimAll()
    {
        SortedDictionary<CurrencyType, int> totals = new SortedDictionary<CurrencyType, int>();

        for (int i = 0; i < _series.Length; i++)
        {
            while (CanClaim(i))
            {
                CurrencyCost? reward = Claim(i);

                if (!reward.HasValue)
                    break;

                totals.TryGetValue(reward.Value.Type, out int total);
                totals[reward.Value.Type] = total + reward.Value.Amount;
            }
        }

        List<CurrencyCost> rewards = new List<CurrencyCost>(totals.Count);

        foreach (KeyValuePair<CurrencyType, int> pair in totals)
            rewards.Add(new CurrencyCost(pair.Key, pair.Value));

        return rewards;
    }

    /// <summary>
    /// 세이브에 적을 수령 기록 (업적 id → 받은 단계 수). 한 단계도 받지 않은 업적은 뺀다
    /// </summary>
    public Dictionary<string, int> GetClaimRecords()
    {
        Dictionary<string, int> records = new Dictionary<string, int>(_unlistedClaims);

        for (int i = 0; i < _series.Length; i++)
        {
            if (_claimedSteps[i] > 0)
                records[_series[i].Id] = _claimedSteps[i];
        }

        return records;
    }

    /// <summary>
    /// 세이브 복원. 두 배열은 같은 길이이며 인덱스가 서로 대응한다. 업적이 생기기 전 세이브(null)는 받은 것이 없다
    /// </summary>
    public void Restore(string[] ids, int[] claimedSteps)
    {
        Array.Clear(_claimedSteps, 0, _claimedSteps.Length);
        _unlistedClaims.Clear();

        if (ids == null || claimedSteps == null)
            return;

        for (int i = 0; i < ids.Length; i++)
            _unlistedClaims[ids[i]] = claimedSteps[i];

        for (int i = 0; i < _series.Length; i++)
        {
            if (_unlistedClaims.Remove(_series[i].Id, out int claimed))
                _claimedSteps[i] = Mathf.Min(claimed, _series[i].Steps.Count);
        }
    }

    //목록 범위 검사
    private bool IsValidIndex(int index)
    {
        if (index >= 0 && index < _series.Length)
            return true;

        Debug.LogError($"[AchievementManager]: 없는 업적 번호입니다 ({index})");
        return false;
    }
}
