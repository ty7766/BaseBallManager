using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 뽑기 연출 화면. 뽑기 로비 위를 통째로 덮는 차분한 남색 무대에서 빛이 가운데로 모였다 터지며 카드를 나눠 준다.
/// 카드가 뒤집힐 때마다 카드 뒤 빛 안개가 그 카드 등급 색으로 차올랐다 가라앉고, 시그 · 골글을 드는 동안에는 바탕이 어두워지며 안개가 짙어진다.
/// 다 뒤집기 전에는 닫히지 않는다
/// </summary>
public sealed class GachaRevealStage
{
    private const string BackgroundPath = "UI/Gacha/gacha_reveal_bg";
    private const string HazePath = "UI/Gacha/gacha_stage_haze";
    private const string SummonPath = "UI/Gacha/fx_gacha_summon";
    private const string AdditiveMaterialPath = "UI/Materials/AdditiveLight";
    private const string FlareMaterialPath = "UI/Materials/AdditiveFlare";
    private const float ArtWidth = 1080f;
    private const float ArtHeight = 2340f;
    private const float TitleTop = 120f;
    private const float ResultTop = 220f;
    private const float ResultBottom = 64f;
    //빛 안개: 크기 · 평소 세기 · 공개 때 더해지는 세기(등급 세기 곱) · 차오르는 비율 · 한 번 출렁이는 길이 · 처음 깔리는 시간
    private const float HazeSize = 1500f;
    private const float HazeRestAlpha = 0.1f;
    private const float HazePulseAlpha = 0.4f;
    private const float HazeRiseRatio = 0.15f;
    private const float HazePulseSeconds = 1.1f;
    private const float HazeInSeconds = 0.6f;
    //시그 · 골글을 활짝 들었을 때 안개 세기 · 바탕 밝기, 공개 뒤 바탕이 밝아지는 시간
    private const float HazeChargeAlpha = 0.5f;
    private const float ChargeShade = 0.55f;
    private const float UnshadeSeconds = 0.7f;
    //소환: 빛이 모였다 터지는 플립북 크기 · 길이 (절반에서 터진다 — GachaRevealView.DealPause 와 짝).
    //7 × 7 칸이라 초당 56장꼴로 넘어간다. 마지막 칸은 비어 있다
    private const float SummonSize = 1100f;
    private const float SummonSeconds = 0.85f;
    private const int SummonGrid = 7;
    private const int SummonLastFrame = SummonGrid * SummonGrid - 1;
    //시그 · 골글이 뒤집히면 무대 전체가 잠깐 번쩍인다
    private const float ScreenFlashAlpha = 0.35f;
    private const float ScreenFlashSeconds = 0.4f;
    private const float ScreenFlashWhiteness = 0.5f;
    //뽑기 로비의 바로 아래 자식 수(제목 · 재화 · 배너 · 점 · 천장 · 버튼들)보다 넉넉히
    private const int CoveredCapacity = 16;

    private readonly RectTransform _root;
    private readonly RawImage _background;
    private readonly RawImage _haze;
    private readonly RawImage _summon;
    private readonly Image _screenFlash;
    private readonly TextMeshProUGUI _title;
    private readonly GachaRevealView _reveal;
    //무대가 덮어 꺼 둔 아래 로비 요소 (닫을 때 되돌린다) · 화면 전체를 덮었는지(true) 걷었는지(false) 알릴 곳
    private readonly List<GameObject> _coveredObjects = new List<GameObject>(CoveredCapacity);
    private readonly Action<bool> _onCoverChanged;

    private Color _lightColor;
    private UiTween _hazeTween;
    private UiTween _summonTween;
    private UiTween _flashTween;
    private UiTween _shadeTween;
    //바탕을 원래 색에서 얼마나 어둡게 눌렀는지 (1 = 그대로)
    private float _shade = 1f;

    /// <summary>
    /// 열려 있는가
    /// </summary>
    public bool IsOpen => _root.gameObject.activeSelf;

