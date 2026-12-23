using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 업적 단계 한 줄. 아이콘 · 이름 · 진행 막대 · 보상 · 받기 버튼.
/// 이미 깬 단계는 검은 막을 씌우고 버튼 자리에 완료 표시를 둔다. 스크롤하면 다른 단계로 다시 채워 쓴다
/// </summary>
public class AchievementRowView : UiWidgetBehaviour
{
    public const float RowHeight = 172f;

    private const string IconResourcePrefix = "Lobby/Icons/icon_";
    private const string CheckSprite = "Common/check_circle";
    private const float IconLeft = 34f;
    private const float IconSize = 76f;
    private const float TextLeft = 142f;
    private const float TitleWidth = 500f;
    private const float BarWidth = 300f;
    private const float BarHeight = 14f;
    private const float ProgressLeft = TextLeft + BarWidth + 22f;
    private const float ProgressWidth = 180f;
    private const float ButtonRight = 28f;
    private const float ButtonWidth = 168f;
    private const float ButtonHeight = 92f;
    private const float RewardRight = ButtonRight + ButtonWidth + 20f;
    private const float RewardWidth = 150f;
    private const float RewardHeight = 148f;
    private const float RewardIconSize = 72f;
    private const float ShadeAlpha = 0.5f;
    private const float CheckSize = 60f;

    private Image _icon;
    private TextMeshProUGUI _titleText;
    private TextMeshProUGUI _stepText;
    private TextMeshProUGUI _progressText;
    private Image _barFill;
    private Image _rewardIcon;
    private TextMeshProUGUI _rewardText;
    private CurrencyInfoTrigger _rewardInfo;
    private Button _claimButton;
    private TextMeshProUGUI _claimLabel;
    private GameObject _clearedLayer;
    private UnityAction<int> _onClaim;
    private int _seriesIndex;

    /// <summary>
    /// 줄을 만든다. 받기를 누르면 채워 둔 업적 번호를 넘긴다. 세로 자리는 호출부가 정한다
    /// </summary>
    public static AchievementRowView Create(Transform parent, UnityAction<int> onClaim)
    {
        AchievementRowView row = CreateNode<AchievementRowView>(parent, "AchievementRow");

        row._onClaim = onClaim;
        row.BuildWidget();

        return row;
    }

    /// <summary>
    /// 업적의 한 단계로 채운다. value 는 지금까지 쌓인 기록
    /// </summary>
    public void Fill(int seriesIndex, AchievementSeries series, int stepIndex, int value, AchievementRowState state)
    {
        AchievementStep step = series.Steps[stepIndex];
        bool claimable = state == AchievementRowState.Claimable;

        _seriesIndex = seriesIndex;
        _icon.sprite = UiSprites.Get(IconResourcePrefix + series.IconName);
        _icon.color = claimable ? UiPalette.AccentGold : UiPalette.Text2;
        _titleText.text = AchievementTexts.GetTitle(series, stepIndex);
        _stepText.text = $"{stepIndex + 1} / {series.Steps.Count} 단계";
        _progressText.text = AchievementTexts.GetProgress(series, stepIndex, value);
        _rewardIcon.sprite = UiSprites.Get(CurrencyIcons.GetPath(step.Reward.Type));
        _rewardText.text = $"x{step.Reward.Amount:N0}";
        _rewardInfo.SetType(step.Reward.Type);

        SetBar(Mathf.Clamp01((float)value / step.Goal), claimable);
        SetButton(claimable);
        _claimButton.gameObject.SetActive(state != AchievementRowState.Cleared);
        _clearedLayer.SetActive(state == AchievementRowState.Cleared);
    }

    //막대를 비율만큼 채운다. 둥근 끝이 찌그러지지 않게 조금이라도 있으면 막대 높이만큼은 채운다
    private void SetBar(float ratio, bool claimable)
    {
        _barFill.enabled = ratio > 0f;
        _barFill.color = claimable ? UiPalette.AccentGold : UiPalette.StateReserved;
        _barFill.rectTransform.sizeDelta = new Vector2(Mathf.Max(BarHeight, BarWidth * ratio), BarHeight);
    }

    //받을 수 있을 때만 흰 버튼. 아니면 어둡게 두고 누르지 못한다
    private void SetButton(bool claimable)
    {
        _claimButton.interactable = claimable;
        _claimButton.targetGraphic.color = claimable ? UiPalette.ButtonPrimary : UiPalette.WithAlpha(UiPalette.BgRow, 0.45f);
        _claimLabel.color = claimable ? UiPalette.ButtonPrimaryText : UiPalette.Text3;
    }

