using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 뽑기 로비의 큰 배너. 뽑기 종류 색으로 물든 무대(위 조명 · 카드 뒤 빛무리 · 무대 끝선 · 바닥 빛줄)가 배너 전체를 덮고,
/// 가운데 카드 뒤에서 빛살이 천천히 돈다. 그 위에 대표 카드 3장을 부채꼴로 세우고 아래에 배너 이름 · 설명 · 확정 띠 · 천장 상자를 얹는다.
/// 배너를 넘기는 일은 GachaBannerCarouselView 가 맡는다
/// </summary>
public class GachaBannerView : UiWidgetBehaviour
{
    /// <summary>
    /// 대표 카드 수
    /// </summary>
    public const int FeaturedCount = 3;

    /// <summary>
    /// 무대 끝선 높이 (배너 위쪽 기준). 넘김 화살표를 이 높이 양끝에 둔다
    /// </summary>
    public static float StageEdgeTop => CardsTop + CardHeight(CenterCardWidth) + StageEdgeGap;

    private const string ArtPath = "UI/Gacha/gacha_banner_art";
    private const string RaysPath = "UI/Gacha/gacha_banner_rays";
    private const string ShadePath = "UI/Gacha/gacha_banner_shade";
    //무대 그림은 배너 위에 붙인다. 배너가 그림보다 길면 아래는 그늘이 덮는다 (render_gacha_stage_art.py 와 짝)
    private const float ArtWidth = 1016f;
    private const float ArtHeight = 1800f;
    private const float ArtAlpha = 0.7f;
    //빛살은 가운데 카드 중심에서 돈다. 가장자리로 갈수록 0 이라 배너 어디서도 끊겨 보이지 않는다
    private const float RaysSize = 2800f;
    private const float RaysAlpha = 0.3f;
    private const float RaysSpinSpeed = 4f;
    private const float FrameAlpha = 0.75f;
    //대표 카드: 가운데 큰 카드 + 양옆 조금 작게 기울여 뒤에 둔다 (배너 위쪽 기준)
    private const float CenterCardWidth = 580f;
    private const float SideCardWidth = 400f;
    private const float SideCardOffsetX = 290f;
    private const float SideCardDrop = 100f;
    private const float SideCardTilt = 9f;
    private const float CardsTop = 130f;
    //무대 끝선은 가운데 카드 아래 이만큼에 그려져 있다 (render_gacha_stage_art.py)
    private const float StageEdgeGap = 40f;
    //아래 글자 받침
    private const float ShadeHeight = 560f;
    private const float TitleBottom = 156f;
    private const float SubtitleBottom = 108f;
    private const float BadgeBottom = 36f;
    private const float BadgeHeight = 58f;
    private const float BadgeWidth = 460f;
    private const float TextLeft = 40f;
    //천장 상자는 확정 띠 오른쪽에 붙는다
    private const float PityLeft = TextLeft + BadgeWidth + 16f;
    private const float PityWidth = ArtWidth - PityLeft - TextLeft;

    [SerializeField] private RawImage _art;
    [SerializeField] private RawImage _rays;
    [SerializeField] private Image _frame;
    [SerializeField] private Image _badge;
    [SerializeField] private TextMeshProUGUI _title;
    [SerializeField] private TextMeshProUGUI _subtitle;
    [SerializeField] private TextMeshProUGUI _badgeText;
    [SerializeField] private Image _pityBox;
    [SerializeField] private Image _pityFrame;
    [SerializeField] private TextMeshProUGUI _pityText;
    [SerializeField] private CardView[] _featured = new CardView[FeaturedCount];

