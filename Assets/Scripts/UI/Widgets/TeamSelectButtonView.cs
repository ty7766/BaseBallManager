using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 팀 선택 칸 하나. 팀 색이 살짝 밴 불투명 버튼 바탕 위에 왼쪽에서 칸 80% 까지 옅어지는 팀 색을 깔고, 엠블럼을 왼쪽 끝에 반쯤 걸쳐 흐리게 둔다.
/// 고르면 엠블럼이 제 색으로 또렷해진다. 경기 후 화면의 AWAY · HOME 탭도 이 칸을 쓴다
/// </summary>
public class TeamSelectButtonView : UiWidgetBehaviour
{
    //엠블럼 너비 중 버튼 안으로 들어오는 비율. 반보다 살짝 더 들어온다
    private const float EmblemVisibleRatio = 0.56f;
    private const float EmblemHeightRatio = 0.94f;
    //가로로 긴 엠블럼은 이 가로세로비까지만 넓히고 높이를 줄인다
    private const float EmblemMaxAspect = 1.45f;
    private const float LabelRightPadding = 34f;

    //흰색 저알파는 Linear 블렌딩에서 진한 팀 색에 묻힌다. 어둡게 눌러 얹어야 어디서나 위로 떠 보인다
    private static readonly Color EmblemTint = new Color(0.35f, 0.35f, 0.35f, 0.35f);
    //고르면 엠블럼 제 색을 그대로 띄운다. 흰 부분이 없는 엠블럼(LG)도 회색으로 누르지 않아야 또렷해진다
    private static readonly Color EmblemSelectedTint = new Color(1f, 1f, 1f, 0.75f);

    /// <summary>
    /// 칸의 버튼 (프리팹 인스턴스에서 핸들러를 다시 건다)
    /// </summary>
    public Button Button => _button;

    [SerializeField] private float _height;
    [SerializeField] private Button _button;
    [SerializeField] private Image _base;
    [SerializeField] private Image _tint;
    [SerializeField] private Image _emblem;
    [SerializeField] private Image _frame;
    [SerializeField] private TextMeshProUGUI _label;

    /// <summary>
    /// 칸을 만든다. 크기는 부모 기준 왼쪽 위 좌표로 Place 해서 쓴다
    /// </summary>
    public static TeamSelectButtonView Create(Transform parent, float height, float fontSize, UnityAction onClick)
    {
        TeamSelectButtonView view = CreateNode<TeamSelectButtonView>(parent, "TeamButton");
        Image shape = TeamColorBackdrop.Create(view.Root, out view._base, out view._tint);

        view._height = height;
        view._emblem = UiBuilder.CreateImage(shape.rectTransform, "TeamEmblem", EmblemTint);

        view._frame = UiBuilder.CreateImage(view.Root, "Frame", UiPalette.BgRow, UiSprites.ButtonNormal, Image.Type.Sliced);
        UiBuilder.Stretch(view._frame.rectTransform, 0f, 0f, 0f, 0f);

        view._label = UiBuilder.CreateText(view.Root, "TeamLabel", fontSize, UiPalette.Text1,
            TextAlignmentOptions.MidlineRight);
        UiBuilder.Stretch(view._label.rectTransform, 0f, 0f, LabelRightPadding, 0f);

        view._button = view.gameObject.AddComponent<Button>();
        view._button.targetGraphic = shape;
        view._button.transition = Selectable.Transition.None;
        view.gameObject.AddComponent<UiPressFeedback>();

        if (onClick != null)
            view._button.onClick.AddListener(onClick);

        return view;
    }

    /// <summary>
    /// 팀 이름 · 팀 색 · 엠블럼을 채운다. label 을 주면 팀 이름 대신 쓴다. 엠블럼 그림이 없으면 색과 글자만 보인다
    /// </summary>
    public void SetTeam(string teamName, string label = null)
    {
        _label.text = label ?? teamName;
        TeamColorBackdrop.Paint(_base, _tint, teamName);

        Sprite emblem = UiSprites.GetTeamEmblem(teamName);

        _emblem.sprite = emblem;
        _emblem.enabled = emblem != null;

        if (emblem != null)
            FitEmblem(emblem);
    }

    /// <summary>
    /// 선택 표시. 흰 테두리를 두르고 엠블럼을 제 색으로 띄운다
    /// </summary>
    public void SetSelected(bool selected)
    {
        _frame.color = selected ? UiPalette.ButtonPrimary : UiPalette.BgRow;
        _emblem.color = selected ? EmblemSelectedTint : EmblemTint;
    }

    //높이를 칸에 거의 맞추고 왼쪽 밖으로 밀어 너비의 EmblemVisibleRatio 만 보이게 한다
    private void FitEmblem(Sprite emblem)
    {
        float maxHeight = _height * EmblemHeightRatio;
        float aspect = emblem.rect.width / emblem.rect.height;
        float width = Mathf.Min(maxHeight * aspect, maxHeight * EmblemMaxAspect);
        float height = width / aspect;

        UiBuilder.Place(_emblem.rectTransform, -(1f - EmblemVisibleRatio) * width, (_height - height) * 0.5f,
            width, height);
    }
}
