using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 타자 · 투수가 따로 고른 연도를 들고, 라인업에 넣은 그 연도 카드 수로 연도 보너스를 구한다
/// </summary>
public class YearBonusManager : SingletonBehaviour<YearBonusManager>
{
    /// <summary>
    /// 연도를 아직 고르지 않음
    /// </summary>
    public const int NoYear = 0;

    /// <summary>
    /// 고를 수 있는 첫 연도 (프로야구 원년)
    /// </summary>
    public const int FirstYear = 1982;

    /// <summary>
    /// 고를 수 있는 마지막 연도 (올해)
    /// </summary>
    public static int LastYear => DateTime.Now.Year;

    [Header("게임 설정 연결")]
    [SerializeField, Tooltip("게임 설정 > 연도 보너스")]
    private YearBonusSettings _settings;

    private readonly List<CardMasterData> _cards = new List<CardMasterData>(LineUpManager.HitterSlotCount + LineUpManager.BenchSlotCount);
    private int _hitterYear = NoYear;
    private int _pitcherYear = NoYear;

    protected override void OnSingletonAwake()
    {
        if (_settings == null)
            Debug.LogError("[YearBonusManager]: 게임 설정 > 연도 보너스가 연결되어 있지 않습니다");
    }

    /// <summary>
    /// 고른 연도. 고르지 않았으면 NoYear
    /// </summary>
    public int GetYear(LineUpRole role)
    {
        return role == LineUpRole.Hitter ? _hitterYear : _pitcherYear;
    }

    /// <summary>
    /// 타자 또는 투수의 연도를 고른다
    /// </summary>
    public bool SelectYear(LineUpRole role, int year)
    {
        if (!IsSelectable(year))
        {
            Debug.LogWarning($"[YearBonusManager]: 고를 수 없는 연도입니다 ({year})");
            return false;
        }

        if (role == LineUpRole.Hitter)
            _hitterYear = year;
        else
            _pitcherYear = year;

        return true;
    }

    /// <summary>
    /// 지금 라인업의 타자 또는 투수 중 그 연도 카드 수
    /// </summary>
    public int CountCards(LineUpRole role, int year)
    {
        int cardCount = 0;

        LineUpCards.Collect(role, _cards);

        foreach (CardMasterData card in _cards)
        {
            if (IsYear(card, year))
                cardCount++;
        }

        return cardCount;
    }

    /// <summary>
    /// 지금 라인업의 타자 또는 투수가 받는 연도 보너스. 연도를 고르지 않았으면 0
    /// </summary>
    public LineUpBonusStatus GetStatus(LineUpRole role)
    {
        int year = GetYear(role);

        return _settings == null || year == NoYear ? default : _settings.Evaluate(role, CountCards(role, year));
    }

    /// <summary>
    /// 세이브에서 되살린다. 연도 보너스가 생기기 전 세이브(0)나 범위를 벗어난 연도는 고르지 않은 것으로 읽는다
    /// </summary>
    public void Restore(int hitterYear, int pitcherYear)
    {
        _hitterYear = IsSelectable(hitterYear) ? hitterYear : NoYear;
        _pitcherYear = IsSelectable(pitcherYear) ? pitcherYear : NoYear;
    }

    //카드에는 연도가 뒤 두 자리로 적혀 있다 (2024 → 24)
    private static bool IsYear(CardMasterData card, int year)
    {
        return card.Year == year % 100;
    }

    //원년부터 올해까지
    private static bool IsSelectable(int year)
    {
        return year >= FirstYear && year <= LastYear;
    }
}
