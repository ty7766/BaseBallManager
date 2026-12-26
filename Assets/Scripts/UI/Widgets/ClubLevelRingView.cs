using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 구단 레벨 배지. 내 구단 로고 둘레로 경험치 고리가 차오르고 아래에 레벨이 걸린다. 지름에 맞춰 모든 크기가 정해진다
/// </summary>
public class ClubLevelRingView : UiWidgetBehaviour
{
    //지름을 1 로 본 크기
    private const float LogoDiscRatio = 0.76f;
    private const float LogoRaiseRatio = 0.03f;
    private const float PlateWidthRatio = 0.62f;
    private const float PlateHeightRatio = 0.27f;
    private const float PlateFontRatio = 0.2f;
    //레벨 판이 고리 아래로 내려온 비율 (판 높이 기준)
    private const float PlateDropRatio = 0.35f;
    private const float DiscAlpha = 0.92f;
    private const float TrackAlpha = 0.16f;

    [SerializeField] private Image _disc;
    [SerializeField] private Image _fill;
    [SerializeField] private TeamLogoBadgeView _logo;
    [SerializeField] private TextMeshProUGUI _levelText;

    private UiTween _gainTween;
    private int _shownLevel;

    /// <summary>
    /// 위젯을 조립한다. 위치는 호출부가 정한다
    /// </summary>
    public static ClubLevelRingView Bake(Transform parent, float diameter)
    {
        ClubLevelRingView view = CreateNode<ClubLevelRingView>(parent, "ClubLevelRing");

        view.BuildWidget(diameter);

        return view;
    }

    /// <summary>
    /// 레벨과 경험치 고리를 바로 맞춘다
    /// </summary>
    public void SetProgress(ClubLevelProgress progress)
    {
        Stop();
        _logo.ShowPlayerTeam();
        Show(progress.Level, progress.Ratio);
    }

    /// <summary>
    /// 얻기 전 자리에서 얻은 만큼 고리를 채운다. 레벨이 오르면 한 바퀴를 채우고 다음 레벨로 넘어간다
    /// </summary>
    public void PlayGain(ClubExpGain gain, float duration, float delay)
    {
        SetProgress(gain.Before);

        float from = gain.Before.Level + gain.Before.Ratio;
        float to = gain.After.Level + gain.After.Ratio;

        _gainTween = UiAnimator.Play(duration, t =>
        {
            float position = Mathf.Lerp(from, to, t);
            int level = Mathf.Min(Mathf.FloorToInt(position), gain.After.Level);

            Show(level, position - level);
        }, null, UiEase.OutCubic, delay);
    }

    /// <summary>
    /// 돌고 있는 연출을 끊는다 (화면을 떠날 때)
    /// </summary>
    public void Stop()
    {
        UiAnimator.Cancel(_gainTween);
        _gainTween = null;
    }

    /// <summary>
    /// 배지를 누를 수 있게 한다 (조립할 때 한 번)
    /// </summary>
    public Button AddButton()
    {
        _disc.raycastTarget = true;

        Button button = gameObject.AddComponent<Button>();
        button.targetGraphic = _disc;
        button.transition = Selectable.Transition.None;
        gameObject.AddComponent<UiPressFeedback>();

        return button;
    }

    //어두운 원판 → 옅은 고리 → 금빛 경험치 고리 → 밝은 원판 위 로고 → 레벨 판
    private void BuildWidget(float diameter)
    {
        Root.sizeDelta = new Vector2(diameter, diameter);

        _disc = UiBuilder.CreateImage(Root, "Disc", UiPalette.WithAlpha(UiPalette.BgPanel, DiscAlpha), UiSprites.Disc);
        UiBuilder.Stretch(_disc.rectTransform, 0f, 0f, 0f, 0f);

        Image track = UiBuilder.CreateImage(Root, "Track", UiPalette.WithAlpha(Color.white, TrackAlpha), UiSprites.ProgressRing);
        UiBuilder.Stretch(track.rectTransform, 0f, 0f, 0f, 0f);

        _fill = UiBuilder.CreateImage(Root, "Fill", UiPalette.AccentGold, UiSprites.ProgressRing);
        UiBuilder.Stretch(_fill.rectTransform, 0f, 0f, 0f, 0f);
        _fill.type = Image.Type.Filled;
        _fill.fillMethod = Image.FillMethod.Radial360;
        _fill.fillOrigin = (int)Image.Origin360.Top;
        _fill.fillClockwise = true;
        _fill.fillAmount = 0f;

        _logo = TeamLogoBadgeView.Bake(Root, diameter * LogoDiscRatio, diameter * LogoRaiseRatio);
        PlaceCenter(_logo.Root, 0f, diameter * LogoDiscRatio, diameter * LogoDiscRatio);

        float plateHeight = diameter * PlateHeightRatio;
        Image plate = UiBuilder.CreateImage(Root, "LevelPlate", UiPalette.ButtonPrimaryText, UiSprites.CutFillSmall, Image.Type.Sliced);
        PlaceCenter(plate.rectTransform, -diameter * 0.5f + plateHeight * (0.5f - PlateDropRatio), diameter * PlateWidthRatio, plateHeight);

        _levelText = BroadcastPanel.CreateNumber(plate.transform, "Level", diameter * PlateFontRatio, UiPalette.Text1);
        UiBuilder.Stretch(_levelText.rectTransform, 0f, 0f, 0f, 0f);
        _levelText.text = NumberTexts.Get(ClubLevelManager.FirstLevel);
    }

    //레벨 글자는 바뀔 때만 다시 쓴다
    private void Show(int level, float ratio)
    {
        _fill.fillAmount = ratio;

        if (_shownLevel == level)
            return;

        _shownLevel = level;
        _levelText.text = NumberTexts.Get(level);
    }

    //고리 가운데 기준으로 세로만 옮겨 놓는다
    private static void PlaceCenter(RectTransform rect, float offsetY, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, offsetY);
        rect.sizeDelta = new Vector2(width, height);
    }
}
