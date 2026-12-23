using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

/// <summary>
/// 카드 아트(Resources/UI/Card 의 배경·전경·장식·뒷면·메달·별)의 임포트 설정을 고정한다.
/// 카드를 덮는 큰 그림은 2048 캔버스 왼쪽 아래 카드 칸만 스프라이트로 자른다. 모바일 압축 형식은 MobileTextureFormatImporter 가 정한다
/// </summary>
public class CardArtImporter : AssetPostprocessor
{
    private const string CardFolder = "Assets/Resources/UI/Card/";
    private const int MaxSize = 2048;
    //카드를 덮는 큰 그림이 담긴 정사각 캔버스 (Design/ui_assets/card_shape.py 의 POT_CANVAS)
    private const int PotCanvasSize = 2048;
    //카드 칸의 30% 만 칠하는 테두리. 모양대로 자른 메시로 그려 투명한 가운데는 GPU 가 칠하지 않는다
    private const string FramePrefix = "card_fg_";
    //밉맵으로 줄면 가장자리 알파가 바깥으로 번지므로 메시를 원본 32픽셀(최대치) 키운다. 1/16 크기까지 번진 알파가 메시 안에 든다
    private const uint FrameMeshExtrude = 32;

    //카드 한 장을 덮는 큰 그림. POT 캔버스에 담겨 있어 밉맵을 켠 채 ASTC 로 누를 수 있다
    private static readonly string[] FullCardPrefixes = { "card_base_", "card_fg_", "card_ov_", "card_back" };
    //작은 메달 · 별 · 사진 자리에 서는 선수 실루엣. 줄여 그리므로 밉맵만 켠다
    private static readonly string[] SmallArtPrefixes = { "badge_enhance_", "card_star_", "player_silhouette" };

    /// <summary>
    /// 카드 한 장을 덮는 큰 그림인지. MobileTextureFormatImporter 가 압축 형식을 고를 때 쓴다
    /// </summary>
    public static bool IsFullCardArt(string path)
    {
        return path.StartsWith(CardFolder) && StartsWithAny(path.Substring(CardFolder.Length), FullCardPrefixes);
    }

    //카드가 150~700폭으로 줄어 그려지므로 밉맵을 켠다
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(CardFolder))
            return;

        string fileName = assetPath.Substring(CardFolder.Length);
        bool fullCard = StartsWithAny(fileName, FullCardPrefixes);

        if (!fullCard && !StartsWithAny(fileName, SmallArtPrefixes))
            return;

        TextureImporter importer = (TextureImporter)assetImporter;
        bool onPotCanvas = fullCard && IsPotCanvas(importer);

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = onPotCanvas ? SpriteImportMode.Multiple : SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.maxTextureSize = MaxSize;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;

        TextureImporterSettings settings = new TextureImporterSettings();

        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;

        if (fileName.StartsWith(FramePrefix))
        {
            settings.spriteMeshType = SpriteMeshType.Tight;
            settings.spriteExtrude = FrameMeshExtrude;
        }

        settings.spriteAlignment = (int)SpriteAlignment.Center;
        settings.spriteGenerateFallbackPhysicsShape = false;
        importer.SetTextureSettings(settings);

        if (onPotCanvas)
            ApplyCardRect(System.IO.Path.GetFileNameWithoutExtension(assetPath));
    }

    //원본 그림이 POT 캔버스 크기인지. 카드 크기 그대로면 예전처럼 그림 전체를 스프라이트 하나로 쓴다
    private static bool IsPotCanvas(TextureImporter importer)
    {
        importer.GetSourceTextureWidthAndHeight(out int width, out int height);

        return width == PotCanvasSize && height == PotCanvasSize;
    }

    //캔버스 왼쪽 아래 카드 칸 하나만 스프라이트로 둔다. 이미 같으면 손대지 않아 스프라이트 ID 가 바뀌지 않는다
    private void ApplyCardRect(string spriteName)
    {
        SpriteDataProviderFactories factories = new SpriteDataProviderFactories();

        factories.Init();

        ISpriteEditorDataProvider provider = factories.GetSpriteEditorDataProviderFromObject(assetImporter);

        provider.InitSpriteEditorDataProvider();

        Rect cardRect = new Rect(0f, 0f, CardView.BaseWidth, CardView.BaseHeight);
        SpriteRect[] rects = provider.GetSpriteRects();

        if (rects.Length == 1 && rects[0].rect == cardRect && rects[0].name == spriteName)
            return;

        SpriteRect cardSprite = rects.Length > 0 ? rects[0] : new SpriteRect();

        if (cardSprite.spriteID == default)
            cardSprite.spriteID = GUID.Generate();

        cardSprite.name = spriteName;
        cardSprite.rect = cardRect;
        cardSprite.alignment = SpriteAlignment.Center;
        cardSprite.pivot = new Vector2(0.5f, 0.5f);

        provider.SetSpriteRects(new[] { cardSprite });
        provider.Apply();
    }

    //파일 이름이 앞부분 목록 중 하나로 시작하는지
    private static bool StartsWithAny(string fileName, string[] prefixes)
    {
        foreach (string prefix in prefixes)
        {
            if (fileName.StartsWith(prefix))
                return true;
        }

        return false;
    }
}
