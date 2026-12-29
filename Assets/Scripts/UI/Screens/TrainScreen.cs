using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 훈련과 훈련돌파. 카드를 고르면 위 칸에 훈련 단계 · 4개 스탯 · 비용이 나오고, 아래 슬라이더로 올릴 단계를 골라 훈련한다.
/// 상한에 닿으면 같은 버튼이 돌파로 바뀌어 상한을 연다. 아래 목록은 보유 카드 그대로라 다른 카드를 누르면 바로 바뀐다
/// </summary>
public class TrainScreen : TargetWorkScreen
{
    private const int StatCount = CardInstance.TrainStatCount;
    private const int CostChipCount = 2;
    //세 묶음(이름 + 단계 막대 / 스탯 2×2 / 비용 칩 + 안내)으로 나눠 묶음 사이만 넓게 벌린다. 카드 높이 안에서 가운데쯤
    private const float NameTop = TargetTop + 14f;
    private const float LevelTop = NameTop + 52f;
    private const float LevelHeight = 44f;
    private const float BarWidth = 600f;
    private const float BarHeight = 16f;
    private const float BarLeft = PreviewLeft + (PreviewWidth - BarWidth) * 0.5f;
    private const float BarTop = LevelTop + LevelHeight + 6f;
    private const int StatColumns = 2;
    private const float StatTop = BarTop + BarHeight + 40f;
    private const float StatRowHeight = 60f;
    private const float StatCellWidth = PreviewWidth / StatColumns;
    private const float CostTop = StatTop + StatRowHeight * (StatCount / StatColumns) + 38f;
    private const float CostChipWidth = 290f;
    private const float CostChipHeight = 64f;
    private const float CostChipGap = 24f;
    private const float CostIconSize = 52f;
    private const float BarSlideSeconds = 0.3f;
    private const float GainFadeDelay = 0.5f;
    private const float GainFadeSeconds = 0.6f;
    private const float FlashPeak = 0.2f;
    private const float BreakthroughGlossSeconds = 0.6f;
    private const float BreakthroughGlossStrength = 0.45f;
    private const float FlashSeconds = 0.28f;
    private const string PreviewColorTag = "<color=#F2C14E>";
    private const string MaxLevelColorTag = "<color=#6E7C92>";
    private const string MaxReason = "최대 훈련";

    /// <summary>
    /// 화면 제목 · 빈 칸 안내 · 실행 버튼
    /// </summary>
    protected override string Title => "훈련";
    protected override string EmptyMessage => "훈련할 카드를 선택하세요";
    protected override string ActionLabel => "훈련";

    /// <summary>
    /// 아래 버튼 위에 올릴 단계 슬라이더 한 줄
    /// </summary>
    protected override float WorkFooterHeight => StepSliderView.Height;

    [SerializeField] private TextMeshProUGUI _targetName;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private Image _levelBarAdded;
    [SerializeField] private Image _levelBarFill;
    [SerializeField] private StepSliderView _levelSlider;
    [SerializeField] private TextMeshProUGUI _limitText;
    [SerializeField] private TextMeshProUGUI[] _statLabels = new TextMeshProUGUI[StatCount];
    [SerializeField] private TextMeshProUGUI[] _statValues = new TextMeshProUGUI[StatCount];
    [SerializeField] private TextMeshProUGUI[] _statDeltas = new TextMeshProUGUI[StatCount];
    [SerializeField] private TextMeshProUGUI[] _statGains = new TextMeshProUGUI[StatCount];
    [SerializeField] private RectTransform[] _costChips = new RectTransform[CostChipCount];
    [SerializeField] private Image[] _costIcons = new Image[CostChipCount];
    [SerializeField] private CurrencyInfoTrigger[] _costInfos = new CurrencyInfoTrigger[CostChipCount];
    [SerializeField] private TextMeshProUGUI[] _costAmounts = new TextMeshProUGUI[CostChipCount];
    [SerializeField] private TextMeshProUGUI[] _costOwned = new TextMeshProUGUI[CostChipCount];
    [SerializeField] private TextMeshProUGUI _noteText;

