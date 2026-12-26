using UnityEngine;

/// <summary>
/// 구단 레벨. 누적 경험치만 갖고 레벨 · 혜택은 설정 수치로 그때그때 구한다 (설정을 고치면 저장된 진행에도 바로 반영된다)
/// </summary>
public class ClubLevelManager : SingletonBehaviour<ClubLevelManager>
{
    /// <summary>
    /// 처음 레벨
    /// </summary>
    public const int FirstLevel = 1;

    /// <summary>
    /// 더 받을 혜택이 없을 때의 레벨
    /// </summary>
    public const int NoLevel = 0;

    /// <summary>
    /// 지금까지 받은 경험치 전부. 저장하는 값이다
    /// </summary>
    public int TotalExp => _totalExp;
    public ClubLevelProgress Progress => GetProgress(_totalExp);

    /// <summary>
    /// 지금 레벨로 늘어난 카드 보유 한도
    /// </summary>
    public int CapacityBonus => GetCapacityBonus(Progress.Level);

    /// <summary>
    /// 지금 레벨로 라인업 전원이 받는 능력치
    /// </summary>
    public int StatBonus => GetStatBonus(Progress.Level);

    [Header("게임 설정 연결")]
    [SerializeField, Tooltip("게임 설정 > 구단 레벨")]
    private ClubLevelSettings _settings;

    private int _totalExp;

    protected override void OnSingletonAwake()
    {
        if (_settings == null)
            Debug.LogError("[ClubLevelManager]: 게임 설정 > 구단 레벨이 연결되어 있지 않습니다");
    }

    /// <summary>
    /// 내 경기 1건을 마친 경험치를 더한다. 최고 레벨을 채우면 더 쌓이지 않는다
    /// </summary>
    public void AddGameExp(LeagueTier tier, bool isWin)
    {
        ClubExpReward reward = _settings == null ? default : _settings.GetGameExp(tier);

        _totalExp = Mathf.Min(_totalExp + (isWin ? reward.Win : reward.NotWin), Mathf.Max(_totalExp, GetMaxTotalExp()));
    }

    /// <summary>
    /// 적어 둔 누적 경험치(TotalExp) 뒤로 얻은 경험치와 레벨 변화
    /// </summary>
    public ClubExpGain GetGainSince(int previousTotalExp)
    {
        return new ClubExpGain(_totalExp - previousTotalExp, GetProgress(previousTotalExp), Progress);
    }

    /// <summary>
    /// 그 레벨에서 늘어난 카드 보유 한도
    /// </summary>
    public int GetCapacityBonus(int level)
    {
        return _settings == null ? 0 : level / _settings.CapacityLevelInterval * _settings.CapacityPerInterval;
    }

    /// <summary>
    /// 그 레벨에서 라인업 전원이 받는 능력치
    /// </summary>
    public int GetStatBonus(int level)
    {
        return _settings == null ? 0 : level / _settings.StatLevelInterval * _settings.StatPerInterval;
    }

    /// <summary>
    /// 카드 보유 한도가 다음으로 늘어나는 레벨. 없으면 NoLevel
    /// </summary>
    public int GetNextCapacityLevel(int level)
    {
        return _settings == null ? NoLevel : GetNextPerkLevel(level, _settings.CapacityLevelInterval, _settings.CapacityPerInterval);
    }

    /// <summary>
    /// 라인업 능력치가 다음으로 오르는 레벨. 없으면 NoLevel
    /// </summary>
    public int GetNextStatLevel(int level)
    {
        return _settings == null ? NoLevel : GetNextPerkLevel(level, _settings.StatLevelInterval, _settings.StatPerInterval);
    }

    /// <summary>
    /// 세이브 복원용 누적 경험치 주입
    /// </summary>
    public void Restore(int totalExp)
    {
        _totalExp = Mathf.Max(0, totalExp);
    }

    //누적 경험치를 1레벨부터 필요한 만큼 덜어 내며 레벨을 구한다
    private ClubLevelProgress GetProgress(int totalExp)
    {
        if (_settings == null)
            return new ClubLevelProgress(FirstLevel, 0, 0);

        int level = FirstLevel;
        int remaining = totalExp;

        while (level < _settings.MaxLevel)
        {
            int required = _settings.GetRequiredExp(level);

            if (remaining < required)
                return new ClubLevelProgress(level, remaining, required);

            remaining -= required;
            level++;
        }

        return new ClubLevelProgress(level, 0, 0);
    }

    //최고 레벨에 닿는 누적 경험치
    private int GetMaxTotalExp()
    {
        if (_settings == null)
            return 0;

        int total = 0;

        for (int level = FirstLevel; level < _settings.MaxLevel; level++)
            total += _settings.GetRequiredExp(level);

        return total;
    }

    //간격의 다음 배수 레벨. 최대 레벨을 넘거나 늘어나는 양이 없으면 NoLevel
    private int GetNextPerkLevel(int level, int interval, int amount)
    {
        int next = (level / interval + 1) * interval;

        return amount > 0 && next <= _settings.MaxLevel ? next : NoLevel;
    }
}
