using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 카드 강화. 카드를 고르면 아래 목록이 재료(같은 카드 + 강화 전용 카드)로 바뀐다.
/// 재료를 고를수록 오른쪽 포인트 막대가 차고 오를 단계(+3 → +5)를 미리 보여 준다. 한 단계를 다 채우지 않아도 넣을 수 있다
/// </summary>
public class EnhanceScreen : TargetWorkScreen
{
    private const int StatCount = CardInstance.TrainStatCount;
    private const int StatColumns = 2;
    //글자 크기와 줄 높이는 훈련 화면의 세부 능력치와 같다
    private const float StatRowHeight = 60f;
    private const float StatFontSize = 44f;
    //열 간격은 왼쪽 열의 오를 값과 오른쪽 열의 이름이 붙어 보이지 않을 만큼
    private const float StatInset = 8f;
    private const float StatColumnStep = 338f;
    private const float StatWidth = 298f;
    private const float NoteFontSize = 46f;
    private const float MedalWidth = 150f;
    private const float MedalHeight = MedalWidth * 208f / 240f;
    private const float MedalFontSize = 66f;
    private const float MedalWideFontSize = 55f;
    private const float ArrowWidth = 104f;
    private const float ArrowHeight = ArrowWidth * 164f / 330f;
    private const float MedalGap = 24f;
    //세 묶음(이름 + 메달 / 포인트 막대 / 스탯)으로 나눠 묶음 사이만 넓게 벌린다. 이름 글자 윗변이 카드 윗변에 온다
    private const float NameTop = TargetTop - 6f;
    private const float MedalTop = NameTop + 62f;
    private const float GaugeTop = MedalTop + MedalHeight + 40f;
    private const float StatTop = GaugeTop + EnhanceGaugeView.Height + 40f;
    private const float SurplusTop = StatTop + StatRowHeight * 2f;
    //재료가 없으면 지금 메달 하나만 가운데, 고르면 왼쪽으로 비켜서며 화살표 · 오를 메달이 나온다
    private const float MedalRowWidth = MedalWidth * 2f + ArrowWidth + MedalGap * 2f;
    private const float MedalRowLeft = PreviewLeft + (PreviewWidth - MedalRowWidth) * 0.5f;
    private const float MedalSingleLeft = PreviewLeft + (PreviewWidth - MedalWidth) * 0.5f;
    private const float MedalSlideSeconds = 0.22f;
    private const float GaugeWidth = 560f;
    //강화 연출 — 한 단계씩 올라가는 간격
    private const float StepSeconds = 0.3f;
    private const float SettleSeconds = 0.5f;
    //단계가 다 올랐을 때 카드를 훑는 광택
    private const float GlossSeconds = 0.6f;
    private const float GlossStrength = 0.45f;
    private const float GlossDelay = 0.12f;
    private const string ArrowSprite = "Gacha/swipe_arrow";
    private const string PreviewColorTag = "<color=#F2C14E>";
    private const string StatValueColorTag = "<color=#F3F6FA>";
    //스탯 이름 길이와 상관없이 값 · 화살표 · 오른 값이 세로로 줄을 맞추는 자리
    private const string StatNameTag = "<size=34>";
    private const string StatValueTag = "</size><pos=104>";
    private const string StatArrowTag = "<pos=181><size=34>→</size><pos=222>";
    private const string MaxReason = "최대 강화";
    private static readonly Color EmptyMedalColor = new Color(0.36f, 0.38f, 0.42f, 1f);
    private static readonly Color EmptyMedalInk = new Color(0.1f, 0.11f, 0.13f, 1f);

    /// <summary>
    /// 화면 제목 · 빈 칸 안내 · 실행 버튼
    /// </summary>
    protected override string Title => "강화";
    protected override string EmptyMessage => "강화할 카드를 선택하세요";
    protected override string ActionLabel => "강화";

    /// <summary>
    /// 카드를 고르면 목록이 재료로 바뀐다
    /// </summary>
    protected override string MaterialListLabel => "재료 카드";