    private readonly UiTween[] _gainTweens = new UiTween[StatCount];
    private UiTween _barTween;
    private UiTween _flashTween;
    private float _barLevelWidth;
    private float _barTargetWidth;

    //이름 · 단계 · 막대 · 스탯 2×2(이름 · 값 · 훈련 누적 · 이번 상승) · 비용 칩 2개 · 안내, 아래 줄에 슬라이더(돌파 때는 상한 안내)
    protected override void BuildTargetWork()
    {
        _targetName = CreatePreviewText("TargetName", 44f, UiPalette.Text1, NameTop, 56f);
        _levelText = CreatePreviewText("Level", 36f, UiPalette.Text1, LevelTop, LevelHeight);
        UiBuilder.CenterPivot(_levelText.rectTransform);

        Image track = UiBuilder.CreateImage(WorkPanel, "LevelBar", UiPalette.WithAlpha(UiPalette.Text1, 0.12f),
            UiSprites.ScrollHandle, Image.Type.Sliced);
        UiBuilder.Place(track.rectTransform, BarLeft, BarTop, BarWidth, BarHeight);

        _levelBarAdded = CreateBarFill(track.transform, "AddedFill", UiPalette.AccentGold);
        _levelBarFill = CreateBarFill(track.transform, "Fill", UiPalette.WithAlpha(UiPalette.Text1, 0.95f));

        _levelSlider = StepSliderView.Bake(WorkFooter, "LevelSlider", 1080f - SideMargin * 2f);

        _limitText = UiBuilder.CreateText(WorkFooter, "Limit", 34f, UiPalette.Text2, TextAlignmentOptions.Center);
        UiBuilder.Stretch(_limitText.rectTransform, 0f, 0f, 0f, 0f);

        for (int i = 0; i < StatCount; i++)
            BuildStatCell(i, PreviewLeft + i % StatColumns * StatCellWidth, StatTop + i / StatColumns * StatRowHeight);

        for (int i = 0; i < CostChipCount; i++)
            BuildCostChip(i);

        _noteText = CreatePreviewText("Note", 24f, UiPalette.Text3, CostTop + CostChipHeight + 8f, 34f);
    }

    //올릴 단계를 바꾸면 비용과 미리보기를 다시 그린다
    protected override void WireWork()
    {
        base.WireWork();
        _levelSlider.SetChangedHandler(OnLevelsChanged);
    }

    //대상을 바꾸면 올릴 단계를 1로 되돌리고 떠 있던 +N 을 지운다
    protected override void OnTargetChanged()
    {
        _levelSlider.SetRange(1, 1);

        for (int i = 0; i < StatCount; i++)
        {
            CancelTween(ref _gainTweens[i]);
            _statGains[i].text = string.Empty;
        }
    }

    //더 훈련도 돌파도 못 하는 카드는 막는다
    protected override string GetTargetBlockedReason(CardDisplayInfo info)
    {
        return GetStep(info.InstanceId) == TrainStep.Done ? MaxReason : null;
    }

    //이름 · 스탯은 늘 보이고, 단계 미리보기 · 비용 칩 · 버튼은 훈련 / 돌파 / 끝 에 따라 바뀐다
    protected override void RefreshTargetWork(CardDisplayInfo target, bool animate)
    {
        TrainStep step = GetStep(target.InstanceId);
        string[] labels = target.StatLabels;

        _targetName.text = PlayerLabelFormat.NameWithYear(target.Name, target.Year);
        _levelSlider.SetVisible(step == TrainStep.Train);

        for (int i = 0; i < StatCount; i++)
        {
            _statLabels[i].text = labels[i];
            ShowStat(i, target);
        }

        switch (step)
        {
            case TrainStep.Train:
                _levelSlider.SetRange(TrainManager.Instance.GetAffordableLevels(target.InstanceId), _levelSlider.Value);
                ShowTrain(target, animate);
                break;
            case TrainStep.Breakthrough:
                ShowLevel(target, 0, animate);
                ShowBreakthroughCost(target);
                break;
            default:
                ShowLevel(target, 0, animate);
                SetCostChipCount(0);
                _limitText.text = "훈련을 모두 마친 카드입니다";
                _noteText.text = string.Empty;
                SetAction(false, MaxReason);
                break;
        }
    }

