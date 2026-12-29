using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 중계 한 줄 칸. 헤더 · 타석 · 도루 세 모양을 부분 토글로 공유한다.
/// 한 칸이 여러 줄을 돌려 그리므로 그릴 때마다 앞 줄의 연출을 끊고 자리부터 다시 잡는다
/// </summary>
public class PlayLogRowView : UiWidgetBehaviour
{
    private const float SentenceSize = 38f;
    private const float HeaderSentenceSize = 32f;

    //한 타석 최대 득점은 만루 홈런 4점. 득점 배지 글자를 미리 만들어 둔다
    private static readonly string[] ScoreTexts = { string.Empty, "+1점", "+2점", "+3점", "+4점" };

    [SerializeField] private CanvasGroup _group;
    [SerializeField] private Image _background;
    [SerializeField] private Image _teamField;
    [SerializeField] private Image _inningChip;
    [SerializeField] private TextMeshProUGUI _inningText;
    [SerializeField] private TextMeshProUGUI _sentenceText;
    [SerializeField] private Image _scoreBadge;
    [SerializeField] private TextMeshProUGUI _scoreText;

    //진행 중인 등장 연출. 칸이 다른 줄로 넘어갈 때 끊어야 옛 자리로 끌려가지 않는다
    private UiTween _entranceTween;

    /// <summary>
    /// 위젯을 조립한다. 꺼진 채로 만들어진다 (프리팹 베이크 시점)
    /// </summary>
    public static PlayLogRowView Bake(Transform parent)
    {
        PlayLogRowView view = CreateNode<PlayLogRowView>(parent, "LogRow");

        view.BuildWidget();
        view.gameObject.SetActive(false);

        return view;
    }

    /// <summary>
    /// 항목 하나를 그린다. animate 면 새로 들어온 줄이라 등장 연출을 붙인다
    /// </summary>
    public void Show(in PlayLogEntry entry, bool animate)
    {
        StopEntrance();
        UiBuilder.PlaceRow(Root, entry.Top, entry.Height);
        gameObject.SetActive(true);

        switch (entry.Kind)
        {
            case PlayLogEntryKind.InningHeader:
                ShowInningHeader(entry, animate);
                break;
            case PlayLogEntryKind.Batter:
                ShowBatterLog(entry, animate);
                break;
            case PlayLogEntryKind.Steal:
                ShowStealLog(entry, animate);
                break;
        }
    }

