using UnityEngine;

/// <summary>
/// 카드 셰이더 머티리얼. Resources 의 원본을 스타일마다 한 번만 복제해 색을 넣어 둔다.
/// 같은 스타일 카드끼리 머티리얼을 나눠 써서 카드 수만큼 늘지 않는다
/// </summary>
public static class CardMaterials
{
    private const string MaterialRoot = "UI/Materials/";
    //사진 뒤 그림자 진하기 (시안 값)
    private const float ShadowAlpha = 0.8f;

    private static readonly int RimColorId = Shader.PropertyToID("_RimColor");
    private static readonly int RimStrengthId = Shader.PropertyToID("_RimStrength");
    private static readonly int GradeColorId = Shader.PropertyToID("_GradeColor");
    private static readonly int ShadowColorId = Shader.PropertyToID("_ShadowColor");
    private static readonly int GlowColorId = Shader.PropertyToID("_GlowColor");
    private static readonly int HoloAmountId = Shader.PropertyToID("_HoloAmount");
    private static readonly int HoloScaleId = Shader.PropertyToID("_HoloScale");
    private static readonly int SweepId = Shader.PropertyToID("_Sweep");
    private static readonly int PhotoRectId = Shader.PropertyToID("_PhotoRect");
    private static readonly int GrayscaleId = Shader.PropertyToID("_Grayscale");

    //카드 전체 칸 안에서 사진 칸이 차지하는 uv (아래에서부터). 사진이 카드보다 커서 0 ~ 1 을 넘는다
    private static readonly Vector4 PhotoRectUv = new Vector4(CardView.PhotoLeft / CardView.BaseWidth,
        (CardView.BaseHeight - CardView.PhotoTop - CardView.PhotoHeight) / CardView.BaseHeight,
        CardView.PhotoWidth / CardView.BaseWidth, CardView.PhotoHeight / CardView.BaseHeight);

    private static readonly Material[] Photos = new Material[CardStyle.Count];
    private static readonly Material[] GrayPhotos = new Material[CardStyle.Count];
    private static readonly Material[] Holos = new Material[CardStyle.Count];
    private static Material _shine;
    private static Material _gloss;
    private static Material _gray;

    /// <summary>
    /// 광택 띠. 화면 좌표로 계산하므로 모든 카드가 하나를 쓴다
    /// </summary>
    public static Material Shine
    {
        get
        {
            if (_shine == null)
                _shine = Clone("CardShine");

            return _shine;
        }
    }

    /// <summary>
    /// 제작 연출 때 카드를 한 번 훑는 굵은 광택. 시간 대신 SetGlossSweep 이 정한 자리에 띠를 그린다
    /// </summary>
    public static Material Gloss
    {
        get
        {
            if (_gloss == null)
                _gloss = Clone("CardGloss");

            return _gloss;
        }
    }

    /// <summary>
    /// 얻지 못한 카드의 흑백 그림 (배경 · 장식 · 전경 · 로고 · 별). 색이 없어 모든 카드가 하나를 쓴다
    /// </summary>
    public static Material Gray
    {
        get
        {
            if (_gray == null)
                _gray = Clone("CardGray");

            return _gray;
        }
    }

    /// <summary>
    /// 굵은 광택의 띠 자리 (0 = 카드 왼쪽 밖, 1 = 오른쪽 밖)
    /// </summary>
    public static void SetGlossSweep(float sweep)
    {
        if (Gloss != null)
            Gloss.SetFloat(SweepId, sweep);
    }

    /// <summary>
    /// 선수 사진 + 사진 뒤 그림자 · 빛 번짐 (가장자리 빛 · 색 물들임). 카드 전체 칸 한 장에 함께 그린다. grayscale 이면 흑백
    /// </summary>
    public static Material GetPhoto(CardStyle style, bool grayscale = false)
    {
        Material[] cache = grayscale ? GrayPhotos : Photos;
        Material material = cache[style.Index];

        if (material != null)
            return material;

        material = Clone("CardPhoto");

        if (material != null)
        {
            material.SetVector(PhotoRectId, PhotoRectUv);
            material.SetColor(RimColorId, style.AccentColor);
            material.SetFloat(RimStrengthId, style.RimStrength);
            material.SetColor(GradeColorId, style.GradeColor);
            material.SetColor(ShadowColorId, UiPalette.WithAlpha(style.ShadowColor, ShadowAlpha));
            material.SetColor(GlowColorId, UiPalette.WithAlpha(style.AccentColor, style.GlowStrength));
            material.SetFloat(GrayscaleId, grayscale ? 1f : 0f);
        }

        cache[style.Index] = material;

        return material;
    }

    /// <summary>
    /// 배경 홀로 반사. 세기가 0인 스타일은 null (기본 UI 머티리얼로 그린다)
    /// </summary>
    public static Material GetHolo(CardStyle style)
    {
        if (style.HoloAmount <= 0f)
            return null;

        Material material = Holos[style.Index];

        if (material != null)
            return material;

        material = Clone("CardHolo");

        if (material != null)
        {
            material.SetFloat(HoloAmountId, style.HoloAmount);
            material.SetVector(HoloScaleId, Vector4.Scale(material.GetVector(HoloScaleId), CardUvScale(UiSprites.Get(style.BaseSprite))));
        }

        Holos[style.Index] = material;

        return material;
    }

    //홀로 결은 uv 로 그린다. 카드 그림이 큰 캔버스의 일부만 차지하면 uv 폭이 줄어든 만큼 배율을 키워 결 간격을 지킨다
    private static Vector4 CardUvScale(Sprite cardSprite)
    {
        if (cardSprite == null)
            return Vector4.one;

        Rect rect = cardSprite.textureRect;

        return new Vector4(cardSprite.texture.width / rect.width, cardSprite.texture.height / rect.height, 1f, 1f);
    }

    //원본이 없으면 null 을 돌려 기본 UI 머티리얼로 떨어진다 (효과만 빠지고 카드는 그려진다)
    private static Material Clone(string name)
    {
        Material source = Resources.Load<Material>(MaterialRoot + name);

        if (source == null)
        {
            Debug.LogError($"[CardMaterials]: '{MaterialRoot}{name}' 머티리얼이 없습니다");
            return null;
        }

        return new Material(source) { name = name + " (Runtime)" };
    }
}
