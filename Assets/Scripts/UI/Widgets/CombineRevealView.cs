using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 조합 완료 연출. 재료 3장이 칸에서 떠올라 뒷면으로 뒤집히고, 가운데로 모여 한 장이 된 뒤 결과 카드로 뒤집힌다.
/// 등급색 띠가 카드 뒤를 쓸고 지나가고 별이 하나씩 찍힌다. 승급이면 오른 별만 한 박자 늦게 크게 찍힌다.
/// 끝나면 결과 카드가 결과 칸으로 들어간다. 화면을 누르면 남은 연출을 빨리 넘긴다
/// </summary>
public class CombineRevealView : UiWidgetBehaviour, IPointerClickHandler
{
    private const string BackSprite = "Card/card_back";
    private const string MaskSprite = "Fx/card_mask";
    private const int StarCount = 5;
    private const int EchoCount = 2;
    //무대 규격 — 카드 가운데 높이(화면 가운데 기준) · 모일 때 카드 폭 · 결과 카드 폭 · 별 줄
    private const float StageCenterY = 90f;
    private const float MaterialWidth = 250f;
    private const float MaterialSpacing = 292f;
    private const float ResultWidth = 620f;
    private const float ResultHeight = ResultWidth * CardView.BaseHeight / CardView.BaseWidth;
    private const float StarSize = 96f;
    private const float StarSpacing = 104f;
    private const float StarY = StageCenterY - ResultHeight * 0.5f - 84f;
    //등급색 띠 3줄 (위 가는 선 · 넓은 면 · 아래 가는 선)
    private const float BandSlant = 150f;
    private const float BandOverhang = 260f;
    private const float WideBandHeight = 440f;
    private const float ThinBandHeight = 12f;
    private const float ThinBandGap = 20f;
    //넓은 면은 등급색을 이만큼 짙게 눌러 카드가 떠 보이게 한다 (채도 배수 · 명도 배수)
    private const float WideBandSaturation = 1.15f;
    private const float WideBandValue = 0.62f;
    //시간표(초)
    private const float GatherDuration = 0.36f;
    private const float TurnBackAt = 0.2f;
    private const float TurnBackStagger = 0.07f;
    private const float TurnBackHalf = 0.1f;
    private const float WindUpAt = 0.62f;
    private const float WindUpDuration = 0.16f;
    private const float WindUpDistance = 34f;
    private const float WindUpTilt = 5f;
    private const float MergeAt = WindUpAt + WindUpDuration;
    private const float MergeDuration = 0.13f;
    private const float ImpactAt = MergeAt + MergeDuration;
    private const float TurnFrontAt = ImpactAt + 0.12f;
    private const float TurnFrontHalf = 0.11f;
    private const float RevealAt = TurnFrontAt + TurnFrontHalf;
    private const float GrowDuration = 0.36f;
    private const float BandStagger = 0.05f;
    private const float BandDuration = 0.34f;
    private const float FirstStarAt = RevealAt + 0.2f;
    private const float StarInterval = 0.08f;
    private const float StarDrop = 0.13f;
    private const float UpgradePause = 0.26f;
    private const float HoldSeconds = 0.9f;
    private const float SettleDuration = 0.34f;
    //눌렀을 때 남은 연출 배속
    private const float HurryScale = 4f;

    [SerializeField] private Image _cover;
    [SerializeField] private SlantedBandGraphic[] _bands;
    [SerializeField] private RectTransform[] _materials;
    [SerializeField] private CardView[] _materialCards;
    [SerializeField] private Image[] _materialBacks;
    [SerializeField] private RectTransform _result;
    [SerializeField] private CardView _resultCard;
    [SerializeField] private Image _resultFlash;
    [SerializeField] private CardOutlineGraphic[] _echoes;
    [SerializeField] private Image[] _stars;

    private Sequence _sequence;

    /// <summary>
    /// 화면 전체를 덮는 무대를 만든다. 처음엔 꺼져 있다
    /// </summary>
    public static CombineRevealView Bake(Transform parent, int materialCount)
    {
        CombineRevealView view = CreateNode<CombineRevealView>(parent, "CombineReveal");

        view.BuildStage(materialCount);
        view.SetVisible(false);

        return view;
    }

