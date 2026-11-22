using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 자주 쓰는 연출 묶음. 모두 UiAnimator 위에서 돈다
/// </summary>
public static class UiEffects
{
    private const int SpinnerFrameCount = 8;
    //멈출 때까지 도는 스피너의 총 길이. 그 전에 끊는다
    private const float SpinForeverSeconds = 3600f;

    //스피너 프레임 그림. 경로마다 한 번만 읽고, 프레임이 하나도 없으면 null 을 둔다
    private static readonly Dictionary<string, Sprite[]> SpinnerFrames = new Dictionary<string, Sprite[]>(2);

    /// <summary>
    /// 화면 맨 위 파티클 레이어. 부트스트랩이 한 번 넣는다
    /// </summary>
    public static UiEffectLayer Layer { get; set; }

    /// <summary>
    /// 대상 위젯 위에서 파티클을 뿌린다. 레이어가 없으면 아무 일도 하지 않는다
    /// </summary>
    public static void Burst(RectTransform target, UiEffectKind kind)
    {
        Layer?.Burst(target, kind);
    }

    /// <summary>
    /// 투명도 0 → 1
    /// </summary>
    public static UiTween FadeIn(CanvasGroup group, float duration = 0.18f, float delay = 0f)
    {
        if (group == null)
            return null;

        group.alpha = 0f;

        return UiAnimator.Play(duration, t => group.alpha = t, null, UiEase.OutCubic, delay);
    }

    /// <summary>
    /// 투명도 1 → 0. 끝나면 숨긴다
    /// </summary>
    public static UiTween FadeOutAndHide(CanvasGroup group, float duration = 0.14f)
    {
        if (group == null)
            return null;

        return UiAnimator.Play(duration, t => group.alpha = 1f - t,
            () => group.gameObject.SetActive(false), UiEase.Linear);
    }

    /// <summary>
    /// 작아지며 사라진다. 끝나면 숨긴다 (조합 · 분해 재료)
    /// </summary>
    public static UiTween ShrinkAndHide(RectTransform target, float duration)
    {
        if (target == null)
            return null;

        return UiAnimator.Play(duration, t =>
        {
            float scale = 1f - t;

            target.localScale = new Vector3(scale, scale, 1f);
        }, () => target.gameObject.SetActive(false), UiEase.InCubic);
    }

    /// <summary>
    /// 아래에서 올라오며 나타난다 (중계 행 · 토스트)
    /// </summary>
    public static UiTween SlideUp(RectTransform rect, CanvasGroup group, float distance = 28f,
        float duration = 0.22f, float delay = 0f)
    {
        if (rect == null)
            return null;

        Vector2 target = rect.anchoredPosition;
        Vector2 start = new Vector2(target.x, target.y - distance);

        if (group != null)
            group.alpha = 0f;

        rect.anchoredPosition = start;

        return UiAnimator.Play(duration, t =>
        {
            rect.anchoredPosition = new Vector2(target.x, start.y + distance * t);

            if (group != null)
                group.alpha = t;
        }, () => rect.anchoredPosition = target, UiEase.OutCubic, delay);
    }

    /// <summary>
    /// 작게 시작해 살짝 넘겼다 제자리 (배지 · 숫자 · 결과 카드)
    /// </summary>
    public static UiTween Pop(Transform target, float from = 0.6f, float duration = 0.28f, float delay = 0f)
    {
        if (target == null)
            return null;

        target.localScale = new Vector3(from, from, 1f);

        return UiAnimator.Play(duration, t =>
        {
            float scale = from + (1f - from) * t;

            target.localScale = new Vector3(scale, scale, 1f);
        }, () => target.localScale = Vector3.one, UiEase.OutBack, delay);
    }

    /// <summary>
    /// 색이 번쩍 들어왔다 원래 색으로 (득점 · 강화 성공 · 승급)
    /// </summary>
    public static UiTween Flash(Graphic graphic, Color flashColor, float duration = 0.45f, float delay = 0f)
    {
        if (graphic == null)
            return null;

        Color original = graphic.color;

        return UiAnimator.Play(duration, t => graphic.color = Color.LerpUnclamped(original, flashColor, UiEase.Pulse(t)),
            () => graphic.color = original, UiEase.Linear, delay);
    }

    /// <summary>
    /// 숫자가 올라가며 바뀐다 (훈련 스탯 · 획득 재화). 숫자가 바뀐 프레임에만 글자를 새로 만든다
    /// </summary>
    public static UiTween CountUp(TMP_Text text, int from, int to, string format = "{0}",
        float duration = 0.5f, float delay = 0f)
    {
        if (text == null)
            return null;

        int shown = int.MinValue;

        return UiAnimator.Play(duration, t =>
        {
            int value = from + Mathf.RoundToInt((to - from) * t);

            if (value == shown)
                return;

            shown = value;
            text.text = string.Format(format, value);
        }, () => text.text = string.Format(format, to), UiEase.OutCubic, delay);
    }

    /// <summary>
    /// 가로로 눌렸다 펴지며 앞뒤가 바뀐다. 오버레이 캔버스에서 3D 회전 대신 쓰는 뒤집기
    /// </summary>
    public static UiTween Flip(Transform target, Action onHalfway, float duration = 0.34f)
    {
        if (target == null)
            return null;

        bool swapped = false;

        return UiAnimator.Play(duration, t =>
        {
            float squash = Mathf.Abs(1f - 2f * t);

            if (!swapped && t >= 0.5f)
            {
                swapped = true;
                onHalfway?.Invoke();
            }

            target.localScale = new Vector3(Mathf.Max(0.02f, squash), 1f, 1f);
        }, () => target.localScale = Vector3.one, UiEase.Linear);
    }

    /// <summary>
    /// 멈출 때까지 계속 도는 스피너 (일시정지 예약됨 표시). 반환한 트윈을 Cancel하면 멈춘다.
    /// 프레임 그림이 없으면 아이콘을 통째로 돌린다
    /// </summary>
    public static UiTween SpinForever(Image image, string framePathPrefix, float secondsPerLoop = 0.8f)
    {
        if (image == null)
            return null;

        Sprite[] frames = GetSpinnerFrames(framePathPrefix);

        if (frames == null)
        {
            RectTransform rect = image.rectTransform;

            return UiAnimator.Play(SpinForeverSeconds, t =>
                    rect.localEulerAngles = new Vector3(0f, 0f, -360f * (t * SpinForeverSeconds / secondsPerLoop % 1f)),
                () => rect.localEulerAngles = Vector3.zero, UiEase.Linear);
        }

        return UiAnimator.Play(SpinForeverSeconds, t =>
        {
            float loopProgress = t * SpinForeverSeconds / secondsPerLoop % 1f;
            int frame = Mathf.Clamp((int)(loopProgress * SpinnerFrameCount), 0, SpinnerFrameCount - 1);

            if (frames[frame] != null)
                image.sprite = frames[frame];
        }, null, UiEase.Linear);
    }

    //prefix00 ~ prefix07 프레임. 하나도 없으면 null
    private static Sprite[] GetSpinnerFrames(string framePathPrefix)
    {
        if (SpinnerFrames.TryGetValue(framePathPrefix, out Sprite[] cached))
            return cached;

        Sprite[] frames = new Sprite[SpinnerFrameCount];
        int loaded = 0;

        for (int i = 0; i < SpinnerFrameCount; i++)
        {
            frames[i] = UiSprites.Get(framePathPrefix + i.ToString("00"));

            if (frames[i] != null)
                loaded++;
        }

        if (loaded == 0)
            frames = null;

        SpinnerFrames[framePathPrefix] = frames;

        return frames;
    }
}
