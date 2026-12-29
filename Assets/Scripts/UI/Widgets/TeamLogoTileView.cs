using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 팀 로고 칸 하나 (골든글러브 팀 지정 · 카드 필터). 팀 선택 칸처럼 칸보다 큰 로고를 왼쪽 밖으로 밀어 왼쪽 반에 일부만 보이고,
/// 그 뒤에 왼쪽부터 옅어지는 팀 색, 오른쪽 아래에 팀 이름. 로고마다 그림 여백 · 비율이 달라 눈에 보이는 부분의 넓이를 맞춘다
/// </summary>
public class TeamLogoTileView : UiWidgetBehaviour
{
    private const float LabelFontSize = 26f;
    private const float LabelRight = 14f;
    private const float LabelBottom = 8f;
    private const float LabelHeight = 36f;
    //로고 너비 중 칸 안으로 들어오는 비율. 나머지는 왼쪽 밖으로 잘린다
    private const float LogoVisibleRatio = 0.68f;
    //세로로 긴 로고도 위아래가 많이 잘리지 않게 하는 높이 한계 (칸 높이 비율)
    private const float LogoMaxHeightRatio = 1.12f;
    private const float LogoShadowOffset = 2.5f;
    private const float LogoShadowAlpha = 0.55f;

    /// <summary>
    /// 누르는 버튼. 프리팹에서 깨어난 화면이 핸들러를 다시 걸 때 쓴다
    /// </summary>
    public Button Button => _button;

    [SerializeField] private string _teamName;
    [SerializeField] private float _height;
    [SerializeField] private float _logoSize;
    [SerializeField] private Button _button;
    [SerializeField] private Image _logo;
    [SerializeField] private Image _frame;
    [SerializeField] private TextMeshProUGUI _label;

    /// <summary>
    /// 칸을 만들어 부모 왼쪽 위 기준 자리에 놓는다. logoSize 는 팀별 배율을 걸기 전 로고의 긴 변
    /// </summary>
    public static TeamLogoTileView Create(Transform parent, string teamName, Rect place, float logoSize, UnityAction onClick)
    {
        TeamLogoTileView view = CreateNode<TeamLogoTileView>(parent, "Team");

        view._teamName = teamName;
        view._height = place.height;
        view._logoSize = logoSize;
        UiBuilder.Place(view.Root, place.x, place.y, place.width, place.height);
        view.BuildWidget(place.width, onClick);

        return view;
    }

    /// <summary>
    /// 로고를 불러 붙인다. 로고는 공개 저장소에 없는 로컬 파일이라 프리팹이 참조하지 않게 실행 중에 넣는다
    /// </summary>
    public void LoadLogo()
    {
        if (_logo.sprite != null)
            return;

        Sprite logo = UiSprites.GetTeamLogo(_teamName);

        _logo.sprite = logo;
        _logo.enabled = logo != null;

        if (logo != null)
            FitLogo(logo);
    }

    /// <summary>
    /// 선택 표시. 고르면 테두리와 이름이 accent 색으로 바뀐다
    /// </summary>
    public void SetSelected(bool selected, Color accent)
    {
        _frame.color = selected ? accent : UiPalette.LineBorder;
        _label.color = selected ? accent : UiPalette.Text2;
    }

    //팀 색 바탕 · 로고 · 테두리 · 이름 · 버튼
    private void BuildWidget(float width, UnityAction onClick)
    {
        Image shape = TeamColorBackdrop.Create(Root, out Image baseFill, out Image tint);

        TeamColorBackdrop.PaintLogoTile(baseFill, tint, _teamName);

        _logo = UiBuilder.CreateImage(shape.rectTransform, "Logo", Color.white);
        _logo.enabled = false;

        Shadow shadow = _logo.gameObject.AddComponent<Shadow>();

        shadow.effectColor = UiPalette.WithAlpha(Color.black, LogoShadowAlpha);
        shadow.effectDistance = new Vector2(LogoShadowOffset, -LogoShadowOffset);

        _frame = UiBuilder.CreateImage(Root, "Frame", UiPalette.LineBorder, UiSprites.ButtonNormal, Image.Type.Sliced);
        UiBuilder.Stretch(_frame.rectTransform, 0f, 0f, 0f, 0f);

        _label = UiBuilder.CreateText(Root, "TeamLabel", LabelFontSize, UiPalette.Text2, TextAlignmentOptions.MidlineRight);
        UiBuilder.Place(_label.rectTransform, 0f, _height - LabelBottom - LabelHeight, width - LabelRight, LabelHeight);
        _label.text = _teamName;

        _button = gameObject.AddComponent<Button>();
        _button.targetGraphic = shape;
        _button.transition = Selectable.Transition.None;
        gameObject.AddComponent<UiPressFeedback>();

        if (onClick != null)
            _button.onClick.AddListener(onClick);
    }

    //그림 여백을 뺀 부분을 팀별 배율에 맞춰 키우고, 왼쪽 밖으로 밀어 너비의 LogoVisibleRatio 만 보이게 한다
    private void FitLogo(Sprite logo)
    {
        Rect visible = GetVisibleRect(logo);
        float longSide = _logoSize * TeamLogoSizing.GetScale(_teamName);
        float scale = Mathf.Min(longSide / Mathf.Max(visible.width, visible.height), _height * LogoMaxHeightRatio / visible.height);
        Vector2 size = logo.rect.size * scale;
        float left = -(visible.xMin + visible.width * (1f - LogoVisibleRatio)) * scale;
        float top = _height * 0.5f - (size.y - visible.center.y * scale);

        UiBuilder.Place(_logo.rectTransform, left, top, size.x, size.y);
    }

    //그림에서 투명 여백을 뺀 부분 (왼쪽 아래 기준 픽셀). 텍스처를 읽지 않고 윤곽 메시의 꼭짓점으로 구한다
    private static Rect GetVisibleRect(Sprite logo)
    {
        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);

        foreach (Vector2 vertex in logo.vertices)
        {
            Vector2 pixel = vertex * logo.pixelsPerUnit + logo.pivot;

            min = Vector2.Min(min, pixel);
            max = Vector2.Max(max, pixel);
        }

        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }
}
