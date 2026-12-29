using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 밝은 원판 위의 내 구단 로고. 검은 로고도 어두운 화면에서 보이도록 원판을 깐다.
/// 로고는 저장소에 없는 로컬 그림이라 프리팹에 넣지 않고 런타임에만 불러오며, 없으면 구단 문장을 대신 보인다
/// </summary>
public class TeamLogoBadgeView : UiWidgetBehaviour
{
    //원판 지름을 1 로 본 로고 크기
    private const float LogoRatio = 0.68f;

    [SerializeField] private Image _logo;

    /// <summary>
    /// 위젯을 조립한다. logoRaise 만큼 로고를 위로 올린다 (아래를 다른 것이 가릴 때). 위치는 호출부가 정한다
    /// </summary>
    public static TeamLogoBadgeView Bake(Transform parent, float diameter, float logoRaise = 0f)
    {
        TeamLogoBadgeView view = CreateNode<TeamLogoBadgeView>(parent, "TeamLogo");

        view.BuildWidget(diameter, logoRaise);

        return view;
    }

    /// <summary>
    /// 지금 내 구단의 로고로 바꾼다
    /// </summary>
    public void ShowPlayerTeam()
    {
        string teamName = PlayerDataManager.Instance == null ? null : PlayerDataManager.Instance.PlayerTeamName;
        Sprite logo = UiSprites.GetTeamLogo(teamName);

        _logo.sprite = logo != null ? logo : UiSprites.Get(UiSprites.IconClub);
        _logo.color = logo != null ? Color.white : UiPalette.BgPanel;
        TeamLogoSizing.Apply(_logo, logo != null ? teamName : null);
    }

    //밝은 원판 → 로고
    private void BuildWidget(float diameter, float logoRaise)
    {
        Root.sizeDelta = new Vector2(diameter, diameter);

        Image disc = UiBuilder.CreateImage(Root, "Disc", UiPalette.ButtonPrimary, UiSprites.Disc);
        UiBuilder.Stretch(disc.rectTransform, 0f, 0f, 0f, 0f);

        _logo = UiBuilder.CreateImage(Root, "Logo", UiPalette.BgPanel, UiSprites.IconClub);
        _logo.preserveAspect = true;

        RectTransform rect = _logo.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, logoRaise);
        rect.sizeDelta = new Vector2(diameter * LogoRatio, diameter * LogoRatio);
    }
}
