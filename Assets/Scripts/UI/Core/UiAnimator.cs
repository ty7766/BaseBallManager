using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 돌고 있는 트윈을 한곳에서 갱신한다. 흐름 제어기의 Update가 Tick을 불러준다.
/// 뷰가 MonoBehaviour가 아니어도 애니메이션을 쓸 수 있게 하는 축
/// </summary>
public static class UiAnimator
{
    private static readonly List<UiTween> Active = new List<UiTween>(64);
    //Tick 도중에 시작된 트윈. 돌고 있는 목록이 흔들리지 않게 다음 Tick 에 합친다
    private static readonly List<UiTween> Pending = new List<UiTween>(16);
    //끝난 트윈을 한 번에 걷어내는 조건. 매 프레임 대리자를 만들지 않도록 한 번만 만든다
    private static readonly Predicate<UiTween> IsTweenDone = tween => tween.IsDone;

    private static bool _ticking;

    /// <summary>
    /// 트윈을 시작한다
    /// </summary>
    public static UiTween Play(float duration, Action<float> onUpdate,
        Action onComplete = null, Func<float, float> ease = null, float delay = 0f)
    {
        UiTween tween = new UiTween(duration, onUpdate, onComplete, ease, delay);

        if (_ticking)
            Pending.Add(tween);
        else
            Active.Add(tween);

        return tween;
    }

    /// <summary>
    /// 지정한 트윈을 중단한다 (null도 허용)
    /// </summary>
    public static void Cancel(UiTween tween)
    {
        tween?.Cancel();
    }

    /// <summary>
    /// 모든 트윈을 중단한다 (화면을 갈아엎을 때)
    /// </summary>
    public static void CancelAll()
    {
        foreach (UiTween tween in Active)
            tween.Cancel();

        Pending.Clear();
    }

    /// <summary>
    /// 한 프레임 진행. Time.unscaledDeltaTime을 넘긴다.
    /// 끝난 트윈은 순서를 지킨 채 한 번에 걷어낸다 (나중에 시작한 트윈이 같은 값을 마지막에 쓴다)
    /// </summary>
    public static void Tick(float deltaSeconds)
    {
        if (Active.Count == 0 && Pending.Count == 0)
            return;

        _ticking = true;

        for (int i = 0; i < Active.Count; i++)
            Active[i].Tick(deltaSeconds);

        _ticking = false;

        Active.RemoveAll(IsTweenDone);

        if (Pending.Count == 0)
            return;

        Active.AddRange(Pending);
        Pending.Clear();
    }
}
