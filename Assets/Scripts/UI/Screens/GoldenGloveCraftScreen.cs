using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 골든글러브 제작. 위는 만들어질 카드 자리(선수 실루엣 + 고른 팀 로고), 아래는 제작 방식(무작위 / 팀 지정) · 팀 · 비용.
/// 나올 수 있는 카드는 오른쪽 위 카드 목록 창에서 본다. 제작하면 빛이 차오른 뒤 칸에 새 카드가 나타난다
/// </summary>
public class GoldenGloveCraftScreen : UiScreenBehaviour
{
    //팀 지정 칸 = 리그 구단 순서
    private static readonly IReadOnlyList<string> TeamNames = LeagueTeams.Names;

    private const int TeamColumns = 5;
    private const int CostCount = 3;
    private const float SideMargin = 32f;
    private const float RowWidth = 1080f - SideMargin * 2f;
    //아래에서부터 쌓는다 — 버튼 · 비용 칩 · 방식별 내용 · 탭. 위 남는 칸 가운데에 카드 자리
    private const float ButtonBottom = 40f;
    private const float ButtonHeight = 120f;
    private const float CostBottom = 196f;
    private const float CostHeight = 76f;
    private const float ContentBottom = CostBottom + CostHeight + 24f;
    private const float ContentHeight = 300f;
    private const float TabBottom = ContentBottom + ContentHeight + 24f;
    private const float TabHeight = 96f;
    private const float TabInset = 8f;
    private const float StageTop = 120f;
    private const float ListButtonTop = 22f;
    private const float ListButtonWidth = 200f;
    private const float ListButtonHeight = 80f;
    private const float StageBottom = TabBottom + TabHeight + 24f;
    private const float SlotWidth = 400f;
    private const float SlotHeight = SlotWidth * CardView.BaseHeight / CardView.BaseWidth;
    private const float BloomScale = 1.7f;
    private const float BloomRestAlpha = 0.35f;
    //팀 칸 5 × 2
    private const float TeamTileWidth = 188f;
    private const float TeamTileHeight = 136f;
    private const float TeamTileGap = 14f;
    private const float TeamLogoSize = 170f;
    private const float CostChipWidth = 320f;
    private const float CostChipGap = 18f;
    private const float CostIconSize = 52f;
    //빛이 차오르는 동안 광택이 두 번, 새 카드가 나온 뒤 굵게 한 번 훑는다
    private const float ChargeSeconds = 0.9f;
    private const float ChargeGlossSeconds = 0.42f;
    private const float ChargeGlossStrength = 0.35f;
    private const float RevealGlossSeconds = 0.75f;
    private const float RevealGlossStrength = 0.6f;
    private const float RevealGlossDelay = 0.3f;
    //팀 로고가 바뀔 때 카드를 옅게 한 번 훑는 광택
    private const float LogoGlossSeconds = 0.5f;
    private const float LogoGlossStrength = 0.3f;
    private const string TabTrackSprite = "Gacha/tab_track";
    private const string TabPillSprite = "Gacha/tab_pill";
    private const string BloomSprite = "Fx/card_bloom";
    private const string CardMaskSprite = "Fx/card_mask";
    private const string AdditiveMaterialPath = "UI/Materials/AdditiveLight";

    [SerializeField] private Button _listButton;
    [SerializeField] private Image _bloom;
    [SerializeField] private CardView _previewCard;
    [SerializeField] private CardView _resultCard;
    [SerializeField] private Image _slotFlash;
    [SerializeField] private TextMeshProUGUI _resultLabel;
    [SerializeField] private Button _randomTab;
    [SerializeField] private TextMeshProUGUI _randomTabLabel;
    [SerializeField] private Button _teamTab;
    [SerializeField] private TextMeshProUGUI _teamTabLabel;
    [SerializeField] private RectTransform _randomContent;
    [SerializeField] private RectTransform _teamContent;
    [SerializeField] private TeamLogoTileView[] _teamTiles = new TeamLogoTileView[TeamNames.Count];
    [SerializeField] private Image[] _costIcons = new Image[CostCount];
    [SerializeField] private CurrencyInfoTrigger[] _costInfos = new CurrencyInfoTrigger[CostCount];
    [SerializeField] private TextMeshProUGUI[] _costAmounts = new TextMeshProUGUI[CostCount];
    [SerializeField] private TextMeshProUGUI[] _costOwned = new TextMeshProUGUI[CostCount];
    [SerializeField] private RectTransform[] _costChips = new RectTransform[CostCount];
    [SerializeField] private Button _lobbyButton;
    [SerializeField] private Button _craftButton;
    [SerializeField] private CanvasGroup _craftGroup;
    [SerializeField] private Image _inputBlocker;