    /// <summary>
    /// 재료가 없을 때 문구. 이미 최대면 따로 알린다
    /// </summary>
    protected override string MaterialEmptyMessage =>
        IsTargetMaxed() ? "최대 강화 카드입니다" : "카드가 없습니다";

    /// <summary>
    /// 고른 같은 카드
    /// </summary>
    protected override IReadOnlyCollection<int> MaterialSelection => _selectedMaterialIds;

    [SerializeField] private TextMeshProUGUI _targetName;
    [SerializeField] private Image _currentMedal;
    [SerializeField] private TextMeshProUGUI _currentMedalText;
    [SerializeField] private Image _arrow;
    [SerializeField] private Image _nextMedal;
    [SerializeField] private TextMeshProUGUI _nextMedalText;
    [SerializeField] private EnhanceGaugeView _gauge;
    [SerializeField] private TextMeshProUGUI[] _statTexts = new TextMeshProUGUI[StatCount];
    [SerializeField] private TextMeshProUGUI _surplusText;

    private readonly List<CardInstance> _materials = new List<CardInstance>(16);
    private readonly List<int> _selectedMaterialIds = new List<int>(10);

    private EnhanceCardTileView _enhanceCardTile;
    private UiTween _medalSlide;
    private bool _medalPairShown = true;
    private int _selectedEnhanceCards;
    private CurrencyType _enhanceCardType;
    private int _pointPerEnhanceCard;
    private int _ownedEnhanceCards;
    private int _shownGain;
    private bool _medalFontApplied;
    private ConfirmPopupView _confirmPopup;

    private bool HasMaterial => _selectedMaterialIds.Count + _selectedEnhanceCards > 0;
    private int MaxLevel => EnhanceManager.Instance != null ? EnhanceManager.Instance.MaxEnhanceLevel : 0;

    /// <summary>
    /// 재료 확인 창이 열려 있으면 그것부터 닫는다
    /// </summary>
    public override bool HandleBack()
    {
        if (_confirmPopup != null && _confirmPopup.IsOpen)
        {
            _confirmPopup.Close();
            return true;
        }

        return base.HandleBack();
    }

    //이름 · 지금 메달 → 오를 메달 / 포인트 막대 / 세부 스탯. 맨 아래는 버려지는 포인트가 있을 때만 뜨는 경고
    protected override void BuildTargetWork()
    {
        _targetName = CreatePreviewText("TargetName", 40f, UiPalette.Text1, NameTop, 48f);

        _currentMedal = CreateMedal("CurrentMedal", MedalRowLeft, MedalTop, out _currentMedalText);

        _arrow = UiBuilder.CreateImage(WorkPanel, "Arrow", UiPalette.Text1, ArrowSprite);
        UiBuilder.CenterPivot(UiBuilder.Place(_arrow.rectTransform, MedalRowLeft + MedalWidth + MedalGap,
            MedalTop + (MedalHeight - ArrowHeight) * 0.5f, ArrowWidth, ArrowHeight));
        _arrow.preserveAspect = true;

        _nextMedal = CreateMedal("NextMedal", MedalRowLeft + MedalWidth + MedalGap * 2f + ArrowWidth, MedalTop,
            out _nextMedalText);

        _gauge = EnhanceGaugeView.Bake(WorkPanel, GaugeWidth);
        UiBuilder.Place(_gauge.Root, PreviewLeft + (PreviewWidth - GaugeWidth) * 0.5f, GaugeTop, GaugeWidth, EnhanceGaugeView.Height);

        for (int i = 0; i < StatCount; i++)
        {
            _statTexts[i] = UiBuilder.CreateText(WorkPanel, "Stat", StatFontSize, UiPalette.Text2, TextAlignmentOptions.MidlineLeft);
            UiBuilder.Place(_statTexts[i].rectTransform, PreviewLeft + StatInset + i % StatColumns * StatColumnStep,
                StatTop + i / StatColumns * StatRowHeight, StatWidth, StatRowHeight);
            UiBuilder.CenterPivot(_statTexts[i].rectTransform);
        }

        _surplusText = CreatePreviewText("Surplus", 24f, UiPalette.AccentGold, SurplusTop, 32f);
    }

