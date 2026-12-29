using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 경기 중 화면 최상단 스코어보드 (명세 1-3 · 6-4 · 중계 그래픽 B안).
/// 양 끝 팀 색 면 · 반쯤 걸친 엠블럼 위에 로고, 팀 이름은 아래 귀퉁이, 가운데 이사만루 점수 아래 이닝
/// </summary>
public class ScoreboardView : UiWidgetBehaviour
{
    /// <summary>
    /// 스코어보드 크기 (화면 좌우 여백 24 안쪽)
    /// </summary>
    public const float BoardWidth = 1032f;
    public const float BoardHeight = ScoreboardTeamSideView.ContentHeight;

    private const float ScoreFontSize = 136f;
    private const float ScoreTop = 6f;
    private const float ScoreHeight = 142f;
    private const float InningFontSize = 46f;
    private const float InningTop = 150f;
    private const float InningWidth = 200f;
    private const float InningHeight = 56f;

    [SerializeField] private ScoreboardTeamSideView _awaySide;
    [SerializeField] private ScoreboardTeamSideView _homeSide;
    [SerializeField] private TextMeshProUGUI _awayScoreText;
    [SerializeField] private TextMeshProUGUI _homeScoreText;
    [SerializeField] private TextMeshProUGUI _inningText;

    //마지막으로 그린 점수,이닝 -> 바뀐 칸만 글자를 새로 쓰기
    private int _lastAwayScore = -1;
    private int _lastHomeScore = -1;
    private int _lastInning = -1;
    private bool _lastIsTopInning;
    private UiTween _awayFlashTween;
    private UiTween _homeFlashTween;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static ScoreboardView Bake(Transform parent)
    {
        ScoreboardView view = CreateNode<ScoreboardView>(parent, "Scoreboard");

        view.BuildWidget();

        return view;
    }

    /// <summary>
    /// 양 팀 이름 · 로고 · 팀 색과 내 팀 표식. 경기 시작 시 한 번만 호출한다
    /// </summary>
    public void SetTeams(string awayTeamName, string homeTeamName, bool isPlayerHome)
    {
        _awaySide.SetTeam(awayTeamName, !isPlayerHome);
        _homeSide.SetTeam(homeTeamName, isPlayerHome);

        _lastAwayScore = -1;
        _lastHomeScore = -1;
        _lastInning = -1;
    }

    /// <summary>
    /// 점수 · 이닝 · 공격 표시를 현재 상태로 갱신한다
    /// </summary>
    public void Refresh(GameState state)
    {
        if (state == null)
            return;

        RefreshScore(_awayScoreText, state.AwayScore, state.HomeScore, ref _lastAwayScore, ref _awayFlashTween);
        RefreshScore(_homeScoreText, state.HomeScore, state.AwayScore, ref _lastHomeScore, ref _homeFlashTween);
        RefreshInning(state);

        _awaySide.SetAttacking(state.IsTopInning);
        _homeSide.SetAttacking(!state.IsTopInning);
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget()
    {
        UiBuilder.Place(Root, 0f, 0f, BoardWidth, BoardHeight);

        Image panel = BroadcastPanel.Create(Root, "Panel", true);
        RectTransform rect = panel.rectTransform;

        UiBuilder.Stretch(rect, 0f, 0f, 0f, 0f);

        _awaySide = ScoreboardTeamSideView.Bake(rect, true);
        _homeSide = ScoreboardTeamSideView.Bake(rect, false);

        float center = BoardWidth * 0.5f;

        _awayScoreText = BroadcastPanel.CreateNumber(rect, "AwayScore", ScoreFontSize, UiPalette.Text1, TextAlignmentOptions.MidlineRight);
        UiBuilder.Place(_awayScoreText.rectTransform, center - 220f, ScoreTop, 190f, ScoreHeight);

        TextMeshProUGUI colon = BroadcastPanel.CreateNumber(rect, "Colon", 70f, UiPalette.Text3, TextAlignmentOptions.Midline);
        UiBuilder.Place(colon.rectTransform, center - 30f, ScoreTop, 60f, ScoreHeight);
        colon.text = ":";

        _homeScoreText = BroadcastPanel.CreateNumber(rect, "HomeScore", ScoreFontSize, UiPalette.Text1, TextAlignmentOptions.MidlineLeft);
        UiBuilder.Place(_homeScoreText.rectTransform, center + 30f, ScoreTop, 190f, ScoreHeight);

        _inningText = BroadcastPanel.CreateNumber(rect, "Inning", InningFontSize, UiPalette.Text2);
        UiBuilder.Place(_inningText.rectTransform, center - InningWidth * 0.5f, InningTop, InningWidth, InningHeight);
    }

    //이기고 있으면 밝은 글자, 지고 있으면 흐린 글자. 점수가 바뀐 쪽만 글자를 새로 쓴다.
    //번쩍임은 시작할 때의 색으로 돌아오므로 앞 번쩍임을 끊고 새 색을 칠한 뒤에 시작한다
    private static void RefreshScore(TextMeshProUGUI scoreText, int score, int opponentScore,
        ref int lastScore, ref UiTween flashTween)
    {
        bool isChanged = score != lastScore;
        bool isScored = lastScore >= 0 && score > lastScore;

        if (isChanged)
            UiAnimator.Cancel(flashTween);

        scoreText.color = score >= opponentScore ? UiPalette.Text1 : UiPalette.Text3;

        if (!isChanged)
            return;

        lastScore = score;
        scoreText.text = score.ToString();

        if (isScored)
            flashTween = PlayScoreEffect(scoreText);
    }

    //초, 말이 바뀔 때만 이닝 글자를 새로 쓴다
    private void RefreshInning(GameState state)
    {
        if (state.Inning == _lastInning && state.IsTopInning == _lastIsTopInning)
            return;

        _lastInning = state.Inning;
        _lastIsTopInning = state.IsTopInning;
        _inningText.text = PlayLogTextProvider.GetInningChipText(state.Inning, state.IsTopInning);
    }

    //점수가 오른 쪽만 튀어오르고 금색으로 번쩍이며 빛이 터진다. 돌려주는 값은 번쩍임
    private static UiTween PlayScoreEffect(TextMeshProUGUI scoreText)
    {
        UiEffects.Pop(scoreText.transform, 0.84f, 0.26f);
        UiEffects.Burst(scoreText.rectTransform, UiEffectKind.Score);

        return UiEffects.Flash(scoreText, UiPalette.AccentGold, 0.4f);
    }
}