    private Action _onBack;
    private Action<string, bool> _onNotify;
    private Action<int> _onShowCardDetail;
    private Action<int> _onShowMasterCard;
    private GoldenGloveListPopupView _listPopup;
    private GoldenGloveCraftType _craftType = GoldenGloveCraftType.Random;
    private string _selectedTeam;
    private int _resultInstanceId = InventoryManager.InvalidInstanceId;
    private Coroutine _craftRoutine;

    //미리보기 카드에 보일 팀. 무작위이거나 아직 고르지 않았으면 null (물음표)
    private string PreviewTeam => _craftType == GoldenGloveCraftType.TeamSelect ? _selectedTeam : null;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. onShowCardDetail 은 instanceId, onShowMasterCard 는 cardId 를 받는다
    /// </summary>
    public void Initialize(Action onBack, Action<string, bool> onNotify, Action<int> onShowCardDetail, Action<int> onShowMasterCard)
    {
        _onBack = onBack;
        _onNotify = onNotify;
        _onShowCardDetail = onShowCardDetail;
        _onShowMasterCard = onShowMasterCard;
    }

    /// <summary>
    /// 방식 · 팀 · 비용 · 결과 칸을 다시 그린다
    /// </summary>
    public void Refresh()
    {
        bool teamMode = _craftType == GoldenGloveCraftType.TeamSelect;

        SetTabSelected(_randomTab, _randomTabLabel, !teamMode);
        SetTabSelected(_teamTab, _teamTabLabel, teamMode);
        _randomContent.gameObject.SetActive(!teamMode);
        _teamContent.gameObject.SetActive(teamMode);

        for (int i = 0; i < TeamNames.Count; i++)
            _teamTiles[i].SetSelected(TeamNames[i] == _selectedTeam, UiPalette.AccentGold);

        _previewCard.SetSilhouette(CardType.GoldenGlove, PreviewTeam);

        bool affordable = RefreshCosts();
        bool ready = affordable && (!teamMode || !string.IsNullOrEmpty(_selectedTeam));

        _craftButton.interactable = ready;
        _craftGroup.alpha = ready ? 1f : 0.4f;

        RefreshResult();
    }

    /// <summary>
    /// 연출 중에는 뒤로가기를 막고, 카드 목록 창이 열려 있으면 그것부터 닫는다
    /// </summary>
    public override bool HandleBack()
    {
        return _craftRoutine != null || (_listPopup != null && _listPopup.HandleBack());
    }

    protected override void BindEvents()
    {
        WireWidgets();
        Bind(_listButton, OnListClicked);
        Bind(_randomTab, SelectRandom);
        Bind(_teamTab, SelectTeamMode);
        BindEach(Array.ConvertAll(_teamTiles, tile => tile.Button), SelectTeam);
        Bind(_lobbyButton, OnLobbyClicked);
        Bind(_craftButton, OnCraftClicked);
    }