    /// <summary>
    /// 화면 밖으로 나간 칸을 끈다
    /// </summary>
    public void Hide()
    {
        StopEntrance();
        gameObject.SetActive(false);
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget()
    {
        _group = gameObject.AddComponent<CanvasGroup>();

        _background = UiBuilder.CreateImage(Root, "Background", UiPalette.BgRow,
            UiSprites.RowNormal, Image.Type.Sliced);
        UiBuilder.Stretch(_background.rectTransform, 0f, 0f, 0f, 0f);

        _teamField = BroadcastPanel.CreateTeamField(Root, "TeamField", true, 1f);
        _teamField.gameObject.SetActive(false);

        _inningChip = UiBuilder.CreateImage(Root, "InningChip", UiPalette.LineBorder,
            UiSprites.LogInningChip, Image.Type.Sliced);
        UiBuilder.Place(_inningChip.rectTransform, 10f, 14f, 88f, 40f);

        _inningText = UiBuilder.CreateText(_inningChip.transform, "InningText", 26f,
            UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Stretch(_inningText.rectTransform, 0f, 0f, 0f, 0f);

        _sentenceText = UiBuilder.CreateText(Root, "Sentence", SentenceSize, UiPalette.LogNormal);
        UiBuilder.PlaceRow(_sentenceText.rectTransform, 12f, 44f, 0f);
        _sentenceText.rectTransform.offsetMin = new Vector2(112f, _sentenceText.rectTransform.offsetMin.y);
        _sentenceText.rectTransform.offsetMax = new Vector2(-160f, _sentenceText.rectTransform.offsetMax.y);

        _scoreBadge = UiBuilder.CreateImage(Root, "ScoreBadge", UiPalette.AccentGold,
            UiSprites.BadgeScore, Image.Type.Sliced);
        UiBuilder.PlaceRight(_scoreBadge.rectTransform, 12f, 14f, 136f, 40f);

        _scoreText = UiBuilder.CreateText(_scoreBadge.transform, "ScoreText", 28f,
            UiPalette.BgApp, TextAlignmentOptions.Center);
        UiBuilder.Stretch(_scoreText.rectTransform, 0f, 0f, 0f, 0f);
    }

    //이닝 구분 헤더 모양. 공격 팀 색이 왼쪽에서 옅어진다
    private void ShowInningHeader(in PlayLogEntry entry, bool animate)
    {
        _inningChip.gameObject.SetActive(false);
        _scoreBadge.gameObject.SetActive(false);

        _background.sprite = UiSprites.Get(UiSprites.LogInningHeader);
        _background.color = UiPalette.WithAlpha(UiPalette.LineHair, 0.9f);
        _teamField.gameObject.SetActive(true);
        BroadcastPanel.PaintTeamField(_teamField, entry.AttackTeamName);

        SetSentence(entry, HeaderSentenceSize);
        _sentenceText.fontStyle = FontStyles.Bold;

        if (animate)
            _entranceTween = UiEffects.SlideUp(Root, _group, 20f, 0.18f);
    }

    //타석 결과 모양. 득점이 있으면 금색 배지가 붙는다
    private void ShowBatterLog(in PlayLogEntry entry, bool animate)
    {
        ShowInningChip(entry.ChipText);
        SetSentence(entry, SentenceSize);

        bool hasScore = entry.RunsScored > 0;

        _background.sprite = UiSprites.Get(GetBackgroundSprite(entry.RunsScored, entry.IsHighlight));
        _background.color = GetBackgroundColor(entry.RunsScored, entry.IsHighlight);

        _scoreBadge.gameObject.SetActive(hasScore);

        if (hasScore)
            _scoreText.text = GetScoreText(entry.RunsScored);

        if (!animate)
            return;

        _entranceTween = UiEffects.SlideUp(Root, _group, 26f, 0.22f);

        if (entry.IsHighlight)
            UiEffects.Burst(Root, UiEffectKind.HomeRun);

        if (hasScore)
            UiEffects.Pop(_scoreBadge.transform, 0.75f, 0.24f);
    }

    //도루 결과 모양
    private void ShowStealLog(in PlayLogEntry entry, bool animate)
    {
        ShowInningChip(entry.ChipText);
        SetSentence(entry, SentenceSize);

        _background.sprite = UiSprites.Get(UiSprites.RowNormal);
        _background.color = UiPalette.WithAlpha(UiPalette.BgRow, 0.6f);

        _scoreBadge.gameObject.SetActive(false);

        if (!animate)
            return;

        _entranceTween = UiEffects.SlideUp(Root, _group, 22f, 0.2f);

        if (entry.IsHighlight)
            UiEffects.Burst(Root, UiEffectKind.Steal);
    }

    //이닝 칩은 공격 팀과 상관없이 같은 회색이다
    private void ShowInningChip(string chipText)
    {
        _teamField.gameObject.SetActive(false);
        _inningChip.gameObject.SetActive(true);
        _inningChip.color = UiPalette.LineBorder;
        _inningText.text = chipText;
    }

    //문장 글자 · 색 · 크기. 헤더와 일반 줄은 크기만 다르다
    private void SetSentence(in PlayLogEntry entry, float fontSize)
    {
        _sentenceText.text = entry.Sentence;
        _sentenceText.color = entry.SentenceColor;
        _sentenceText.fontSize = fontSize;
        _sentenceText.fontStyle = FontStyles.Normal;
    }

    //앞 줄의 등장 연출을 끊는다. 끊긴 순간의 반투명이 남지 않게 불투명으로 되돌린다
    private void StopEntrance()
    {
        UiAnimator.Cancel(_entranceTween);
        _entranceTween = null;
        _group.alpha = 1f;
    }

    //득점 배지 글자. 미리 만든 범위를 넘는 득점만 새로 만든다
    private static string GetScoreText(int runsScored)
    {
        return runsScored < ScoreTexts.Length ? ScoreTexts[runsScored] : $"+{runsScored}점";
    }

    //홈런 > 득점 > 일반 공격 순으로 줄 바탕 그림을 고른다
    private static string GetBackgroundSprite(int runsScored, bool isHomeRun)
    {
        if (isHomeRun)
            return UiSprites.LogRowHomeRun;

        return runsScored > 0 ? UiSprites.LogRowScore : UiSprites.LogRowOffense;
    }

    //줄 바탕 색. 홈런 · 득점은 금색을 옅게 깐다
    private static Color GetBackgroundColor(int runsScored, bool isHomeRun)
    {
        if (isHomeRun)
            return UiPalette.WithAlpha(UiPalette.AccentGold, 0.22f);

        return runsScored > 0
            ? UiPalette.WithAlpha(UiPalette.AccentGold, 0.12f)
            : UiPalette.WithAlpha(UiPalette.BgRow, 0.75f);
    }
}