    //카드 앞면 글꼴은 런타임에 만들어지므로 처음 보일 때 입힌다
    protected override void OnWorkShown()
    {
        if (_medalFontApplied)
            return;

        _medalFontApplied = true;

        foreach (TextMeshProUGUI label in new[] { _currentMedalText, _nextMedalText })
        {
            label.font = UiFontProvider.Card;
            label.fontSharedMaterial = CardTextMaterials.Emboss;
        }
    }

    //재료 목록의 카드마다 채워지는 포인트를 쪽지로 얹는다
    protected override void WireWork()
    {
        base.WireWork();
        Grid.SetNote(GetMaterialNote);
    }

    //화면을 떠나면 확인 창도 닫는다
    protected override void OnHidden()
    {
        if (_confirmPopup != null)
            _confirmPopup.CloseImmediately();

        base.OnHidden();
    }

    //대상을 바꾸면 고르던 재료는 비운다
    protected override void OnTargetChanged()
    {
        _selectedMaterialIds.Clear();
        _selectedEnhanceCards = 0;
        _shownGain = 0;
    }

    //같은 카드(덜 키운 것부터) · 맨 앞 전용 카드 칸. 쓸 수 없게 된 선택은 뺀다
    protected override void CollectMaterials(List<int> instanceIds, List<RectTransform> leadingTiles)
    {
        if (EnhanceManager.Instance == null)
            return;

        bool maxed = IsTargetMaxed();

        _materials.Clear();

        if (!maxed)
            _materials.AddRange(EnhanceManager.Instance.GetIdenticalCards(TargetInstanceId));

        _materials.Sort(CompareMaterial);

        for (int i = _selectedMaterialIds.Count - 1; i >= 0; i--)
        {
            if (!ContainsMaterial(_selectedMaterialIds[i]))
                _selectedMaterialIds.RemoveAt(i);
        }

        (_enhanceCardType, _pointPerEnhanceCard) = EnhanceManager.Instance.GetEnhanceCard(TargetInstanceId);
        _ownedEnhanceCards = CurrencyManager.Instance == null || _enhanceCardType == CurrencyType.None
            ? 0
            : CurrencyManager.Instance.GetAmount(_enhanceCardType);
        _selectedEnhanceCards = maxed ? 0 : Mathf.Min(_selectedEnhanceCards, _ownedEnhanceCards);

        foreach (CardInstance material in _materials)
            instanceIds.Add(material.InstanceId);

        if (maxed || _ownedEnhanceCards <= 0)
            return;

        EnsureEnhanceCardTile();
        _enhanceCardTile.SetCard(_enhanceCardType, _ownedEnhanceCards, _pointPerEnhanceCard);
        _enhanceCardTile.SetSelectedCount(_selectedEnhanceCards);
        leadingTiles.Add(_enhanceCardTile.Root);
    }

    //같은 카드 재료를 넣고 뺀다. 최대 단계까지 찼으면 더 넣지 않는다
    protected override void OnMaterialClicked(int instanceId)
    {
        if (!_selectedMaterialIds.Remove(instanceId))
        {
            if (GetRemainingPoint() <= 0)
            {
                NotifyMaxReached();
                return;
            }

            _selectedMaterialIds.Add(instanceId);
        }

        OnMaterialsChanged();
    }

    //이미 최대인 카드는 고를 수 없다
    protected override string GetTargetBlockedReason(CardDisplayInfo info)
    {
        return info.EnhanceLevel >= MaxLevel ? MaxReason : null;
    }

    //최대 단계까지 찼으면 남은 재료를 막는다
    protected override string GetMaterialBlockedReason(CardDisplayInfo info)
    {
        return GetRemainingPoint() <= 0 && !_selectedMaterialIds.Contains(info.InstanceId) ? MaxReason : null;
    }

