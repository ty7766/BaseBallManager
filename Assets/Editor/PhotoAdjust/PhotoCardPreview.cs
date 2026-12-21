using System;
using System.IO;
using Unity.Collections;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>
/// 게임과 같은 카드 1장을 열린 씬과 상관없는 임시 씬에 그린다. 사진만 옮긴 자리로 바꿔 끼운다
/// </summary>
public sealed class PhotoCardPreview : IDisposable
{
    /// <summary>
    /// 미리보기 그림 크기. 카드 둘레 빛이 잘리지 않게 여백을 둔다
    /// </summary>
    public const int Width = 880;
    public const int Height = 1200;

    /// <summary>
    /// 그려진 카드
    /// </summary>
    public Texture Result => _result;

    //사진 틀 크기 (build_photos.py 의 OUT_W · OUT_H)
    private const int PhotoWidth = 768;
    private const int PhotoHeight = 960;
    //사진 아래에서 서서히 사라지는 줄 수 (build_photos.py 의 FADE_START 0.87 = 위에서 835번째 줄부터)
    private const int FadeRows = PhotoHeight - 835;
    private const float CardWidth = 790f;
    private const float CardScale = CardWidth / CardView.BaseWidth;
    private const float CardLeft = (Width - CardWidth) * 0.5f;
    private const float CardTop = (Height - CardView.BaseHeight * CardScale) * 0.5f;

    private readonly Scene _scene;
    private readonly Camera _camera;
    private readonly RenderTexture _result;
    private readonly RenderTexture _frame;
    private readonly Texture2D _photo;
    private readonly Sprite _photoSprite;
    private readonly Material _copyMaterial;
    private readonly CardView _card;
    private readonly Image _photoImage;
    private Texture2D _picture;
    private Rect _pictureCell;
    private bool _pictureHasFade;