    //제목 · 카드 목록 버튼 · 카드 자리(빛 · 실루엣 카드 · 결과 카드 · 이름) · 탭 · 방식별 내용 · 비용 칩 · 아래 버튼 · 입력 막이
    protected override void Build()
    {
        TextMeshProUGUI title = UiBuilder.CreateText(Root, "Title", 48f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, SideMargin, 32f, 700f, 60f);
        title.text = "골든글러브 제작";

        _listButton = UiBuilder.CreateButton(Root, "ListButton", "카드 목록", 34f, true, OnListClicked,
            out TextMeshProUGUI listLabel);
        listLabel.fontStyle = FontStyles.Bold;
        UiBuilder.PlaceRight(_listButton.GetComponent<RectTransform>(), SideMargin, ListButtonTop, ListButtonWidth, ListButtonHeight);

        BuildStage();
        BuildTabs();
        BuildRandomContent();
        BuildTeamContent();
        BuildCosts();

        _lobbyButton = UiBuilder.CreateButton(Root, "BackButton", "로비로", 34f, false, OnLobbyClicked);
        PlaceBottomButton(_lobbyButton, 0f, 0.5f);

        _craftButton = UiBuilder.CreateButton(Root, "CraftButton", "제작", 36f, true, OnCraftClicked);
        _craftButton.targetGraphic.color = UiPalette.AccentGold;
        PlaceBottomButton(_craftButton, 0.5f, 1f);
        _craftGroup = _craftButton.gameObject.AddComponent<CanvasGroup>();

        _inputBlocker = UiBuilder.CreateImage(Root, "InputBlocker", UiPalette.WithAlpha(Color.black, 0f));
        UiBuilder.Stretch(_inputBlocker.rectTransform, 0f, 0f, 0f, 0f);
        _inputBlocker.raycastTarget = true;
        _inputBlocker.gameObject.SetActive(false);

        WireWidgets();
    }

    protected override void OnShown()
    {
        foreach (TeamLogoTileView tile in _teamTiles)
            tile.LoadLogo();

        Refresh();
    }

    //다시 들어오면 무작위 · 팀 없음 · 빈 칸
    protected override void OnHidden()
    {
        _craftRoutine = null;
        _inputBlocker.gameObject.SetActive(false);
        _craftType = GoldenGloveCraftType.Random;
        _selectedTeam = null;
        _resultInstanceId = InventoryManager.InvalidInstanceId;

        if (_listPopup != null)
            _listPopup.CloseImmediately();
    }

    //위 남는 칸 가운데: 뒤의 금빛 번짐 · 실루엣 카드 · 결과 카드 · 번쩍임, 칸 아래 이름
    private void BuildStage()
    {
        RectTransform stage = UiBuilder.CreateRect(Root, "Stage");
        UiBuilder.Stretch(stage, 0f, StageTop, 0f, StageBottom);

        _bloom = UiBuilder.CreateImage(stage, "Bloom", UiPalette.WithAlpha(UiPalette.AccentGold, BloomRestAlpha), BloomSprite);
        _bloom.material = Resources.Load<Material>(AdditiveMaterialPath);
        PlaceCentered(_bloom.rectTransform, SlotWidth * BloomScale, SlotHeight * BloomScale, 0f);

        _previewCard = CardView.Bake(stage, SlotWidth, false);
        PlaceCentered(_previewCard.Root, SlotWidth, SlotHeight, 0f);

        _resultCard = CardView.Bake(stage, SlotWidth, false);
        PlaceCentered(_resultCard.Root, SlotWidth, SlotHeight, 0f);
        _resultCard.Root.gameObject.SetActive(false);

        _slotFlash = UiBuilder.CreateImage(stage, "Flash", UiPalette.WithAlpha(Color.white, 0f), CardMaskSprite);
        PlaceCentered(_slotFlash.rectTransform, SlotWidth, SlotHeight, 0f);

        _resultLabel = UiBuilder.CreateText(stage, "ResultLabel", 34f, UiPalette.AccentGold, TextAlignmentOptions.Center);
        PlaceCentered(_resultLabel.rectTransform, RowWidth, 52f, -(SlotHeight * 0.5f + 40f));
    }

    //뽑기와 같은 알약 탭 두 칸
    private void BuildTabs()
    {
        RectTransform row = CreateBottomRow("Tabs", TabBottom, TabHeight);
        Image track = UiBuilder.CreateImage(row, "TabTrack", Color.white, TabTrackSprite, Image.Type.Sliced);
        UiBuilder.Stretch(track.rectTransform, 0f, 0f, 0f, 0f);

        float half = RowWidth * 0.5f;

        _randomTab = CreateTab(row, "RandomTab", "무작위", 0f, half, SelectRandom, out _randomTabLabel);
        _teamTab = CreateTab(row, "TeamTab", "팀 지정", half, half, SelectTeamMode, out _teamTabLabel);
    }

