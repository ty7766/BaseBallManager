using UnityEngine;

/// <summary>
/// 구단 레벨. 누적 경험치만 갖고 레벨은 설정 수치로 그때그때 구한다 (설정을 고치면 저장된 진행에도 바로 반영된다)
/// </summary>
public class ClubLevelManager : SingletonBehaviour<ClubLevelManager>
{
    /// <summary>
    /// 처음 레벨
    /// </summary>
    public const int FirstLevel = 1;

    /// <summary>
    /// 지금까지 받은 경험치 전부. 저장하는 값이다
    /// </summary>
    public int TotalExp => _totalExp;
    public ClubLevelProgress Progress => GetProgress(_totalExp);

    [Header("게임 설정 연결")]
    [SerializeField, Tooltip("게임 설정 > 구단 레벨")]
    private ClubLevelSettings _settings;

    private int _totalExp;

    protected override void OnSingletonAwake()
    {
        if (_settings == null)
            Debug.LogError("[ClubLevelManager]: 게임 설정 > 구단 레벨이 연결되어 있지 않습니다");
    }

    private void Start()
    {
        RecordLevel();
    }

    /// <summary>
    /// 내 경기 1건을 마친 경험치를 더한다. 최고 레벨을 채우면 더 쌓이지 않는다
    /// </summary>
    public void AddGameExp(LeagueTier tier, bool isWin)
    {
        ClubExpReward reward = _settings == null ? default : _settings.GetGameExp(tier);

        _totalExp = Mathf.Min(_totalExp + (isWin ? reward.Win : reward.NotWin), Mathf.Max(_totalExp, GetMaxTotalExp()));
        RecordLevel();
    }

    /// <summary>
    /// 적어 둔 누적 경험치(TotalExp) 뒤로 얻은 경험치와 레벨 변화
    /// </summary>
    public ClubExpGain GetGainSince(int previousTotalExp)
    {
        return new ClubExpGain(_totalExp - previousTotalExp, GetProgress(previousTotalExp), Progress);
    }

    /// <summary>
    /// 세이브 복원용 누적 경험치 주입. 레벨 기록이 덮이지 않게 누적 기록을 복원한 뒤에 부른다
    /// </summary>
    public void Restore(int totalExp)
    {
        _totalExp = Mathf.Max(0, totalExp);
        RecordLevel();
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

    //업적이 보는 최고 기록에 지금 레벨을 올린다
    private void RecordLevel()
    {
        PlayRecordManager.RaiseTo(PlayRecordType.ClubLevelReached, Progress.Level);
    }
}
