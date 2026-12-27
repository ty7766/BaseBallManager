using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 라인업(벤치 포함)에 넣은 카드로 받는 보너스. 내 구단 · 시그니쳐 · 골든글러브 카드 수를 따로 세어 모두 더한다.
/// 값을 저장하지 않고 물을 때마다 라인업을 센다
/// </summary>
public class CardBonusManager : SingletonBehaviour<CardBonusManager>
{
    /// <summary>
    /// 모든 종류. 화면에 보이는 순서다
    /// </summary>
    public static readonly CardBonusKind[] Kinds = { CardBonusKind.Team, CardBonusKind.Signature, CardBonusKind.GoldenGlove };

    [Header("게임 설정 연결")]
    [SerializeField, Tooltip("게임 설정 > 팀 보너스")]
    private TeamBonusSettings _teamSettings;

    [SerializeField, Tooltip("게임 설정 > 시그니쳐 보너스")]
    private SignatureBonusSettings _signatureSettings;

    [SerializeField, Tooltip("게임 설정 > 골든글러브 보너스")]
    private GoldenGloveBonusSettings _goldenGloveSettings;

    private readonly List<CardInstance> _cards = new List<CardInstance>(LineUpManager.HitterSlotCount + LineUpManager.BenchSlotCount);

    protected override void OnSingletonAwake()
    {
        if (_teamSettings == null || _signatureSettings == null || _goldenGloveSettings == null)
            Debug.LogError("[CardBonusManager]: 게임 설정 > 팀 · 시그니쳐 · 골든글러브 보너스가 모두 연결되어 있지 않습니다");
    }

    /// <summary>
    /// 지금 라인업의 타자 또는 투수가 받는 카드 보너스를 모두 더한 능력치
    /// </summary>
    public int GetTotalStatBonus(LineUpRole role)
    {
        int total = 0;

        foreach (CardBonusKind kind in Kinds)
            total += GetStatBonus(kind, role);

        return total;
    }

    /// <summary>
    /// 지금 라인업의 타자 또는 투수가 받는 보너스 한 종류의 능력치
    /// </summary>
    public int GetStatBonus(CardBonusKind kind, LineUpRole role)
    {
        LineUpBonusSettings settings = GetSettings(kind);

        if (settings == null)
            return 0;

        CollectCards(kind, role, _cards);

        return settings.GetStatBonus(role, _cards.Count);
    }

    /// <summary>
    /// 그 보너스에 들어가는 라인업 카드로 results 를 새로 채운다
    /// </summary>
    public void CollectCards(CardBonusKind kind, LineUpRole role, List<CardInstance> results)
    {
        LineUpCards.Collect(role, card => IsCounted(kind, card), results);
    }

    //그 보너스가 세는 카드인지
    private static bool IsCounted(CardBonusKind kind, CardMasterData card)
    {
        return kind switch
        {
            CardBonusKind.Team => PlayerDataManager.Instance != null && card.TeamName == PlayerDataManager.Instance.PlayerTeamName,
            CardBonusKind.Signature => card.CardType == CardType.Signature,
            CardBonusKind.GoldenGlove => card.CardType == CardType.GoldenGlove,
            _ => throw new ArgumentException($"알 수 없는 카드 보너스: {kind}")
        };
    }

    //종류마다 쓰는 단계표
    private LineUpBonusSettings GetSettings(CardBonusKind kind)
    {
        return kind switch
        {
            CardBonusKind.Team => _teamSettings,
            CardBonusKind.Signature => _signatureSettings,
            CardBonusKind.GoldenGlove => _goldenGloveSettings,
            _ => throw new ArgumentException($"알 수 없는 카드 보너스: {kind}")
        };
    }
}
