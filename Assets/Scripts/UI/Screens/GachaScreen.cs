using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 뽑기 로비. 위에서 가운데 아래까지 큰 배너(일반 · 시그니쳐)를 좌우로 넘기고, 아래 뽑기권 버튼으로 1회 · 10회를 돌린다.
/// 뽑으면 화면 전체를 덮는 연출 무대에서 카드를 뒤집고, 다 뒤집은 뒤 확인을 누르면 이 로비로 돌아온다
/// </summary>
public class GachaScreen : UiScreenBehaviour
{
    private const int TenRollCount = 10;
    //뽑기권 모양 버튼. 절취선 왼쪽은 카드 그림 칸이라 글자는 그 오른쪽 가운데에 둔다. 일반 뽑기는 파랑, 시그니쳐는 분홍
    private const string TicketOnceBlueSprite = "Gacha/ticket_once_blue";
    private const string TicketTenBlueSprite = "Gacha/ticket_ten_blue";
    private const string TicketOncePinkSprite = "Gacha/ticket_once_pink";
    private const string TicketTenPinkSprite = "Gacha/ticket_ten_pink";
    private const float TicketStubWidth = 150f;
    private const float TicketWidth = 500f;
    private const float DisabledAlpha = 0.4f;
    //화면 아래부터: 로비로 · 뽑기권 버튼 · 배너 넘김 점 · 배너
    private const float BackBottom = 40f;
    private const float BackHeight = 120f;
    private const float TicketBottom = 184f;
    private const float TicketHeight = 130f;
    private const float DotsBottom = 338f;
    private const float DotHeight = 12f;
    private const float DotWidth = 24f;
    private const float DotActiveWidth = 56f;
    private const float DotGap = 12f;
    private const float BannerTop = 204f;
    private const float BannerBottom = 372f;
    //뽑기권 두 칸이 한 줄을 반씩 채운다. 배너 · 버튼과 같은 너비
    private const float TicketBarTop = 100f;
    private const float TicketBarWidth = 1016f;
    private const float TicketIconSize = 62f;
    private const float TicketFontSize = 40f;
    private const string GuaranteeBadge = "10회 뽑기 시 4성 이상 1장 확정";
    private const string RollFailedMessage = "뽑기에 실패했습니다 (뽑기권 또는 보관함 공간 확인)";

    //배너 순서 (좌우로 넘긴다)
    private static readonly GachaType[] BannerOrder = { GachaType.Normal, GachaType.Signature };

    [SerializeField] private CurrencyBarView _currencyBar;
    [SerializeField] private GachaBannerCarouselView _banners;
    [SerializeField] private Image[] _dots = new Image[BannerOrder.Length];
    [SerializeField] private Button _rollOnceButton;
    [SerializeField] private Button _rollTenButton;
    [SerializeField] private TextMeshProUGUI _rollOnceLabel;
    [SerializeField] private TextMeshProUGUI _rollTenLabel;

    private readonly List<int> _resultInstanceIds = new List<int>(TenRollCount);
    private readonly List<CardDisplayInfo> _resultCards = new List<CardDisplayInfo>(TenRollCount);
    //배너마다 대표 카드. 내 팀이 같으면 늘 같아 팀이 바뀔 때만 카드 전체를 다시 훑는다 (null 이면 아직)
    private readonly List<CardDisplayInfo>[] _featured = new List<CardDisplayInfo>[BannerOrder.Length];
    private readonly List<CardMasterData> _featuredCandidates = new List<CardMasterData>(64);
    //배너마다 지금 내용이 채워져 있는지. 화면을 떠나면 사진이 내려가므로 다시 채운다
    private readonly bool[] _bannerFilled = new bool[BannerOrder.Length];

    private Action _onBack;
    private Action<int> _onCardSelected;
    private Action<string, bool> _onNotify;
    //공개 무대가 화면 전체를 덮으면 true, 걷히면 false (가려지는 공용 배경을 끄고 켠다)
    private Action<bool> _onStageCoverChanged;
    private string _featuredTeam;
    private GachaRevealStage _stage;
    //배너에 있는 동안 공개 무대 · 카드를 미리 만드는 코루틴
    private Coroutine _prewarm;
    private GachaHistoryPanel _historyPanel;
    private GachaOddsPopupView _oddsPopup;

