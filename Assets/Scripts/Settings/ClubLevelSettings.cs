using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 구단 레벨. 레벨마다 필요한 경험치, 리그마다 경기 1건에 받는 경험치
/// </summary>
[SettingsPanel("구단 레벨", "내 경기를 치르면 경험치가 쌓이고 레벨이 오른다. 보상은 업적(구단 N레벨 달성)으로 준다", "#6FB1FF")]
public class ClubLevelSettings : GameSettingsBehaviour
{
    public int MaxLevel => _maxLevel;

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
    /// 지는 편이 경험치를 더 많이 받는 리그를 알린다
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
    }

    //진 경기의 경험치가 이긴 경기보다 많은지
    private static void WarnIfLosingPaysMore(List<string> warnings, string groupName, ClubExpReward reward)
    {
        if (reward.NotWin > reward.Win)
            warnings.Add($"{groupName}: 지거나 비긴 경기의 경험치({reward.NotWin})가 이긴 경기({reward.Win})보다 많습니다");
    }
}
