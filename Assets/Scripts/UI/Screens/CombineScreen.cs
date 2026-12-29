using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 카드 조합. 위 칸은 재료 3칸 → 배선 → 결과(?) 칸, 아래는 보유 카드. 목록에서 누르는 순서대로 재료 칸이 찬다.
/// 고른 카드는 재료 칸 안에서 하얗게 생겨나고 배선이 차오른다. 같은 종류끼리만 고를 수 있고(다른 종류는 흐리게),
/// 노말은 재료를 다 채우면 결과 등급 확률을 보여 준다. 완료 연출은 CombineRevealView 가 맡는다
/// </summary>
public class CombineScreen : CardWorkScreen
{
    private const int MaterialSlotCount = 3;
    private const int OddsGradeCount = 3;
    //결과 칸은 위 가운데, 재료 3칸은 아래 줄. 사이를 직각 배선으로 잇는다
    private const float ScreenCenterX = 540f;
    private const float ResultWidth = 170f;
    private const float ResultHeight = ResultWidth * CardView.BaseHeight / CardView.BaseWidth;
    private const float ResultLeft = ScreenCenterX - ResultWidth * 0.5f;
    private const float ResultTop = WorkTop;
    private const float MaterialWidth = 136f;
    private const float MaterialHeight = MaterialWidth * CardView.BaseHeight / CardView.BaseWidth;
    private const float MaterialTop = WorkTop + WorkHeight - MaterialHeight;
    private const float MaterialSpacing = 300f;
    private const float SlotPlusSize = 52f;
    private const float UnknownFontSize = 110f;
    //배선 — 어두운 선 위로 채움 선이 재료 칸에서 결과 칸까지 자란다
    private const float PipeThickness = 8f;
    //양옆 안내 칸 — 왼쪽 처음 안내, 오른쪽 결과 확률 · 안내
    private const float SidePanelTop = WorkTop + 20f;
    private const float SidePanelHeight = ResultHeight - 20f;
    private const float LeftPanelWidth = ResultLeft - SideMargin - 40f;
    private const float RightPanelLeft = ResultLeft + ResultWidth + 40f;
    private const float RightPanelWidth = 1080f - SideMargin - RightPanelLeft;
    private const float OddsRowTop = SidePanelTop + 48f;
    private const float OddsRowHeight = 46f;
    private const float OddsBarWidth = 170f;
    private const float OddsBarHeight = 12f;
    private const float GuideFontSize = 34f;
    //등록 연출 — 재료 칸 안에서 하얀 카드 모양이 솟아 카드로 바뀌는 시간 · 배선이 차는 시간 · 둘레로 퍼지는 테두리
    private const float AppearSeconds = 0.36f;
    private const float AppearStartScale = 0.55f;
    //솟아오르는 구간(이 안에 크기가 다 찬다) · 하얀 빛이 걷히기 시작하는 때 (연출 길이 대비)
    private const float AppearGrowPortion = 0.6f;
    private const float AppearClearFrom = 0.35f;
    private const float FillSeconds = 0.24f;
    private const float EchoSeconds = 0.34f;
    private const float EchoGrowth = 1.26f;
    private const float EchoThickness = 5f;
    private const string PlusSprite = "Common/icon_plus";
    private const string CardMaskSprite = "Fx/card_mask";
    private const string OtherTypeReason = "선택 불가";

    private static readonly CardGrade[] OddsGrades = { CardGrade.Star3, CardGrade.Star4, CardGrade.Star5 };
    private static readonly Color PipeEmptyColor = UiPalette.LineBorder;
    private static readonly Color PipeFilledColor = UiPalette.Text1;

    /// <summary>
    /// 화면 제목 · 실행 버튼
    /// </summary>
    protected override string Title => "조합";
    protected override string ActionLabel => "조합";

    /// <summary>
    /// 재료를 1장이라도 골랐는가
    /// </summary>
    protected override bool HasWork => _materialIds.Count > 0;

    /// <summary>
    /// 고른 재료
    /// </summary>
    protected override IReadOnlyCollection<int> ListSelection => _materialIds;

