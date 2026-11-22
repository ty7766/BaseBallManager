using System.Collections.Generic;

/// <summary>
/// 리그에 참가하는 10개 구단 이름. 팀 선택 · 팀 색 순서 · 카드 필터 · 골든글러브 팀 지정이 같은 목록 · 같은 순서를 쓴다
/// </summary>
public static class LeagueTeams
{
    /// <summary>
    /// 구단 이름 (화면에 늘어놓는 순서)
    /// </summary>
    public static readonly IReadOnlyList<string> Names = new[]
    {
        "기아", "삼성", "LG", "한화", "두산", "SSG", "KT", "NC", "키움", "롯데"
    };
}
