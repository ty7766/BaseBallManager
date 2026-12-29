using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 다음 강화 단계까지의 포인트 막대. 이미 모은 만큼은 흰색, 이번에 채울 만큼은 금색으로 칠하고
/// 위에 모은 포인트 / 필요한 포인트와 이번에 더할 포인트를 적는다
/// </summary>
public class EnhanceGaugeView : UiWidgetBehaviour
{
    /// <summary>
    /// 글자 줄까지 포함한 전체 높이
    /// </summary>
    public const float Height = TextHeight + TextGap + BarHeight;

    private const float TextHeight = 36f;
    private const float TextGap = 4f;
    private const float BarHeight = 22f;
    private const float FontSize = 30f;
    private const float SlideSeconds = 0.22f;
    private const string MaxText = "MAX";
    private const string PreviewColorTag = "<color=#F2C14E>";
    private const string RequiredColorTag = "<color=#A9B4C5>";

    [SerializeField] private Image _addedFill;
    [SerializeField] private Image _ownedFill;
    [SerializeField] private TextMeshProUGUI _pointText;
    [SerializeField] private TextMeshProUGUI _addedText;
    [SerializeField] private float _width;

    private UiTween _slide;
    private float _ownedRatio;
    private float _addedRatio;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static EnhanceGaugeView Bake(Transform parent, float width)
    {
        EnhanceGaugeView view = CreateNode<EnhanceGaugeView>(parent, "EnhanceGauge");

        view.BuildWidget(width);

        return view;
    }

    /// <summary>
    /// 모은 포인트(흰색)와 재료까지 더한 포인트(금색)를 보인다. addedPoint 는 재료가 채우는 전체 양
    /// </summary>
    public void Show(int ownedPoint, int previewPoint, int requiredPoint, int addedPoint, bool animate)
    {
        string point = addedPoint > 0 ? $"{PreviewColorTag}{previewPoint:N0}</color>" : previewPoint.ToString("N0");

        _pointText.text = $"{point} {RequiredColorTag}/ {requiredPoint:N0}</color>";
        _addedText.text = addedPoint > 0 ? $"+{addedPoint:N0}" : string.Empty;
        SetFill(GetRatio(ownedPoint, requiredPoint), GetRatio(previewPoint, requiredPoint), animate ? SlideSeconds : 0f);
    }

    /// <summary>
    /// 최대 강화 — 막대를 꽉 채우고 MAX. addedPoint 가 있으면 재료로 최대에 닿는 미리보기다
    /// </summary>
    public void ShowMax(int addedPoint, bool animate)
    {
        bool preview = addedPoint > 0;

        _pointText.text = PreviewColorTag + MaxText + "</color>";
        _addedText.text = preview ? $"+{addedPoint:N0}" : string.Empty;
        SetFill(0f, 1f, animate ? SlideSeconds : 0f);
    }

    /// <summary>
    /// 강화 연출 — 흰 막대가 from 에서 to 까지 seconds 동안 차오른다
    /// </summary>
    public void PlayFill(int fromPoint, int toPoint, int requiredPoint, float seconds)
    {
        _pointText.text = $"{toPoint:N0} {RequiredColorTag}/ {requiredPoint:N0}</color>";
        _addedText.text = string.Empty;

        SetFill(GetRatio(fromPoint, requiredPoint), 0f, 0f);
        SetFill(GetRatio(toPoint, requiredPoint), 0f, seconds);
    }

    //글자 줄(왼쪽 포인트 · 오른쪽 더할 양) 아래에 어두운 홈 → 금색 → 흰색 막대
    private void BuildWidget(float width)
    {
        _width = width;

        _pointText = BroadcastPanel.CreateNumber(Root, "Point", FontSize, UiPalette.Text1, TextAlignmentOptions.MidlineLeft);
        UiBuilder.Place(_pointText.rectTransform, 0f, 0f, width * 0.65f, TextHeight);

        _addedText = BroadcastPanel.CreateNumber(Root, "Added", FontSize, UiPalette.AccentGold, TextAlignmentOptions.MidlineRight);
        UiBuilder.Place(_addedText.rectTransform, width * 0.65f, 0f, width * 0.35f, TextHeight);

        Image track = UiBuilder.CreateImage(Root, "Track", UiPalette.WithAlpha(UiPalette.Text1, 0.12f),
            UiSprites.ScrollHandle, Image.Type.Sliced);
        UiBuilder.Place(track.rectTransform, 0f, TextHeight + TextGap, width, BarHeight);

        _addedFill = CreateFill(track.transform, "AddedFill", UiPalette.AccentGold);
        _ownedFill = CreateFill(track.transform, "OwnedFill", UiPalette.WithAlpha(UiPalette.Text1, 0.95f));
    }

    //홈 안에서 왼쪽부터 차는 막대 하나
    private static Image CreateFill(Transform track, string name, Color color)
    {
        Image fill = UiBuilder.CreateImage(track, name, color, UiSprites.ScrollHandle, Image.Type.Sliced);
        UiBuilder.Place(fill.rectTransform, 0f, 0f, 0f, BarHeight);

        return fill;
    }

    //모은 비율 (0 ~ 1)
    private static float GetRatio(int point, int requiredPoint)
    {
        return requiredPoint > 0 ? Mathf.Clamp01((float)point / requiredPoint) : 0f;
    }

    //두 막대를 seconds 동안 목표 비율로 옮긴다. 0 이면 바로
    private void SetFill(float ownedRatio, float addedRatio, float seconds)
    {
        UiAnimator.Cancel(_slide);
        _slide = null;

        if (seconds <= 0f)
        {
            ApplyFill(ownedRatio, addedRatio);
            return;
        }

        float fromOwned = _ownedRatio;
        float fromAdded = _addedRatio;

        _slide = UiAnimator.Play(seconds,
            t => ApplyFill(Mathf.Lerp(fromOwned, ownedRatio, t), Mathf.Lerp(fromAdded, addedRatio, t)),
            () => ApplyFill(ownedRatio, addedRatio), UiEase.OutCubic);
    }

    //지금 비율을 기억하고 두 막대에 입힌다
    private void ApplyFill(float ownedRatio, float addedRatio)
    {
        _ownedRatio = ownedRatio;
        _addedRatio = addedRatio;
        SetWidth(_ownedFill, ownedRatio);
        SetWidth(_addedFill, addedRatio);
    }

    //막대 하나의 폭. 비었으면 그리지 않고, 조금이라도 찼으면 둥근 끝이 찌그러지지 않게 높이만큼은 그린다
    private void SetWidth(Image fill, float ratio)
    {
        fill.enabled = ratio > 0f;
        fill.rectTransform.sizeDelta = new Vector2(Mathf.Max(BarHeight, _width * ratio), BarHeight);
    }
}
