using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 연속 경기 고리. 진행 중에는 끝낸 경기만큼 차오르고, 끝나면 승 · 무 · 패 비율로 나뉜 승률 고리가 된다
/// </summary>
public class ConsecutiveRingView : UiWidgetBehaviour
{
    /// <summary>
    /// 고리 지름
    /// </summary>
    public const float Diameter = 480f;

    private const float TrackAlpha = 0.1f;
    private const float CaptionFontSize = 32f;
    private const float MainFontSize = 116f;
    private const float SubFontSize = 34f;
    private const float ResultSeconds = 0.9f;

    /// <summary>
    /// 고리 칸마다의 색 (승 · 패 · 무 칸이 같은 색을 쓴다)
    /// </summary>
    public static readonly Color WinColor = UiPalette.AccentGold;
    public static readonly Color DrawColor = UiPalette.Text3;
    public static readonly Color LossColor = new Color(0.78f, 0.28f, 0.34f);

    //아래부터 패 · 무 · 승 순으로 겹쳐 그려, 위 고리가 덮지 않은 만큼만 아래 고리가 보인다
    [SerializeField] private Image _lossArc;
    [SerializeField] private Image _drawArc;
    [SerializeField] private Image _winArc;
    [SerializeField] private TextMeshProUGUI _captionText;
    [SerializeField] private TextMeshProUGUI _mainText;
    [SerializeField] private TextMeshProUGUI _subText;

    private UiTween _resultTween;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static ConsecutiveRingView Bake(Transform parent)
    {
        ConsecutiveRingView view = CreateNode<ConsecutiveRingView>(parent, "Ring");

        view.BuildWidget();

        return view;
    }

    /// <summary>
    /// 빈 고리로 되돌리고 치를 경기 수를 적는다
    /// </summary>
    public void BeginProgress(int gameCount)
    {
        Stop();

        _lossArc.fillAmount = 0f;
        _drawArc.fillAmount = 0f;
        _winArc.color = UiPalette.Text1;
        _captionText.text = string.Empty;
        _subText.text = $"/ {gameCount}경기";

        SetProgress(0, 0f);
    }

    /// <summary>
    /// 끝낸 경기 수와 고리 채움 (0 ~ 1)
    /// </summary>
    public void SetProgress(int playedCount, float ratio)
    {
        _winArc.fillAmount = ratio;
        _mainText.text = NumberTexts.Get(playedCount);
    }

    /// <summary>
    /// 승 · 무 · 패 순서로 고리를 한 바퀴 채우며 승률을 센다
    /// </summary>
    public void PlayResult(TeamRecord record)
    {
        Stop();

        float games = Mathf.Max(1, record.GamePlayedCount);
        float winShare = record.Wins / games;
        float drawEnd = (record.Wins + record.Draws) / games;

        _winArc.color = WinColor;
        _captionText.text = "승률";
        _subText.text = $"{record.Wins}승 {record.Losses}패 {record.Draws}무";

        _resultTween = UiAnimator.Play(ResultSeconds, t =>
        {
            _winArc.fillAmount = Mathf.Min(t, winShare);
            _drawArc.fillAmount = Mathf.Min(t, drawEnd);
            _lossArc.fillAmount = t;
            _mainText.text = (record.WinRate * t).ToString(".000", CultureInfo.InvariantCulture);
        }, null, UiEase.OutCubic);
    }

    /// <summary>
    /// 돌고 있는 연출을 끊는다 (화면을 떠날 때)
    /// </summary>
    public void Stop()
    {
        UiAnimator.Cancel(_resultTween);
        _resultTween = null;
    }

    //옅은 바탕 고리 → 패 → 무 → 승, 가운데 글자 세 줄
    private void BuildWidget()
    {
        Root.sizeDelta = new Vector2(Diameter, Diameter);

        Image track = UiBuilder.CreateImage(Root, "Track", UiPalette.WithAlpha(Color.white, TrackAlpha), UiSprites.ProgressRing);
        UiBuilder.Stretch(track.rectTransform, 0f, 0f, 0f, 0f);

        _lossArc = CreateArc("LossArc", LossColor);
        _drawArc = CreateArc("DrawArc", DrawColor);
        _winArc = CreateArc("WinArc", WinColor);

        _captionText = CreateLine("Caption", CaptionFontSize, 92f);
        _subText = CreateLine("Sub", SubFontSize, -88f);

        _mainText = BroadcastPanel.CreateNumber(Root, "Main", MainFontSize, UiPalette.Text1);
        PlaceCenterLine(_mainText.rectTransform, 4f, 140f);
    }

    //위에서 시작해 시계 방향으로 차는 고리 한 겹
    private Image CreateArc(string name, Color color)
    {
        Image arc = UiBuilder.CreateImage(Root, name, color, UiSprites.ProgressRing);
        UiBuilder.Stretch(arc.rectTransform, 0f, 0f, 0f, 0f);

        arc.type = Image.Type.Filled;
        arc.fillMethod = Image.FillMethod.Radial360;
        arc.fillOrigin = (int)Image.Origin360.Top;
        arc.fillClockwise = true;
        arc.fillAmount = 0f;

        return arc;
    }

    //고리 가운데 작은 글자 한 줄
    private TextMeshProUGUI CreateLine(string name, float fontSize, float offsetY)
    {
        TextMeshProUGUI line = UiBuilder.CreateText(Root, name, fontSize, UiPalette.Text2, TextAlignmentOptions.Center);
        PlaceCenterLine(line.rectTransform, offsetY, 48f);

        return line;
    }

    //고리 가운데 기준으로 세로만 옮겨 놓는다
    private static void PlaceCenterLine(RectTransform rect, float offsetY, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, offsetY);
        rect.sizeDelta = new Vector2(Diameter, height);
    }
}
