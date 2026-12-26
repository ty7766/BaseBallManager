using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 구단 레벨 창. 닉네임 · 레벨 · 경험치 아래에 지금 혜택과 다음 혜택을 적는다. 화면 아무 곳이나 누르면 닫힌다
/// </summary>
public class ClubLevelPopupView : BlurPopupView
{
    private const int PerkCount = 2;
    private const float WindowWidth = 880f;
    private const float Padding = 56f;
    private const float ContentWidth = WindowWidth - Padding * 2f;
    private const float RingTop = 56f;
    private const float RingSize = 220f;
    private const float HeadLeft = Padding + RingSize + 48f;
    private const float HeadWidth = WindowWidth - HeadLeft - Padding;
    private const float BarHeight = 16f;
    private const float PerkTop = RingTop + RingSize + 76f;
    private const float PerkHeaderHeight = 48f;
    private const float PerkRowHeight = 92f;
    private const float PerkNowLeft = 330f;
    private const float PerkNowWidth = 160f;
    private const float PerkNextLeft = PerkNowLeft + PerkNowWidth;
    private const float PerkNextWidth = ContentWidth - PerkNextLeft;
    private const float HintTop = PerkTop + PerkHeaderHeight + PerkRowHeight * PerkCount + 36f;
    private const float HintHeight = 34f;
    private const float WindowHeight = HintTop + HintHeight + 34f;

    private readonly TextMeshProUGUI[] _perkNowTexts = new TextMeshProUGUI[PerkCount];
    private readonly TextMeshProUGUI[] _perkNextTexts = new TextMeshProUGUI[PerkCount];

    private ClubLevelRingView _ring;
    private TextMeshProUGUI _nicknameText;
    private TextMeshProUGUI _levelText;
    private TextMeshProUGUI _expText;
    private RectTransform _expBar;

    /// <summary>
    /// 화면 위에 덮을 창을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static ClubLevelPopupView Create(Transform parent)
    {
        return CreateClosed<ClubLevelPopupView>(parent, "ClubLevelPopup");
    }

    /// <summary>
    /// 지금 닉네임 · 구단 레벨로 채워 연다
    /// </summary>
    public void Show()
    {
        ClubLevelManager club = ClubLevelManager.Instance;

        if (club == null)
        {
            Debug.LogError("[ClubLevelPopupView]: ClubLevelManager 가 씬에 없습니다");
            return;
        }

        ClubLevelProgress progress = club.Progress;
        int nextCapacityLevel = club.GetNextCapacityLevel(progress.Level);
        int nextStatLevel = club.GetNextStatLevel(progress.Level);

        _ring.SetProgress(progress);
        _nicknameText.text = GetNickname();
        _levelText.text = $"구단 레벨 {progress.Level}";
        _expText.text = progress.IsMaxLevel ? "최고 레벨" : $"경험치 {progress.Exp:N0} / {progress.RequiredExp:N0}";
        _expBar.anchorMax = new Vector2(progress.Ratio, 1f);

        _perkNowTexts[0].text = $"+{club.GetCapacityBonus(progress.Level)}장";
        _perkNextTexts[0].text = FormatNext(nextCapacityLevel, $"+{club.GetCapacityBonus(nextCapacityLevel)}장");
        _perkNowTexts[1].text = $"+{club.GetStatBonus(progress.Level)}";
        _perkNextTexts[1].text = FormatNext(nextStatLevel, $"+{club.GetStatBonus(nextStatLevel)}");

        Open();
    }

    //창도 누름을 막지 않아 화면 전체가 닫기 버튼이다
    protected override RectTransform BuildWindow()
    {
        RectTransform panel = CreateCutWindow(WindowWidth, WindowHeight);
        panel.GetComponent<Image>().raycastTarget = false;

        BuildHead(panel);
        BuildPerks(panel);

        TextMeshProUGUI hint = UiBuilder.CreateText(panel, "Hint", 24f, UiPalette.Text3, TextAlignmentOptions.Center);
        UiBuilder.Place(hint.rectTransform, Padding, HintTop, ContentWidth, HintHeight);
        hint.text = "화면을 누르면 닫힙니다";

        return panel;
    }

