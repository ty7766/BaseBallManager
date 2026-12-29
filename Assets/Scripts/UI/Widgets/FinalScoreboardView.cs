using TMPro;
using UnityEngine;

/// <summary>
/// 경기 후 화면 맨 위 최종 점수 판. 경기 중 전광판과 같은 짜임에 가운데가 FINAL · 최종 점수 · 내 팀 승패다
/// </summary>
public class FinalScoreboardView : UiWidgetBehaviour
{
    /// <summary>
    /// 판 높이. 폭은 경기 중 전광판과 같다
    /// </summary>
    public const float BoardHeight = 272f;

    private const float FinalTop = 16f;
    private const float FinalHeight = 34f;
    private const float ScoreFontSize = 132f;
    private const float ScoreTop = 48f;
    private const float ScoreHeight = 140f;
    private const float ResultFontSize = 58f;
    private const float ResultTop = 188f;
    private const float ResultWidth = 300f;
    private const float ResultHeight = 68f;

    [SerializeField] private ScoreboardTeamSideView _awaySide;
    [SerializeField] private ScoreboardTeamSideView _homeSide;
    [SerializeField] private TextMeshProUGUI _awayScoreText;
    [SerializeField] private TextMeshProUGUI _homeScoreText;
    [SerializeField] private TextMeshProUGUI _resultText;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static FinalScoreboardView Bake(Transform parent)
    {
        FinalScoreboardView view = CreateNode<FinalScoreboardView>(parent, "FinalScoreboard");

        view.BuildWidget();

        return view;
    }

    /// <summary>
    /// 두 팀과 최종 점수, 내 팀 기준 승패를 채운다. 진 쪽 점수는 흐리다
    /// </summary>
    public void SetResult(BoxScore boxScore, string awayTeamName, string homeTeamName, bool isPlayerHome)
    {
        _awaySide.SetTeam(awayTeamName, !isPlayerHome);
        _homeSide.SetTeam(homeTeamName, isPlayerHome);
        SetScore(_awayScoreText, boxScore.AwayRuns, boxScore.HomeRuns);
        SetScore(_homeScoreText, boxScore.HomeRuns, boxScore.AwayRuns);

        int playerRuns = isPlayerHome ? boxScore.HomeRuns : boxScore.AwayRuns;
        int opponentRuns = isPlayerHome ? boxScore.AwayRuns : boxScore.HomeRuns;

        _resultText.text = GetResultLabel(playerRuns, opponentRuns);
        _resultText.color = GetResultColor(playerRuns, opponentRuns);

        PlayResultEffect(playerRuns > opponentRuns);
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget()
    {
        UiBuilder.Place(Root, 0f, 0f, ScoreboardView.BoardWidth, BoardHeight);

        RectTransform panel = BroadcastPanel.Create(Root, "Panel", true).rectTransform;
        float sideTop = (BoardHeight - ScoreboardTeamSideView.ContentHeight) * 0.5f;
        float center = ScoreboardView.BoardWidth * 0.5f;

        UiBuilder.Stretch(panel, 0f, 0f, 0f, 0f);

        _awaySide = ScoreboardTeamSideView.Bake(panel, true, sideTop);
        _homeSide = ScoreboardTeamSideView.Bake(panel, false, sideTop);

        TextMeshProUGUI finalLabel = UiBuilder.CreateLabel(panel, "FinalLabel", "FINAL", 28f, UiPalette.Text2, TextAlignmentOptions.Center);
        UiBuilder.Place(finalLabel.rectTransform, center - ResultWidth * 0.5f, FinalTop, ResultWidth, FinalHeight);

        _awayScoreText = BroadcastPanel.CreateNumber(panel, "AwayScore", ScoreFontSize, UiPalette.Text1, TextAlignmentOptions.MidlineRight);
        UiBuilder.Place(_awayScoreText.rectTransform, center - 220f, ScoreTop, 190f, ScoreHeight);

        TextMeshProUGUI colon = BroadcastPanel.CreateNumber(panel, "Colon", 70f, UiPalette.Text3, TextAlignmentOptions.Midline);
        UiBuilder.Place(colon.rectTransform, center - 30f, ScoreTop, 60f, ScoreHeight);
        colon.text = ":";

        _homeScoreText = BroadcastPanel.CreateNumber(panel, "HomeScore", ScoreFontSize, UiPalette.Text1, TextAlignmentOptions.MidlineLeft);
        UiBuilder.Place(_homeScoreText.rectTransform, center + 30f, ScoreTop, 190f, ScoreHeight);

        _resultText = BroadcastPanel.CreateNumber(panel, "Result", ResultFontSize, UiPalette.Text1);
        UiBuilder.Place(_resultText.rectTransform, center - ResultWidth * 0.5f, ResultTop, ResultWidth, ResultHeight);
    }

    //점수와 승패 글자가 튀어오르고, 이겼으면 파티클이 터진다
    private void PlayResultEffect(bool isWin)
    {
        UiEffects.Pop(_awayScoreText.transform, 0.78f, 0.36f);
        UiEffects.Pop(_homeScoreText.transform, 0.78f, 0.36f);
        UiEffects.Pop(_resultText.transform, 0.5f, 0.42f, 0.1f);

        if (!isWin)
            return;

        UiEffects.Flash(_resultText, UiPalette.Text1, 0.8f);
        UiEffects.Burst(_resultText.rectTransform, UiEffectKind.HomeRun);
    }

    //한 팀의 점수
    private static void SetScore(TextMeshProUGUI scoreText, int runs, int opponentRuns)
    {
        scoreText.text = NumberTexts.Get(runs);
        scoreText.color = runs >= opponentRuns ? UiPalette.Text1 : UiPalette.Text3;
    }

    //내 팀 기준 승 · 패 · 무 글자
    private static string GetResultLabel(int playerRuns, int opponentRuns)
    {
        if (playerRuns > opponentRuns)
            return "WIN";

        return playerRuns < opponentRuns ? "LOSE" : "DRAW";
    }

    //승은 금색, 패는 흐린 색
    private static Color GetResultColor(int playerRuns, int opponentRuns)
    {
        if (playerRuns > opponentRuns)
            return UiPalette.AccentGold;

        return playerRuns < opponentRuns ? UiPalette.Text3 : UiPalette.Text2;
    }
}