    //훈련 · 돌파 중 지금 할 수 있는 것을 한다
    protected override void OnActionClicked()
    {
        switch (GetStep(TargetInstanceId))
        {
            case TrainStep.Train:
                Train();
                break;
            case TrainStep.Breakthrough:
                Breakthrough();
                break;
        }
    }

    //한 칸 = 스탯 이름 · 최종 값 · 오른쪽 아래 훈련 누적(+5). 이번에 오른 만큼(+1)은 누적 바로 위에 잠깐 떴다 사라진다
    private void BuildStatCell(int index, float left, float top)
    {
        _statLabels[index] = CreateStatText("StatLabel", 34f, UiPalette.Text2, TextAlignmentOptions.MidlineLeft,
            left + 16f, top, 120f, StatRowHeight);
        _statValues[index] = CreateStatNumber("StatValue", 44f, UiPalette.Text1, TextAlignmentOptions.MidlineRight,
            left + 126f, top, 104f, StatRowHeight);
        UiBuilder.CenterPivot(_statValues[index].rectTransform);
        _statDeltas[index] = CreateStatNumber("StatDelta", 24f, UiPalette.Text3, TextAlignmentOptions.MidlineLeft,
            left + 239f, top + 31f, 70f, 28f);
        _statGains[index] = CreateStatNumber("StatGain", 26f, UiPalette.AccentGold, TextAlignmentOptions.MidlineLeft,
            left + 239f, top + 3f, 70f, 28f);
        UiBuilder.CenterPivot(_statGains[index].rectTransform);
    }

    //스탯 칸 안의 글자 하나
    private TextMeshProUGUI CreateStatText(string name, float fontSize, Color color, TextAlignmentOptions alignment,
        float left, float top, float width, float height)
    {
        TextMeshProUGUI text = UiBuilder.CreateText(WorkPanel, name, fontSize, color, alignment);

        UiBuilder.Place(text.rectTransform, left, top, width, height);

        return text;
    }

    //스탯 칸 안의 숫자 하나 (이사만루)
    private TextMeshProUGUI CreateStatNumber(string name, float fontSize, Color color, TextAlignmentOptions alignment,
        float left, float top, float width, float height)
    {
        TextMeshProUGUI text = CreateStatText(name, fontSize, color, alignment, left, top, width, height);

        text.font = UiFontProvider.Card;

        return text;
    }

    //아이콘 · 드는 양 · 보유량
    private void BuildCostChip(int index)
    {
        Image plate = UiBuilder.CreateImage(WorkPanel, "CostChip", UiPalette.BgRow, UiSprites.ButtonPrimary, Image.Type.Sliced);
        _costChips[index] = plate.rectTransform;
        UiBuilder.Place(_costChips[index], 0f, CostTop, CostChipWidth, CostChipHeight);
        _costInfos[index] = CurrencyInfoTrigger.Attach(_costChips[index]);

        _costIcons[index] = UiBuilder.CreateImage(plate.transform, "Icon", Color.white);
        UiBuilder.Place(_costIcons[index].rectTransform, 12f, (CostChipHeight - CostIconSize) * 0.5f, CostIconSize, CostIconSize);
        _costIcons[index].preserveAspect = true;

        _costAmounts[index] = UiBuilder.CreateText(plate.transform, "Amount", 30f, UiPalette.Text1);
        UiBuilder.Place(_costAmounts[index].rectTransform, 76f, 4f, CostChipWidth - 88f, 34f);

        _costOwned[index] = UiBuilder.CreateText(plate.transform, "Owned", 22f, UiPalette.Text3);
        UiBuilder.Place(_costOwned[index].rectTransform, 76f, 36f, CostChipWidth - 88f, 24f);
    }

