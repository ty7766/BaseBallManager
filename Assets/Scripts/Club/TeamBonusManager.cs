using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 라인업에 넣은 내 구단 카드 수로 팀 보너스를 구한다. 값을 따로 저장하지 않고 물을 때마다 라인업을 센다
/// </summary>
public class TeamBonusManager : SingletonBehaviour<TeamBonusManager>
{
    [Header("게임 설정 연결")]
    [SerializeField, Tooltip("게임 설정 > 팀 보너스")]
    private TeamBonusSettings _settings;

    private readonly List<CardMasterData> _cards = new List<CardMasterData>(LineUpManager.HitterSlotCount + LineUpManager.BenchSlotCount);

    protected override void OnSingletonAwake()
    {
        if (_settings == null)
            Debug.LogError("[TeamBonusManager]: 게임 설정 > 팀 보너스가 연결되어 있지 않습니다");
    }

    /// <summary>
    /// 지금 라인업의 타자 또는 투수가 받는 팀 보너스
    /// </summary>
    public LineUpBonusStatus GetStatus(LineUpRole role)
    {
        if (_settings == null || PlayerDataManager.Instance == null)
            return default;

        string playerTeamName = PlayerDataManager.Instance.PlayerTeamName;
        int cardCount = 0;

        LineUpCards.Collect(role, _cards);

        foreach (CardMasterData card in _cards)
        {
            if (card.TeamName == playerTeamName)
                cardCount++;
        }

        return _settings.Evaluate(role, cardCount);
    }
}