    /// <summary>
    /// 뒷면이 하나도 남지 않았는가
    /// </summary>
    public bool IsAllRevealed => _reveal.IsAllRevealed;

    /// <summary>
    /// 무대를 만들 때 그 자리에서 읽던 바탕 · 안개 · 소환 플립북 텍스처와 머티리얼을 백그라운드로 읽는다.
    /// 코루틴으로 돌려 다 읽힌 뒤 무대를 만들면 만드는 프레임에 파일 읽기가 없다
    /// </summary>
    public static IEnumerator PreloadAssets()
    {
        ResourceRequest[] requests =
        {
            Resources.LoadAsync<Texture2D>(BackgroundPath),
            Resources.LoadAsync<Texture2D>(HazePath),
            Resources.LoadAsync<Texture2D>(SummonPath),
            Resources.LoadAsync<Material>(AdditiveMaterialPath),
            Resources.LoadAsync<Material>(FlareMaterialPath)
        };

        foreach (ResourceRequest request in requests)
            yield return request;
    }

    /// <summary>
    /// 화면 전체를 덮는 무대를 만들고 숨겨 둔다. 처음 뽑을 때 한 번 (뽑기 배너에서 미리 만들 수도 있다).
    /// onCoverChanged 는 무대가 화면을 덮을 때 true, 걷힐 때 false 로 불린다 (가려지는 공용 배경을 끄고 켜는 데 쓴다)
    /// </summary>
    public GachaRevealStage(RectTransform parent, Action<bool> onCoverChanged)
    {
        _onCoverChanged = onCoverChanged;
        _root = UiBuilder.CreateRect(parent, "RevealStage");
        UiBuilder.Stretch(_root, 0f, 0f, 0f, 0f);

        _background = CreateBackground();

        Material additive = Resources.Load<Material>(AdditiveMaterialPath);

        _haze = CreateCenteredRaw("Haze", HazePath, additive, HazeSize);

        _title = UiBuilder.CreateText(_root, "Title", 40f, UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Place(_title.rectTransform, 0f, TitleTop, 1080f, 56f);

        RectTransform resultArea = UiBuilder.CreateRect(_root, "Result");
        UiBuilder.Stretch(resultArea, 32f, ResultTop, 32f, ResultBottom);
        _reveal = new GachaRevealView(resultArea, OnCardRevealed, OnCardCharged);

        _summon = CreateCenteredRaw("Summon", SummonPath, Resources.Load<Material>(FlareMaterialPath), SummonSize);

        _screenFlash = UiBuilder.CreateImage(_root, "ScreenFlash", Color.clear);
        UiBuilder.Stretch(_screenFlash.rectTransform, 0f, 0f, 0f, 0f);
        _screenFlash.material = additive;
        _screenFlash.gameObject.SetActive(false);

        _root.gameObject.SetActive(false);
    }

    /// <summary>
    /// 무대를 띄우고 빛을 모았다 터뜨리며 결과를 나눠 깐다. lightColor 는 이번에 나온 가장 좋은 카드 색, 다 뒤집힌 뒤 확인을 누르면 onConfirm
    /// </summary>
    public void Open(string title, List<CardDisplayInfo> cards, Color lightColor, Action<int> onOpenCard, Action onConfirm)
    {
        _root.SetAsLastSibling();
        _root.gameObject.SetActive(true);
        HideCovered();
        _title.text = title;
        _lightColor = lightColor;

        StopLights();
        _reveal.Show(cards, onOpenCard, onConfirm);
        PlayHazeIn();
        PlaySummon();
    }

    /// <summary>
    /// 결과를 걷고 무대를 숨긴다
    /// </summary>
    public void Close()
    {
        bool wasOpen = IsOpen;

        StopLights();
        _reveal.Hide();
        _root.gameObject.SetActive(false);

        if (wasOpen)
            ShowCovered();
    }

    /// <summary>
    /// 결과 카드를 한 장 미리 만든다. 다 만들었으면 false (뽑기 배너에서 프레임마다 부른다)
    /// </summary>
    public bool PrewarmNextCard()
    {
        return _reveal.PrewarmNext();
    }

    //1080 × 2340 불투명 바탕을 화면 비율과 상관없이 빈틈 없이 덮는다. 바탕이 입력도 받아 아래 로비를 누르지 못한다
    private RawImage CreateBackground()
    {
        RectTransform art = UiBuilder.CreateRect(_root, "Background");
        art.anchorMin = art.anchorMax = new Vector2(0.5f, 0.5f);
        art.sizeDelta = new Vector2(ArtWidth, ArtHeight);

        AspectRatioFitter fitter = art.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = ArtWidth / ArtHeight;

        RawImage background = art.gameObject.AddComponent<RawImage>();
        background.texture = Resources.Load<Texture2D>(BackgroundPath);
        background.raycastTarget = true;

        if (background.texture == null)
        {
            Debug.LogError($"[GachaRevealStage]: 바탕 텍스처 '{BackgroundPath}' 가 없습니다");
            background.color = UiPalette.BgApp;
        }

        return background;
    }

    //무대는 불투명해 아래 로비 · 공용 배경이 보이지 않는다. 덮는 동안 켜져 있던 것만 꺼 GPU 가 가려진 층을 칠하지 않게 한다
    private void HideCovered()
    {
        Transform parent = _root.parent;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform sibling = parent.GetChild(i);

            if (sibling == _root || !sibling.gameObject.activeSelf)
                continue;

            sibling.gameObject.SetActive(false);
            _coveredObjects.Add(sibling.gameObject);
        }

        _onCoverChanged?.Invoke(true);
    }

