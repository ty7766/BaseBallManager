using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 로비 메뉴 칸 하나. 칸보다 큰 아이콘을 왼쪽 끝에 반쯤 걸쳐 흐리게 깔고, 이름은 왼쪽 아래에 둔다 (팀 선택 칸과 같은 짜임).
/// 주 칸(리그 입장)은 흰 채움에 굵은 글씨, 나머지는 바탕보다 한 단계 밝은 남색 채움. 리그 화면은 중계 그래픽 판과 같은 깎인 모양을 쓴다
/// </summary>
public class LobbyMenuTileView : UiWidgetBehaviour
{
    private const string IconResourcePrefix = "Lobby/Icons/icon_";
    //아이콘 크기 = 칸 높이 × 이 배수. 너비 중 칸 안으로 들어오는 비율
    private const float IconScale = 1.3f;
    private const float IconVisibleRatio = 0.6f;
    //바탕 붓질이 아주 살짝만 비치게 거의 불투명하게 깐다
    private const float FillAlpha = 0.92f;
    private const float DisabledAlpha = 0.45f;
    private const float LabelLeft = 28f;
    private const float LabelBottom = 18f;
    private const float BadgeSize = 28f;
    private const float BadgeInset = 22f;

    //선형 색 공간에서 흰색 저알파는 어두운 바탕 위로 생각보다 밝게 뜬다. 흰 채움 위 어두운 아이콘은 반대로 묻힌다
    private static readonly Color IconTint = new Color(1f, 1f, 1f, 0.05f);
    private static readonly Color PrimaryIconTint = new Color(0.04f, 0.07f, 0.11f, 0.3f);

    /// <summary>
    /// 칸의 버튼 (프리팹 인스턴스에서 핸들러를 다시 건다)
    /// </summary>
    public Button Button => _button;

    [SerializeField] private Button _button;
    [SerializeField] private CanvasGroup _group;
    //받을 것이 있음을 알리는 점. AddBadge 를 부른 칸에만 있다
    [SerializeField] private Image _badge;

    /// <summary>
    /// 칸을 만든다. 아이콘 크기를 칸 높이로 정하므로 크기를 함께 받고, 위치는 호출부가 정한다.
    /// cutShape 를 켜면 둥근 공용 버튼 대신 오른쪽 위 · 왼쪽 아래를 깎은 모양이 된다 (리그 화면)
    /// </summary>
    public static LobbyMenuTileView Create(Transform parent, string name, string label, string iconName,
        Vector2 size, float fontSize, bool primary, UnityAction onClick, bool cutShape = false)
    {
        LobbyMenuTileView view = CreateNode<LobbyMenuTileView>(parent, name);
        view.Root.sizeDelta = size;
        view._group = view.gameObject.AddComponent<CanvasGroup>();

        Image shape = UiBuilder.CreateShapeMask(view.Root, cutShape ? UiSprites.CutFill : UiSprites.ButtonPrimary);
        Image fill = UiBuilder.CreateImage(shape.rectTransform, "Fill",
            primary ? UiPalette.ButtonPrimary : UiPalette.WithAlpha(UiPalette.BgRow, FillAlpha));
        UiBuilder.Stretch(fill.rectTransform, 0f, 0f, 0f, 0f);

        CreateIcon(shape.rectTransform, iconName, size.y, primary);

        if (!primary)
        {
            Image frame = UiBuilder.CreateImage(view.Root, "Frame", UiPalette.LineBorder,
                cutShape ? UiSprites.CutOutline : UiSprites.ButtonNormal, Image.Type.Sliced);
            UiBuilder.Stretch(frame.rectTransform, 0f, 0f, 0f, 0f);
        }

        TextMeshProUGUI text = UiBuilder.CreateText(view.Root, "Label", fontSize,
            primary ? UiPalette.ButtonPrimaryText : UiPalette.Text1, TextAlignmentOptions.BottomLeft);
        UiBuilder.Stretch(text.rectTransform, LabelLeft, 0f, LabelLeft, LabelBottom);
        text.text = label;
        text.fontStyle = primary && !cutShape ? FontStyles.Bold : FontStyles.Normal;

        view._button = view.gameObject.AddComponent<Button>();
        view._button.targetGraphic = fill;
        view._button.transition = Selectable.Transition.None;
        view.gameObject.AddComponent<UiPressFeedback>();

        if (onClick != null)
            view._button.onClick.AddListener(onClick);

        return view;
    }

    /// <summary>
    /// 누를 수 있는지. 못 누르면 칸 전체를 흐리게 한다
    /// </summary>
    public void SetInteractable(bool interactable)
    {
        _button.interactable = interactable;
        _group.alpha = interactable ? 1f : DisabledAlpha;
    }

    /// <summary>
    /// 오른쪽 위에 빨간 알림 점을 단다 (조립할 때 한 번). 처음엔 꺼져 있다
    /// </summary>
    public void AddBadge()
    {
        _badge = UiBuilder.CreateImage(Root, "Badge", UiPalette.StateOut, UiSprites.Disc);

        RectTransform rect = _badge.rectTransform;

        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
        rect.anchoredPosition = new Vector2(-BadgeInset, -BadgeInset);
        rect.sizeDelta = new Vector2(BadgeSize, BadgeSize);
        _badge.enabled = false;
    }

    /// <summary>
    /// 알림 점을 켜고 끈다. 점을 달지 않은 칸이면 아무 일도 하지 않는다
    /// </summary>
    public void SetBadgeVisible(bool visible)
    {
        if (_badge != null)
            _badge.enabled = visible;
    }

    //칸 높이보다 크게, 왼쪽 밖으로 밀어 너비의 IconVisibleRatio 만 보이게 한다
    private static void CreateIcon(RectTransform shape, string iconName, float tileHeight, bool primary)
    {
        Image icon = UiBuilder.CreateImage(shape, "Icon", primary ? PrimaryIconTint : IconTint, IconResourcePrefix + iconName);

        if (icon.sprite == null)
        {
            Debug.LogError($"[LobbyMenuTileView]: 아이콘 '{iconName}' 이 없습니다");
            icon.enabled = false;
            return;
        }

        float size = tileHeight * IconScale;

        icon.preserveAspect = true;
        UiBuilder.Place(icon.rectTransform, -(1f - IconVisibleRatio) * size, (tileHeight - size) * 0.5f, size, size);
    }
}
