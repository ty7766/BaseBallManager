using System;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 라인업 편성. 야수 9포지션 · 벤치 5 · 투수 SP5/RP5/CP1. 칸은 교체만 할 수 있고 비울 수 없다.
/// 포지션·타순·중복 검사는 LineUpManager가 하고 화면은 결과만 보여준다
/// </summary>
public class LineUpScreen : UiScreenBehaviour
{
    //야수 칸: 카드 폭 · 위 포지션 글자 · 아래 타순 줄 · 그 사이 간격
    private const float SlotCardWidth = 170f;
    private const float SlotLabelHeight = 30f;
    private const float SlotOrderHeight = 44f;
    private const float SlotGap = 4f;
    //벤치는 DH 와 함께 6장이 한 줄에 들어가야 해 야수 칸보다 작다
    private const float SmallCardWidth = 150f;
    private const float FieldWidth = 1016f;
    //투수는 한 행 5장. 열 사이를 좁히고 남는 폭을 모두 카드에 쓴다
    private const float PitcherColumnGap = 14f;
    private const float PitcherRowGap = 96f;
    private const float PitcherCardWidth = (FieldWidth + PitcherColumnGap) / LineUpManager.StartingPitcherCount - PitcherColumnGap;
    private const float PitcherSlotHeight = SlotLabelHeight + SlotGap + PitcherCardWidth * CardView.BaseHeight / CardView.BaseWidth;
    //탭 줄 · 보너스 줄(카드 | 연도) · 맨 아래 줄(자동 편성 | 로비로)은 같은 두 칸으로 나눈다
    private const float HalfWidth = 500f;
    private const float RightHalfLeft = 548f;
    private const float TabTop = 110f;
    private const float TabHeight = 112f;
    //아래에서부터 버튼 줄 → 팀 OVR 칸 → 보너스 줄
    private const float RowGap = 16f;
    private const float BoxHeight = 96f;
    private const float FootRowHeight = 120f;
    private const float FootRowBottom = 40f;
    private const float AverageBottom = FootRowBottom + FootRowHeight + RowGap;
    private const float BonusBottom = AverageBottom + BoxHeight + RowGap;
    //야수 영역 = 탭 줄 아래 ~ 보너스 줄 위. 수비 배치 + 벤치 묶음을 이 안의 세로 가운데에 둔다
    private const float FieldTop = TabTop + TabHeight + 20f;
    private const float FieldBottom = BonusBottom + BoxHeight + 20f;
    //수비 배치 칸 높이(C·DH 타순 버튼 아래 끝) · 벤치와의 간격 · 벤치 카드 사이
    private const float FormationHeight = 1066f;
    private const float BenchGap = 110f;
    private const float BenchCardGap = 30f;
    private const string FieldLinesSprite = "Lineup/lineup_field";
    //투수 배경 선 그림. 3행 묶음보다 위아래로 크게 깔아 세로가 긴 기기의 빈 곳을 채운다
    private const string PitcherLinesSprite = "Lineup/pitcher_field";
    private const float PitcherLinesHeight = 1300f;

    private static readonly HitterPosition[] HitterSlots =
    {
        HitterPosition.C, HitterPosition.FB, HitterPosition.SB, HitterPosition.TB,
        HitterPosition.SS, HitterPosition.LF, HitterPosition.CF, HitterPosition.RF, HitterPosition.DH
    };

    //HitterSlots 순서대로 야구장 자리 (수비 배치 칸 좌상단 기준). CF 를 축으로 좌우대칭 5열 — 바깥 ±403 · 안쪽 ±183
    private static readonly Vector2[] HitterSlotPoints =
    {
        new Vector2(240f, 740f),  //C   홈 왼쪽 (SS 아래)
        new Vector2(826f, 545f),  //1B  오른쪽
        new Vector2(606f, 370f),  //2B  오른쪽 중간
        new Vector2(20f, 545f),   //3B  왼쪽
        new Vector2(240f, 370f),  //SS  왼쪽 중간
        new Vector2(20f, 70f),    //LF  좌익
        new Vector2(423f, 0f),    //CF  중견
        new Vector2(826f, 70f),   //RF  우익
        new Vector2(606f, 740f)   //DH  수비 자리가 없어 C 와 대칭인 홈 오른쪽 (2B 아래)
    };