    //훈련 → 돌파 → 끝 순으로 지금 할 수 있는 것
    private static TrainStep GetStep(int instanceId)
    {
        if (TrainManager.Instance != null && TrainManager.Instance.CanTrain(instanceId))
            return TrainStep.Train;

        if (BreakthroughManager.Instance != null && BreakthroughManager.Instance.CanBreakthrough(instanceId))
            return TrainStep.Breakthrough;

        return TrainStep.Done;
    }

    //슬라이더를 끌거나 - · + 를 눌렀다. 카드 그림은 그대로라 단계 · 비용만 다시 그린다
    private void OnLevelsChanged(int levels)
    {
        if (CardDisplayInfo.TryCreate(TargetInstanceId, out CardDisplayInfo target))
            ShowTrain(target, true);
    }

    //고른 단계만큼의 미리보기와 비용. 슬라이더 오른쪽 끝은 가진 재화로 올릴 수 있는 만큼이고, 모자라도 1단계 비용은 보인다
    private void ShowTrain(CardDisplayInfo target, bool animate)
    {
        ShowLevel(target, _levelSlider.Value, animate);
        ShowTrainCost(target, _levelSlider.Value);
    }

    //Lv.12 → 22 / 50 과 막대. 올릴 만큼은 금색이다
    private void ShowLevel(CardDisplayInfo target, int addedLevels, bool animate)
    {
        int level = target.TrainLevel;
        int maxLevel = target.GetMaxTrainLevel();
        string preview = addedLevels > 0 ? $" → {PreviewColorTag}{level + addedLevels}</color>" : string.Empty;

        _levelText.text = $"Lv.{level}{preview}  {MaxLevelColorTag}/ {maxLevel}</color>";
        _levelBarFill.color = level >= maxLevel ? UiPalette.AccentGold : UiPalette.WithAlpha(UiPalette.Text1, 0.95f);
        SetBar(GetBarWidth(level, maxLevel), GetBarWidth(level + addedLevels, maxLevel), animate);
    }

    //포인트 · 훈련 카드. 모자란 쪽은 빨간 글자
    private void ShowTrainCost(CardDisplayInfo target, int levels)
    {
        (int pointCost, int trainCardCost) = TrainManager.Instance.GetTrainCost(target.InstanceId, levels);

        SetCostChipCount(CostChipCount);
        bool pointEnough = SetCostChip(0, pointCost, CurrencyType.Point);
        bool cardEnough = SetCostChip(1, trainCardCost, CurrencyType.TrainCard);

        _limitText.text = string.Empty;
        _noteText.text = $"능력치 총 +{levels * TrainManager.Instance.StatPointPerTrain} 무작위 분배";
        SetAction(pointEnough && cardEnough, ActionLabel);
    }

    //돌파 카드 한 칸. 돌파하면 상한이 얼마로 열리는지 알린다
    private void ShowBreakthroughCost(CardDisplayInfo target)
    {
        int cost = BreakthroughManager.Instance.GetBreakthroughCost(target.InstanceId);
        int openedLevel = BreakthroughManager.Instance.GetOpenedLevel(target.InstanceId);

        SetCostChipCount(1);
        bool enough = SetCostChip(0, cost, CurrencyType.BreakthroughCard) && cost > 0;

        _limitText.text = $"돌파하면 훈련 상한 {target.GetMaxTrainLevel()} → {PreviewColorTag}{openedLevel}</color>";
        _noteText.text = string.Empty;
        SetAction(enough, "돌파", true);
    }

    //비용 칩 하나를 채우고 보유량이 충분한지 돌려준다
    private bool SetCostChip(int index, int cost, CurrencyType type)
    {
        int owned = CurrencyManager.Instance == null ? 0 : CurrencyManager.Instance.GetAmount(type);
        bool enough = owned >= cost;

        _costIcons[index].sprite = UiSprites.Get(CurrencyIcons.GetPath(type));
        _costInfos[index].SetType(type);
        _costAmounts[index].text = cost.ToString("N0");
        _costAmounts[index].color = enough ? UiPalette.Text1 : UiPalette.StateOut;
        _costOwned[index].text = $"보유 {owned:N0}";

        return enough;
    }

