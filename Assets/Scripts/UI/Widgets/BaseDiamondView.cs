using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 주자 상황 다이아몬드 (명세 1-4). 1루 우 · 2루 상 · 3루 좌 · 홈 하. 주자가 선 루는 공격 팀 색으로 찬다
/// </summary>
public class BaseDiamondView : UiWidgetBehaviour
{
    private const float BaseSize = 54f;

    [SerializeField] private Image _first;
    [SerializeField] private Image _second;
    [SerializeField] private Image _third;
    [SerializeField] private Image _runnerDot;

    private UiTween _stealTween;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static BaseDiamondView Bake(Transform parent, float size)
    {
        BaseDiamondView view = CreateNode<BaseDiamondView>(parent, "BaseDiamond");

        view.BuildWidget(size);

        return view;
    }

    /// <summary>
    /// 주자 유무를 현재 상태로 갱신한다. attackColor 는 공격 팀 색
    /// </summary>
    public void Refresh(GameState state, Color attackColor)
    {
        if (state == null)
            return;

        SetOccupied(_first, state.FirstBase != GameState.NoRunner, attackColor);
        SetOccupied(_second, state.SecondBase != GameState.NoRunner, attackColor);
        SetOccupied(_third, state.ThirdBase != GameState.NoRunner, attackColor);
    }

    /// <summary>
    /// 도루 연출. 주자 점이 출발 베이스에서 도착 베이스로 움직인다. 앞 도루가 아직 움직이는 중이면 끊고 새로 시작한다
    /// </summary>
    public void PlaySteal(int fromBase, bool isSuccess)
    {
        RectTransform origin = GetBaseRect(fromBase);
        RectTransform destination = GetBaseRect(fromBase + 1);

        if (origin == null || destination == null)
            return;

        Vector2 start = origin.anchoredPosition;
        Vector2 end = destination.anchoredPosition;

        _runnerDot.gameObject.SetActive(true);
        _runnerDot.color = isSuccess ? UiPalette.StatePitching : UiPalette.StateOut;
        _runnerDot.rectTransform.anchoredPosition = start;

        UiAnimator.Cancel(_stealTween);
        _stealTween = UiAnimator.Play(0.45f,
            t => _runnerDot.rectTransform.anchoredPosition =
                new Vector2(start.x + (end.x - start.x) * t, start.y + (end.y - start.y) * t),
            () => OnStealAnimationEnded(destination, isSuccess),
            UiEase.OutCubic);
    }

    /// <summary>
    /// 움직이던 도루를 끊는다. 도착할 때 터지는 빛이 다른 화면 위에 나타나지 않게 한다
    /// </summary>
    public void StopSteal()
    {
        UiAnimator.Cancel(_stealTween);
        _stealTween = null;
        _runnerDot.gameObject.SetActive(false);
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget(float size)
    {
        UiBuilder.Place(Root, 0f, 0f, size, size);

        float center = (size - BaseSize) * 0.5f;
        float edge = size - BaseSize;

        _second = CreateBase("Second", center, 0f);
        _third = CreateBase("Third", 0f, center);
        _first = CreateBase("First", edge, center);

        Image home = UiBuilder.CreateImage(Root, "Home", UiPalette.TextOff, UiSprites.BaseHome);
        UiBuilder.Place(home.rectTransform, center, edge, BaseSize, BaseSize);

        _runnerDot = UiBuilder.CreateImage(Root, "RunnerDot", UiPalette.StatePitching,
            UiSprites.BaseDiamondOccupied);
        UiBuilder.Place(_runnerDot.rectTransform, center, center, BaseSize * 0.55f, BaseSize * 0.55f);
        _runnerDot.gameObject.SetActive(false);
    }

    //도착 뒤 처리. 성공이면 도착 베이스가 튀고 파티클이 터진다
    private void OnStealAnimationEnded(RectTransform destination, bool isSuccess)
    {
        _runnerDot.gameObject.SetActive(false);

        if (!isSuccess)
            return;

        UiEffects.Pop(destination, 0.7f, 0.26f);
        UiEffects.Burst(destination, UiEffectKind.Steal);
    }

    //1 = 1루 · 2 = 2루 · 3 = 3루
    private RectTransform GetBaseRect(int baseNumber)
    {
        return baseNumber switch
        {
            1 => _first.rectTransform,
            2 => _second.rectTransform,
            3 => _third.rectTransform,
            _ => null
        };
    }

    //베이스 한 칸을 빈 상태로 만든다
    private Image CreateBase(string name, float x, float y)
    {
        Image image = UiBuilder.CreateImage(Root, name, UiPalette.LineBorder, UiSprites.BaseDiamondEmpty);

        UiBuilder.Place(image.rectTransform, x, y, BaseSize, BaseSize);

        return image;
    }

    //주자 있는 베이스는 공격 팀 색 채움
    private static void SetOccupied(Image image, bool occupied, Color attackColor)
    {
        image.sprite = UiSprites.Get(occupied ? UiSprites.BaseDiamondOccupied : UiSprites.BaseDiamondEmpty);
        image.color = occupied ? attackColor : UiPalette.LineBorder;
    }
}
