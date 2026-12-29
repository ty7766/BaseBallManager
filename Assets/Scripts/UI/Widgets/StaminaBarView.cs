using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 투수 체력 바 (명세 ②). 모서리가 둥근 칸 안을 채운다. 50% 지점에 눈금, 구간별로 색이 바뀐다. "체력" 은 바 왼쪽 안에 쓴다 —
/// 채움이 글자를 덮을 만큼 길면 진한 글자, 짧아 빈 칸 위에 서면 흰 글자
/// </summary>
public class StaminaBarView : UiWidgetBehaviour
{
    private const float TextLeft = 16f;
    //둥근 모서리 그림을 키우는 배율. 작을수록 모서리가 크게 둥글다
    private const float CornerPixelScale = 0.45f;
    //글자 폭이 바의 이 비율쯤이다. 채움이 이보다 길어야 진한 글자가 채움 위에 온전히 선다
    private const float DarkTextMinRatio = 0.2f;
    private const string Label = "체력";

    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _labelText;
    [SerializeField] private float _width;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static StaminaBarView Bake(Transform parent, float width, float height)
    {
        StaminaBarView view = CreateNode<StaminaBarView>(parent, "StaminaBar");

        view.BuildWidget(width, height);

        return view;
    }

    /// <summary>
    /// 남은 체력 비율을 반영한다. 투수가 없으면 숨긴다
    /// </summary>
    public void Refresh(PitcherState pitcherState)
    {
        if (pitcherState == null)
        {
            Root.gameObject.SetActive(false);
            return;
        }

        Root.gameObject.SetActive(true);

        float ratio = Mathf.Clamp01(pitcherState.GetFatigueRatio());

        UiBuilder.Place(_fill.rectTransform, 0f, 0f, _width * ratio, Root.sizeDelta.y);
        _fill.color = UiPalette.GetStaminaColor(ratio);
        _labelText.color = ratio >= DarkTextMinRatio ? UiPalette.ButtonPrimaryText : UiPalette.Text1;
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget(float width, float height)
    {
        _width = width;
        UiBuilder.Place(Root, 0f, 0f, width, height);

        Image track = UiBuilder.CreateImage(Root, "Track", UiPalette.LineBorder, UiSprites.ScrollHandle, Image.Type.Sliced);
        UiBuilder.Stretch(track.rectTransform, 0f, 0f, 0f, 0f);
        track.pixelsPerUnitMultiplier = CornerPixelScale;
        track.gameObject.AddComponent<Mask>().showMaskGraphic = true;

        _fill = UiBuilder.CreateImage(track.transform, "Fill", UiPalette.StaminaHigh);
        UiBuilder.Place(_fill.rectTransform, 0f, 0f, width, height);

        Image tick = UiBuilder.CreateImage(track.transform, "Tick", UiPalette.WithAlpha(UiPalette.Text1, 0.4f),
            UiSprites.StaminaTick);
        UiBuilder.Place(tick.rectTransform, width * 0.5f - 2f, 0f, 4f, height);

        _labelText = UiBuilder.CreateLabel(Root, "Label", Label, height * 0.58f, UiPalette.ButtonPrimaryText);
        UiBuilder.Place(_labelText.rectTransform, TextLeft, 0f, width - TextLeft * 2f, height);
        _labelText.fontStyle = FontStyles.Bold;
    }
}