    //칩 수에 맞춰 가운데로 모은다
    private void SetCostChipCount(int count)
    {
        float rowWidth = count * CostChipWidth + Mathf.Max(0, count - 1) * CostChipGap;
        float left = PreviewLeft + (PreviewWidth - rowWidth) * 0.5f;

        for (int i = 0; i < CostChipCount; i++)
        {
            bool shown = i < count;

            _costChips[i].gameObject.SetActive(shown);

            if (shown)
                UiBuilder.Place(_costChips[i], left + i * (CostChipWidth + CostChipGap), CostTop, CostChipWidth, CostChipHeight);
        }
    }

    //홈 안에서 왼쪽부터 차는 막대 하나
    private static Image CreateBarFill(Transform track, string name, Color color)
    {
        Image fill = UiBuilder.CreateImage(track, name, color, UiSprites.ScrollHandle, Image.Type.Sliced);
        UiBuilder.Place(fill.rectTransform, 0f, 0f, 0f, BarHeight);

        return fill;
    }

    //레벨만큼의 막대 폭. 둥근 끝이 찌그러지지 않게 높이만큼은 그린다
    private static float GetBarWidth(int level, int maxLevel)
    {
        return maxLevel > 0 ? Mathf.Max(BarHeight, BarWidth * Mathf.Clamp01((float)level / maxLevel)) : 0f;
    }

    //지금 단계(흰색)와 올릴 단계(금색) 막대. animate 면 늘어나는 연출
    private void SetBar(float levelWidth, float targetWidth, bool animate)
    {
        CancelTween(ref _barTween);

        if (!animate)
        {
            ApplyBar(levelWidth, targetWidth);
            return;
        }

        float fromLevel = _barLevelWidth;
        float fromTarget = _barTargetWidth;

        _barTween = UiAnimator.Play(BarSlideSeconds,
            t => ApplyBar(Mathf.LerpUnclamped(fromLevel, levelWidth, t), Mathf.LerpUnclamped(fromTarget, targetWidth, t)),
            () => ApplyBar(levelWidth, targetWidth), UiEase.OutCubic);
    }

    //지금 폭을 기억하고 두 막대에 입힌다
    private void ApplyBar(float levelWidth, float targetWidth)
    {
        _barLevelWidth = levelWidth;
        _barTargetWidth = targetWidth;
        _levelBarFill.rectTransform.sizeDelta = new Vector2(levelWidth, BarHeight);
        _levelBarAdded.rectTransform.sizeDelta = new Vector2(targetWidth, BarHeight);
    }

    //고른 단계만큼 훈련. 카드에서 오른 스탯으로 빛줄기가 날아가고, 닿는 순간 값이 오르며 +N 이 뜬다
    private void Train()
    {
        if (TrainManager.Instance == null || !CardDisplayInfo.TryCreate(TargetInstanceId, out CardDisplayInfo before))
            return;

        if (!TrainManager.Instance.Train(TargetInstanceId, _levelSlider.Value))
        {
            Notify("포인트나 훈련 카드가 부족합니다", false);
            RefreshTarget(false);
            return;
        }

        RefreshTarget(true);

        if (!CardDisplayInfo.TryCreate(TargetInstanceId, out CardDisplayInfo after))
            return;

        UpgradeFx.SetStyle(UpgradeFxStyle.Train);
        UpgradeFx.PlayRise();

        int order = 0;

        for (int i = 0; i < StatCount; i++)
        {
            if (after.GetFinalStat(i) > before.GetFinalStat(i))
                SendGain(i, before, after, order++);
        }

        UiEffects.Pop(_levelText.transform, 0.85f, 0.22f);
        FlashCard(FlashPeak, FlashSeconds);
        Grid.RefreshCard(TargetInstanceId);
    }