    //깎인 판 위에 [아이콘][이름 · 막대 · 단계][보상][버튼], 맨 위에 완료 막
    private void BuildWidget()
    {
        Image panel = BroadcastPanel.Create(Root, "Panel");
        UiBuilder.Stretch(panel.rectTransform, 0f, 0f, 0f, 0f);

        _icon = UiBuilder.CreateImage(Root, "Icon", UiPalette.Text2);
        _icon.preserveAspect = true;
        UiBuilder.PlaceMiddle(_icon.rectTransform, IconLeft, 0f, IconSize, IconSize);

        _titleText = UiBuilder.CreateText(Root, "Title", 38f, UiPalette.Text1);
        UiBuilder.PlaceMiddle(_titleText.rectTransform, TextLeft, 44f, TitleWidth, 50f);
        _titleText.fontStyle = FontStyles.Bold;

        BuildBar();

        _stepText = UiBuilder.CreateText(Root, "Step", 26f, UiPalette.Text3);
        UiBuilder.PlaceMiddle(_stepText.rectTransform, TextLeft, -46f, TitleWidth, 36f);

        BuildReward();

        _claimButton = UiBuilder.CreateButton(Root, "ClaimButton", "받기", 34f, true, OnClaimClicked, out _claimLabel);
        BroadcastPanel.ApplyButtonStyle(_claimButton, true);
        _claimLabel.fontStyle = FontStyles.Bold;
        UiBuilder.PlaceMiddleRight(_claimButton.GetComponent<RectTransform>(), ButtonRight, 0f, ButtonWidth, ButtonHeight);

        BuildClearedLayer();
    }

    //진행 막대와 그 옆 진행 글자
    private void BuildBar()
    {
        Image track = UiBuilder.CreateImage(Root, "BarTrack", UiPalette.WithAlpha(Color.white, 0.1f),
            UiSprites.ScrollHandle, Image.Type.Sliced);
        UiBuilder.PlaceMiddle(track.rectTransform, TextLeft, -4f, BarWidth, BarHeight);

        _barFill = UiBuilder.CreateImage(track.transform, "Fill", UiPalette.StateReserved,
            UiSprites.ScrollHandle, Image.Type.Sliced);
        UiBuilder.PlaceMiddle(_barFill.rectTransform, 0f, 0f, BarHeight, BarHeight);

        _progressText = UiBuilder.CreateText(Root, "Progress", 28f, UiPalette.Text2);
        UiBuilder.PlaceMiddle(_progressText.rectTransform, ProgressLeft, -4f, ProgressWidth, 38f);
    }

    //보상 아이콘과 수량. 누르면 재화 설명이 뜬다
    private void BuildReward()
    {
        RectTransform reward = UiBuilder.CreateRect(Root, "Reward");
        UiBuilder.PlaceMiddleRight(reward, RewardRight, 0f, RewardWidth, RewardHeight);
        _rewardInfo = CurrencyInfoTrigger.Attach(reward);

        _rewardIcon = UiBuilder.CreateImage(reward, "Icon", Color.white);
        _rewardIcon.preserveAspect = true;
        UiBuilder.PlaceMiddle(_rewardIcon.rectTransform, (RewardWidth - RewardIconSize) * 0.5f, 22f, RewardIconSize, RewardIconSize);

        _rewardText = BroadcastPanel.CreateNumber(reward, "Amount", 34f, UiPalette.Text1);
        UiBuilder.PlaceMiddle(_rewardText.rectTransform, 0f, -42f, RewardWidth, 44f);
    }

    //줄 전체를 덮는 검은 막과 버튼 자리의 체크 · 완료
    private void BuildClearedLayer()
    {
        Image shade = UiBuilder.CreateImage(Root, "ClearedShade", UiPalette.WithAlpha(Color.black, ShadeAlpha),
            UiSprites.CutFill, Image.Type.Sliced);
        UiBuilder.Stretch(shade.rectTransform, 0f, 0f, 0f, 0f);
        _clearedLayer = shade.gameObject;

        Image check = UiBuilder.CreateImage(shade.transform, "Check", Color.white, CheckSprite);
        UiBuilder.PlaceMiddleRight(check.rectTransform, ButtonRight + (ButtonWidth - CheckSize) * 0.5f, 20f, CheckSize, CheckSize);

        TextMeshProUGUI label = UiBuilder.CreateText(shade.transform, "Label", 30f, UiPalette.Text1, TextAlignmentOptions.Center);
        label.fontStyle = FontStyles.Bold;
        label.text = "완료";
        UiBuilder.PlaceMiddleRight(label.rectTransform, ButtonRight, -38f, ButtonWidth, 40f);
    }

    //채워 둔 업적 번호를 넘긴다
    private void OnClaimClicked()
    {
        _onClaim?.Invoke(_seriesIndex);
    }
}
