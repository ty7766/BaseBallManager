using TMPro;
using UnityEngine;

/// <summary>
/// 경기 중 현재 타자 · 투수 칩 (명세 1-1 · 중계 그래픽 B안). 실제 카드 옆에 OVR · 역할 · 이름을 위아래로 쌓는다.
/// 바탕은 놓인 판이 맡는다. 오른쪽 칩은 카드 · 글자를 거울처럼 뒤집어 둔다
/// </summary>
public class PlayerChipView : UiWidgetBehaviour
{
    /// <summary>
    /// 칩 높이
    /// </summary>
    public const float ChipHeight = CardWidth * CardView.BaseHeight / CardView.BaseWidth;

    private const float CardWidth = 216f;
    private const float TextGap = 16f;
    private const float OvrTop = 82f;
    private const float RoleTop = OvrTop + 44f;
    private const float NameTop = RoleTop + 38f;
    private const float NameHeight = 54f;
    private const float NameFontSize = 40f;
    private const float MinNameFontSize = 24f;
    private const string PitcherRole = "투수";

    //아직 아무도 그리지 않은 칩
    private const int NoShownPlayer = int.MinValue;

    [SerializeField] private CardView _card;
    [SerializeField] private TextMeshProUGUI _roleText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _ovrText;

    //지금 칩에 그려진 선수. 같은 선수를 다시 받으면 글자를 새로 만들지 않는다
    private int _shownInstanceId = NoShownPlayer;
    private int _shownOvr;
    private int _shownBattingOrder;
    private bool _shownIsPlayerCard;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static PlayerChipView Bake(Transform parent, float width, bool alignRight)
    {
        PlayerChipView view = CreateNode<PlayerChipView>(parent, "PlayerChip");

        view.BuildWidget(width, alignRight);

        return view;
    }

    /// <summary>
    /// 타자 칩. 타순을 역할에 함께 표기한다
    /// </summary>
    public void SetHitter(HitterSnapshot snapshot, int battingOrder, bool isPlayerCard)
    {
        if (!TryUpdateShownPlayer(snapshot.InstanceId, snapshot.OVR, battingOrder, isPlayerCard))
            return;

        _roleText.text = $"{battingOrder}번 타자";
        _nameText.text = snapshot.Name;
        ApplyCard(snapshot.InstanceId, snapshot.OVR, isPlayerCard);
    }

    /// <summary>
    /// 투수 칩
    /// </summary>
    public void SetPitcher(PitcherSnapshot snapshot, bool isPlayerCard)
    {
        if (!TryUpdateShownPlayer(snapshot.InstanceId, snapshot.OVR, 0, isPlayerCard))
            return;

        _roleText.text = PitcherRole;
        _nameText.text = snapshot.Name;
        ApplyCard(snapshot.InstanceId, snapshot.OVR, isPlayerCard);
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget(float width, bool alignRight)
    {
        UiBuilder.Place(Root, 0f, 0f, width, ChipHeight);

        _card = CardView.Bake(Root, CardWidth, false);

        float textLeft = CardWidth + TextGap;
        float textWidth = width - textLeft;
        TextAlignmentOptions align = alignRight ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.MidlineLeft;

        _ovrText = BroadcastPanel.CreateNumber(Root, "Ovr", 36f, UiPalette.Text1, align);
        _roleText = UiBuilder.CreateLabel(Root, "Role", PitcherRole, 26f, UiPalette.Text2, align);
        _nameText = UiBuilder.CreateText(Root, "Name", NameFontSize, UiPalette.Text1, align);
        _nameText.fontStyle = FontStyles.Bold;
        _nameText.enableAutoSizing = true;
        _nameText.fontSizeMin = MinNameFontSize;
        _nameText.fontSizeMax = NameFontSize;

        if (alignRight)
        {
            UiBuilder.PlaceRight(_card.Root, 0f, 0f, CardWidth, ChipHeight);
            UiBuilder.PlaceRight(_ovrText.rectTransform, textLeft, OvrTop, textWidth, 42f);
            UiBuilder.PlaceRight(_roleText.rectTransform, textLeft, RoleTop, textWidth, 34f);
            UiBuilder.PlaceRight(_nameText.rectTransform, textLeft, NameTop, textWidth, NameHeight);
            return;
        }

        UiBuilder.Place(_card.Root, 0f, 0f, CardWidth, ChipHeight);
        UiBuilder.Place(_ovrText.rectTransform, textLeft, OvrTop, textWidth, 42f);
        UiBuilder.Place(_roleText.rectTransform, textLeft, RoleTop, textWidth, 34f);
        UiBuilder.Place(_nameText.rectTransform, textLeft, NameTop, textWidth, NameHeight);
    }

    //카드 · OVR 색. 내 카드만 카드 종류 색으로 OVR 을 칠한다
    private void ApplyCard(int snapshotId, int ovr, bool isPlayerCard)
    {
        _ovrText.text = ovr.ToString();
        _ovrText.color = UiPalette.Text1;

        if (!CardDisplayInfo.TryCreateForSnapshot(snapshotId, isPlayerCard, out CardDisplayInfo info))
        {
            _card.SetEmpty(string.Empty);
            return;
        }

        _card.SetCard(info);

        if (isPlayerCard)
            _ovrText.color = CardVisualLookup.GetTypeColor(info.CardType);
    }

    //그려진 선수와 다를 때만 기록하고 true. 투수는 타순이 0 이라 타자와 섞이지 않는다
    private bool TryUpdateShownPlayer(int instanceId, int ovr, int battingOrder, bool isPlayerCard)
    {
        if (instanceId == _shownInstanceId && ovr == _shownOvr && battingOrder == _shownBattingOrder && isPlayerCard == _shownIsPlayerCard)
            return false;

        _shownInstanceId = instanceId;
        _shownOvr = ovr;
        _shownBattingOrder = battingOrder;
        _shownIsPlayerCard = isPlayerCard;
        return true;
    }
}