    //지금 배너의 뽑기 종류
    private GachaType CurrentType => BannerOrder[_banners.Index];

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action onBack, Action<int> onCardSelected, Action<string, bool> onNotify,
        Action<bool> onStageCoverChanged)
    {
        _onBack = onBack;
        _onCardSelected = onCardSelected;
        _onNotify = onNotify;
        _onStageCoverChanged = onStageCoverChanged;
    }

    /// <summary>
    /// 뽑기권 수 · 배너 · 천장 · 뽑기권 버튼을 지금 상태로 다시 그린다
    /// </summary>
    public void Refresh()
    {
        _currencyBar.Refresh();

        GachaType gachaType = CurrentType;
        bool signature = gachaType == GachaType.Signature;
        CurrencyType ticketType = signature ? CurrencyType.SignatureTicket : CurrencyType.NormalTicket;
        int tickets = CurrencyManager.Instance == null ? 0 : CurrencyManager.Instance.GetAmount(ticketType);

        FillBanner(_banners.Index);
        RefreshDots();

        for (int i = 0; i < BannerOrder.Length; i++)
            _banners.GetBanner(i).SetPity(BuildPityText(BannerOrder[i]));

        SetTicketSprite(_rollOnceButton, signature ? TicketOncePinkSprite : TicketOnceBlueSprite);
        SetTicketSprite(_rollTenButton, signature ? TicketTenPinkSprite : TicketTenBlueSprite);
        SetTicketEnabled(_rollOnceButton, _rollOnceLabel, tickets >= 1);
        SetTicketEnabled(_rollTenButton, _rollTenLabel, tickets >= TenRollCount);
    }

    /// <summary>
    /// 연출 중엔 뒤로 가기를 막고(다 뒤집은 뒤엔 확인과 같다), 아니면 확률 · 기록 창부터 닫는다
    /// </summary>
    public override bool HandleBack()
    {
        if (_stage != null && _stage.IsOpen)
        {
            if (_stage.IsAllRevealed)
                CloseStage();

            return true;
        }

        if (_oddsPopup != null && _oddsPopup.IsOpen)
        {
            _oddsPopup.Close();
            return true;
        }

        if (_historyPanel == null || !_historyPanel.gameObject.activeSelf)
            return false;

        _historyPanel.Close();

        return true;
    }

    protected override void BindEvents()
    {
        _banners.Initialize(FillBanner, Refresh);
        Bind(_banners.HistoryButton, OpenHistory);
        Bind(_banners.OddsButton, OpenOdds);
        Bind(_rollOnceButton, RollOnce);
        Bind(_rollTenButton, RollTen);
        BindButton("BackButton", OnBackClicked);
    }

    protected override void Build()
    {
        TextMeshProUGUI title = UiBuilder.CreateText(Root, "Title", 48f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, 32f, 32f, 500f, 60f);
        title.text = "뽑기";

        _currencyBar = CurrencyBarView.Bake(Root, CurrencyBarView.TicketsOnly, TicketBarWidth,
            TicketIconSize, TicketFontSize);
        UiBuilder.Place(_currencyBar.Root, 32f, TicketBarTop, TicketBarWidth, CurrencyBarView.BarHeight);

        _banners = GachaBannerCarouselView.Bake(Root, BannerOrder.Length);
        UiBuilder.Stretch(_banners.Root, 32f, BannerTop, 32f, BannerBottom);

        BuildDots();

        _rollOnceButton = CreateTicket("RollOnce", "1회", TicketOnceBlueSprite, 32f, RollOnce, out _rollOnceLabel);
        _rollTenButton = CreateTicket("RollTen", "10회", TicketTenBlueSprite, 548f, RollTen, out _rollTenLabel);

        Button backButton = UiBuilder.CreateButton(Root, "BackButton", "로비로", 34f, true, OnBackClicked);
        RectTransform backRect = backButton.GetComponent<RectTransform>();

        backRect.anchorMin = new Vector2(0f, 0f);
        backRect.anchorMax = new Vector2(1f, 0f);
        backRect.pivot = new Vector2(0.5f, 0f);
        backRect.offsetMin = new Vector2(32f, BackBottom);
        backRect.offsetMax = new Vector2(-32f, BackBottom + BackHeight);
    }

    protected override void OnShown()
    {
        Refresh();
        _prewarm = StartCoroutine(PrewarmStage());
    }

    //다시 들어오면 일반 배너 · 무대 · 확률 · 기록 창 닫힘 (뽑은 카드는 이미 인벤토리에 있다)
    protected override void OnHidden()
    {
        if (_prewarm != null)
        {
            StopCoroutine(_prewarm);
            _prewarm = null;
        }

        _banners.ResetToFirst();
        Array.Clear(_bannerFilled, 0, _bannerFilled.Length);
        CloseHistory();

        if (_oddsPopup != null)
            _oddsPopup.CloseImmediately();

        _stage?.Close();
    }

    //배너 수만큼 넘김 표시. 지금 배너만 길게 · 밝게
    private void BuildDots()
    {
        float left = GetDotsLeft();

        for (int i = 0; i < _dots.Length; i++)
        {
            _dots[i] = UiBuilder.CreateImage(Root, "Dot", UiPalette.Text1, UiSprites.ScrollHandle, Image.Type.Sliced);
            PlaceFromBottom(_dots[i].rectTransform, left + i * (DotWidth + DotGap), DotsBottom, DotWidth, DotHeight);
        }
    }

    //뽑기권 모양 버튼. 글자는 절취선 오른쪽 칸 가운데
    private Button CreateTicket(string name, string label, string spritePath, float x,
        UnityAction onClick, out TextMeshProUGUI labelText)
    {
        Button ticket = UiBuilder.CreateButton(Root, name, label, 56f, false, onClick, out labelText);
        Image background = (Image)ticket.targetGraphic;

        background.sprite = UiSprites.Get(spritePath);
        background.type = Image.Type.Simple;
        background.color = Color.white;
        labelText.color = UiPalette.Text1;
        labelText.rectTransform.offsetMin = new Vector2(TicketStubWidth, 0f);
        PlaceFromBottom(ticket.GetComponent<RectTransform>(), x, TicketBottom, TicketWidth, TicketHeight);

        return ticket;
    }

    //화면 아래 기준 배치 (세로가 긴 기기에서도 버튼은 아래에 붙는다)
    private static void PlaceFromBottom(RectTransform rect, float x, float bottom, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.pivot = Vector2.zero;
        rect.anchoredPosition = new Vector2(x, bottom);
        rect.sizeDelta = new Vector2(width, height);
    }

    //배너 한 장의 이름 · 설명 · 확정 띠 · 대표 카드. 이미 채웠으면 건너뛴다
    private void FillBanner(int index)
    {
        if (_bannerFilled[index])
            return;

        bool signature = BannerOrder[index] == GachaType.Signature;

        _bannerFilled[index] = true;
        _banners.GetBanner(index).SetBanner(signature ? "시그니쳐 선수 뽑기" : "일반 선수 뽑기",
            signature ? "4성 · 5성 카드와 시그니쳐 카드" : "3성 · 4성 · 5성 일반 카드",
            GuaranteeBadge, signature ? UiPalette.CardSignature : UiPalette.CardStar3, GetFeatured(index));
    }

    //지금 배너의 점만 길고 밝게
    private void RefreshDots()
    {
        float x = GetDotsLeft();

        for (int i = 0; i < _dots.Length; i++)
        {
            bool active = i == _banners.Index;
            float width = active ? DotActiveWidth : DotWidth;
            RectTransform rect = _dots[i].rectTransform;

            rect.anchoredPosition = new Vector2(x, DotsBottom);
            rect.sizeDelta = new Vector2(width, DotHeight);
            _dots[i].color = active ? UiPalette.Text1 : UiPalette.WithAlpha(UiPalette.Text1, 0.3f);
            x += width + DotGap;
        }
    }

    //넘김 점 줄의 왼쪽 끝. 긴 점 하나 + 짧은 점들을 화면 가운데에 놓는다
    private float GetDotsLeft()
    {
        float total = DotActiveWidth + (_dots.Length - 1) * (DotWidth + DotGap);

        return (UiBuilder.DesignSize.x - total) * 0.5f;
    }

    //대표 카드는 모두 내 팀 카드다. 등급 높은 순 → OVR 높은 순이라 5성이 모자라면 4성 · 3성으로 채운다 (일반은 노말, 시그니쳐는 시그니쳐).
    //내 팀 카드가 3장도 안 될 때만 다른 팀에서 채운다
    private List<CardDisplayInfo> GetFeatured(int index)
    {
        string team = PlayerDataManager.Instance == null ? null : PlayerDataManager.Instance.PlayerTeamName;

        if (_featuredTeam != team)
            Array.Clear(_featured, 0, _featured.Length);

        _featuredTeam = team;

        if (_featured[index] != null)
            return _featured[index];

        List<CardDisplayInfo> featured = new List<CardDisplayInfo>(GachaBannerView.FeaturedCount);

        if (CardDataManager.Instance == null)
            return featured;

        _featured[index] = featured;

        CardType wantedType = BannerOrder[index] == GachaType.Signature ? CardType.Signature : CardType.Normal;
        List<CardMasterData> candidates = _featuredCandidates;

        candidates.Clear();

        foreach (CardMasterData card in CardDataManager.Instance.GetAllHitters())
            AddCandidate(candidates, card, wantedType);

        foreach (CardMasterData card in CardDataManager.Instance.GetAllPitchers())
            AddCandidate(candidates, card, wantedType);

        candidates.Sort((a, b) =>
        {
            int byTeam = (b.TeamName == team).CompareTo(a.TeamName == team);

            if (byTeam != 0)
                return byTeam;

            int byGrade = ((int)b.CardGrade).CompareTo((int)a.CardGrade);

            return byGrade != 0 ? byGrade : b.OVR.CompareTo(a.OVR);
        });

        foreach (CardMasterData card in candidates)
        {
            if (featured.Count >= GachaBannerView.FeaturedCount)
                break;

            if (CardDisplayInfo.TryCreateFromMaster(card.CardId, out CardDisplayInfo info))
                featured.Add(info);
        }

        return featured;
    }

    //배너 종류와 같은 카드만 후보로 모은다
    private static void AddCandidate(List<CardMasterData> candidates, CardMasterData card, CardType wantedType)
    {
        if (card.CardType == wantedType)
            candidates.Add(card);
    }

    //천장까지 남은 횟수. 천장이 없으면 빈 글자. 시그니쳐 뽑기의 천장은 자팀 시그니쳐 카드다
    private static string BuildPityText(GachaType gachaType)
    {
        if (GachaManager.Instance == null || GachaManager.Instance.PityLimit <= 0)
            return string.Empty;

        bool signature = gachaType == GachaType.Signature;
        int count = signature ? GachaManager.Instance.SignaturePityCount : GachaManager.Instance.NormalPityCount;
        int remaining = Mathf.Max(1, GachaManager.Instance.PityLimit - count);

        return $"자팀 {(signature ? "시그니쳐" : "5성")} 확정까지 {UiFontProvider.WrapCardFont(NumberTexts.Get(remaining))}회";
    }

    //고른 뽑기 종류의 색으로 바꾼다
    private static void SetTicketSprite(Button ticket, string spritePath)
    {
        ((Image)ticket.targetGraphic).sprite = UiSprites.Get(spritePath);
    }

    //뽑기권이 모자라면 누를 수 없고 흐리게 보인다
    private static void SetTicketEnabled(Button ticket, TextMeshProUGUI label, bool enabled)
    {
        float alpha = enabled ? 1f : DisabledAlpha;

        ticket.interactable = enabled;
        ticket.targetGraphic.color = UiPalette.WithAlpha(Color.white, alpha);
        label.alpha = alpha;
    }

    //1회 뽑기
    private void RollOnce()
    {
        if (GachaManager.Instance == null)
            return;

        GachaResult result = GachaManager.Instance.Roll1(CurrentType);

        if (result == null)
        {
            NotifyRollFailed();
            return;
        }

        _resultInstanceIds.Clear();
        AddResult(result);
        OpenStage(1);
    }

    //10회 뽑기
    private void RollTen()
    {
        if (GachaManager.Instance == null)
            return;

        List<GachaResult> results = GachaManager.Instance.Roll10(CurrentType);

        if (results.Count == 0)
        {
            NotifyRollFailed();
            return;
        }

        _resultInstanceIds.Clear();

        foreach (GachaResult result in results)
            AddResult(result);

        OpenStage(results.Count);
    }

    //뽑기가 실패하면 알리고 버튼 상태를 다시 맞춘다
    private void NotifyRollFailed()
    {
        _onNotify?.Invoke(RollFailedMessage, false);
        Refresh();
    }

    //인벤토리에 들어간 카드만 결과로 모은다
    private void AddResult(GachaResult result)
    {
        if (result.InstanceId != GachaResult.NoInstanceId)
            _resultInstanceIds.Add(result.InstanceId);
    }

    //결과를 연출 무대에 넘긴다. 무대는 처음 뽑을 때 만든다
    private void OpenStage(int rolledCount)
    {
        _resultCards.Clear();

        foreach (int instanceId in _resultInstanceIds)
        {
            if (CardDisplayInfo.TryCreate(instanceId, out CardDisplayInfo info))
                _resultCards.Add(info);
        }

        EnsureStage();

        string kind = CurrentType == GachaType.Signature ? "시그니쳐 뽑기" : "일반 뽑기";

        CloseHistory();
        _stage.Open($"{kind}  ·  {rolledCount}회", _resultCards, GetLightColor(_resultCards), OnResultClicked, CloseStage);

        if (_resultInstanceIds.Count < rolledCount)
            _onNotify?.Invoke("보관함이 꽉 차 일부 카드를 받지 못했습니다", false);
    }

    //다 뒤집은 뒤 확인. 무대를 걷고 로비를 다시 그린다. 뽑은 카드 사진에 밀려 내려갔을 수 있어 배너도 다시 채운다
    private void CloseStage()
    {
        _stage?.Close();
        Array.Clear(_bannerFilled, 0, _bannerFilled.Length);
        Refresh();
    }

    //배너에 있는 동안 옆 배너를 채우고 공개 무대 · 카드를 미리 만든다. 그림을 다 읽은 뒤 한 프레임에 한 장씩 조립한다
    private IEnumerator PrewarmStage()
    {
        for (int i = 0; i < BannerOrder.Length; i++)
        {
            yield return null;
            FillBanner(i);
        }

        yield return GachaRevealStage.PreloadAssets();
        yield return GachaRevealCard.PreloadAssets();
        yield return null;
        EnsureStage();

        while (_stage.PrewarmNextCard())
            yield return null;

        _prewarm = null;
    }

    //무대는 처음 쓸 때 한 번 만든다
    private void EnsureStage()
    {
        if (_stage == null)
            _stage = new GachaRevealStage(Root, _onStageCoverChanged);
    }

    //가장 좋은 카드의 색 — 골든글러브 > 시그니쳐 > 등급 별 색
    private static Color GetLightColor(List<CardDisplayInfo> cards)
    {
        bool golden = false;
        bool signature = false;
        CardGrade best = CardGrade.Star3;

        foreach (CardDisplayInfo card in cards)
        {
            golden |= card.CardType == CardType.GoldenGlove;
            signature |= card.CardType == CardType.Signature;

            if (card.CardGrade > best)
                best = card.CardGrade;
        }

        if (golden)
            return UiPalette.CardGoldenGlove;

        if (signature)
            return UiPalette.CardSignature;

        return best switch
        {
            CardGrade.Star5 => UiPalette.CardStar5,
            CardGrade.Star4 => UiPalette.CardStar4,
            _ => UiPalette.CardStar3
        };
    }

    //처음 열 때 만들어 화면 맨 위에 덮는다
    private void OpenHistory()
    {
        if (_historyPanel == null)
            _historyPanel = GachaHistoryPanel.Create(Root);

        _historyPanel.Open();
    }

    //지금 배너의 확률 창을 연다. 처음 열 때 만든다
    private void OpenOdds()
    {
        if (_oddsPopup == null)
            _oddsPopup = GachaOddsPopupView.Create(Root);

        _oddsPopup.Show(CurrentType);
    }

    //기록 창이 있으면 닫는다
    private void CloseHistory()
    {
        if (_historyPanel != null)
            _historyPanel.Close();
    }

    //결과 카드를 누르면 상세 보기
    private void OnResultClicked(int instanceId)
    {
        _onCardSelected?.Invoke(instanceId);
    }

    //로비로
    private void OnBackClicked()
    {
        _onBack?.Invoke();
    }
}
