using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 이긴 경기의 MVP 를 알리는 팝업. 도는 금빛 살 앞에 선수 카드와 그 경기 기록 네 칸을 보인다. 아무 곳이나 누르면 닫힌다
/// </summary>
public class GameMvpPopupView : BlurPopupView
{
    private const int StatCount = 4;
    private const string CrownSprite = "Lobby/Icons/icon_postseason";
    private const float WindowWidth = 1032f;
    private const float WindowHeight = 1330f;
    private const float CrownSize = 88f;
    private const float TitleTop = 84f;
    private const float TitleHeight = 120f;
    private const float CardTop = 232f;
    private const float CardWidth = 480f;
    private const float CardHeight = CardWidth * CardView.BaseHeight / CardView.BaseWidth;
    private const float NameTop = CardTop + CardHeight + 32f;
    private const float TeamTop = NameTop + 66f;
    private const float StatTop = TeamTop + 66f;
    private const float StatWidth = 216f;
    private const float StatHeight = 132f;
    private const float StatGap = 16f;
    private const float HintTop = StatTop + StatHeight + 40f;
    private const float RaysSize = 1900f;
    //번짐 그림은 가장자리가 흐려 카드보다 크게 깔아야 테두리 밖으로 비친다
    private const float BloomScale = 1.65f;

    protected override float BackdropShade => 0.45f;
    protected override float DimAlpha => 0.55f;

    private readonly TextMeshProUGUI[] _statValues = new TextMeshProUGUI[StatCount];
    private readonly TextMeshProUGUI[] _statLabels = new TextMeshProUGUI[StatCount];

    private RectTransform _title;
    private CardView _card;
    private TextMeshProUGUI _nameText;
    private TextMeshProUGUI _teamText;
    private RectTransform _stats;
    private CanvasGroup _statsGroup;

    /// <summary>
    /// 화면 위에 덮을 MVP 창을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static GameMvpPopupView Create(Transform parent)
    {
        return CreateClosed<GameMvpPopupView>(parent, "GameMvpPopup");
    }

    /// <summary>
    /// MVP 카드와 경기 기록을 채워 연다. 보유 카드에서 찾지 못하면 열지 않는다
    /// </summary>
    public void Show(GameMvp mvp)
    {
        if (mvp == null)
            return;

        if (!CardDisplayInfo.TryCreate(mvp.InstanceId, out CardDisplayInfo info))
        {
            Debug.LogError($"[GameMvpPopupView]: MVP 카드(보유 번호 {mvp.InstanceId})를 찾지 못했습니다");
            return;
        }

        _card.SetCard(info);
        _nameText.text = PlayerLabelFormat.NameWithSmallYear(info.Name, info.Year);
        _teamText.text = $"{info.TeamName} · {info.Position}";

        if (mvp.IsHitter)
            FillHitter(mvp.Hitter);
        else
            FillPitcher(mvp.Pitcher);

        Open();
    }

    //제목 → 카드 → 기록 순으로 나타나고 카드 위로 광택이 한 번 지나간다
    protected override void PlayOpenEffect(RectTransform window)
    {
        UiEffects.Pop(_title, 0.6f, 0.32f);
        UiEffects.Pop(_card.Root, 0.7f, 0.42f, 0.06f);
        UiEffects.FadeIn(_statsGroup, 0.3f, 0.28f);
        UiEffects.Burst(_card.Root, UiEffectKind.HomeRun);
        _card.PlayGloss(0.7f, 0.45f, 0.5f);
    }

