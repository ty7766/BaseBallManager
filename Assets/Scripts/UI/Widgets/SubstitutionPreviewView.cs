using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 교체 미리보기 판 (중계 그래픽 B안). 왼쪽 나가는 선수(붉은 면) · 가운데 교체 화살표 · 오른쪽 들어오는 선수(청록 면).
/// 두 선수는 실제 카드로 보이고, 아직 고르지 않은 쪽은 빈 카드 자리만 남는다
/// </summary>
public class SubstitutionPreviewView : UiWidgetBehaviour
{
    private const int OutgoingSide = 0;
    private const int IncomingSide = 1;
    private const float FieldRatio = 0.42f;
    private const float FieldAlpha = 0.34f;
    private const float SideInset = 28f;
    private const float CardWidth = 212f;
    private const float CardHeight = CardWidth * CardView.BaseHeight / CardView.BaseWidth;
    private const float TextGap = 22f;
    private const float ArrowSize = 76f;
    private const float NameFontSize = 50f;
    private const float MinNameFontSize = 30f;
    private const float TextBlockHeight = 148f;

    [SerializeField] private CardView[] _cards = new CardView[2];
    [SerializeField] private TextMeshProUGUI[] _nameTexts = new TextMeshProUGUI[2];
    [SerializeField] private TextMeshProUGUI[] _detailTexts = new TextMeshProUGUI[2];

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static SubstitutionPreviewView Bake(Transform parent, float width, float height)
    {
        SubstitutionPreviewView view = CreateNode<SubstitutionPreviewView>(parent, "SubstitutionPreview");

        view.BuildWidget(width, height);

        return view;
    }

    /// <summary>
    /// 한쪽에 선수를 채운다. detail 은 이름 아래 보조 줄 (타순 · 포지션 · OVR)
    /// </summary>
    public void SetPlayer(bool isOutgoing, int snapshotId, string name, string detail)
    {
        int side = isOutgoing ? OutgoingSide : IncomingSide;

        _nameTexts[side].text = name;
        _detailTexts[side].text = detail;

        if (CardDisplayInfo.TryCreateForSnapshot(snapshotId, true, out CardDisplayInfo info))
            _cards[side].SetCard(info);
        else
            _cards[side].SetEmpty(string.Empty);
    }

    /// <summary>
    /// 아직 고르지 않은 쪽을 비운다
    /// </summary>
    public void SetEmpty(bool isOutgoing)
    {
        int side = isOutgoing ? OutgoingSide : IncomingSide;

        _nameTexts[side].text = string.Empty;
        _detailTexts[side].text = string.Empty;
        _cards[side].SetEmpty(string.Empty);
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget(float width, float height)
    {
        UiBuilder.Place(Root, 0f, 0f, width, height);

        RectTransform panel = BroadcastPanel.Create(Root, "Panel", true).rectTransform;
        UiBuilder.Stretch(panel, 0f, 0f, 0f, 0f);

        Image outField = BroadcastPanel.CreateTeamField(panel, "OutField", true, FieldRatio);
        outField.color = UiPalette.WithAlpha(UiPalette.StateOut, FieldAlpha);

        Image inField = BroadcastPanel.CreateTeamField(panel, "InField", false, FieldRatio);
        inField.color = UiPalette.WithAlpha(UiPalette.StatePitching, FieldAlpha);

        Image arrow = UiBuilder.CreateImage(panel, "Arrow", UiPalette.AccentGold, UiSprites.IconSwap);
        UiBuilder.Place(arrow.rectTransform, (width - ArrowSize) * 0.5f, (height - ArrowSize) * 0.5f, ArrowSize, ArrowSize);
        arrow.preserveAspect = true;

        float textWidth = width * 0.5f - SideInset - CardWidth - TextGap - ArrowSize * 0.5f - 12f;

        BuildSide(panel, OutgoingSide, "OUT", UiPalette.StateOut, height, textWidth);
        BuildSide(panel, IncomingSide, "IN", UiPalette.StatePitching, height, textWidth);
    }

    //한쪽: 바깥 끝 카드, 안쪽으로 꼬리표 · 이름 · 보조 줄. 들어오는 쪽은 거울처럼 뒤집는다
    private void BuildSide(RectTransform panel, int side, string tag, Color tagColor, float height, float textWidth)
    {
        bool mirrored = side == IncomingSide;
        float textLeft = SideInset + CardWidth + TextGap;
        TextAlignmentOptions align = mirrored ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.MidlineLeft;

        CardView card = CardView.Bake(panel, CardWidth, false);
        TextMeshProUGUI tagText = UiBuilder.CreateLabel(panel, "Tag", tag, 24f, tagColor, align);
        TextMeshProUGUI nameText = UiBuilder.CreateText(panel, "Name", NameFontSize, UiPalette.Text1, align);
        TextMeshProUGUI detailText = UiBuilder.CreateText(panel, "Detail", 30f, UiPalette.Text2, align);

        tagText.fontStyle = FontStyles.Bold;
        nameText.enableAutoSizing = true;
        nameText.fontSizeMin = MinNameFontSize;
        nameText.fontSizeMax = NameFontSize;

        float cardTop = (height - CardHeight) * 0.5f;
        float textTop = (height - TextBlockHeight) * 0.5f;

        if (mirrored)
        {
            UiBuilder.PlaceRight(card.Root, SideInset, cardTop, CardWidth, CardHeight);
            UiBuilder.PlaceRight(tagText.rectTransform, textLeft, textTop, textWidth, 30f);
            UiBuilder.PlaceRight(nameText.rectTransform, textLeft, textTop + 38f, textWidth, 64f);
            UiBuilder.PlaceRight(detailText.rectTransform, textLeft, textTop + 108f, textWidth, 40f);
        }
        else
        {
            UiBuilder.Place(card.Root, SideInset, cardTop, CardWidth, CardHeight);
            UiBuilder.Place(tagText.rectTransform, textLeft, textTop, textWidth, 30f);
            UiBuilder.Place(nameText.rectTransform, textLeft, textTop + 38f, textWidth, 64f);
            UiBuilder.Place(detailText.rectTransform, textLeft, textTop + 108f, textWidth, 40f);
        }

        _cards[side] = card;
        _nameTexts[side] = nameText;
        _detailTexts[side] = detailText;
    }
}
