using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 라인업 상태 배지. 경기를 할 수 있으면 초록, 문제가 있으면 붉은 테두리로 까닭을 적는다.
/// 글자 길이에 맞춰 폭이 정해지고 오른쪽 끝은 고정이다
/// </summary>
public class LineUpStateBadgeView : UiWidgetBehaviour
{
    private const float BorderWidth = 3f;
    private const float DotSize = 18f;
    private const float SideInset = 22f;
    private const float TextLeft = SideInset + DotSize + 14f;
    private const float MaxWidth = 800f;

    [SerializeField] private Image _border;
    [SerializeField] private Image _dot;
    [SerializeField] private TextMeshProUGUI _text;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점). 위치 · 높이는 호출부가 정한다
    /// </summary>
    public static LineUpStateBadgeView Bake(Transform parent, string name)
    {
        LineUpStateBadgeView view = CreateNode<LineUpStateBadgeView>(parent, name);

        view.BuildWidget();

        return view;
    }

    /// <summary>
    /// 문제를 적는다. 빈 문자열이면 "라인업 완성"
    /// </summary>
    public void SetProblem(string problem)
    {
        bool isReady = problem.Length == 0;
        Color stateColor = isReady ? UiPalette.StatePitching : UiPalette.StateOut;

        _border.color = stateColor;
        _dot.color = stateColor;
        _text.text = isReady ? "라인업 완성" : problem;

        float width = Mathf.Min(TextLeft + _text.preferredWidth + SideInset, MaxWidth);

        Root.sizeDelta = new Vector2(width, Root.sizeDelta.y);
    }

    //상태 색 판 위에 테두리 두께만큼 작은 어두운 판을 얹어 테두리로 보이게 한다
    private void BuildWidget()
    {
        _border = UiBuilder.CreateImage(Root, "Border", UiPalette.StatePitching, UiSprites.CutFillSmall, Image.Type.Sliced);
        UiBuilder.Stretch(_border.rectTransform, 0f, 0f, 0f, 0f);

        Image fill = UiBuilder.CreateImage(Root, "Fill", UiPalette.BgPanel, UiSprites.CutFillSmall, Image.Type.Sliced);
        UiBuilder.Stretch(fill.rectTransform, BorderWidth, BorderWidth, BorderWidth, BorderWidth);

        _dot = UiBuilder.CreateImage(Root, "Dot", UiPalette.StatePitching, UiSprites.Disc);
        UiBuilder.PlaceMiddle(_dot.rectTransform, SideInset, 0f, DotSize, DotSize);

        _text = UiBuilder.CreateText(Root, "Text", 30f, UiPalette.Text1);
        UiBuilder.Stretch(_text.rectTransform, TextLeft, 0f, SideInset, 0f);
        _text.overflowMode = TextOverflowModes.Ellipsis;
    }
}