    /// <summary>
    /// 재료 칸에서 시작해 결과 칸에서 끝나는 연출을 튼다. 별이 다 찍히면 onShown 을 부른다.
    /// 돌려받은 값을 코루틴에서 기다린 뒤, 결과 칸을 채우고 Stop 으로 무대를 끈다
    /// </summary>
    public YieldInstruction Play(IReadOnlyList<CardDisplayInfo> materials, IReadOnlyList<CardView> materialSlots,
        CardDisplayInfo result, CardGrade baseGrade, RectTransform resultSlot, Action onShown)
    {
        Stop();
        Root.SetAsLastSibling();
        SetVisible(true);
        ResetStage(materials, result);

        Color rarityColor = CardStyle.GetRarityColor(result.CardType, result.CardGrade);
        bool upgraded = result.CardGrade > baseGrade;

        _sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        _sequence.Insert(0f, _cover.DOFade(1f, GatherDuration));

        for (int i = 0; i < _materials.Length; i++)
            InsertMaterial(i, materialSlots[i].Root);

        InsertReveal(rarityColor);
        InsertBands(rarityColor);

        float shownAt = InsertStars(result.CardGrade, baseGrade, rarityColor, upgraded);

        _sequence.InsertCallback(shownAt, () => onShown?.Invoke());
        InsertSettle(shownAt + HoldSeconds, resultSlot);

        return _sequence.WaitForCompletion();
    }

    /// <summary>
    /// 연출을 멈추고 무대를 끈다
    /// </summary>
    public void Stop()
    {
        _sequence?.Kill();
        _sequence = null;

        foreach (CardOutlineGraphic echo in _echoes)
            echo.StopEcho();

        SetVisible(false);
    }

    void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
    {
        if (_sequence != null)
            _sequence.timeScale = HurryScale;
    }

    //덮개 → 띠 → 재료 → 메아리 → 결과 카드 → 별 순서로 쌓는다
    private void BuildStage(int materialCount)
    {
        UiBuilder.Stretch(Root, 0f, 0f, 0f, 0f);

        _cover = UiBuilder.CreateImage(Root, "Cover", UiPalette.BgApp);
        UiBuilder.Stretch(_cover.rectTransform, 0f, 0f, 0f, 0f);
        _cover.raycastTarget = true;

        BuildBands();

        _materials = new RectTransform[materialCount];
        _materialCards = new CardView[materialCount];
        _materialBacks = new Image[materialCount];

        for (int i = 0; i < materialCount; i++)
            BuildMaterial(i);

        _echoes = new CardOutlineGraphic[EchoCount];

        for (int i = 0; i < EchoCount; i++)
        {
            _echoes[i] = CardOutlineGraphic.Create(Root, "Echo", i == 0 ? MaterialWidth : ResultWidth, 8f);
            _echoes[i].rectTransform.anchoredPosition = new Vector2(0f, StageCenterY);
        }

        _result = CreateCardNode("Result", ResultWidth, ResultHeight);
        _resultCard = CardView.Bake(_result, ResultWidth, false);
        _resultFlash = UiBuilder.CreateImage(_result, "Flash", Color.white, MaskSprite);
        UiBuilder.Stretch(_resultFlash.rectTransform, 0f, 0f, 0f, 0f);

        _stars = new Image[StarCount];

        for (int i = 0; i < StarCount; i++)
        {
            RectTransform star = CreateCentered("Star", StarSize, StarSize);
            Image back = UiBuilder.CreateImage(star, "Back", Color.white, UiSprites.CardStarBack);

            UiBuilder.Stretch(back.rectTransform, 0f, 0f, 0f, 0f);
            _stars[i] = UiBuilder.CreateImage(star, "Fill", Color.white, UiSprites.CardStarFill);
            UiBuilder.Stretch(_stars[i].rectTransform, 0f, 0f, 0f, 0f);
        }
    }

    //화면보다 넓게 깔아 비스듬한 끝은 쓸고 지나갈 때만 보인다
    private void BuildBands()
    {
        float edge = (WideBandHeight + ThinBandHeight) * 0.5f + ThinBandGap;

        _bands = new[]
        {
            BuildBand("UpperLine", ThinBandHeight, StageCenterY + edge),
            BuildBand("WideBand", WideBandHeight, StageCenterY),
            BuildBand("LowerLine", ThinBandHeight, StageCenterY - edge)
        };
    }

    //가로로 화면 폭 + 여유, 높이는 가운데 기준
    private SlantedBandGraphic BuildBand(string bandName, float height, float centerY)
    {
        SlantedBandGraphic band = SlantedBandGraphic.Create(Root, bandName, BandSlant * height / WideBandHeight);
        RectTransform rect = band.rectTransform;

        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.sizeDelta = new Vector2(BandOverhang * 2f, height);
        rect.anchoredPosition = new Vector2(0f, centerY);

        return band;
    }

    //앞면(재료 카드) 위에 뒷면 그림을 겹친 한 장
    private void BuildMaterial(int index)
    {
        _materials[index] = CreateCardNode("Material", MaterialWidth, MaterialWidth * CardView.BaseHeight / CardView.BaseWidth);
        _materialCards[index] = CardView.Bake(_materials[index], MaterialWidth, false);
        _materialBacks[index] = UiBuilder.CreateImage(_materials[index], "Back", Color.white, BackSprite);
        UiBuilder.Stretch(_materialBacks[index].rectTransform, 0f, 0f, 0f, 0f);
    }