    //알약 탭 하나. 고른 탭만 흰 알약이 깔린다
    private static Button CreateTab(RectTransform row, string name, string label, float left, float width,
        UnityAction onClick, out TextMeshProUGUI labelText)
    {
        Button tab = UiBuilder.CreateButton(row, name, label, 34f, false, onClick, out labelText);
        Image pill = (Image)tab.targetGraphic;

        pill.sprite = UiSprites.Get(TabPillSprite);
        pill.type = Image.Type.Sliced;
        UiBuilder.Place(tab.GetComponent<RectTransform>(), left + TabInset, TabInset, width - TabInset * 2f,
            TabHeight - TabInset * 2f);

        return tab;
    }

    //무작위 방식 안내 한 줄
    private void BuildRandomContent()
    {
        _randomContent = CreateBottomRow("RandomContent", ContentBottom, ContentHeight);

        TextMeshProUGUI main = UiBuilder.CreateText(_randomContent, "Main", 44f, UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Stretch(main.rectTransform, 0f, 0f, 0f, 0f);
        main.text = "전체 골든글러브 카드 중 무작위 1장";
    }

    //팀 로고 칸 5 × 2. 고른 팀은 금색 테두리
    private void BuildTeamContent()
    {
        _teamContent = CreateBottomRow("TeamContent", ContentBottom, ContentHeight);

        float gridWidth = TeamColumns * TeamTileWidth + (TeamColumns - 1) * TeamTileGap;
        float gridLeft = (RowWidth - gridWidth) * 0.5f;
        float gridTop = (ContentHeight - (TeamTileHeight * 2f + TeamTileGap)) * 0.5f;

        for (int i = 0; i < TeamNames.Count; i++)
        {
            int index = i;
            float left = gridLeft + i % TeamColumns * (TeamTileWidth + TeamTileGap);
            float top = gridTop + i / TeamColumns * (TeamTileHeight + TeamTileGap);

            _teamTiles[i] = TeamLogoTileView.Create(_teamContent, TeamNames[i],
                new Rect(left, top, TeamTileWidth, TeamTileHeight), TeamLogoSize, () => SelectTeam(index));
        }
    }

    //골글 포인트 · 포인트 · 훈련 카드 — 아이콘 · 드는 양 · 보유량
    private void BuildCosts()
    {
        RectTransform row = CreateBottomRow("Costs", CostBottom, CostHeight);
        float chipsWidth = CostCount * CostChipWidth + (CostCount - 1) * CostChipGap;
        float left = (RowWidth - chipsWidth) * 0.5f;

        for (int i = 0; i < CostCount; i++)
        {
            Image plate = UiBuilder.CreateImage(row, "CostChip", UiPalette.BgRow, UiSprites.ButtonPrimary, Image.Type.Sliced);
            _costChips[i] = plate.rectTransform;
            UiBuilder.Place(_costChips[i], left + i * (CostChipWidth + CostChipGap), 0f, CostChipWidth, CostHeight);
            _costInfos[i] = CurrencyInfoTrigger.Attach(_costChips[i]);

            _costIcons[i] = UiBuilder.CreateImage(plate.transform, "Icon", Color.white);
            UiBuilder.Place(_costIcons[i].rectTransform, 14f, (CostHeight - CostIconSize) * 0.5f, CostIconSize, CostIconSize);
            _costIcons[i].preserveAspect = true;

            _costAmounts[i] = UiBuilder.CreateText(plate.transform, "Amount", 30f, UiPalette.Text1);
            UiBuilder.Place(_costAmounts[i].rectTransform, 80f, 6f, CostChipWidth - 92f, 36f);

            _costOwned[i] = UiBuilder.CreateText(plate.transform, "Owned", 22f, UiPalette.Text3);
            UiBuilder.Place(_costOwned[i].rectTransform, 80f, 42f, CostChipWidth - 92f, 26f);
        }
    }

    //화면 폭 · 아래에서 bottom 만큼 떨어진 줄. 안쪽은 Place 로 왼쪽 위 기준
    private RectTransform CreateBottomRow(string name, float bottom, float height)
    {
        RectTransform row = UiBuilder.CreateRect(Root, name);

        row.anchorMin = new Vector2(0f, 0f);
        row.anchorMax = new Vector2(1f, 0f);
        row.pivot = new Vector2(0.5f, 0f);
        row.offsetMin = new Vector2(SideMargin, bottom);
        row.offsetMax = new Vector2(-SideMargin, bottom + height);

        return row;
    }

    //부모 가운데 기준 배치. offsetY 만큼 위로
    private static void PlaceCentered(RectTransform rect, float width, float height, float offsetY)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, offsetY);
        rect.sizeDelta = new Vector2(width, height);
    }

    //아래 가로 절반 버튼. 화면 끝 쪽은 여백, 가운데 쪽은 좁게 띄운다
    private void PlaceBottomButton(Button button, float anchorLeft, float anchorRight)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        float leftInset = anchorLeft > 0f ? 12f : SideMargin;
        float rightInset = anchorRight < 1f ? 12f : SideMargin;

        rect.anchorMin = new Vector2(anchorLeft, 0f);
        rect.anchorMax = new Vector2(anchorRight, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.offsetMin = new Vector2(leftInset, ButtonBottom);
        rect.offsetMax = new Vector2(-rightInset, ButtonBottom + ButtonHeight);
    }

    //프리팹에 저장되지 않는 콜백
    private void WireWidgets()
    {
        _resultCard.SetLongPressHandler(OnResultLongPressed);
    }

    //고른 탭은 흰 알약 · 진한 글자, 아니면 투명 · 흐린 글자
    private static void SetTabSelected(Button tab, TextMeshProUGUI label, bool selected)
    {
        tab.targetGraphic.color = selected ? Color.white : UiPalette.WithAlpha(Color.white, 0f);
        label.color = selected ? UiPalette.ButtonPrimaryText : UiPalette.Text2;
    }

    //방식별 비용 칩. 모자란 재화는 빨간 글자. 다 있으면 true
    private bool RefreshCosts()
    {
        CurrencyCost[] costs = GoldenGloveCraftManager.Instance == null
            ? null
            : GoldenGloveCraftManager.Instance.GetCost(_craftType);
        bool affordable = costs != null && costs.Length > 0;

        for (int i = 0; i < CostCount; i++)
        {
            bool shown = costs != null && i < costs.Length;

            _costChips[i].gameObject.SetActive(shown);

            if (!shown)
                continue;

            int owned = CurrencyManager.Instance == null ? 0 : CurrencyManager.Instance.GetAmount(costs[i].Type);
            bool enough = owned >= costs[i].Amount;

            _costIcons[i].sprite = UiSprites.Get(CurrencyIcons.GetPath(costs[i].Type));
            _costInfos[i].SetType(costs[i].Type);
            _costAmounts[i].text = costs[i].Amount.ToString("N0");
            _costAmounts[i].color = enough ? UiPalette.Text1 : UiPalette.StateOut;
            _costOwned[i].text = $"보유 {owned:N0}";
            affordable &= enough;
        }

        return affordable;
    }

    //방금 만든 카드가 있으면 그 카드와 이름을, 없으면 실루엣 카드만
    private void RefreshResult()
    {
        bool hasResult = CardDisplayInfo.TryCreate(_resultInstanceId, out CardDisplayInfo info);

        _previewCard.Root.gameObject.SetActive(!hasResult);
        _resultCard.Root.gameObject.SetActive(hasResult);

        if (!hasResult)
        {
            _resultLabel.text = string.Empty;
            return;
        }

        _resultCard.SetCard(info);
        _resultLabel.text = $"{info.TeamName}  {PlayerLabelFormat.NameWithYear(info.Name, info.Year)}";
    }

    //무작위 탭
    private void SelectRandom()
    {
        SelectCraft(GoldenGloveCraftType.Random, _selectedTeam);
    }

    //팀 지정 탭
    private void SelectTeamMode()
    {
        SelectCraft(GoldenGloveCraftType.TeamSelect, _selectedTeam);
    }

    //팀 칸
    private void SelectTeam(int index)
    {
        SelectCraft(GoldenGloveCraftType.TeamSelect, TeamNames[index]);
        UiEffects.Pop(_teamTiles[index].transform, 0.92f, 0.2f);
    }

    //방식 · 팀을 바꾸면 방금 만든 카드를 치우고 새로 만들 카드 자리를 보인다. 로고가 바뀌었을 때만 연출한다
    private void SelectCraft(GoldenGloveCraftType craftType, string teamName)
    {
        string shownTeam = PreviewTeam;
        bool hadResult = _resultInstanceId != InventoryManager.InvalidInstanceId;

        _craftType = craftType;
        _selectedTeam = teamName;
        _resultInstanceId = InventoryManager.InvalidInstanceId;
        Refresh();

        if (!hadResult && PreviewTeam == shownTeam)
            return;

        _previewCard.PlayTeamLogoAppear();
        _previewCard.PlayGloss(LogoGlossSeconds, LogoGlossStrength);
    }

    //제작. 성공하면 빛이 차오르는 연출 뒤 결과 카드
    private void OnCraftClicked()
    {
        if (_craftRoutine != null || GoldenGloveCraftManager.Instance == null)
            return;

        GoldenGloveCraftResult result = _craftType == GoldenGloveCraftType.Random
            ? GoldenGloveCraftManager.Instance.CraftRandom()
            : GoldenGloveCraftManager.Instance.CraftForTeam(_selectedTeam);

        if (result == null)
        {
            _onNotify?.Invoke("제작하지 못했습니다 (재화 · 골글 카드 풀 확인)", false);
            Refresh();
            return;
        }

        _craftRoutine = StartCoroutine(PlayCraft(result.InstanceId));
    }

    //금빛이 차오르며 실루엣 카드가 떨리고 광택이 훑다가 번쩍이고, 새 카드가 튀어나와 굵은 광택이 지나간다
    private IEnumerator PlayCraft(int instanceId)
    {
        _inputBlocker.gameObject.SetActive(true);
        _resultInstanceId = InventoryManager.InvalidInstanceId;
        RefreshResult();

        RectTransform bloom = _bloom.rectTransform;
        RectTransform preview = _previewCard.Root;
        Vector2 restPosition = preview.anchoredPosition;

        UiAnimator.Play(ChargeSeconds, t =>
        {
            float scale = 1f + 0.3f * t;

            bloom.localScale = new Vector3(scale, scale, 1f);
            _bloom.color = UiPalette.WithAlpha(UiPalette.AccentGold, Mathf.Lerp(BloomRestAlpha, 1f, t));
            preview.anchoredPosition = restPosition + new Vector2(Mathf.Sin(t * 60f) * 6f * t, 0f);
        }, () => preview.anchoredPosition = restPosition, UiEase.InCubic);

        _previewCard.PlayGloss(ChargeGlossSeconds, ChargeGlossStrength);

        yield return new WaitForSecondsRealtime(ChargeSeconds * 0.5f);

        _previewCard.PlayGloss(ChargeGlossSeconds, RevealGlossStrength);

        yield return new WaitForSecondsRealtime(ChargeSeconds * 0.5f);

        _resultInstanceId = instanceId;
        RefreshResult();
        UiEffects.Flash(_slotFlash, UiPalette.WithAlpha(Color.white, 0.9f), 0.5f);
        UiEffects.Pop(_resultCard.Root, 0.6f, 0.4f);
        UiEffects.Pop(_resultLabel.transform, 0.7f, 0.3f);
        UiEffects.Burst(_resultCard.Root, UiEffectKind.Craft);
        _resultCard.PlayGloss(RevealGlossSeconds, RevealGlossStrength, RevealGlossDelay);

        UiAnimator.Play(0.6f, t =>
        {
            float scale = 1.3f - 0.3f * t;

            bloom.localScale = new Vector3(scale, scale, 1f);
            _bloom.color = UiPalette.WithAlpha(UiPalette.AccentGold, Mathf.Lerp(1f, BloomRestAlpha, t));
        }, null, UiEase.OutCubic);

        _onNotify?.Invoke("골든글러브 카드를 만들었습니다", true);

        yield return new WaitForSecondsRealtime(0.6f);

        _craftRoutine = null;
        _inputBlocker.gameObject.SetActive(false);
        Refresh();
    }

    //결과 카드를 길게 누르면 상세 보기
    private void OnResultLongPressed()
    {
        if (_resultInstanceId != InventoryManager.InvalidInstanceId)
            _onShowCardDetail?.Invoke(_resultInstanceId);
    }

    //나올 수 있는 카드 목록 창을 연다. 고르던 팀은 그대로 남는다
    private void OnListClicked()
    {
        if (_listPopup == null)
            _listPopup = GoldenGloveListPopupView.Create(Root, _onShowMasterCard);

        _listPopup.Show();
    }

    //로비로
    private void OnLobbyClicked()
    {
        _onBack?.Invoke();
    }
}