    //카드 뒤 빛살을 천천히 돌린다 (배너가 보이는 동안만 돈다)
    private void Update()
    {
        _rays.rectTransform.localEulerAngles = new Vector3(0f, 0f, -Time.unscaledTime * RaysSpinSpeed);
    }

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점). 크기는 부모가 Stretch 로 정한다
    /// </summary>
    public static GachaBannerView Bake(Transform parent)
    {
        GachaBannerView view = CreateNode<GachaBannerView>(parent, "GachaBanner");

        view.BuildWidget();

        return view;
    }

    /// <summary>
    /// 배너 내용을 채운다. 대표 카드가 모자라면 남는 자리는 비운다
    /// </summary>
    public void SetBanner(string title, string subtitle, string badge, Color accent, IReadOnlyList<CardDisplayInfo> featured)
    {
        _title.text = title;
        _subtitle.text = subtitle;
        _badgeText.text = badge;
        _art.color = UiPalette.WithAlpha(accent, ArtAlpha);
        _rays.color = UiPalette.WithAlpha(accent, RaysAlpha);
        _frame.color = UiPalette.WithAlpha(accent, FrameAlpha);
        _badge.color = accent;
        _pityFrame.color = accent;

        for (int i = 0; i < _featured.Length; i++)
        {
            bool shown = i < featured.Count;

            _featured[i].Root.gameObject.SetActive(shown);

            if (shown)
                _featured[i].SetCard(featured[i]);
        }
    }

    /// <summary>
    /// 자팀 확정까지 남은 횟수 상자. 빈 글자면 상자를 숨긴다
    /// </summary>
    public void SetPity(string text)
    {
        _pityBox.gameObject.SetActive(!string.IsNullOrEmpty(text));
        _pityText.text = text;
    }

    //모양 마스크 안: 바탕 · 빛살 · 무늬 · 대표 카드 · 그늘 · 글자. 마스크 밖: 테두리
    private void BuildWidget()
    {
        Image shape = UiBuilder.CreateImage(Root, "Shape", UiPalette.BgPanel, UiSprites.ButtonPrimary, Image.Type.Sliced);
        UiBuilder.Stretch(shape.rectTransform, 0f, 0f, 0f, 0f);
        shape.raycastTarget = true;
        shape.gameObject.AddComponent<Mask>().showMaskGraphic = true;

        RectTransform content = shape.rectTransform;

        _rays = CreateRawImage(content, "Rays", RaysPath);
        _rays.rectTransform.anchorMin = _rays.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        _rays.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        _rays.rectTransform.anchoredPosition = new Vector2(0f, -(CardsTop + CardHeight(CenterCardWidth) * 0.5f));
        _rays.rectTransform.sizeDelta = new Vector2(RaysSize, RaysSize);

        _art = CreateRawImage(content, "Art", ArtPath);
        _art.rectTransform.anchorMin = _art.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        _art.rectTransform.pivot = new Vector2(0.5f, 1f);
        _art.rectTransform.anchoredPosition = Vector2.zero;
        _art.rectTransform.sizeDelta = new Vector2(ArtWidth, ArtHeight);

        BuildFeaturedCards(content);

        RawImage shade = CreateRawImage(content, "Shade", ShadePath);
        shade.color = UiPalette.BgApp;
        RectTransform shadeRect = shade.rectTransform;
        shadeRect.anchorMin = new Vector2(0f, 0f);
        shadeRect.anchorMax = new Vector2(1f, 0f);
        shadeRect.pivot = new Vector2(0.5f, 0f);
        shadeRect.offsetMin = Vector2.zero;
        shadeRect.offsetMax = new Vector2(0f, ShadeHeight);

        _title = CreateBottomText(content, "Title", 62f, UiPalette.Text1, TitleBottom, 76f);
        _title.fontStyle = FontStyles.Bold;
        _subtitle = CreateBottomText(content, "Subtitle", 30f, UiPalette.Text2, SubtitleBottom, 42f);

        _badge = UiBuilder.CreateImage(content, "Badge", Color.white, UiSprites.ButtonPrimary, Image.Type.Sliced);
        PlaceBottomLeft(_badge.rectTransform, TextLeft, BadgeBottom, BadgeWidth, BadgeHeight);
        _badgeText = UiBuilder.CreateText(_badge.transform, "Text", 28f, UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Stretch(_badgeText.rectTransform, 0f, 0f, 0f, 0f);
        _badgeText.fontStyle = FontStyles.Bold;

        BuildPityBox(content);

        _frame = UiBuilder.CreateImage(Root, "Frame", Color.white, UiSprites.ButtonNormal, Image.Type.Sliced);
        UiBuilder.Stretch(_frame.rectTransform, 0f, 0f, 0f, 0f);
    }

    //확정 띠 오른쪽의 천장 상자. 띠와 헷갈리지 않게 어두운 채움에 배너 색 테두리만 두른다
    private void BuildPityBox(RectTransform content)
    {
        _pityBox = UiBuilder.CreateImage(content, "PityBox", UiPalette.BgApp, UiSprites.ButtonPrimary, Image.Type.Sliced);
        PlaceBottomLeft(_pityBox.rectTransform, PityLeft, BadgeBottom, PityWidth, BadgeHeight);

        _pityFrame = UiBuilder.CreateImage(_pityBox.transform, "Frame", Color.white, UiSprites.ButtonNormal, Image.Type.Sliced);
        UiBuilder.Stretch(_pityFrame.rectTransform, 0f, 0f, 0f, 0f);

        _pityText = UiBuilder.CreateText(_pityBox.transform, "Text", 28f, UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Stretch(_pityText.rectTransform, 0f, 0f, 0f, 0f);
        _pityText.fontStyle = FontStyles.Bold;
    }

    //양옆을 먼저 만들어 가운데 카드 뒤에 깔리게 한다
    private void BuildFeaturedCards(RectTransform content)
    {
        RectTransform group = UiBuilder.CreateRect(content, "Featured");
        group.anchorMin = group.anchorMax = new Vector2(0.5f, 1f);
        group.pivot = new Vector2(0.5f, 1f);
        group.anchoredPosition = new Vector2(0f, -CardsTop);
        group.sizeDelta = new Vector2(CenterCardWidth, CardHeight(CenterCardWidth));

        _featured[1] = CreateFeaturedCard(group, SideCardWidth, -SideCardOffsetX, SideCardDrop, SideCardTilt);
        _featured[2] = CreateFeaturedCard(group, SideCardWidth, SideCardOffsetX, SideCardDrop, -SideCardTilt);
        _featured[0] = CreateFeaturedCard(group, CenterCardWidth, 0f, 0f, 0f);
    }

    //묶음 위쪽 가운데 기준 (가로 offsetX · 아래로 drop) 에 기울여 세운다. 대표 카드는 누를 수 없다
    private static CardView CreateFeaturedCard(RectTransform group, float width, float offsetX, float drop, float tilt)
    {
        CardView card = CardView.Bake(group, width, false);
        RectTransform rect = card.Root;
        float height = CardHeight(width);

        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(offsetX, -drop - height * 0.5f);
        rect.localEulerAngles = new Vector3(0f, 0f, tilt);
        rect.gameObject.SetActive(false);

        return card;
    }

    //텍스처 한 장을 그대로 까는 층
    private static RawImage CreateRawImage(RectTransform parent, string name, string texturePath)
    {
        RectTransform rect = UiBuilder.CreateRect(parent, name);
        RawImage image = rect.gameObject.AddComponent<RawImage>();

        image.texture = Resources.Load<Texture2D>(texturePath);
        image.raycastTarget = false;

        return image;
    }

    //배너 아래쪽 기준 글자 한 줄
    private static TextMeshProUGUI CreateBottomText(RectTransform parent, string name, float fontSize, Color color,
        float bottom, float height)
    {
        TextMeshProUGUI text = UiBuilder.CreateText(parent, name, fontSize, color, TextAlignmentOptions.MidlineLeft);

        PlaceBottomLeft(text.rectTransform, TextLeft, bottom, 900f, height);

        return text;
    }

    //배너 왼쪽 아래 기준 배치
    private static void PlaceBottomLeft(RectTransform rect, float left, float bottom, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.pivot = Vector2.zero;
        rect.anchoredPosition = new Vector2(left, bottom);
        rect.sizeDelta = new Vector2(width, height);
    }

    //카드 폭에 맞는 높이
    private static float CardHeight(float width)
    {
        return width * CardView.BaseHeight / CardView.BaseWidth;
    }
}
