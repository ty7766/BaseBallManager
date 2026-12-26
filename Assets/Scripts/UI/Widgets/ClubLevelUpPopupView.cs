using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 구단 레벨이 오른 것을 알리는 창. 도는 금빛 살 앞에 새 레벨 배지와 이번에 받은 혜택을 보인다. 아무 곳이나 누르면 닫힌다
/// </summary>
public class ClubLevelUpPopupView : BlurPopupView
{
    private const int MaxPerkRows = 2;
    private const float WindowWidth = 1032f;
    private const float TitleHeight = 130f;
    private const float RingTop = 176f;
    private const float RingSize = 360f;
    private const float LevelTop = RingTop + RingSize + 72f;
    private const float LevelHeight = 74f;
    private const float PerkTop = LevelTop + LevelHeight + 36f;
    private const float PerkWidth = 720f;
    private const float PerkHeight = 96f;
    private const float PerkGap = 14f;
    private const float HintTop = PerkTop + (PerkHeight + PerkGap) * MaxPerkRows + 26f;
    private const float WindowHeight = HintTop + 40f;
    private const float RaysSize = 1700f;
    private const float BloomSize = 760f;

    protected override float BackdropShade => 0.45f;
    protected override float DimAlpha => 0.55f;

    private readonly RectTransform[] _perkRows = new RectTransform[MaxPerkRows];
    private readonly TextMeshProUGUI[] _perkLabels = new TextMeshProUGUI[MaxPerkRows];
    private readonly TextMeshProUGUI[] _perkValues = new TextMeshProUGUI[MaxPerkRows];

    private RectTransform _title;
    private ClubLevelRingView _ring;
    private TextMeshProUGUI _levelText;
    private TextMeshProUGUI _nextText;
    private RectTransform _perks;
    private CanvasGroup _perksGroup;

    /// <summary>
    /// 화면 위에 덮을 창을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static ClubLevelUpPopupView Create(Transform parent)
    {
        return CreateClosed<ClubLevelUpPopupView>(parent, "ClubLevelUpPopup");
    }

    /// <summary>
    /// previousLevel 에서 지금 레벨까지 오르며 받은 혜택을 채워 연다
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
        int capacityGain = club.GetCapacityBonus(progress.Level) - club.GetCapacityBonus(previousLevel);
        int statGain = club.GetStatBonus(progress.Level) - club.GetStatBonus(previousLevel);
        int used = 0;

        if (capacityGain > 0)
            SetPerk(used++, "카드 보유 한도", $"+{capacityGain}장");

        if (statGain > 0)
            SetPerk(used++, "라인업 전원 능력치", $"+{statGain}");

        for (int i = 0; i < MaxPerkRows; i++)
            _perkRows[i].gameObject.SetActive(i < used);

        _ring.SetProgress(progress);
        _levelText.text = previousLevel + 1 < progress.Level
            ? $"구단 레벨 {previousLevel} → {progress.Level}"
            : $"구단 레벨 {progress.Level}";
        _nextText.text = used > 0 ? string.Empty : GetNextPerkText(club, progress.Level);

        Open();
    }

    //제목 → 배지 → 혜택 순으로 나타난다
    protected override void PlayOpenEffect(RectTransform window)
    {
        UiEffects.Pop(_title, 0.6f, 0.32f);
        UiEffects.Pop(_ring.transform, 0.6f, 0.42f, 0.08f);
        UiEffects.FadeIn(_perksGroup, 0.3f, 0.3f);
        UiEffects.Burst(_ring.Root, UiEffectKind.HomeRun);
    }

    //빛살 → 제목 → 배지 → 레벨 → 혜택 두 줄 → 닫기 안내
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

        BuildPerks(window);

        TextMeshProUGUI hint = CreateCenterLine(window, "Hint", 26f, UiPalette.Text3, HintTop, 36f);
        hint.text = "화면을 누르면 닫힙니다";

        return window;
    }

    //이번에 받은 혜택 줄들. 받은 것이 없으면 다음 혜택 안내가 그 자리에 뜬다
    private void BuildPerks(RectTransform window)
    {
        _perks = UiBuilder.CreateRect(window, "Perks");
        PlaceTopCenter(_perks, PerkTop, PerkWidth, (PerkHeight + PerkGap) * MaxPerkRows - PerkGap);
        _perksGroup = _perks.gameObject.AddComponent<CanvasGroup>();

        for (int i = 0; i < MaxPerkRows; i++)
        {
            Image row = BroadcastPanel.Create(_perks, "Perk");
            _perkRows[i] = UiBuilder.Place(row.rectTransform, 0f, i * (PerkHeight + PerkGap), PerkWidth, PerkHeight);

            _perkLabels[i] = UiBuilder.CreateText(row.transform, "Label", 36f, UiPalette.Text1, TextAlignmentOptions.MidlineLeft);
            UiBuilder.Stretch(_perkLabels[i].rectTransform, 40f, 0f, 220f, 0f);

            _perkValues[i] = UiBuilder.CreateText(row.transform, "Value", 44f, UiPalette.AccentGold, TextAlignmentOptions.MidlineRight);
            _perkValues[i].fontStyle = FontStyles.Bold;
            UiBuilder.Stretch(_perkValues[i].rectTransform, 460f, 0f, 40f, 0f);
        }

        _nextText = UiBuilder.CreateText(_perks, "Next", 32f, UiPalette.Text2, TextAlignmentOptions.Center);
        UiBuilder.Place(_nextText.rectTransform, 0f, 0f, PerkWidth, PerkHeight);
    }

    //혜택 한 줄을 채운다
    private void SetPerk(int index, string label, string value)
    {
        _perkLabels[index].text = label;
        _perkValues[index].text = value;
    }

    //가장 가까운 다음 혜택 한 줄. 모두 받았으면 빈 글자
    private static string GetNextPerkText(ClubLevelManager club, int level)
    {
        int capacityLevel = club.GetNextCapacityLevel(level);
        int statLevel = club.GetNextStatLevel(level);

        if (capacityLevel == ClubLevelManager.NoLevel && statLevel == ClubLevelManager.NoLevel)
            return string.Empty;

        bool capacityFirst = statLevel == ClubLevelManager.NoLevel
            || (capacityLevel != ClubLevelManager.NoLevel && capacityLevel <= statLevel);

        return capacityFirst
            ? $"{capacityLevel}레벨이 되면 카드 보유 한도가 늘어납니다"
            : $"{statLevel}레벨이 되면 라인업 전원의 능력치가 오릅니다";
    }
}
