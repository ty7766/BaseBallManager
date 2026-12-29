using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 아웃 카운트 (명세 1-3). "OUT" 옆에 점 둘. 잡은 만큼 붉게 찬다
/// </summary>
public class OutCountView : UiWidgetBehaviour
{
    /// <summary>
    /// 글자와 점을 합친 크기
    /// </summary>
    public const float Width = 152f;
    public const float Height = 40f;

    private const int DotCount = 2;
    private const float LabelWidth = 72f;
    private const float DotSize = 34f;
    private const float DotGap = 8f;

    [SerializeField] private Image[] _dots = new Image[DotCount];

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static OutCountView Bake(Transform parent)
    {
        OutCountView view = CreateNode<OutCountView>(parent, "Outs");

        view.BuildWidget();

        return view;
    }

    /// <summary>
    /// 아웃 수만큼 점을 채운다
    /// </summary>
    public void SetOutCount(int outCount)
    {
        for (int i = 0; i < DotCount; i++)
        {
            bool filled = i < outCount;

            _dots[i].sprite = UiSprites.Get(filled ? UiSprites.OutDotFilled : UiSprites.OutDotEmpty);
            _dots[i].color = filled ? UiPalette.StateOut : UiPalette.TextOff;
        }
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget()
    {
        TextMeshProUGUI label = UiBuilder.CreateLabel(Root, "OutLabel", "OUT", 26f, UiPalette.Text2);
        UiBuilder.PlaceMiddle(label.rectTransform, 0f, 0f, LabelWidth, 34f);

        for (int i = 0; i < DotCount; i++)
        {
            _dots[i] = UiBuilder.CreateImage(Root, "OutDot", UiPalette.TextOff, UiSprites.OutDotEmpty);
            UiBuilder.PlaceMiddle(_dots[i].rectTransform, LabelWidth + i * (DotSize + DotGap), 0f, DotSize, DotSize);
        }
    }
}