    //지금 단계 → 오를 단계 메달, 포인트 막대(모은 만큼 · 이번에 채울 만큼), 세부 스탯 변화
    protected override void RefreshTargetWork(CardDisplayInfo target, bool animate)
    {
        int current = target.EnhanceLevel;
        int addedPoint = GetAddedPoint();
        EnhanceProgress next = EnhanceManager.Instance.Preview(TargetInstanceId, addedPoint);
        int gain = next.Level - current;
        bool hasGain = gain > 0;

        _targetName.text = PlayerLabelFormat.NameWithYear(target.Name, target.Year);

        ApplyMedal(_currentMedal, _currentMedalText, current);
        ApplyMedal(_nextMedal, _nextMedalText, next.Level);
        SetMedalPair(hasGain, animate);

        ShowGauge(target, next, addedPoint, animate);

        FillStats(target, 0, gain);
        _surplusText.text = BuildSurplusWarning(current >= MaxLevel);

        SetAction(HasMaterial, hasGain ? $"강화  +{gain}" : ActionLabel);

        if (animate && gain != _shownGain)
        {
            UiEffects.Pop(_nextMedal.transform, 0.7f, 0.26f);
            PopStats();
        }

        _shownGain = gain;
    }

    //재료까지 더한 포인트 막대. 딱 맞게 채워 오르면 다음 단계의 빈 막대 대신 꽉 찬 막대로 보인다
    private void ShowGauge(CardDisplayInfo target, EnhanceProgress next, int addedPoint, bool animate)
    {
        if (next.Level >= MaxLevel)
        {
            _gauge.ShowMax(addedPoint, animate);
            return;
        }

        bool justFilled = next.Level > target.EnhanceLevel && next.Point == 0;
        int shownLevel = justFilled ? next.Level - 1 : next.Level;
        int required = EnhanceManager.Instance.GetRequiredPoint(TargetInstanceId, shownLevel);

        _gauge.Show(shownLevel == target.EnhanceLevel ? target.EnhancePoint : 0, justFilled ? required : next.Point,
            required, addedPoint, animate);
    }

    //키운 카드가 재료에 섞여 있으면 한 번 더 묻고, 아니면 바로 강화한다
    protected override void OnActionClicked()
    {
        if (!HasMaterial || EnhanceManager.Instance == null)
            return;

        if (!TryDescribeGrownMaterials(out string growth, out string cards))
        {
            EnhanceTarget();
            return;
        }

        if (_confirmPopup == null)
            _confirmPopup = ConfirmPopupView.Create(Root);

        _confirmPopup.Show($"{growth}된 카드가 포함되어 있습니다", $"{cards}\n재료로 쓰시겠습니까?",
            "재료로 쓴 카드는 사라지고 되돌릴 수 없습니다", EnhanceTarget);
    }

    //강화 실행. 성공하면 막대가 차며 한 단계씩 오르는 연출을 튼다
    private void EnhanceTarget()
    {
        if (!CardDisplayInfo.TryCreate(TargetInstanceId, out CardDisplayInfo before))
            return;

        if (!EnhanceManager.Instance.Enhance(TargetInstanceId, _selectedMaterialIds, _selectedEnhanceCards))
        {
            Notify("강화하지 못했습니다", false);
            Refresh();
            return;
        }

        _selectedMaterialIds.Clear();
        _selectedEnhanceCards = 0;
        PlaySequence(PlayEnhance(before));
    }

    //고른 재료 중 강화 · 훈련한 카드가 있는지. growth 는 "강화 · 훈련", cards 는 첫 카드와 나머지 장수
    private bool TryDescribeGrownMaterials(out string growth, out string cards)
    {
        int count = 0;
        bool enhanced = false;
        bool trained = false;

        cards = null;

        foreach (int instanceId in _selectedMaterialIds)
        {
            if (!CardDisplayInfo.TryCreate(instanceId, out CardDisplayInfo info))
                continue;

            bool cardEnhanced = info.EnhanceLevel > 0 || info.EnhancePoint > 0;
            bool cardTrained = info.TrainLevel > 1 || info.BreakthroughUsed;

            if (!cardEnhanced && !cardTrained)
                continue;

            cards ??= $"{PlayerLabelFormat.NameWithYear(info.Name, info.Year)}  +{info.EnhanceLevel} · 훈련 Lv.{info.TrainLevel}";
            enhanced |= cardEnhanced;
            trained |= cardTrained;
            count++;
        }

        if (count > 1)
            cards += $" 외 {count - 1}장";

        growth = enhanced && trained ? "강화 · 훈련" : enhanced ? "강화" : "훈련";

        return count > 0;
    }

