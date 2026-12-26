using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 축하 창 뒤에서 천천히 도는 금빛 살과 번짐 (경기 MVP · 구단 레벨 업)
/// </summary>
public class CelebrationLightView : UiWidgetBehaviour
{
    /// <summary>
    /// 카드 뒤에 두는 카드 모양 번짐
    /// </summary>
    public const string CardBloomSprite = "Fx/card_bloom";

    /// <summary>
    /// 둥근 배지 뒤에 두는 원 모양 번짐. 가운데 원은 그림 폭의 절반이다
    /// </summary>
    public const string RoundBloomSprite = "Fx/round_bloom";

    private const string RaysPath = "UI/Gacha/gacha_banner_rays";
    private const float RaysAlpha = 0.55f;
    private const float RaysSpinSpeed = 6f;
    private const float BloomAlpha = 0.45f;

    [SerializeField] private RectTransform _rays;

    //켜져 있는 동안만 돈다
    private void Update()
    {
        _rays.localEulerAngles = new Vector3(0f, 0f, -Time.unscaledTime * RaysSpinSpeed);
    }

    /// <summary>
    /// 빛살 지름과 번짐 크기 · 그림으로 만든다. 둘 다 이 위젯 가운데에 놓이고, 위젯 위치는 호출부가 정한다
    /// </summary>
    public static CelebrationLightView Create(Transform parent, float raysSize, Vector2 bloomSize, string bloomSprite)
    {
        CelebrationLightView view = CreateNode<CelebrationLightView>(parent, "Light");

        view._rays = UiBuilder.CreateRect(view.Root, "Rays");
        PlaceCenter(view._rays, new Vector2(raysSize, raysSize));

        RawImage raysImage = view._rays.gameObject.AddComponent<RawImage>();
        raysImage.texture = Resources.Load<Texture2D>(RaysPath);
        raysImage.color = UiPalette.WithAlpha(UiPalette.AccentGold, RaysAlpha);
        raysImage.raycastTarget = false;

        Image bloom = UiBuilder.CreateImage(view.Root, "Bloom", UiPalette.WithAlpha(UiPalette.AccentGold, BloomAlpha), bloomSprite);
        PlaceCenter(bloom.rectTransform, bloomSize);

        return view;
    }

    //위젯 가운데에 놓는다
    private static void PlaceCenter(RectTransform rect, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
    }
}
