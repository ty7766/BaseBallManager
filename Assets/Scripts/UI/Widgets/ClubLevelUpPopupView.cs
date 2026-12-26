using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 구단 레벨이 오른 것을 알리는 창. 도는 금빛 살 앞에 새 레벨 배지를 보인다. 아무 곳이나 누르면 닫힌다
/// </summary>
public class ClubLevelUpPopupView : BlurPopupView
{
    private const float WindowWidth = 1032f;
    private const float TitleHeight = 130f;
    private const float RingTop = 176f;
    private const float RingSize = 360f;
    private const float LevelTop = RingTop + RingSize + 72f;
    private const float LevelHeight = 74f;
    private const float HintTop = LevelTop + LevelHeight + 40f;
    private const float WindowHeight = HintTop + 40f;
    private const float RaysSize = 1700f;
    private const float BloomSize = 760f;

    protected override float BackdropShade => 0.45f;
    protected override float DimAlpha => 0.55f;

    private RectTransform _title;
    private ClubLevelRingView _ring;
    private TextMeshProUGUI _levelText;

    /// <summary>
    /// 화면 위에 덮을 창을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static ClubLevelUpPopupView Create(Transform parent)
    {
        return CreateClosed<ClubLevelUpPopupView>(parent, "ClubLevelUpPopup");
    }

    /// <summary>
    /// previousLevel 에서 지금 레벨까지 오른 것을 채워 연다
    /// </summary>
    public void Show(int previousLevel)
    {
        ClubLevelManager club = ClubLevelManager.Instance;

        if (club == null)
        {
            Debug.LogError("[ClubLevelUpPopupView]: ClubLevelManager 가 씬에 없습니다");
            return;
        }

        ClubLevelProgress progress = club.Progress;

        _ring.SetProgress(progress);
        _levelText.text = previousLevel + 1 < progress.Level
            ? $"구단 레벨 {previousLevel} → {progress.Level}"
            : $"구단 레벨 {progress.Level}";

        Open();
    }

    //제목 → 배지 순으로 나타난다
    protected override void PlayOpenEffect(RectTransform window)
    {
        UiEffects.Pop(_title, 0.6f, 0.32f);
        UiEffects.Pop(_ring.transform, 0.6f, 0.42f, 0.08f);
        UiEffects.Burst(_ring.Root, UiEffectKind.HomeRun);
    }

    //빛살 → 제목 → 배지 → 레벨 → 닫기 안내
    protected override RectTransform BuildWindow()
    {
        RectTransform window = PlaceCenter(UiBuilder.CreateRect(Root, "Window"), WindowWidth, WindowHeight);

        CelebrationLightView light = CelebrationLightView.Create(window, RaysSize, new Vector2(BloomSize, BloomSize),
            CelebrationLightView.RoundBloomSprite);
        PlaceTopCenter(light.Root, RingTop, RingSize, RingSize);

        TextMeshProUGUI title = CreateCenterLine(window, "Title", 92f, UiPalette.AccentGold, 0f, TitleHeight);
        title.text = "레벨 업!";
        title.fontStyle = FontStyles.Bold;
        _title = title.rectTransform;

        _ring = ClubLevelRingView.Bake(window, RingSize);
        PlaceTopCenter(_ring.Root, RingTop, RingSize, RingSize);

        _levelText = CreateCenterLine(window, "Level", 54f, UiPalette.Text1, LevelTop, LevelHeight);
        _levelText.fontStyle = FontStyles.Bold;

        TextMeshProUGUI hint = CreateCenterLine(window, "Hint", 26f, UiPalette.Text3, HintTop, 36f);
        hint.text = "화면을 누르면 닫힙니다";

        return window;
    }
}