    //카드가 놓일 노드. 카드 위를 눌러도 무대가 누름을 받게 비워 둔다
    private RectTransform CreateCardNode(string nodeName, float width, float height)
    {
        RectTransform rect = CreateCentered(nodeName, width, height);

        rect.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;

        return rect;
    }

    //화면 가운데 기준 노드
    private RectTransform CreateCentered(string nodeName, float width, float height)
    {
        RectTransform rect = UiBuilder.CreateRect(Root, nodeName);

        rect.sizeDelta = new Vector2(width, height);

        return rect;
    }

    //재료 앞면 · 결과 카드를 그리고 모두 첫 상태로 되돌린다
    private void ResetStage(IReadOnlyList<CardDisplayInfo> materials, CardDisplayInfo result)
    {
        _cover.color = UiPalette.WithAlpha(UiPalette.BgApp, 0f);

        for (int i = 0; i < _materials.Length; i++)
        {
            _materialCards[i].SetCard(materials[i]);
            _materialBacks[i].gameObject.SetActive(false);
            _materials[i].gameObject.SetActive(true);
            _materials[i].localRotation = Quaternion.identity;
        }

        _resultCard.SetCard(result);
        _result.gameObject.SetActive(false);
        _resultFlash.color = UiPalette.WithAlpha(Color.white, 0f);

        foreach (SlantedBandGraphic band in _bands)
            band.gameObject.SetActive(false);

        foreach (Image star in _stars)
            star.transform.parent.gameObject.SetActive(false);
    }

    //칸에서 떠올라 가운데 줄로 → 뒷면으로 → 양옆 카드는 살짝 벌어졌다가 가운데로 겹친다
    private void InsertMaterial(int index, RectTransform slot)
    {
        RectTransform card = _materials[index];
        float side = index - (_materials.Length - 1) * 0.5f;
        float rowX = side * MaterialSpacing;
        float turnAt = TurnBackAt + index * TurnBackStagger;
        GameObject back = _materialBacks[index].gameObject;

        card.anchoredPosition = GetSlotCenter(slot);
        card.localScale = Vector3.one * (GetSlotWidth(slot) / MaterialWidth);

        _sequence.Insert(0f, card.DOAnchorPos(new Vector2(rowX, StageCenterY), GatherDuration).SetEase(Ease.OutCubic));
        _sequence.Insert(0f, card.DOScaleY(1f, GatherDuration).SetEase(Ease.OutCubic));
        _sequence.Insert(0f, card.DOScaleX(1f, turnAt).SetEase(Ease.OutCubic));
        _sequence.Insert(turnAt, card.DOScaleX(0f, TurnBackHalf).SetEase(Ease.InSine));
        _sequence.InsertCallback(turnAt + TurnBackHalf, () => back.SetActive(true));
        _sequence.Insert(turnAt + TurnBackHalf, card.DOScaleX(1f, TurnBackHalf).SetEase(Ease.OutSine));

        _sequence.Insert(WindUpAt, card.DOAnchorPosX(rowX + side * WindUpDistance, WindUpDuration).SetEase(Ease.OutQuad));
        _sequence.Insert(WindUpAt, card.DOLocalRotate(new Vector3(0f, 0f, -side * WindUpTilt), WindUpDuration).SetEase(Ease.OutQuad));
        _sequence.Insert(MergeAt, card.DOAnchorPosX(0f, MergeDuration).SetEase(Ease.InCubic));
        _sequence.Insert(MergeAt, card.DOLocalRotate(Vector3.zero, MergeDuration).SetEase(Ease.InCubic));

        _sequence.Insert(TurnFrontAt, card.DOScaleX(0f, TurnFrontHalf).SetEase(Ease.InSine));
        _sequence.InsertCallback(RevealAt, () => card.gameObject.SetActive(false));
    }

    //겹치는 순간 흰 테두리가 한 겹 퍼지고, 결과 앞면이 펴지며 커진 뒤 등급색 테두리가 퍼진다
    private void InsertReveal(Color rarityColor)
    {
        float startScale = MaterialWidth / ResultWidth;

        _result.anchoredPosition = new Vector2(0f, StageCenterY);
        _result.localScale = new Vector3(0f, startScale, 1f);

        _sequence.InsertCallback(ImpactAt, () => _echoes[0].PlayEcho(UiPalette.Text1, 1.3f, 0.32f));
        _sequence.InsertCallback(RevealAt, () =>
        {
            _result.gameObject.SetActive(true);
            _echoes[1].PlayEcho(rarityColor, 1.24f, 0.5f);
            _resultCard.PlayGloss(0.55f, 0.5f, 0.3f);
        });
        _sequence.Insert(RevealAt, _result.DOScaleX(1f, GrowDuration).SetEase(Ease.OutBack, 1.3f));
        _sequence.Insert(RevealAt, _result.DOScaleY(1f, GrowDuration).SetEase(Ease.OutBack, 1.3f));
        _sequence.Insert(RevealAt, _resultFlash.DOFade(0f, 0.2f).From(1f).SetEase(Ease.OutCubic));
    }