    //카드 앞면과 같은 육각 메달 + 새긴 숫자
    private Image CreateMedal(string name, float left, float top, out TextMeshProUGUI label)
    {
        Image medal = UiBuilder.CreateImage(WorkPanel, name, Color.white, EnhanceBadgeStyle.GetSpritePath(1));
        UiBuilder.CenterPivot(UiBuilder.Place(medal.rectTransform, left, top, MedalWidth, MedalHeight));

        label = UiBuilder.CreateText(medal.transform, "Level", MedalFontSize, Color.black, TextAlignmentOptions.Center);
        UiBuilder.Stretch(label.rectTransform, 0f, 0f, 0f, 0f);

        return medal;
    }

    //대상이 이미 최대 강화인지
    private bool IsTargetMaxed()
    {
        return EnhanceManager.Instance == null || !EnhanceManager.Instance.CanEnhance(TargetInstanceId);
    }

    //지금 재료 목록에 있는 카드인지
    private bool ContainsMaterial(int instanceId)
    {
        foreach (CardInstance material in _materials)
        {
            if (material.InstanceId == instanceId)
                return true;
        }

        return false;
    }

    //덜 키운 재료부터 (강화 → 훈련 → 포인트가 적은 등급 → 번호 순)
    private static int CompareMaterial(CardInstance a, CardInstance b)
    {
        int byEnhance = a.EnhanceLevel.CompareTo(b.EnhanceLevel);

        if (byEnhance == 0)
            byEnhance = a.EnhancePoint.CompareTo(b.EnhancePoint);

        if (byEnhance != 0)
            return byEnhance;

        int byTrain = a.TrainLevel.CompareTo(b.TrainLevel);

        if (byTrain != 0)
            return byTrain;

        int byPoint = EnhanceManager.Instance.GetMaterialPoint(a.InstanceId)
            .CompareTo(EnhanceManager.Instance.GetMaterialPoint(b.InstanceId));

        return byPoint != 0 ? byPoint : a.InstanceId.CompareTo(b.InstanceId);
    }

    //재료 카드에 얹는 쪽지 (+1,000). 대상을 고르기 전 목록에는 얹지 않는다
    private string GetMaterialNote(CardDisplayInfo info)
    {
        if (!HasTarget || EnhanceManager.Instance == null)
            return null;

        string point = UiFontProvider.WrapCardFont($"+{EnhanceManager.Instance.GetMaterialPoint(info.InstanceId):N0}");

        return $"<size={NoteFontSize}>{point}</size>";
    }

    //전용 카드 칸은 카드가 아니라 재화라 화면이 직접 만든다
    private void EnsureEnhanceCardTile()
    {
        if (_enhanceCardTile != null)
            return;

        _enhanceCardTile = new EnhanceCardTileView(Grid.Root);
        _enhanceCardTile.SetHandlers(OnAddEnhanceCard, OnRemoveEnhanceCard);
    }

    //지금 고른 재료가 채우는 포인트
    private int GetAddedPoint()
    {
        int point = _selectedEnhanceCards * _pointPerEnhanceCard;

        foreach (int instanceId in _selectedMaterialIds)
            point += EnhanceManager.Instance.GetMaterialPoint(instanceId);

        return point;
    }

    //지금 고른 재료를 다 써도 최대 강화까지 더 채울 수 있는 포인트. 음수면 그만큼 남는다
    private int GetRemainingPoint()
    {
        return EnhanceManager.Instance.GetRemainingPoint(TargetInstanceId) - GetAddedPoint();
    }