    //돌파. 훈련 상한을 연다
    private void Breakthrough()
    {
        if (BreakthroughManager.Instance == null)
            return;

        if (!BreakthroughManager.Instance.Breakthrough(TargetInstanceId))
        {
            Notify("돌파 카드가 부족합니다", false);
            RefreshTarget(false);
            return;
        }

        RefreshTarget(true);
        Grid.RefreshCard(TargetInstanceId);

        UpgradeFx.SetStyle(UpgradeFxStyle.Breakthrough);
        UpgradeFx.PlayImpact();
        TargetCard.PlayGloss(BreakthroughGlossSeconds, BreakthroughGlossStrength);
        UiEffects.Pop(TargetCard.Root, 0.94f, 0.26f);
        UiEffects.Pop(_levelText.transform, 0.7f, 0.3f);
        FlashCard(0.25f, 0.32f);

        Notify($"훈련 상한이 {BreakthroughManager.Instance.GetOpenedLevel(TargetInstanceId)}까지 열렸습니다", true);
    }

    //스탯 값과 그중 훈련으로 오른 몫
    private void ShowStat(int index, in CardDisplayInfo info)
    {
        int trainDelta = info.GetTrainDelta(index);

        _statValues[index].text = CardNumberTexts.Get(info.GetFinalStat(index));
        _statDeltas[index].text = trainDelta > 0 ? $"+{CardNumberTexts.Get(trainDelta)}" : string.Empty;
    }

    //빛줄기가 닿을 때까지 옛 값을 두었다가, 닿으면 새 값으로 바꾼다. 그 전에 다시 훈련하면 새 줄기가 이어받는다
    private void SendGain(int index, CardDisplayInfo before, CardDisplayInfo after, int order)
    {
        float arrival = UpgradeFx.PlayFlight(_statValues[index].rectTransform, order);

        CancelTween(ref _gainTweens[index]);
        _statGains[index].text = string.Empty;
        ShowStat(index, before);

        _gainTweens[index] = UiAnimator.Play(arrival, null, () =>
        {
            ShowStat(index, after);
            ShowGain(index, after.GetFinalStat(index) - before.GetFinalStat(index));
        }, UiEase.Linear);
    }

    //오른 스탯 옆에 금색 +N 이 튀어나왔다 사라진다. 연달아 눌러도 앞의 것을 끊고 새로 띄운다
    private void ShowGain(int index, int gain)
    {
        TextMeshProUGUI text = _statGains[index];

        CancelTween(ref _gainTweens[index]);
        text.text = $"+{CardNumberTexts.Get(gain)}";
        text.color = UiPalette.AccentGold;
        UiEffects.Pop(text.transform, 0.5f, 0.24f);
        UiEffects.Pop(_statValues[index].transform, 0.8f, 0.24f);

        _gainTweens[index] = UiAnimator.Play(GainFadeSeconds,
            t => text.color = UiPalette.WithAlpha(UiPalette.AccentGold, 1f - t),
            () => text.text = string.Empty, UiEase.Linear, GainFadeDelay);
    }

    //연달아 눌러도 번쩍임이 쌓이지 않게 앞의 것을 끊는다
    private void FlashCard(float peak, float seconds)
    {
        Image flash = CardFlash;

        CancelTween(ref _flashTween);
        _flashTween = UiAnimator.Play(seconds,
            t => flash.color = UiPalette.WithAlpha(Color.white, peak * UiEase.Pulse(t)),
            () => flash.color = UiPalette.WithAlpha(Color.white, 0f), UiEase.Linear);
    }

    //돌던 트윈을 끊고 비운다
    private static void CancelTween(ref UiTween tween)
    {
        UiAnimator.Cancel(tween);
        tween = null;
    }

    //지금 카드로 할 수 있는 것
    private enum TrainStep
    {
        Train,
        Breakthrough,
        Done
    }
}