    [SerializeField] private CardView _resultCard;
    [SerializeField] private TextMeshProUGUI _unknownMark;
    [SerializeField] private CardView[] _materialCards = new CardView[MaterialSlotCount];
    [SerializeField] private Image[] _materialFlashes = new Image[MaterialSlotCount];
    [SerializeField] private CardOutlineGraphic[] _materialEchoes = new CardOutlineGraphic[MaterialSlotCount];
    [SerializeField] private CardOutlineGraphic _resultEcho;
    [SerializeField] private RectTransform[] _fillRoots = new RectTransform[MaterialSlotCount];
    [SerializeField] private CombineRevealView _reveal;
    [SerializeField] private TextMeshProUGUI _guideText;
    [SerializeField] private TextMeshProUGUI _infoText;
    [SerializeField] private RectTransform _oddsGroup;
    [SerializeField] private Image[] _oddsFills = new Image[OddsGradeCount];
    [SerializeField] private TextMeshProUGUI[] _oddsTexts = new TextMeshProUGUI[OddsGradeCount];

    private readonly List<int> _materialIds = new List<int>(MaterialSlotCount);
    //재료 칸마다 돌고 있는 등록 연출. 칸의 카드가 바뀌면 끊는다
    private readonly UiTween[] _registerTweens = new UiTween[MaterialSlotCount];
    //재료 칸에 지금 그려진 카드. 바뀐 칸만 자리 · 배선을 다시 맞춘다
    private readonly int[] _shownIds = new int[MaterialSlotCount];
    //결과 확률 (3성 · 4성 · 5성)
    private readonly float[] _odds = new float[OddsGradeCount];

    private CombineResult _lastResult;

    private int RequiredCount => CombineManager.Instance != null ? CombineManager.Instance.GetMaterialCount() : MaterialSlotCount;

    //배선(카드 뒤) → 결과 칸 · 재료 3칸 → 양옆 안내 → 완료 연출 무대
    protected override void BuildWork()
    {
        for (int i = 0; i < MaterialSlotCount; i++)
            _fillRoots[i] = BuildFlowLine(i);

        Image resultSlot = CreateEmptySlot(WorkArea, "ResultSlot", ResultLeft, ResultTop, ResultWidth, ResultHeight);

        _unknownMark = UiBuilder.CreateText(resultSlot.transform, "Unknown", UnknownFontSize, GetEmptySlotLineColor(),
            TextAlignmentOptions.Center);
        UiBuilder.Stretch(_unknownMark.rectTransform, 0f, 0f, 0f, 0f);
        _unknownMark.text = "?";

        _resultCard = CardView.Bake(WorkArea, ResultWidth, false);
        UiBuilder.CenterPivot(UiBuilder.Place(_resultCard.Root, ResultLeft, ResultTop, ResultWidth, ResultHeight));
        _resultEcho = BuildEcho(_resultCard.Root, ResultWidth);

        for (int i = 0; i < MaterialSlotCount; i++)
        {
            float left = GetMaterialCenterX(i) - MaterialWidth * 0.5f;
            Image slot = CreateEmptySlot(WorkArea, "MaterialSlot", left, MaterialTop, MaterialWidth, MaterialHeight);
            Image plus = UiBuilder.CreateImage(slot.transform, "Plus", GetEmptySlotLineColor(), PlusSprite);

            UiBuilder.Place(plus.rectTransform, (MaterialWidth - SlotPlusSize) * 0.5f, (MaterialHeight - SlotPlusSize) * 0.5f,
                SlotPlusSize, SlotPlusSize);

            _materialCards[i] = CardView.Bake(WorkArea, MaterialWidth, false);
            UiBuilder.CenterPivot(UiBuilder.Place(_materialCards[i].Root, left, MaterialTop, MaterialWidth, MaterialHeight));
            _materialFlashes[i] = UiBuilder.CreateImage(_materialCards[i].Root, "Flash", UiPalette.WithAlpha(Color.white, 0f), CardMaskSprite);
            UiBuilder.Stretch(_materialFlashes[i].rectTransform, 0f, 0f, 0f, 0f);
            _materialEchoes[i] = BuildEcho(_materialCards[i].Root, MaterialWidth);
        }

        BuildSidePanels();
        _reveal = CombineRevealView.Bake(Root, MaterialSlotCount);
    }

    //재료 칸을 누르면 빼고, 길게 누르면 상세 보기
    protected override void WireWork()
    {
        for (int i = 0; i < MaterialSlotCount; i++)
        {
            int slot = i;

            _materialCards[i].SetClickHandler(() => RemoveMaterialAt(slot));
            _materialCards[i].SetLongPressHandler(() => ShowMaterialDetail(slot));
        }
    }