    public PhotoCardPreview()
    {
        _scene = EditorSceneManager.NewPreviewScene();
        _result = CreateTarget(Width, Height, 24);
        _frame = CreateTarget(PhotoWidth, PhotoHeight, 0);
        _photo = new Texture2D(PhotoWidth, PhotoHeight, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            wrapMode = TextureWrapMode.Clamp
        };
        _photoSprite = Sprite.Create(_photo, new Rect(0f, 0f, PhotoWidth, PhotoHeight), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        _photoSprite.hideFlags = HideFlags.HideAndDontSave;
        _copyMaterial = new Material(Shader.Find("Hidden/BlitCopy")) { hideFlags = HideFlags.HideAndDontSave };

        _camera = CreateObject("Camera").AddComponent<Camera>();
        _camera.scene = _scene;
        _camera.enabled = false;
        _camera.clearFlags = CameraClearFlags.SolidColor;
        _camera.backgroundColor = new Color(0.07f, 0.075f, 0.08f);
        _camera.orthographic = true;
        _camera.targetTexture = _result;

        Canvas canvas = CreateObject("Canvas").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = _camera;
        canvas.planeDistance = 10f;

        _card = CardView.Bake(canvas.transform, CardWidth, false);
        UiBuilder.Place(_card.Root, CardLeft, CardTop, CardWidth, CardView.BaseHeight * CardScale);
        _card.SetDisplayWidth(CardWidth);
        _photoImage = _card.Root.Find("Front/Photo").GetComponent<Image>();
    }

    /// <summary>
    /// 카드 틀 · 이름 · 능력치를 이 선수로 바꾸고 사진은 비운다
    /// </summary>
    public void SetCard(CardMasterData master)
    {
        ClearPicture();

        if (CardDisplayInfo.TryCreateFromMaster(master, out CardDisplayInfo info))
            _card.SetCard(info);
    }

    /// <summary>
    /// 선수 그림을 올린다. cell 은 저장된 사진 틀에서 그림이 차지하는 칸, hasFade 는 아래쪽이 이미 흐려져 있는 그림인지
    /// </summary>
    public bool TryLoadPicture(string path, Rect cell, bool hasFade)
    {
        if (!File.Exists(path))
            return false;

        Texture2D picture = new Texture2D(2, 2, TextureFormat.RGBA32, true)
        {
            hideFlags = HideFlags.HideAndDontSave,
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Trilinear
        };

        if (!picture.LoadImage(File.ReadAllBytes(path)))
        {
            Object.DestroyImmediate(picture);
            return false;
        }

        ClearPicture();
        _picture = picture;
        _pictureCell = cell;
        _pictureHasFade = hasFade;

        return true;
    }

    /// <summary>
    /// 옮긴 자리로 카드를 다시 그린다
    /// </summary>
    public void Render(PhotoPlacement placement)
    {
        if (_picture != null)
            DrawPhoto(placement.Apply(_pictureCell));

        _photoImage.sprite = _picture != null ? _photoSprite : null;
        _photoImage.gameObject.SetActive(_picture != null);

        Canvas.ForceUpdateCanvases();
        _camera.Render();
    }

    /// <summary>
    /// 미리보기를 previewRect 에 그렸을 때 사진 틀이 놓이는 칸
    /// </summary>
    public static Rect GetPhotoRect(Rect previewRect)
    {
        return ToPreviewRect(previewRect, CardView.PhotoLeft, CardView.PhotoTop, CardView.PhotoWidth, CardView.PhotoHeight);
    }

    /// <summary>
    /// 미리보기를 previewRect 에 그렸을 때 카드가 놓이는 칸
    /// </summary>
    public static Rect GetCardRect(Rect previewRect)
    {
        return ToPreviewRect(previewRect, 0f, 0f, CardView.BaseWidth, CardView.BaseHeight);
    }

    public void Dispose()
    {
        ClearPicture();
        _camera.targetTexture = null;
        EditorSceneManager.ClosePreviewScene(_scene);
        Object.DestroyImmediate(_photoSprite);
        Object.DestroyImmediate(_photo);
        Object.DestroyImmediate(_copyMaterial);
        Object.DestroyImmediate(_result);
        Object.DestroyImmediate(_frame);
    }

    //카드 좌표(1398 기준) 칸을 창에 그린 자리로 바꾼다
    private static Rect ToPreviewRect(Rect previewRect, float x, float y, float width, float height)
    {
        float scale = previewRect.width / Width;

        return new Rect(previewRect.x + (CardLeft + x * CardScale) * scale, previewRect.y + (CardTop + y * CardScale) * scale,
            width * CardScale * scale, height * CardScale * scale);
    }

    //선수 그림을 사진 틀(768×960)에 놓는다. 틀 밖은 잘리고 아래쪽은 게임 사진처럼 흐려진다
    private void DrawPhoto(Rect cell)
    {
        RenderTexture previous = RenderTexture.active;

        RenderTexture.active = _frame;
        GL.PushMatrix();
        GL.LoadPixelMatrix(0f, PhotoWidth, PhotoHeight, 0f);
        GL.Clear(true, true, Color.clear);
        Graphics.DrawTexture(new Rect(cell.x * PhotoWidth, cell.y * PhotoHeight, cell.width * PhotoWidth, cell.height * PhotoHeight),
            _picture, _copyMaterial);
        GL.PopMatrix();
        _photo.ReadPixels(new Rect(0f, 0f, PhotoWidth, PhotoHeight), 0, 0, false);
        RenderTexture.active = previous;

        if (!_pictureHasFade)
            FadeBottom(_photo.GetPixelData<Color32>(0));

        _photo.Apply(false);
    }

    //텍스처는 아래 줄이 먼저다. 맨 아래 0 에서 FadeRows 줄에 걸쳐 1 로 오른다
    private static void FadeBottom(NativeArray<Color32> pixels)
    {
        for (int row = 0; row < FadeRows; row++)
        {
            float strength = row / (FadeRows - 1f);

            for (int i = row * PhotoWidth; i < (row + 1) * PhotoWidth; i++)
            {
                Color32 pixel = pixels[i];

                pixel.a = (byte)(pixel.a * strength);
                pixels[i] = pixel;
            }
        }
    }

    //올려 둔 선수 그림을 내린다
    private void ClearPicture()
    {
        if (_picture != null)
            Object.DestroyImmediate(_picture);

        _picture = null;
    }

    //임시 씬에만 있는 오브젝트를 만든다
    private GameObject CreateObject(string name)
    {
        GameObject created = new GameObject(name);

        SceneManager.MoveGameObjectToScene(created, _scene);

        return created;
    }

    //게임 화면과 같은 색으로 저장되는 그림판
    private static RenderTexture CreateTarget(int width, int height, int depth)
    {
        return new RenderTexture(width, height, depth, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
        {
            hideFlags = HideFlags.HideAndDontSave
        };
    }
}