    //띠가 왼쪽에서 들어와 화면을 가로지른다. 가는 선은 등급색 그대로, 넓은 면은 짙게
    private void InsertBands(Color rarityColor)
    {
        float travel = Root.rect.width + BandOverhang * 2f;

        Color.RGBToHSV(rarityColor, out float hue, out float saturation, out float value);
        Color wideColor = Color.HSVToRGB(hue, Mathf.Clamp01(saturation * WideBandSaturation), value * WideBandValue);

        for (int i = 0; i < _bands.Length; i++)
        {
            SlantedBandGraphic band = _bands[i];
            bool wide = i == 1;

            band.color = wide ? wideColor : rarityColor;
            band.rectTransform.anchoredPosition = new Vector2(-travel, band.rectTransform.anchoredPosition.y);

            float at = RevealAt + (wide ? 0f : BandStagger);

            _sequence.InsertCallback(at, () => band.gameObject.SetActive(true));
            _sequence.Insert(at, band.rectTransform.DOAnchorPosX(0f, BandDuration).SetEase(Ease.OutCubic));
        }
    }

    //기준 등급까지 차례로 찍고, 승급으로 오른 별은 한 박자 쉬었다가 더 크게 찍는다. 다 찍힌 시각을 돌려준다
    private float InsertStars(CardGrade grade, CardGrade baseGrade, Color rarityColor, bool upgraded)
    {
        int count = (int)grade;
        float at = FirstStarAt;

        for (int i = 0; i < count; i++)
        {
            bool gained = upgraded && i >= (int)baseGrade;
            RectTransform star = (RectTransform)_stars[i].transform.parent;

            if (gained)
                at += UpgradePause;

            _stars[i].color = CardStyle.GetStarColor(grade);
            star.anchoredPosition = new Vector2((i - (count - 1) * 0.5f) * StarSpacing, StarY);
            star.localScale = Vector3.one * (gained ? 3.2f : 1.9f);

            _sequence.InsertCallback(at, () => star.gameObject.SetActive(true));
            _sequence.Insert(at, star.DOScale(1f, StarDrop).SetEase(Ease.InQuad));

            if (gained)
                InsertUpgradeHit(at + StarDrop, rarityColor);

            at += StarInterval;
        }

        return at + StarDrop;
    }

    //오른 별이 찍히는 순간 카드가 한 번 눌렸다 튀고 테두리가 다시 퍼진다
    private void InsertUpgradeHit(float at, Color rarityColor)
    {
        _sequence.Insert(at, _result.DOScale(0.965f, 0.05f).SetEase(Ease.OutQuad));
        _sequence.Insert(at + 0.05f, _result.DOScale(1f, 0.2f).SetEase(Ease.OutBack, 3f));
        _sequence.InsertCallback(at, () => _echoes[1].PlayEcho(rarityColor, 1.3f, 0.45f));
    }

    //띠는 오른쪽으로 빠지고 별 · 덮개가 걷히면서 결과 카드가 결과 칸으로 들어간다
    private void InsertSettle(float at, RectTransform slot)
    {
        float travel = Root.rect.width + BandOverhang * 2f;

        foreach (SlantedBandGraphic band in _bands)
            _sequence.Insert(at, band.rectTransform.DOAnchorPosX(travel, SettleDuration).SetEase(Ease.InCubic));

        foreach (Image star in _stars)
            _sequence.Insert(at, star.transform.parent.DOScale(0f, SettleDuration * 0.5f).SetEase(Ease.InBack));

        _sequence.Insert(at + SettleDuration * 0.4f, _cover.DOFade(0f, SettleDuration));
        _sequence.Insert(at + SettleDuration * 0.4f, _result.DOAnchorPos(GetSlotCenter(slot), SettleDuration).SetEase(Ease.InOutCubic));
        _sequence.Insert(at + SettleDuration * 0.4f, _result.DOScale(GetSlotWidth(slot) / ResultWidth, SettleDuration).SetEase(Ease.InOutCubic));
    }

    //칸 가운데를 무대 가운데 기준 좌표로
    private Vector2 GetSlotCenter(RectTransform slot)
    {
        return Root.InverseTransformPoint(slot.TransformPoint(slot.rect.center));
    }

    //무대에서 잰 칸 폭
    private float GetSlotWidth(RectTransform slot)
    {
        return slot.rect.width * slot.lossyScale.x / Root.lossyScale.x;
    }
}
