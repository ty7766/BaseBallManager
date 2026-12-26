using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 구단 레벨. 레벨마다 필요한 경험치, 리그마다 경기 1건에 받는 경험치, 레벨 혜택
/// </summary>
[SettingsPanel("구단 레벨", "내 경기를 치르면 경험치가 쌓인다. 레벨이 오르면 카드 보유 한도와 라인업 전원의 능력치가 늘어난다", "#6FB1FF")]
public class ClubLevelSettings : GameSettingsBehaviour
{
    public int MaxLevel => _maxLevel;
    public int CapacityLevelInterval => _capacityLevelInterval;
    public int CapacityPerInterval => _capacityPerInterval;
    public int StatLevelInterval => _statLevelInterval;
    public int StatPerInterval => _statPerInterval;

    [Header("레벨 · 필요 경험치")]
    [SerializeField, Min(1), Setting("최대 레벨", "레벨")]
    private int _maxLevel = 50;

    [SerializeField, Min(1), Setting("1 → 2레벨 필요 경험치", "경험치")]
    private int _firstLevelExp = 30;

    [SerializeField, Min(0), Setting("레벨마다 더 필요한 양", "경험치"), Tooltip("다음 레벨로 갈 때마다 필요 경험치가 이만큼 늘어난다 (30 · 60 이면 30, 90, 150 …)")]
    private int _expIncreasePerLevel = 60;

    [Header("경기 1건에 받는 경험치 (정규시즌 · 포스트시즌 · 연속 경기)")]
    [SerializeField, Setting("베이직")]
    private ClubExpReward _basicExp = new ClubExpReward(10, 5);

    [SerializeField, Setting("루키")]
    private ClubExpReward _rookieExp = new ClubExpReward(15, 8);

    [SerializeField, Setting("아마추어")]
    private ClubExpReward _amateurExp = new ClubExpReward(20, 10);

    [SerializeField, Setting("프로")]
    private ClubExpReward _proExp = new ClubExpReward(30, 15);

    [SerializeField, Setting("마이너")]
    private ClubExpReward _minorExp = new ClubExpReward(40, 20);

    [SerializeField, Setting("메이저")]
    private ClubExpReward _majorExp = new ClubExpReward(50, 25);

    [SerializeField, Setting("레전드")]
    private ClubExpReward _legendExp = new ClubExpReward(60, 30);

    [Header("혜택 1 · 카드 보유 한도")]
    [SerializeField, Min(1), Setting("받는 간격", "레벨마다")]
    private int _capacityLevelInterval = 5;

    [SerializeField, Min(0), Setting("한 번에 늘어나는 한도", "장"), Tooltip("0 이면 이 혜택을 쓰지 않는다")]
    private int _capacityPerInterval = 10;

    [Header("혜택 2 · 라인업 전원 능력치")]
    [SerializeField, Min(1), Setting("받는 간격", "레벨마다")]
    private int _statLevelInterval = 10;

    [SerializeField, Min(0), Setting("한 번에 오르는 능력치", "점"), Tooltip("라인업 25명의 4개 능력치에 모두 더한다. 0 이면 이 혜택을 쓰지 않는다")]
    private int _statPerInterval = 1;

    /// <summary>
    /// 그 레벨에서 다음 레벨로 가는 데 필요한 경험치
    /// </summary>
    public int GetRequiredExp(int level)
    {
        return _firstLevelExp + _expIncreasePerLevel * (level - 1);
    }

    /// <summary>
    /// 그 리그에서 내 경기 1건을 마치면 받는 경험치
    /// </summary>
    public ClubExpReward GetGameExp(LeagueTier tier)
    {
        return tier switch
        {
            <= LeagueTier.Basic3 => _basicExp,
            <= LeagueTier.Rookie3 => _rookieExp,
            <= LeagueTier.Amateur3 => _amateurExp,
            <= LeagueTier.Pro3 => _proExp,
            <= LeagueTier.Minor3 => _minorExp,
            <= LeagueTier.Major3 => _majorExp,
            _ => _legendExp
        };
    }

    /// <summary>
    /// 지는 편이 더 많이 받거나, 간격이 최대 레벨보다 커서 한 번도 못 받는 혜택을 알린다
    /// </summary>
    public override void CollectWarnings(List<string> warnings)
    {
        WarnIfLosingPaysMore(warnings, "베이직", _basicExp);
        WarnIfLosingPaysMore(warnings, "루키", _rookieExp);
        WarnIfLosingPaysMore(warnings, "아마추어", _amateurExp);
        WarnIfLosingPaysMore(warnings, "프로", _proExp);
        WarnIfLosingPaysMore(warnings, "마이너", _minorExp);
        WarnIfLosingPaysMore(warnings, "메이저", _majorExp);
        WarnIfLosingPaysMore(warnings, "레전드", _legendExp);

        if (_capacityPerInterval > 0 && _capacityLevelInterval > _maxLevel)
            warnings.Add($"카드 보유 한도 혜택의 간격({_capacityLevelInterval})이 최대 레벨({_maxLevel})보다 커서 받을 수 없습니다");

        if (_statPerInterval > 0 && _statLevelInterval > _maxLevel)
            warnings.Add($"능력치 혜택의 간격({_statLevelInterval})이 최대 레벨({_maxLevel})보다 커서 받을 수 없습니다");
    }

    //진 경기의 경험치가 이긴 경기보다 많은지
    private static void WarnIfLosingPaysMore(List<string> warnings, string groupName, ClubExpReward reward)
    {
        if (reward.NotWin > reward.Win)
            warnings.Add($"{groupName}: 지거나 비긴 경기의 경험치({reward.NotWin})가 이긴 경기({reward.Win})보다 많습니다");
    }
}