    //빛살 · 번짐 → 왕관 · MVP → 카드 → 이름 · 팀 → 기록 네 칸 → 닫기 안내
    protected override RectTransform BuildWindow()
    {
        RectTransform window = PlaceCenter(UiBuilder.CreateRect(Root, "Window"), WindowWidth, WindowHeight);

        CelebrationLightView light = CelebrationLightView.Create(window, RaysSize, new Vector2(CardWidth, CardHeight) * BloomScale,
            CelebrationLightView.CardBloomSprite);
        PlaceTopCenter(light.Root, CardTop, CardWidth, CardHeight);

        BuildTitle(window);

        _card = CardView.Bake(window, CardWidth, false);
        PlaceTopCenter(_card.Root, CardTop, CardWidth, CardHeight);
        _card.SetClickHandler(Close);

        _nameText = CreateCenterLine(window, "Name", 50f, UiPalette.Text1, NameTop, 64f);
        _teamText = CreateCenterLine(window, "Team", 32f, UiPalette.Text2, TeamTop, 44f);

        BuildStats(window);

        TextMeshProUGUI hint = CreateCenterLine(window, "Hint", 26f, UiPalette.Text3, HintTop, 36f);
        hint.text = "화면을 누르면 닫힙니다";

        return window;
    }

    //왕관 아래 큰 MVP 글자
    private void BuildTitle(RectTransform window)
    {
        _title = UiBuilder.CreateRect(window, "TitleGroup");
        PlaceTopCenter(_title, 0f, WindowWidth, TitleTop + TitleHeight);

        Image crown = UiBuilder.CreateImage(_title, "Crown", UiPalette.AccentGold, CrownSprite);
        crown.preserveAspect = true;
        PlaceTopCenter(crown.rectTransform, 0f, CrownSize, CrownSize);

        TextMeshProUGUI label = BroadcastPanel.CreateNumber(_title, "TitleText", 112f, UiPalette.AccentGold);
        PlaceTopCenter(label.rectTransform, TitleTop, WindowWidth, TitleHeight);
        label.text = "MVP";
        label.characterSpacing = 6f;
    }

    //그 경기 기록 네 칸 (큰 숫자 + 이름)
    private void BuildStats(RectTransform window)
    {
        float width = StatWidth * StatCount + StatGap * (StatCount - 1);

        _stats = UiBuilder.CreateRect(window, "Stats");
        PlaceTopCenter(_stats, StatTop, width, StatHeight);
        _statsGroup = _stats.gameObject.AddComponent<CanvasGroup>();

        for (int i = 0; i < StatCount; i++)
        {
            Image cell = BroadcastPanel.Create(_stats, "Stat");
            UiBuilder.Place(cell.rectTransform, i * (StatWidth + StatGap), 0f, StatWidth, StatHeight);

            _statValues[i] = BroadcastPanel.CreateNumber(cell.transform, "Value", 54f, UiPalette.Text1);
            UiBuilder.Place(_statValues[i].rectTransform, 0f, 16f, StatWidth, 62f);

            _statLabels[i] = UiBuilder.CreateText(cell.transform, "Label", 26f, UiPalette.Text2, TextAlignmentOptions.Center);
            UiBuilder.Place(_statLabels[i].rectTransform, 0f, 80f, StatWidth, 36f);
        }
    }

    //타자 기록: 안타/타수 · 홈런 · 타점 · 득점
    private void FillHitter(HitterGameStats stats)
    {
        SetStat(0, "안타 / 타수", $"{stats.Hits}/{stats.AtBats}");
        SetStat(1, "홈런", NumberTexts.Get(stats.HomeRuns));
        SetStat(2, "타점", NumberTexts.Get(stats.RunsBattedIn));
        SetStat(3, "득점", NumberTexts.Get(stats.Runs));
    }

    //투수 기록: 이닝 · 실점 · 탈삼진 · 피안타
    private void FillPitcher(PitcherGameStats stats)
    {
        SetStat(0, "이닝", stats.GetInningsPitchedText());
        SetStat(1, "실점", NumberTexts.Get(stats.RunsAllowed));
        SetStat(2, "탈삼진", NumberTexts.Get(stats.StrikeOuts));
        SetStat(3, "피안타", NumberTexts.Get(stats.HitsAllowed));
    }

    //기록 한 칸
    private void SetStat(int index, string label, string value)
    {
        _statLabels[index].text = label;
        _statValues[index].text = value;
    }
}
