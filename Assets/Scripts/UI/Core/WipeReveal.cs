using DG.Tweening;
using UnityEngine;

/// <summary>
/// WipeReveal 셰이더 머티리얼 도우미. 진행(_Progress) 0 → 1 로 그림이 한쪽에서부터 드러난다.
/// 타이틀 키 아트 붓질 · 사진 아래 녹임 · 엠블럼 공 궤적이 같이 쓴다
/// </summary>
public static class WipeReveal
{
    /// <summary>
    /// 셰이더 속성 번호. 문자열 이름 대신 써서 매 프레임 이름을 찾지 않는다
    /// </summary>
    public static readonly int ProgressId = Shader.PropertyToID("_Progress");
    public static readonly int DirectionId = Shader.PropertyToID("_Direction");
    public static readonly int SoftnessId = Shader.PropertyToID("_Softness");

    /// <summary>
    /// 지금 진행에서 1 까지 duration 동안 드러내는 트윈. 머티리얼이 없으면 빈 트윈이라 시퀀스에 그대로 끼울 수 있다
    /// </summary>
    public static Tween Play(Material material, float duration, Ease ease)
    {
        if (material == null)
            return DOTween.Sequence();

        return DOTween.To(() => material.GetFloat(ProgressId), value => material.SetFloat(ProgressId, value), 1f, duration)
            .SetEase(ease);
    }

    /// <summary>
    /// 진행 값을 바로 넣는다. 머티리얼이 없으면 아무것도 하지 않는다
    /// </summary>
    public static void SetProgress(Material material, float progress)
    {
        if (material != null)
            material.SetFloat(ProgressId, progress);
    }
}
