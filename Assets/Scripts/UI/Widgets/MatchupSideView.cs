using TMPro;
using UnityEngine;

/// <summary>
/// 경기 중 한 팀의 현재 선수 판. 공격이면 타자와 다음 타자, 수비면 투수와 체력 바를 보여 준다.
/// 스코어보드와 같은 자리(원정 왼쪽 · 홈 오른쪽)에 고정하고, 공수가 바뀌면 내용만 바뀐다
/// </summary>
public class MatchupSideView : UiWidgetBehaviour
{
    /// <summary>
    /// 판 높이 (카드 + 아랫줄)
    /// </summary>
    public const float PanelHeight = BottomLineTop + BottomLineHeight + ChipTop;

    private const float ChipInset = 18f;
    private const float ChipTop = 18f;
    private const float BottomLineTop = ChipTop + PlayerChipView.ChipHeight + 14f;
    private const float BottomLineHeight = 44f;
    private const float NextLabelWidth = 124f;

    [SerializeField] private PlayerChipView _chip;
    [SerializeField] private RectTransform _nextBatterLine;
    [SerializeField] private TextMeshProUGUI _nextBatterText;
    [SerializeField] private StaminaBarView _staminaBar;

    /// <summary>
    /// 위젯을 조립한다. 오른쪽(홈) 판은 카드 · 글자를 거울처럼 뒤집는다 (프리팹 베이크 시점)
    /// </summary>
    public static MatchupSideView Bake(Transform parent, string name, float width, bool alignRight)
    {
        MatchupSideView view = CreateNode<MatchupSideView>(parent, name);

        view.BuildWidget(width, alignRight);

        return view;
    }

    /// <summary>
    /// 공격 중: 지금 타자와 다음 타자
    /// </summary>
    public void ShowBatting(HitterSnapshot batter, int battingOrder, HitterSnapshot nextBatter, bool isPlayerCard)
    {
        SetBatting(true);
        _chip.SetHitter(batter, battingOrder, isPlayerCard);
        _nextBatterText.text = nextBatter.DisplayName;
    }

    /// <summary>
    /// 수비 중: 지금 투수와 남은 체력
    /// </summary>
    public void ShowPitching(PitcherState pitcherState, bool isPlayerCard)
    {
        SetBatting(false);

        if (pitcherState != null)
            _chip.SetPitcher(pitcherState.Snapshot, isPlayerCard);

        _staminaBar.Refresh(pitcherState);
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget(float width, bool alignRight)
    {
        UiBuilder.Place(Root, 0f, 0f, width, PanelHeight);

        RectTransform panel = BroadcastPanel.Create(Root, "Panel").rectTransform;
        UiBuilder.Stretch(panel, 0f, 0f, 0f, 0f);

        float lineWidth = width - ChipInset * 2f;

        _chip = PlayerChipView.Bake(panel, lineWidth, alignRight);
        UiBuilder.Place(_chip.Root, ChipInset, ChipTop, lineWidth, PlayerChipView.ChipHeight);

        BuildNextBatterLine(panel, lineWidth, alignRight);

        _staminaBar = StaminaBarView.Bake(panel, lineWidth, BottomLineHeight);
        UiBuilder.Place(_staminaBar.Root, ChipInset, BottomLineTop, lineWidth, BottomLineHeight);
        _staminaBar.SetVisible(false);
    }

    //"다음 타자" + 이름 한 줄. 오른쪽 판은 이름표가 오른쪽 끝에 온다
    private void BuildNextBatterLine(RectTransform panel, float width, bool alignRight)
    {
        TextAlignmentOptions align = alignRight ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.MidlineLeft;

        _nextBatterLine = UiBuilder.CreateRect(panel, "NextBatterLine");
        UiBuilder.Place(_nextBatterLine, ChipInset, BottomLineTop, width, BottomLineHeight);

        TextMeshProUGUI label = UiBuilder.CreateLabel(_nextBatterLine, "NextLabel", "다음 타자", 26f, UiPalette.Text3, align);
        _nextBatterText = UiBuilder.CreateText(_nextBatterLine, "NextBatter", 32f, UiPalette.Text2, align);
        _nextBatterText.overflowMode = TextOverflowModes.Ellipsis;

        UiBuilder.Place(label.rectTransform, alignRight ? width - NextLabelWidth : 0f, 0f, NextLabelWidth, BottomLineHeight);
        UiBuilder.Place(_nextBatterText.rectTransform, alignRight ? 0f : NextLabelWidth, 0f, width - NextLabelWidth, BottomLineHeight);
    }

    //아랫줄을 공격(다음 타자) · 수비(체력 바)에 맞춰 바꾼다
    private void SetBatting(bool batting)
    {
        _nextBatterLine.gameObject.SetActive(batting);
        _staminaBar.SetVisible(!batting);
    }
}