    //재료 칸 · 배선 · 결과 칸 · 양옆 안내를 연출 없이 지금 상태로 맞춘다
    protected override void RefreshWork(bool animate)
    {
        for (int i = 0; i < MaterialSlotCount; i++)
            RefreshMaterialSlot(i);

        CardDisplayInfo result = default;
        bool hasResult = _lastResult != null && CardDisplayInfo.TryCreate(_lastResult.InstanceId, out result);

        _resultCard.Root.gameObject.SetActive(hasResult);
        _unknownMark.gameObject.SetActive(!hasResult);

        if (hasResult)
            _resultCard.SetCard(result);

        RefreshInfo();
        SetAction(_materialIds.Count == RequiredCount, ActionLabel);
    }

    //목록 카드를 누르는 순서대로 재료 칸이 찬다. 다시 누르면 뺀다
    protected override void OnListCardClicked(int instanceId)
    {
        if (_materialIds.Remove(instanceId))
        {
            OnMaterialsChanged();
            return;
        }

        if (_materialIds.Count >= RequiredCount)
        {
            Notify($"재료는 {RequiredCount}장까지 고를 수 있습니다", false);
            return;
        }

        _materialIds.Add(instanceId);
        OnMaterialsChanged();
        PlayRegister(_materialIds.Count - 1);
    }

    //떠나면 재료 · 결과를 비운다
    protected override void ClearWork()
    {
        _materialIds.Clear();
        _lastResult = null;
    }

    //떠나면 돌던 연출도 끈다
    protected override void OnHidden()
    {
        _reveal.Stop();
        base.OnHidden();

        for (int i = 0; i < MaterialSlotCount; i++)
            ResetMaterialSlot(i);

        _resultEcho.StopEcho();
    }

    //잠그거나 라인업에 넣어 쓸 수 없게 된 재료는 뺀다
    protected override void ValidateWork()
    {
        for (int i = _materialIds.Count - 1; i >= 0; i--)
        {
            if (!CardDisplayInfo.TryCreate(_materialIds[i], out CardDisplayInfo info) || GetUnusableReason(info) != null)
                _materialIds.RemoveAt(i);
        }
    }

    //잠금 · 라인업 · 먼저 고른 재료와 다른 종류
    protected override string GetBlockedReason(CardDisplayInfo info)
    {
        string unusable = GetUnusableReason(info);

        if (unusable != null)
            return unusable;

        if (_materialIds.Count == 0 || _materialIds.Contains(info.InstanceId))
            return null;

        return CardDisplayInfo.TryCreate(_materialIds[0], out CardDisplayInfo first) && first.CardType != info.CardType
            ? OtherTypeReason
            : null;
    }

    //키운 카드가 재료에 섞여 있으면 한 번 더 묻고, 아니면 바로 조합한다
    protected override void OnActionClicked()
    {
        if (CombineManager.Instance != null && _materialIds.Count == RequiredCount)
            ConfirmGrownMaterials(_materialIds, CombineMaterials);
    }

    //조합 실행. 재료는 조합하면 사라지므로 연출에 쓸 정보를 먼저 떠 둔다
    private void CombineMaterials()
    {
        List<CardDisplayInfo> materials = new List<CardDisplayInfo>(MaterialSlotCount);

        foreach (int instanceId in _materialIds)
        {
            if (CardDisplayInfo.TryCreate(instanceId, out CardDisplayInfo info))
                materials.Add(info);
        }

        CombineResult result = CombineManager.Instance.Combine(_materialIds);

        if (result == null || !CardDisplayInfo.TryCreate(result.InstanceId, out CardDisplayInfo resultInfo))
        {
            Notify("조합하지 못했습니다", false);
            Refresh();
            return;
        }

        _materialIds.Clear();
        PlaySequence(PlayCombine(result, resultInfo, materials));
    }

