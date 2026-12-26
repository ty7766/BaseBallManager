using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 구단 레벨 창. 닉네임 · 레벨 · 경험치를 보인다. 화면 아무 곳이나 누르면 닫힌다
/// </summary>
public class ClubLevelPopupView : BlurPopupView
{
    private const float WindowWidth = 880f;
    private const float Padding = 56f;
    private const float ContentWidth = WindowWidth - Padding * 2f;
    private const float RingTop = 56f;
    private const float RingSize = 220f;
    private const float HeadLeft = Padding + RingSize + 48f;
    private const float HeadWidth = WindowWidth - HeadLeft - Padding;
    private const float BarHeight = 16f;
    private const float HintTop = RingTop + RingSize + 60f;
    private const float HintHeight = 34f;
    private const float WindowHeight = HintTop + HintHeight + 34f;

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

        _ring.SetProgress(progress);
        _nicknameText.text = GetNickname();
        _levelText.text = $"구단 레벨 {progress.Level}";
        _expText.text = progress.IsMaxLevel ? "최고 레벨" : $"경험치 {progress.Exp:N0} / {progress.RequiredExp:N0}";
        _expBar.anchorMax = new Vector2(progress.Ratio, 1f);

        Open();
    }

    //창도 누름을 막지 않아 화면 전체가 닫기 버튼이다
    protected override RectTransform BuildWindow()
    {
        RectTransform panel = CreateCutWindow(WindowWidth, WindowHeight);
        panel.GetComponent<Image>().raycastTarget = false;

        BuildHead(panel);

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

    //닉네임을 아직 정하지 않은 옛 세이브면 구단 이름을 대신 적는다
    private static string GetNickname()
    {
        PlayerDataManager player = PlayerDataManager.Instance;

        if (player == null)
            return string.Empty;

        return player.Nickname.Length > 0 ? player.Nickname : player.PlayerTeamName;
    }
}
