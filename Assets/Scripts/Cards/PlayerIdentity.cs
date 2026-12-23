using System.Collections.Generic;

/// <summary>
/// 카드 두 장이 같은 선수인지 가린다. 연도 · 팀이 달라도 이름이 같으면 같은 선수로 보고,
/// 이름만 같은 다른 사람(동명이인)과 타자 · 투수가 다른 경우는 다른 선수로 본다
/// </summary>
public static class PlayerIdentity
{
    //다른 팀 동명이인 중 한쪽 (이름_팀). 같은 팀 동명이인은 카드 이름에 A · B 가 붙어 있어 넣지 않는다
    private static readonly HashSet<string> HomonymKeys = new HashSet<string>
    {
        "김상훈_LG", "김재현_LG", "오재원_한화", "이원석_한화", "이재원_LG", "이정훈_한화", "이진영_한화", "이호준_롯데",
        "리오스_LG", "산체스_SSG", "에르난데스_한화", "켈리_SSG", "화이트_한화"
    };

    /// <summary>
    /// 같은 선수의 카드끼리 같은 값. 타자와 투수는 이름이 같아도 다른 사람이라 따로 비교한다
    /// </summary>
    public static string GetKey(CardMasterData card)
    {
        string nameWithTeam = CardMasterData.BuildPhotoKey(card.TeamName, card.Name, CardType.Normal);

        return HomonymKeys.Contains(nameWithTeam) ? nameWithTeam : card.Name;
    }

    /// <summary>
    /// 두 카드가 같은 선수인가
    /// </summary>
    public static bool IsSame(CardMasterData left, CardMasterData right)
    {
        if (left.Name != right.Name || left is HitterMasterData != right is HitterMasterData)
            return false;

        return GetKey(left) == GetKey(right);
    }
}