    //왼쪽: 처음 안내, 오른쪽: 결과 확률 막대 3줄 또는 안내 글
    private void BuildSidePanels()
    {
        _guideText = UiBuilder.CreateText(WorkArea, "Guide", GuideFontSize, UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Place(_guideText.rectTransform, SideMargin, SidePanelTop, LeftPanelWidth, SidePanelHeight);
        _guideText.text = "조합할 카드를\n선택하세요";

        _infoText = UiBuilder.CreateText(WorkArea, "Info", GuideFontSize, UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Place(_infoText.rectTransform, RightPanelLeft, SidePanelTop, RightPanelWidth, SidePanelHeight);

        _oddsGroup = UiBuilder.CreateRect(WorkArea, "Odds");
        UiBuilder.Place(_oddsGroup, RightPanelLeft, SidePanelTop, RightPanelWidth, SidePanelHeight);

        TextMeshProUGUI oddsTitle = UiBuilder.CreateText(_oddsGroup, "Title", 26f, UiPalette.Text3, TextAlignmentOptions.Center);
        UiBuilder.Place(oddsTitle.rectTransform, 0f, 0f, RightPanelWidth, 40f);
        oddsTitle.text = "결과 확률";

        for (int i = 0; i < OddsGrades.Length; i++)
            BuildOddsRow(i, OddsRowTop - SidePanelTop + i * OddsRowHeight);
    }

    //등급 글자(등급 색) · 막대 · 퍼센트
    private void BuildOddsRow(int index, float top)
    {
        Color gradeColor = CardStyle.GetStarColor(OddsGrades[index]);

        TextMeshProUGUI label = UiBuilder.CreateText(_oddsGroup, "Grade", 28f, gradeColor);
        UiBuilder.Place(label.rectTransform, 0f, top, 60f, OddsRowHeight);
        label.text = CardStyle.GetGradeLabel(OddsGrades[index]);

        Image track = UiBuilder.CreateImage(_oddsGroup, "Track", UiPalette.WithAlpha(UiPalette.Text1, 0.12f),
            UiSprites.ScrollHandle, Image.Type.Sliced);
        UiBuilder.Place(track.rectTransform, 66f, top + (OddsRowHeight - OddsBarHeight) * 0.5f, OddsBarWidth, OddsBarHeight);

        _oddsFills[index] = UiBuilder.CreateImage(track.transform, "Fill", gradeColor, UiSprites.ScrollHandle, Image.Type.Sliced);
        UiBuilder.Place(_oddsFills[index].rectTransform, 0f, 0f, 0f, OddsBarHeight);

        _oddsTexts[index] = UiBuilder.CreateText(_oddsGroup, "Percent", 28f, UiPalette.Text1, TextAlignmentOptions.MidlineRight);
        UiBuilder.Place(_oddsTexts[index].rectTransform, 66f + OddsBarWidth, top, RightPanelWidth - 66f - OddsBarWidth, OddsRowHeight);
    }

    //재료 칸 위 가운데에서 위로 → 가로 → 결과 칸 아래 가운데로 오르는 직각 경로. 채움 선은 같은 순서로 따로 묶어 돌려준다
    private RectTransform BuildFlowLine(int index)
    {
        RectTransform root = UiBuilder.CreateRect(WorkArea, "FlowLine");
        Vector2[] path = GetFlowPath(index);

        UiBuilder.Place(root, 0f, 0f, 0f, 0f);

        for (int i = 0; i < path.Length - 1; i++)
            SetPipeLength(AddPipe(root, "Pipe", path[i], path[i + 1], PipeEmptyColor), (path[i + 1] - path[i]).magnitude);

        RectTransform fills = UiBuilder.CreateRect(root, "Fills");
        UiBuilder.Place(fills, 0f, 0f, 0f, 0f);

        for (int i = 0; i < path.Length - 1; i++)
            SetPipeLength(AddPipe(fills, "Fill", path[i], path[i + 1], PipeFilledColor), 0f);

        return fills;
    }

    //from 에서 to 쪽으로 자라는 선 한 조각. 꺾인 곳이 비지 않게 굵기 절반만큼 앞에서 시작한다
    private static RectTransform AddPipe(RectTransform parent, string pipeName, Vector2 from, Vector2 to, Color color)
    {
        RectTransform pipe = UiBuilder.CreateImage(parent, pipeName, color).rectTransform;
        Vector2 direction = (to - from).normalized;
        Vector2 start = from - direction * (PipeThickness * 0.5f);

        pipe.anchorMin = new Vector2(0f, 1f);
        pipe.anchorMax = new Vector2(0f, 1f);
        pipe.pivot = new Vector2(0f, 0.5f);
        pipe.anchoredPosition = new Vector2(start.x, -start.y);
        pipe.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-direction.y, direction.x) * Mathf.Rad2Deg);

        return pipe;
    }

    //경로에서 length 만큼 자란 선. 0 이면 보이지 않는다
    private static void SetPipeLength(RectTransform pipe, float length)
    {
        pipe.sizeDelta = new Vector2(length > 0f ? length + PipeThickness : 0f, PipeThickness);
    }

