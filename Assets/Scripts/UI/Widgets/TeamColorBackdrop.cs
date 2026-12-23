using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 팀 칸 바탕. 팀 색이 살짝 밴 불투명 판 위에 왼쪽에서 칸 80% 까지 옅어지는 팀 색을 깐다.
/// 팀 선택 칸(엠블럼)과 팀 로고 칸이 같은 바탕을 쓴다
/// </summary>
public static class TeamColorBackdrop
{
    //셰이더가 그라데이션을 픽셀마다 계산하고 디더링한다. 텍스처로 깔면 어두운 꼬리에 세로 띠가 진다
    private const string GradientMaterialPath = "UI/Materials/GradientDither";
    private const float TintAlpha = 0.7f;
    //팀 색 그라데이션이 차지하는 칸 너비 비율 · 판에 섞는 아주 짙은 팀 색 비율
    private const float TintWidthRatio = 0.8f;
    private const float BaseTeamMix = 0.35f;

    /// <summary>
    /// 둥근 칸 모양으로 자른 판과 그라데이션을 만든다. 돌려주는 모양 아래에 그림을 더 깔면 함께 잘린다
    /// </summary>
    public static Image Create(RectTransform root, out Image baseFill, out Image tint)
    {
        Image shape = UiBuilder.CreateShapeMask(root, UiSprites.ButtonPrimary);

        baseFill = UiBuilder.CreateImage(shape.rectTransform, "TeamBase", UiPalette.BgRow);
        UiBuilder.Stretch(baseFill.rectTransform, 0f, 0f, 0f, 0f);

        tint = UiBuilder.CreateImage(shape.rectTransform, "TeamTint", Color.white);
        tint.material = Resources.Load<Material>(GradientMaterialPath);

        RectTransform rect = tint.rectTransform;

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = new Vector2(TintWidthRatio, 1f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return shape;
    }

    /// <summary>
    /// 판과 그라데이션을 팀 색으로 칠한다
    /// </summary>
    public static void Paint(Image baseFill, Image tint, string teamName)
    {
        baseFill.color = Color.Lerp(UiPalette.BgRow, UiPalette.GetTeamColorDeep(teamName), BaseTeamMix);
        tint.color = UiPalette.WithAlpha(UiPalette.GetTeamColorOnDark(teamName), TintAlpha);
    }
}