    //전용 카드 칸을 누르면 한 장씩 더한다
    private void OnAddEnhanceCard()
    {
        if (IsPlaying)
            return;

        if (GetRemainingPoint() <= 0)
        {
            NotifyMaxReached();
            return;
        }

        if (_selectedEnhanceCards >= _ownedEnhanceCards)
        {
            Notify("강화 카드가 부족합니다", false);
            return;
        }

        _selectedEnhanceCards++;
        OnMaterialsChanged();
    }

    //전용 카드 칸 - 버튼
    private void OnRemoveEnhanceCard()
    {
        if (IsPlaying || _selectedEnhanceCards <= 0)
            return;

        _selectedEnhanceCards--;
        OnMaterialsChanged();
    }

    //최대 단계까지 찼다고 알린다
    private void NotifyMaxReached()
    {
        Notify($"+{MaxLevel} 까지만 올릴 수 있습니다", false);
    }

    //재료가 바뀌면 목록 선택 · 전용 카드 칸 · 미리보기를 다시 맞춘다
    private void OnMaterialsChanged()
    {
        RefreshListSelection();
        _enhanceCardTile?.SetSelectedCount(_selectedEnhanceCards);

        if (CardDisplayInfo.TryCreate(TargetInstanceId, out CardDisplayInfo target))
            RefreshTargetWork(target, true);
    }

    //+0 은 메달이 없으므로 회색 빈 메달
    private void ApplyMedal(Image medal, TextMeshProUGUI label, int level)
    {
        medal.sprite = UiSprites.Get(EnhanceBadgeStyle.GetSpritePath(Mathf.Max(1, level)));
        medal.color = level > 0 ? Color.white : EmptyMedalColor;
        label.text = EnhanceBadgeStyle.GetLevelText(level);
        label.color = level > 0 ? EnhanceBadgeStyle.GetInkColor(level) : EmptyMedalInk;
        label.fontSize = level >= EnhanceBadgeStyle.HoloLevel ? MedalWideFontSize : MedalFontSize;
    }

    //재료가 있으면 지금 메달이 왼쪽으로 비켜서며 화살표 · 오를 메달이 나온다
    private void SetMedalPair(bool pair, bool animate)
    {
        RectTransform current = _currentMedal.rectTransform;
        Vector2 target = GetMedalCenter(pair ? MedalRowLeft : MedalSingleLeft);
        bool changed = pair != _medalPairShown;

        _arrow.gameObject.SetActive(pair);
        _nextMedal.gameObject.SetActive(pair);
        _medalPairShown = pair;

        if (_medalSlide != null)
        {
            UiAnimator.Cancel(_medalSlide);
            _medalSlide = null;
        }

        if (!animate || !changed)
        {
            current.anchoredPosition = target;
            return;
        }

        Vector2 from = current.anchoredPosition;

        _medalSlide = UiAnimator.Play(MedalSlideSeconds, t => current.anchoredPosition = Vector2.LerpUnclamped(from, target, t),
            () => current.anchoredPosition = target, UiEase.OutCubic);

        if (pair)
            UiEffects.Pop(_arrow.transform, 0.4f, 0.24f, MedalSlideSeconds * 0.5f);
    }

    //메달 왼쪽 끝 → 가운데 기준 위치
    private static Vector2 GetMedalCenter(float left)
    {
        return new Vector2(left + MedalWidth * 0.5f, -(MedalTop + MedalHeight * 0.5f));
    }

    //고른 재료가 최대 강화를 넘겨 버려질 포인트가 있으면 알린다
    private string BuildSurplusWarning(bool maxed)
    {
        if (maxed || !HasMaterial)
            return string.Empty;

        int surplus = -GetRemainingPoint();

        return surplus > 0 ? $"최대 강화를 넘는 {surplus:N0} 포인트는 사라집니다" : string.Empty;
    }