    //카드 자리에 겹쳐 둔 퍼지는 테두리
    private CardOutlineGraphic BuildEcho(RectTransform card, float cardWidth)
    {
        CardOutlineGraphic echo = CardOutlineGraphic.Create(WorkArea, "Echo", cardWidth, EchoThickness);

        echo.rectTransform.anchorMin = card.anchorMin;
        echo.rectTransform.anchorMax = card.anchorMax;
        echo.rectTransform.anchoredPosition = card.anchoredPosition;

        return echo;
    }

    //배치 상수에서 나오는 값이라 베이크 때와 실행 때가 같다
    private static Vector2[] GetFlowPath(int index)
    {
        float fromX = GetMaterialCenterX(index);
        float toY = ResultTop + ResultHeight;
        float midY = (toY + MaterialTop) * 0.5f;

        if (Mathf.Approximately(fromX, ScreenCenterX))
            return new[] { new Vector2(fromX, MaterialTop), new Vector2(ScreenCenterX, toY) };

        return new[]
        {
            new Vector2(fromX, MaterialTop),
            new Vector2(fromX, midY),
            new Vector2(ScreenCenterX, midY),
            new Vector2(ScreenCenterX, toY)
        };
    }

    //재료 칸 가운데 x. 가운데 칸이 화면 가운데
    private static float GetMaterialCenterX(int index)
    {
        return ScreenCenterX + (index - (MaterialSlotCount - 1) * 0.5f) * MaterialSpacing;
    }

    //배선 하나를 progress(0 ~ 1)만큼 채운다. 조각마다 지나온 거리를 빼며 차례로 자란다
    private void SetFlowFill(int index, float progress)
    {
        Vector2[] path = GetFlowPath(index);
        float remaining = 0f;

        for (int i = 0; i < path.Length - 1; i++)
            remaining += (path[i + 1] - path[i]).magnitude;

        remaining *= progress;

        for (int i = 0; i < path.Length - 1; i++)
        {
            float length = (path[i + 1] - path[i]).magnitude;

            SetPipeLength((RectTransform)_fillRoots[index].GetChild(i), Mathf.Clamp(remaining, 0f, length));
            remaining -= length;
        }
    }

    //재료 칸 하나를 지금 고른 카드로 맞춘다. 같은 카드가 아직 생겨나는 중이면 연출은 건드리지 않는다
    private void RefreshMaterialSlot(int index)
    {
        int instanceId = index < _materialIds.Count ? _materialIds[index] : InventoryManager.InvalidInstanceId;
        CardDisplayInfo material = default;
        bool filled = instanceId != InventoryManager.InvalidInstanceId && CardDisplayInfo.TryCreate(instanceId, out material);

        if (!filled || _shownIds[index] != instanceId)
        {
            ResetMaterialSlot(index);
            SetFlowFill(index, filled ? 1f : 0f);
        }

        _shownIds[index] = filled ? instanceId : InventoryManager.InvalidInstanceId;
        _materialCards[index].Root.gameObject.SetActive(filled);

        if (filled)
            _materialCards[index].SetCard(material);
    }

    //돌던 등록 연출을 끊고 다 생겨난 모습으로 돌린다
    private void ResetMaterialSlot(int index)
    {
        UiAnimator.Cancel(_registerTweens[index]);
        _registerTweens[index] = null;
        _materialEchoes[index].StopEcho();
        ShowAppear(index, 1f);
    }

    //재료를 다 채울 때까지 왼쪽 안내. 노말은 다 채워야 확률 막대, 시그 · 골글이면 같은 종류 1장
    private void RefreshInfo()
    {
        bool full = _materialIds.Count == RequiredCount;
        CardDisplayInfo first = default;
        bool hasFirst = _materialIds.Count > 0 && CardDisplayInfo.TryCreate(_materialIds[0], out first);
        bool special = hasFirst && first.CardType != CardType.Normal;
        bool showOdds = full && !special && CombineManager.Instance != null;

        _guideText.gameObject.SetActive(!full);
        _infoText.text = special ? $"{CardStyle.GetTypeLabel(first.CardType)} 카드 중\n무작위 1장" : string.Empty;
        _oddsGroup.gameObject.SetActive(showOdds);

        if (showOdds)
            RefreshOdds();
    }

