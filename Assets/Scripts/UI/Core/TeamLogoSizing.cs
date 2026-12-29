using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 팀 로고가 눈에 같은 크기로 보이게 하는 배율. 긴 변만 맞추면 네모를 꽉 채우는 로고(롯데 · 한화)는 커 보이고
/// 납작한 로고(기아 · 키움)는 작아 보여, 10개를 나란히 놓고 보며 정했다. 로고 그림을 바꾸면 그 팀 값도 다시 본다
/// </summary>
public static class TeamLogoSizing
{
    /// <summary>
    /// 긴 변을 칸에 맞춘 크기에 곱할 배율. 모르는 팀이면 1
    /// </summary>
    public static float GetScale(string teamName)
    {
        return teamName switch
        {
            "기아" => 1.04f,
            "삼성" => 0.92f,
            "LG" => 0.97f,
            "한화" => 0.88f,
            "두산" => 0.90f,
            "SSG" => 0.94f,
            "KT" => 0.95f,
            "NC" => 0.86f,
            "키움" => 1.03f,
            "롯데" => 0.86f,
            _ => 1f
        };
    }

    /// <summary>
    /// 비율을 지켜 칸에 맞춘 로고 그림(가운데 피벗)에 배율을 건다. emphasis 는 칸보다 더 크게 보일 때의 추가 배율
    /// </summary>
    public static void Apply(Image logo, string teamName, float emphasis = 1f)
    {
        float scale = GetScale(teamName) * emphasis;

        logo.rectTransform.localScale = new Vector3(scale, scale, 1f);
    }
}