    //왼쪽 배지, 오른쪽에 닉네임 · 레벨 · 경험치 숫자 · 막대
    private void BuildHead(RectTransform panel)
    {
        _ring = ClubLevelRingView.Bake(panel, RingSize);
        UiBuilder.Place(_ring.Root, Padding, RingTop, RingSize, RingSize);

        _nicknameText = UiBuilder.CreateText(panel, "Nickname", 54f, UiPalette.Text1);
        _nicknameText.fontStyle = FontStyles.Bold;
        UiBuilder.Place(_nicknameText.rectTransform, HeadLeft, RingTop + 4f, HeadWidth, 72f);

        _levelText = UiBuilder.CreateText(panel, "Level", 36f, UiPalette.AccentGold);
        UiBuilder.Place(_levelText.rectTransform, HeadLeft, RingTop + 84f, HeadWidth, 48f);

        _expText = UiBuilder.CreateText(panel, "Exp", 30f, UiPalette.Text2);
        UiBuilder.Place(_expText.rectTransform, HeadLeft, RingTop + 136f, HeadWidth, 42f);

        Image track = UiBuilder.CreateImage(panel, "ExpTrack", UiPalette.BgRow);
        UiBuilder.Place(track.rectTransform, HeadLeft, RingTop + 190f, HeadWidth, BarHeight);

        Image bar = UiBuilder.CreateImage(track.transform, "ExpBar", UiPalette.AccentGold);
        UiBuilder.Stretch(bar.rectTransform, 0f, 0f, 0f, 0f);
        _expBar = bar.rectTransform;
    }

    //혜택마다 한 줄 — 이름 · 지금 · 다음
    private void BuildPerks(RectTransform panel)
    {
        RectTransform table = UiBuilder.CreateRect(panel, "Perks");
        UiBuilder.Place(table, Padding, PerkTop, ContentWidth, PerkHeaderHeight + PerkRowHeight * PerkCount);

        CreateCell(table, "Header", "혜택", 28f, UiPalette.Text3, 0f, 0f, PerkNowLeft, PerkHeaderHeight, TextAlignmentOptions.MidlineLeft);
        CreateCell(table, "HeaderNow", "지금", 28f, UiPalette.Text3, PerkNowLeft, 0f, PerkNowWidth, PerkHeaderHeight, TextAlignmentOptions.Center);
        CreateCell(table, "HeaderNext", "다음", 28f, UiPalette.Text3, PerkNextLeft, 0f, PerkNextWidth, PerkHeaderHeight, TextAlignmentOptions.MidlineRight);

        BuildPerkRow(table, 0, "카드 보유 한도");
        BuildPerkRow(table, 1, "라인업 능력치");
    }

    //혜택 한 줄. 위에 가는 선을 긋는다
    private void BuildPerkRow(RectTransform table, int index, string label)
    {
        float top = PerkHeaderHeight + PerkRowHeight * index;

        Image line = UiBuilder.CreateDivider(table, 0f, top, ContentWidth);
        line.color = UiPalette.LineBorder;

        CreateCell(table, "Label", label, 34f, UiPalette.Text1, 0f, top, PerkNowLeft, PerkRowHeight, TextAlignmentOptions.MidlineLeft);
        _perkNowTexts[index] = CreateCell(table, "Now", string.Empty, 38f, UiPalette.AccentGold, PerkNowLeft, top, PerkNowWidth, PerkRowHeight, TextAlignmentOptions.Center);
        _perkNowTexts[index].fontStyle = FontStyles.Bold;
        _perkNextTexts[index] = CreateCell(table, "Next", string.Empty, 32f, UiPalette.Text2, PerkNextLeft, top, PerkNextWidth, PerkRowHeight, TextAlignmentOptions.MidlineRight);
    }

    //표의 글자 한 칸
    private static TextMeshProUGUI CreateCell(RectTransform table, string name, string text, float fontSize, Color color,
        float x, float y, float width, float height, TextAlignmentOptions alignment)
    {
        TextMeshProUGUI cell = UiBuilder.CreateText(table, name, fontSize, color, alignment);
        UiBuilder.Place(cell.rectTransform, x, y, width, height);
        cell.text = text;

        return cell;
    }

    //닉네임을 아직 정하지 않은 옛 세이브면 구단 이름을 대신 적는다
    private static string GetNickname()
    {
        PlayerDataManager player = PlayerDataManager.Instance;

        if (player == null)
            return string.Empty;

        return player.Nickname.Length > 0 ? player.Nickname : player.PlayerTeamName;
    }

    //"15레벨에 +30장". 더 받을 것이 없으면 "모두 받음"
    private static string FormatNext(int level, string value)
    {
        return level == ClubLevelManager.NoLevel ? "모두 받음" : $"{level}레벨에 {value}";
    }
}