    //꺼 두었던 로비 요소 · 공용 배경을 되돌린다
    private void ShowCovered()
    {
        foreach (GameObject covered in _coveredObjects)
            covered.SetActive(true);

        _coveredObjects.Clear();
        _onCoverChanged?.Invoke(false);
    }

    //카드 묶음 가운데(카드를 나눠 주는 자리)에 정사각형으로 두는 가산 합성 층
    private RawImage CreateCenteredRaw(string name, string texturePath, Material material, float size)
    {
        RectTransform rect = UiBuilder.CreateRect(_root, name);
        RawImage image = rect.gameObject.AddComponent<RawImage>();

        image.texture = Resources.Load<Texture2D>(texturePath);
        image.material = material;
        image.raycastTarget = false;
        image.color = Color.clear;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, (ResultBottom - ResultTop) * 0.5f + GachaRevealView.CardsCenterRaise);
        rect.sizeDelta = new Vector2(size, size);

        return image;
    }

    //빛 안개가 이번 최고 등급 색으로 은은하게 깔린다
    private void PlayHazeIn()
    {
        _hazeTween = UiAnimator.Play(HazeInSeconds,
            t => _haze.color = UiPalette.WithAlpha(_lightColor, HazeRestAlpha * t), () => _hazeTween = null, UiEase.OutCubic);
    }

    //빛줄기가 가운데로 빨려 들어 모였다가 터진다. 터지는 순간 결과 자리가 카드를 나눠 준다
    private void PlaySummon()
    {
        _summon.color = UiPalette.WithAlpha(_lightColor, 1f);
        UiFlipbook.SetFrame(_summon, SummonGrid, SummonGrid, 0);
        _summon.gameObject.SetActive(true);

        _summonTween = UiAnimator.Play(SummonSeconds,
            t => UiFlipbook.SetFrame(_summon, SummonGrid, SummonGrid, Mathf.Min(SummonLastFrame, (int)(t * SummonLastFrame))),
            () =>
            {
                _summonTween = null;
                _summon.gameObject.SetActive(false);
            }, UiEase.Linear);
    }

    //카드가 뒤집힐 때마다 안개가 그 카드 색으로 차올랐다 가라앉는다. 시그 · 골글은 무대 전체가 번쩍이고 어두워졌던 바탕이 돌아온다
    private void OnCardRevealed(GachaRevealCard card)
    {
        PulseHaze(card.LightColor, card.LightStrength);

        if (!card.IsSpecial)
            return;

        PlayScreenFlash(card.LightColor);
        PlayUnshade();
    }

    //시그 · 골글을 드는 만큼 바탕을 누르고 안개를 그 카드 색으로 짙게 한다. 놓아서 0 이 되면 원래대로다
    private void OnCardCharged(GachaRevealCard card, float charge)
    {
        UiAnimator.Cancel(_hazeTween);
        UiAnimator.Cancel(_shadeTween);
        _hazeTween = null;
        _shadeTween = null;

        _haze.color = UiPalette.WithAlpha(Color.Lerp(_lightColor, card.LightColor, charge),
            Mathf.Lerp(HazeRestAlpha, HazeChargeAlpha, charge));
        SetShade(Mathf.Lerp(1f, ChargeShade, charge));
    }

    //바탕 밝기 (1 = 그대로)
    private void SetShade(float shade)
    {
        _shade = shade;
        _background.color = _background.texture == null ? UiPalette.BgApp : new Color(shade, shade, shade, 1f);
    }

    //어두워졌던 바탕이 천천히 밝아진다
    private void PlayUnshade()
    {
        float from = _shade;

        UiAnimator.Cancel(_shadeTween);
        _shadeTween = UiAnimator.Play(UnshadeSeconds, t => SetShade(Mathf.Lerp(from, 1f, t)), () => _shadeTween = null, UiEase.Linear);
    }

    //안개가 뒤집힌 카드 색으로 확 차올랐다가 이번 최고 등급 색으로 천천히 가라앉는다
    private void PulseHaze(Color color, float strength)
    {
        float start = Mathf.Max(HazeRestAlpha, _haze.color.a);
        float peak = Mathf.Max(start, HazeRestAlpha + HazePulseAlpha * strength);

        UiAnimator.Cancel(_hazeTween);
        _hazeTween = UiAnimator.Play(HazePulseSeconds, t =>
        {
            float settle = t < HazeRiseRatio ? 0f : (t - HazeRiseRatio) / (1f - HazeRiseRatio);
            float alpha = t < HazeRiseRatio
                ? Mathf.Lerp(start, peak, t / HazeRiseRatio)
                : Mathf.Lerp(peak, HazeRestAlpha, settle * settle);

            _haze.color = UiPalette.WithAlpha(Color.Lerp(color, _lightColor, settle), alpha);
        }, () => _hazeTween = null, UiEase.Linear);
    }

    //무대 전체가 카드 색으로 잠깐 번쩍인다 (시그 · 골글)
    private void PlayScreenFlash(Color color)
    {
        Color flashColor = Color.Lerp(color, Color.white, ScreenFlashWhiteness);

        UiAnimator.Cancel(_flashTween);
        _screenFlash.gameObject.SetActive(true);
        _flashTween = UiAnimator.Play(ScreenFlashSeconds,
            t => _screenFlash.color = UiPalette.WithAlpha(flashColor, ScreenFlashAlpha * (1f - t)), () =>
            {
                _flashTween = null;
                _screenFlash.gameObject.SetActive(false);
            }, UiEase.OutCubic);
    }

    //돌던 빛을 모두 멈추고 숨긴다
    private void StopLights()
    {
        UiAnimator.Cancel(_hazeTween);
        UiAnimator.Cancel(_summonTween);
        UiAnimator.Cancel(_flashTween);
        UiAnimator.Cancel(_shadeTween);
        _hazeTween = null;
        _summonTween = null;
        _flashTween = null;
        _shadeTween = null;
        SetShade(1f);
        _haze.color = Color.clear;
        _summon.gameObject.SetActive(false);
        _screenFlash.gameObject.SetActive(false);
    }
}