    [SerializeField] private TextMeshProUGUI _averageText;
    [SerializeField] private LineUpStateBadgeView _stateBadge;
    [SerializeField] private Button _hitterTabButton;
    [SerializeField] private Button _pitcherTabButton;
    [SerializeField] private LineUpBonusView _cardBonus;
    [SerializeField] private LineUpBonusView _yearBonus;
    [SerializeField] private RectTransform _fieldArea;
    [SerializeField] private RectTransform _formation;
    [SerializeField] private RectTransform _pitcherArea;
    [SerializeField] private RectTransform _pitcherFormation;

    private readonly List<FieldSlot> _fieldSlots = new List<FieldSlot>(LineUpManager.HitterSlotCount);
    private readonly List<FieldSlot> _benchSlots = new List<FieldSlot>(LineUpManager.BenchSlotCount);
    private readonly List<FieldSlot> _pitcherSlots = new List<FieldSlot>(LineUpManager.PitcherSlotCount);

    private Action _onBack;
    private Action<string, int, Func<CardDisplayInfo, bool>, Func<CardDisplayInfo, string>, Action<List<int>>> _onPickCard;
    private Action<string, bool> _onNotify;
    private Action<int> _onOpenDetail;
    private LineUpRole _tab = LineUpRole.Hitter;
    //카드 보너스 상세 창 · 연도 보너스의 연도를 고르는 창. 처음 누를 때 만든다
    private CardBonusPopupView _cardBonusPopup;
    private YearBonusPopupView _yearPopup;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action onBack,
        Action<string, int, Func<CardDisplayInfo, bool>, Func<CardDisplayInfo, string>, Action<List<int>>> onPickCard,
        Action<string, bool> onNotify, Action<int> onOpenDetail)
    {
        _onBack = onBack;
        _onPickCard = onPickCard;
        _onNotify = onNotify;
        _onOpenDetail = onOpenDetail;
    }

    /// <summary>
    /// 현재 탭의 슬롯 상태를 다시 읽는다
    /// </summary>
    public void Refresh()
    {
        if (LineUpManager.Instance == null)
            return;

        bool hitterTab = _tab == LineUpRole.Hitter;

        _stateBadge.SetProblem(LineUpProblem.Describe());
        RefreshAverage();
        RefreshBonus();

        UiTabStyle.Apply(_hitterTabButton, hitterTab);
        UiTabStyle.Apply(_pitcherTabButton, !hitterTab);

        _fieldArea.gameObject.SetActive(hitterTab);
        _pitcherArea.gameObject.SetActive(!hitterTab);

        if (hitterTab)
            RefreshHitterField(LineUpManager.Instance.GetDuplicatedBattingOrders());
        else
            RefreshPitcherField();

        FitToArea(_fieldArea, _formation);
        FitToArea(_pitcherArea, _pitcherFormation);
    }

    /// <summary>
    /// 열려 있는 보너스 창을 먼저 닫는다
    /// </summary>
    public override bool HandleBack()
    {
        return TryClosePopup(_cardBonusPopup) || TryClosePopup(_yearPopup);
    }

    protected override void BindEvents()
    {
        Bind(_hitterTabButton, () => SelectTab(LineUpRole.Hitter));
        Bind(_pitcherTabButton, () => SelectTab(LineUpRole.Pitcher));
        Bind(_cardBonus.Button, OpenCardBonusPopup);
        Bind(_yearBonus.Button, OpenYearPopup);
        BindButton("AutoFill", AutoFill);
        BindButton("BackButton", OnBackClicked);
    }

    protected override void Build()
    {
        TextMeshProUGUI title = UiBuilder.CreateText(Root, "Title", 48f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, 32f, 32f, 500f, 60f);
        title.text = "라인업";

        _stateBadge = LineUpStateBadgeView.Bake(Root, "State");
        UiBuilder.PlaceRight(_stateBadge.Root, 32f, 32f, 300f, 60f);

        _hitterTabButton = UiBuilder.CreateButton(Root, "HitterTab", "타자", 38f, true,
            () => SelectTab(LineUpRole.Hitter));
        UiBuilder.Place(_hitterTabButton.GetComponent<RectTransform>(), 32f, TabTop, HalfWidth, TabHeight);

        _pitcherTabButton = UiBuilder.CreateButton(Root, "PitcherTab", "투수", 38f, false,
            () => SelectTab(LineUpRole.Pitcher));
        UiBuilder.Place(_pitcherTabButton.GetComponent<RectTransform>(), RightHalfLeft, TabTop, HalfWidth, TabHeight);

        _fieldArea = UiBuilder.CreateRect(Root, "Field");
        UiBuilder.Stretch(_fieldArea, 32f, FieldTop, 32f, FieldBottom);

        float benchHeight = SlotLabelHeight + SlotGap + SmallCardWidth * CardView.BaseHeight / CardView.BaseWidth;

        _formation = CreateCenteredGroup(_fieldArea, "Formation", FormationHeight + BenchGap + benchHeight);

        Image fieldLines = UiBuilder.CreateImage(_formation, "FieldLines", Color.white, FieldLinesSprite);
        UiBuilder.Place(fieldLines.rectTransform, 0f, 0f, FieldWidth, FormationHeight);
        fieldLines.gameObject.SetActive(fieldLines.sprite != null);

        _pitcherArea = UiBuilder.CreateRect(Root, "PitcherField");
        UiBuilder.Stretch(_pitcherArea, 32f, FieldTop, 32f, FieldBottom);

        _pitcherFormation = CreateCenteredGroup(_pitcherArea, "PitcherFormation",
            PitcherSlotHeight * 3f + PitcherRowGap * 2f);

        Image pitcherLines = UiBuilder.CreateImage(_pitcherFormation, "PitcherLines", Color.white, PitcherLinesSprite);
        pitcherLines.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        pitcherLines.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        pitcherLines.rectTransform.sizeDelta = new Vector2(FieldWidth, PitcherLinesHeight);
        pitcherLines.rectTransform.anchoredPosition = Vector2.zero;
        pitcherLines.gameObject.SetActive(pitcherLines.sprite != null);

        _cardBonus = LineUpBonusView.Bake(Root, "CardBonus");
        PlaceFromBottom(_cardBonus.Root, 32f, BonusBottom, HalfWidth, BoxHeight);

        _yearBonus = LineUpBonusView.Bake(Root, "YearBonus");
        PlaceFromBottom(_yearBonus.Root, RightHalfLeft, BonusBottom, HalfWidth, BoxHeight);

        BuildAverageBox();

        Button autoFillButton = UiBuilder.CreateButton(Root, "AutoFill", "자동 편성", 34f, false, AutoFill);
        PlaceFromBottom((RectTransform)autoFillButton.transform, 32f, FootRowBottom, HalfWidth, FootRowHeight);

        Button backButton = UiBuilder.CreateButton(Root, "BackButton", "로비로", 34f, true, OnBackClicked);
        PlaceFromBottom((RectTransform)backButton.transform, RightHalfLeft, FootRowBottom, HalfWidth, FootRowHeight);
    }

    protected override void OnShown()
    {
        Refresh();
    }

    //다시 들어오면 야수 탭부터
    protected override void OnHidden()
    {
        _tab = LineUpRole.Hitter;

        if (_cardBonusPopup != null)
            _cardBonusPopup.CloseImmediately();

        if (_yearPopup != null)
            _yearPopup.CloseImmediately();
    }

    //열려 있으면 닫고 true
    private static bool TryClosePopup(BlurPopupView popup)
    {
        if (popup == null || !popup.IsOpen)
            return false;

        popup.Close();

        return true;
    }

    //화면 아래 끝에서 잰 자리에 놓는다
    private static void PlaceFromBottom(RectTransform rect, float left, float bottom, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
        rect.anchoredPosition = new Vector2(left, bottom);
        rect.sizeDelta = new Vector2(width, height);
    }

    //버튼 줄 바로 위의 팀 OVR(라인업 평균) 칸. 누를 수 없어 버튼보다 어둡게 깐다
    private void BuildAverageBox()
    {
        Image box = UiBuilder.CreateImage(Root, "AverageBox", UiPalette.BgPanel, UiSprites.ButtonNormalFill, Image.Type.Sliced);
        PlaceFromBottom(box.rectTransform, 32f, AverageBottom, FieldWidth, BoxHeight);

        TextMeshProUGUI label = UiBuilder.CreateText(box.transform, "Label", 34f, UiPalette.Text1);
        UiBuilder.PlaceMiddle(label.rectTransform, 28f, 0f, 400f, 48f);
        label.text = "팀 OVR";

        _averageText = BroadcastPanel.CreateNumber(box.transform, "Average", 56f, UiPalette.AccentGold, TextAlignmentOptions.MidlineRight);
        UiBuilder.PlaceMiddleRight(_averageText.rectTransform, 28f, 0f, 240f, 70f);
    }

    //타자 · 투수 탭과 상관없이 라인업 전체의 평균 OVR
    private void RefreshAverage()
    {
        _averageText.text = LineUpCards.GetAverageOvr().ToString("0.0", CultureInfo.InvariantCulture);
    }

    //지금 탭(타자 · 투수)이 받는 카드 보너스와 연도 보너스
    private void RefreshBonus()
    {
        if (CardBonusManager.Instance != null)
            _cardBonus.Set("카드 보너스", CardBonusManager.Instance.GetTotalStatBonus(_tab));

        if (YearBonusManager.Instance == null)
            return;

        int year = YearBonusManager.Instance.GetYear(_tab);

        _yearBonus.Set(year == YearBonusManager.NoYear ? "연도 보너스 고르기" : $"{year}년", YearBonusManager.Instance.GetStatBonus(_tab));
    }

    //지금 탭이 받는 카드 보너스의 상세 창을 연다
    private void OpenCardBonusPopup()
    {
        if (_cardBonusPopup == null)
            _cardBonusPopup = CardBonusPopupView.Create(Root);

        _cardBonusPopup.Show(_tab);
    }

    //지금 탭의 연도를 고르는 창을 연다
    private void OpenYearPopup()
    {
        if (_yearPopup == null)
            _yearPopup = YearBonusPopupView.Create(Root);

        _yearPopup.Show(_tab, RefreshBonus);
    }

    //야수 칸도 프리팹에 굽지 않고 런타임에 한 번만 만든다. 칸마다 누를 때의 동작은 자리가 정해져 있어 이때 묶어 둔다
    private void EnsureFieldSlots()
    {
        if (_fieldSlots.Count > 0)
            return;

        for (int i = 0; i < HitterSlots.Length; i++)
        {
            HitterPosition position = HitterSlots[i];
            LineUpSlot slot = LineUpSlot.ForFielder(position);

            _fieldSlots.Add(new FieldSlot(_formation, slot.Label, HitterSlotPoints[i].x, HitterSlotPoints[i].y,
                SlotCardWidth, OpenDetail, () => PickCard(slot), order => ChangeOrder(position, order)));
        }

        float step = SmallCardWidth + BenchCardGap;
        float left = (FieldWidth - (LineUpManager.BenchSlotCount * step - BenchCardGap)) * 0.5f;

        for (int i = 0; i < LineUpManager.BenchSlotCount; i++)
        {
            LineUpSlot slot = LineUpSlot.ForBench(i);

            _benchSlots.Add(new FieldSlot(_formation, slot.Label, left + i * step,
                FormationHeight + BenchGap, SmallCardWidth, OpenDetail, () => PickCard(slot), null));
        }
    }

    //영역 세로 가운데에 고정하는 묶음. 기기 비율이 달라도 위아래 여백이 같다
    private static RectTransform CreateCenteredGroup(RectTransform parent, string name, float height)
    {
        RectTransform group = UiBuilder.CreateRect(parent, name);

        group.anchorMin = new Vector2(0.5f, 0.5f);
        group.anchorMax = new Vector2(0.5f, 0.5f);
        group.pivot = new Vector2(0.5f, 0.5f);
        group.anchoredPosition = Vector2.zero;
        group.sizeDelta = new Vector2(FieldWidth, height);

        return group;
    }

    //세로가 짧은 기기에서는 카드 묶음을 영역 높이에 맞춰 통째로 줄인다 (긴 기기는 그대로)
    private static void FitToArea(RectTransform area, RectTransform group)
    {
        float available = area.rect.height;
        float needed = group.sizeDelta.y;
        float scale = available > 0f && needed > available ? available / needed : 1f;

        group.localScale = new Vector3(scale, scale, 1f);
    }

    //9포지션을 야구장 자리대로 깐다. 겹치는 타순은 붉게
    private void RefreshHitterField(List<int> duplicatedOrders)
    {
        EnsureFieldSlots();

        for (int i = 0; i < _fieldSlots.Count; i++)
        {
            (int instanceId, int battingOrder) = LineUpManager.Instance.GetHitterSlot(HitterSlots[i]);

            _fieldSlots[i].SetSlot(instanceId, battingOrder, duplicatedOrders.Contains(battingOrder));
        }

        int[] bench = LineUpManager.Instance.GetBenchInstanceIds();

        for (int i = 0; i < _benchSlots.Count; i++)
            _benchSlots[i].SetSlot(i < bench.Length ? bench[i] : InventoryManager.InvalidInstanceId);
    }

    //투수는 1행 선발 5 · 2행 중계 5 · 3행 마무리 1(가운데)
    private void EnsurePitcherSlots()
    {
        if (_pitcherSlots.Count > 0)
            return;

        const float rowStep = PitcherSlotHeight + PitcherRowGap;

        AddPitcherRow(PitcherPosition.SP, LineUpManager.StartingPitcherCount, 0f);
        AddPitcherRow(PitcherPosition.RP, LineUpManager.RelieverCount, rowStep);
        AddPitcherRow(PitcherPosition.CP, LineUpManager.CloserCount, rowStep * 2f);
    }

    //한 행을 가운데 정렬로 깐다
    private void AddPitcherRow(PitcherPosition position, int count, float top)
    {
        float step = PitcherCardWidth + PitcherColumnGap;
        float left = (FieldWidth - (count * step - PitcherColumnGap)) * 0.5f;

        for (int i = 0; i < count; i++)
        {
            LineUpSlot slot = LineUpSlot.ForPitcher(position, i);

            _pitcherSlots.Add(new FieldSlot(_pitcherFormation, slot.Label, left + i * step, top,
                PitcherCardWidth, OpenDetail, () => PickCard(slot), null));
        }
    }

    //투수 칸 11개를 선발 → 중계 → 마무리 순으로 채운다
    private void RefreshPitcherField()
    {
        EnsurePitcherSlots();

        int index = FillPitcherRow(LineUpManager.Instance.GetPitcherInstanceIds(PitcherPosition.SP),
            LineUpManager.StartingPitcherCount, 0);

        index = FillPitcherRow(LineUpManager.Instance.GetPitcherInstanceIds(PitcherPosition.RP),
            LineUpManager.RelieverCount, index);
        FillPitcherRow(LineUpManager.Instance.GetPitcherInstanceIds(PitcherPosition.CP),
            LineUpManager.CloserCount, index);
    }

    //한 행을 index 번 칸부터 채우고 다음 칸 번호를 돌려준다
    private int FillPitcherRow(int[] instanceIds, int count, int index)
    {
        for (int i = 0; i < count && index < _pitcherSlots.Count; i++, index++)
            _pitcherSlots[index].SetSlot(i < instanceIds.Length ? instanceIds[i] : InventoryManager.InvalidInstanceId);

        return index;
    }

    //칸을 누르면 그 자리에 설 수 있는 카드를 고르는 모달. 라인업의 다른 칸에 있는 카드를 고르면 두 칸을 맞바꾼다
    private void PickCard(LineUpSlot slot)
    {
        string role = slot.Kind == LineUpSlotKind.Pitcher ? "투수" : "야수";

        _onPickCard?.Invoke($"{slot.Label} 자리에 넣을 {role}", 1,
            info => LineUpManager.Instance.CanPlace(slot, info.InstanceId),
            GetSwapNote, ids => PlaceCard(slot, ids[0]));
    }

    //이미 라인업에 있는 카드면 지금 자리를 알린다
    private static string GetSwapNote(CardDisplayInfo info)
    {
        return LineUpManager.Instance.TryFindSlot(info.InstanceId, out LineUpSlot slot)
            ? $"{slot.Label} 자리와 교체"
            : null;
    }

    //고른 카드로 교체한다
    private void PlaceCard(LineUpSlot slot, int instanceId)
    {
        if (!LineUpManager.Instance.Place(slot, instanceId))
            _onNotify?.Invoke("교체하지 못했습니다", false);

        Refresh();
    }

    //카드를 꾹 누르면 상세 보기 (뽑기 결과의 상세 보기와 같은 화면)
    private void OpenDetail(int instanceId)
    {
        _onOpenDetail?.Invoke(instanceId);
    }

    //타순 ◀ ▶
    private void ChangeOrder(HitterPosition slot, int order)
    {
        LineUpManager.Instance.SetBattingOrder(slot, order);
        Refresh();
    }

    //자동 편성. 모든 칸을 채울 수 없으면 지금 라인업이 그대로 남는다
    private void AutoFill()
    {
        bool filled = LineUpAutoFill.Fill();

        _onNotify?.Invoke(filled ? "자동 편성 완료" : "보유 카드가 부족해 편성을 바꾸지 못했습니다", filled);
        Refresh();
    }

    //타자 · 투수 탭
    private void SelectTab(LineUpRole tab)
    {
        _tab = tab;
        Refresh();
    }

    //로비로
    private void OnBackClicked()
    {
        _onBack?.Invoke();
    }

    //야구장 자리에 놓이는 1칸. 카드 그림 + 포지션 + (야수면) 타순 조절. 누를 때의 동작은 자리마다 고정이라 만들 때 받는다
    private sealed class FieldSlot
    {
        private readonly CardView _card;
        private readonly TextMeshProUGUI _orderText;
        private readonly Button _orderDownButton;
        private readonly Button _orderUpButton;
        private readonly Action<int> _onOpenDetail;
        private readonly Action<int> _onOrderChanged;
        //길게 누름 동작. 칸에 놓인 카드가 바뀌어도 같은 대리자를 쓴다
        private readonly Action _longPressAction;
        private readonly bool _hasOrder;

        private int _instanceId = InventoryManager.InvalidInstanceId;
        private int _battingOrder;

        public FieldSlot(Transform parent, string label, float x, float y, float width,
            Action<int> onOpenDetail, Action onPick, Action<int> onOrderChanged)
        {
            _hasOrder = onOrderChanged != null;
            _onOpenDetail = onOpenDetail;
            _onOrderChanged = onOrderChanged;
            _longPressAction = OnLongPressed;

            float cardHeight = width * CardView.BaseHeight / CardView.BaseWidth;
            float height = SlotLabelHeight + SlotGap + cardHeight
                + (_hasOrder ? SlotGap + SlotOrderHeight : 0f);

            RectTransform root = UiBuilder.CreateRect(parent, "Slot" + label);

            UiBuilder.Place(root, x, y, width, height);

            //야구장 선 위에 놓이는 칸이 많아 글자 뒤에 하얀 이름표를 깐다
            Image positionPlate = UiBuilder.CreateImage(root, "PositionPlate", UiPalette.ButtonPrimary,
                UiSprites.CutFillSmall, Image.Type.Sliced);
            UiBuilder.Place(positionPlate.rectTransform, 0f, 0f, width, SlotLabelHeight);

            TextMeshProUGUI positionLabel = UiBuilder.CreateText(positionPlate.transform, "Position", 24f,
                UiPalette.TextOnLight, TextAlignmentOptions.Center);
            UiBuilder.Stretch(positionLabel.rectTransform, 0f, 0f, 0f, 0f);
            positionLabel.fontStyle = FontStyles.Bold;
            positionLabel.text = label;

            float cardTop = SlotLabelHeight + SlotGap;

            //칸 카드는 뒤집지 않는다 (상세 보기는 길게 눌러 연다)
            _card = CardView.Bake(root, width, false);
            UiBuilder.Place(_card.Root, 0f, cardTop, width, cardHeight);
            _card.SetClickHandler(onPick);

            if (!_hasOrder)
                return;

            float orderTop = cardTop + cardHeight + SlotGap;

            _orderDownButton = UiBuilder.CreateButton(root, "OrderDown", "◀", 26f, false, DecreaseOrder);
            UiBuilder.Place(_orderDownButton.GetComponent<RectTransform>(), 0f, orderTop, 44f, SlotOrderHeight);

            _orderText = UiBuilder.CreateText(root, "Order", 30f, UiPalette.AccentGold,
                TextAlignmentOptions.Center);
            UiBuilder.Place(_orderText.rectTransform, 44f, orderTop, width - 88f, SlotOrderHeight);

            _orderUpButton = UiBuilder.CreateButton(root, "OrderUp", "▶", 26f, false, IncreaseOrder);
            UiBuilder.Place(_orderUpButton.GetComponent<RectTransform>(),
                width - 44f, orderTop, 44f, SlotOrderHeight);
        }

        /// <summary>
        /// 이 자리에 놓인 카드와 타순을 다시 그린다
        /// </summary>
        public void SetSlot(int instanceId, int battingOrder = 0, bool duplicated = false)
        {
            _instanceId = instanceId;
            _battingOrder = battingOrder;

            bool filled = CardDisplayInfo.TryCreate(instanceId, out CardDisplayInfo info);

            if (filled)
                _card.SetCard(info);
            else
                _card.SetEmpty(string.Empty);

            _card.SetLongPressHandler(filled ? _longPressAction : null);

            if (!_hasOrder)
                return;

            _orderDownButton.gameObject.SetActive(filled);
            _orderUpButton.gameObject.SetActive(filled);
            _orderText.text = filled ? $"{battingOrder}번" : string.Empty;
            _orderText.color = duplicated ? UiPalette.StateOut : UiPalette.AccentGold;
        }

        //길게 누르면 지금 놓인 카드의 상세 보기
        private void OnLongPressed()
        {
            _onOpenDetail?.Invoke(_instanceId);
        }

        //타순 ◀. 1번에서 누르면 9번으로 돈다
        private void DecreaseOrder()
        {
            _onOrderChanged?.Invoke(_battingOrder <= 1 ? LineUpManager.HitterSlotCount : _battingOrder - 1);
        }

        //타순 ▶. 9번에서 누르면 1번으로 돈다
        private void IncreaseOrder()
        {
            _onOrderChanged?.Invoke(_battingOrder >= LineUpManager.HitterSlotCount ? 1 : _battingOrder + 1);
        }
    }
}