    //노말 재료 3장의 결과 등급 확률 막대
    private void RefreshOdds()
    {
        (float star3, float star4, float star5) = CombineManager.Instance.GetNormalGradeOdds(_materialIds);
        float[] odds = _odds;

        odds[0] = star3;
        odds[1] = star4;
        odds[2] = star5;

        for (int i = 0; i < OddsGrades.Length; i++)
        {
            _oddsFills[i].rectTransform.sizeDelta = new Vector2(OddsBarWidth * odds[i], OddsBarHeight);
            _oddsFills[i].gameObject.SetActive(odds[i] > 0f);
            _oddsTexts[i].text = $"{odds[i] * 100f:0.#}%";
            _oddsTexts[i].color = odds[i] > 0f ? UiPalette.Text1 : UiPalette.TextOff;
        }
    }

    //재료가 바뀌면 지난 결과를 걷고 위 칸 · 목록 선택을 다시 맞춘다
    private void OnMaterialsChanged()
    {
        _lastResult = null;
        RefreshChrome();
        RefreshListSelection();
        RefreshWork(true);
    }

    //재료 칸을 누르면 그 재료를 뺀다
    private void RemoveMaterialAt(int slot)
    {
        if (IsPlaying || slot >= _materialIds.Count)
            return;

        _materialIds.RemoveAt(slot);
        OnMaterialsChanged();
    }

    //재료 칸을 길게 누르면 상세 보기
    private void ShowMaterialDetail(int slot)
    {
        if (slot < _materialIds.Count)
            ShowCardDetail(_materialIds[slot]);
    }

    //고른 카드가 재료 칸 안에서 생겨나고, 다 생겨나면 배선이 결과 칸까지 차오른다
    private void PlayRegister(int slot)
    {
        SetFlowFill(slot, 0f);
        ShowAppear(slot, 0f);
        _materialEchoes[slot].PlayEcho(UiPalette.Text1, EchoGrowth, EchoSeconds);

        _registerTweens[slot] = UiAnimator.Play(AppearSeconds, t => ShowAppear(slot, t), () =>
            _registerTweens[slot] = UiAnimator.Play(FillSeconds, t => SetFlowFill(slot, t), OnFlowFilled, UiEase.InOutSine), UiEase.Linear);
    }

    //생겨나는 정도(0 ~ 1)의 모습. 하얀 카드 모양이 제자리에서 살짝 넘치게 커졌다가 하얀 빛이 걷히며 카드가 드러난다
    private void ShowAppear(int slot, float progress)
    {
        float scale = Mathf.LerpUnclamped(AppearStartScale, 1f, UiEase.OutBack(Mathf.Clamp01(progress / AppearGrowPortion)));
        float clear = Mathf.InverseLerp(AppearClearFrom, 1f, progress);

        _materialCards[slot].Root.localScale = new Vector3(scale, scale, 1f);
        _materialFlashes[slot].color = UiPalette.WithAlpha(Color.white, 1f - UiEase.OutCubic(clear));
    }

    //배선이 다 찼다. 재료 3장이 모두 들어왔으면 결과 칸이 한 번 반응한다
    private void OnFlowFilled()
    {
        if (_materialIds.Count < RequiredCount)
            return;

        UiEffects.Pop(_unknownMark.transform, 0.7f, 0.3f);
        _resultEcho.PlayEcho(UiPalette.Text1, 1.16f, EchoSeconds);
    }

    //무대가 재료 칸에서 이어받아 결과 칸에서 끝난다. 목록은 무대가 덮고 있는 동안 다시 깐다
    private IEnumerator PlayCombine(CombineResult result, CardDisplayInfo resultInfo, List<CardDisplayInfo> materials)
    {
        YieldInstruction reveal = _reveal.Play(materials, _materialCards, resultInfo, result.BaseGrade, _resultCard.Root, () =>
        {
            Notify($"{PlayerLabelFormat.NameWithYear(resultInfo.Name, resultInfo.Year)} 카드를 획득했습니다", true);
            RefreshChrome();
            RefreshList();
        });

        RefreshWork(false);

        yield return reveal;

        _lastResult = result;
        RefreshWork(false);
        _reveal.Stop();
        UiEffects.Pop(_resultCard.Root, 0.94f, 0.2f);
        _resultEcho.PlayEcho(CardStyle.GetRarityColor(resultInfo.CardType, resultInfo.CardGrade), EchoGrowth, EchoSeconds);
    }
}
