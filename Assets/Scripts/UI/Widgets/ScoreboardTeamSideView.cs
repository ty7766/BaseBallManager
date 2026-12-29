using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 전광판 판의 한 팀 쪽 절반. 팀 색 면 · 반쯤 걸친 엠블럼 위에 로고 · 공격 표시, 아래 귀퉁이에 AWAY/HOME · MY TEAM · 팀 이름.
/// 경기 중 전광판과 경기 후 최종 점수 판이 함께 쓴다
/// </summary>
public class ScoreboardTeamSideView : UiWidgetBehaviour
{
    /// <summary>
    /// 로고 위에서 팀 이름 아래까지의 높이. 판이 이보다 높으면 호출부가 contentTop 으로 내린다
    /// </summary>
    public const float ContentHeight = 220f;

    private const float FieldRatio = 0.5f;
    private const float EdgeInset = 30f;
    private const float LogoSize = 92f;
    private const float LogoTop = 12f;
    private const float AttackTop = 38f;
    private const float TagTop = 110f;
    private const float TagHeight = 28f;
    private const float NameTop = 142f;

    [SerializeField] private bool _isAway;
    [SerializeField] private Image _field;
    [SerializeField] private Image _edgeEmblem;
    [SerializeField] private TeamEmblemView _logo;
    [SerializeField] private TextMeshProUGUI _attackTag;
    [SerializeField] private TextMeshProUGUI _myTeamTag;
    [SerializeField] private TextMeshProUGUI _nameText;

    /// <summary>
    /// 판 전체를 덮는 자리에 한 팀 쪽을 조립한다. 원정은 왼쪽, 홈은 오른쪽이다 (프리팹 베이크 시점)
    /// </summary>
    public static ScoreboardTeamSideView Bake(RectTransform panel, bool isAway, float contentTop = 0f)
    {
        ScoreboardTeamSideView view = CreateNode<ScoreboardTeamSideView>(panel, isAway ? "AwaySide" : "HomeSide");

        UiBuilder.Stretch(view.Root, 0f, 0f, 0f, 0f);
        view._isAway = isAway;
        view.BuildWidget(contentTop);

        return view;
    }

    /// <summary>
    /// 팀 이름 · 로고 · 팀 색과 내 팀 표식
    /// </summary>
    public void SetTeam(string teamName, bool isMyTeam)
    {
        _nameText.text = teamName;
        _logo.SetTeam(teamName);
        BroadcastPanel.PaintTeamField(_field, teamName);
        BroadcastPanel.PlaceEdgeEmblem(_edgeEmblem, teamName, _isAway);
        _myTeamTag.gameObject.SetActive(isMyTeam);
    }

    /// <summary>
    /// 로고 옆 공격 표시
    /// </summary>
    public void SetAttacking(bool attacking)
    {
        _attackTag.gameObject.SetActive(attacking);
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget(float contentTop)
    {
        TextAlignmentOptions align = _isAway ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.MidlineRight;

        _field = BroadcastPanel.CreateTeamField(Root, "TeamField", _isAway, FieldRatio);
        _edgeEmblem = BroadcastPanel.CreateEdgeEmblem(Root, "EdgeEmblem");

        _logo = TeamEmblemView.Bake(Root, LogoSize);
        PlaceFromEdge(_logo.Root, EdgeInset, contentTop + LogoTop, LogoSize, LogoSize);

        _attackTag = UiBuilder.CreateText(Root, "Attack", 28f, UiPalette.AccentGold, align);
        PlaceFromEdge(_attackTag.rectTransform, EdgeInset + LogoSize + 14f, contentTop + AttackTop, 100f, 40f);
        _attackTag.text = "공격";
        _attackTag.fontStyle = FontStyles.Bold;
        _attackTag.gameObject.SetActive(false);

        TextMeshProUGUI tag = UiBuilder.CreateLabel(Root, "SideTag", _isAway ? "AWAY" : "HOME", 22f, UiPalette.Text2, align);
        PlaceFromEdge(tag.rectTransform, EdgeInset + 2f, contentTop + TagTop, 96f, TagHeight);

        _myTeamTag = UiBuilder.CreateLabel(Root, "MyTeam", "MY TEAM", 22f, UiPalette.AccentGold, align);
        PlaceFromEdge(_myTeamTag.rectTransform, EdgeInset + 98f, contentTop + TagTop, 160f, TagHeight);
        _myTeamTag.gameObject.SetActive(false);

        _nameText = UiBuilder.CreateText(Root, "TeamName", 46f, UiPalette.Text1, align);
        PlaceFromEdge(_nameText.rectTransform, EdgeInset, contentTop + NameTop, 250f, 60f);
        _nameText.fontStyle = FontStyles.Bold;
    }

    //판 바깥쪽 변에서 안쪽으로 놓는다. 홈은 원정을 거울처럼 뒤집는다
    private void PlaceFromEdge(RectTransform rect, float inset, float y, float width, float height)
    {
        if (_isAway)
            UiBuilder.Place(rect, inset, y, width, height);
        else
            UiBuilder.PlaceRight(rect, inset, y, width, height);
    }
}