    //스탯 이름 · raisedLevels 단계까지 오른 값, 미리 볼 단계가 있으면 → 오를 값(금색). 숫자만 이사만루
    private void FillStats(CardDisplayInfo target, int raisedLevels, int previewLevels)
    {
        string[] labels = target.StatLabels;
        int raised = CardStatsCalculator.CalculateFinalStat(0, raisedLevels, 0);
        int preview = CardStatsCalculator.CalculateFinalStat(0, previewLevels, 0);

        for (int i = 0; i < StatCount; i++)
        {
            int value = target.GetFinalStat(i) + raised;
            string current = UiFontProvider.WrapCardFont(CardNumberTexts.Get(value));
            string next = preview > 0
                ? $"{StatArrowTag}{PreviewColorTag}{UiFontProvider.WrapCardFont(CardNumberTexts.Get(value + preview))}</color>"
                : string.Empty;

            _statTexts[i].text = $"{StatNameTag}{labels[i]}{StatValueTag}{StatValueColorTag}{current}</color>{next}";
        }
    }

    //값이 바뀌었다고 살짝 튄다
    private void PopStats()
    {
        foreach (TextMeshProUGUI stat in _statTexts)
            UiEffects.Pop(stat.transform, 0.92f, 0.2f);
    }

    //재료가 빛으로 빨려 들며 막대가 찰 때마다 메달과 스탯이 한 단계씩 오른다. 단계가 올랐으면 마지막에 충격파가 한 번 퍼진다
    private IEnumerator PlayEnhance(CardDisplayInfo before)
    {
        RefreshList();
        TargetCard.SetCard(before);
        SetMedalPair(false, true);
        FillStats(before, 0, 0);
        _surplusText.text = string.Empty;
        SetAction(false, ActionLabel);

        CardDisplayInfo.TryCreate(TargetInstanceId, out CardDisplayInfo after);

        int steps = after.EnhanceLevel - before.EnhanceLevel;
        int point = before.EnhancePoint;

        UpgradeFx.SetStyle(UpgradeFxStyle.ForEnhance(after.EnhanceLevel));

        if (steps > 0)
            UpgradeFx.PlayCharge(StepSeconds * (steps + 1));
        else
            UpgradeFx.PlayRise();

        for (int level = before.EnhanceLevel; level < after.EnhanceLevel; level++)
        {
            int required = EnhanceManager.Instance.GetRequiredPoint(TargetInstanceId, level);

            _gauge.PlayFill(point, required, required, StepSeconds);

            yield return new WaitForSecondsRealtime(StepSeconds);

            point = 0;
            ApplyMedal(_currentMedal, _currentMedalText, level + 1);
            FillStats(before, level + 1 - before.EnhanceLevel, 0);
            UiEffects.Pop(_currentMedal.transform, 0.7f, 0.24f);
            PopStats();
            UiEffects.Flash(CardFlash, UiPalette.WithAlpha(Color.white, 0.15f), 0.24f);
        }

        if (after.EnhanceLevel >= MaxLevel)
            _gauge.ShowMax(0, false);
        else
            _gauge.PlayFill(point, after.EnhancePoint,
                EnhanceManager.Instance.GetRequiredPoint(TargetInstanceId, after.EnhanceLevel), StepSeconds);

        yield return new WaitForSecondsRealtime(StepSeconds);

        if (steps > 0)
        {
            TargetCard.SetCard(after);
            TargetCard.PlayGloss(GlossSeconds, GlossStrength, GlossDelay);
            UiEffects.Pop(TargetCard.Root, 0.94f, 0.26f);
            UiEffects.Pop(_currentMedal.transform, 1.35f, 0.26f);
            UiEffects.Flash(CardFlash, UiPalette.WithAlpha(Color.white, 0.25f), 0.32f);
            UpgradeFx.PlayImpact();
            Notify($"+{after.EnhanceLevel} 강화 완료", true);
        }
        else
        {
            Notify($"강화 포인트 +{after.EnhancePoint - before.EnhancePoint:N0}", true);
        }

        yield return new WaitForSecondsRealtime(SettleSeconds);

        _shownGain = 0;
        RefreshTargetWork(after, false);
    }
}
