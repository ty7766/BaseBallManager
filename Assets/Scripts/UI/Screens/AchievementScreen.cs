using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// 업적 화면. 목록에서 한 단계씩 받거나 모두 받는다. 받은 보상은 가운데 창으로 알린다
/// </summary>
public class AchievementScreen : UiScreenBehaviour
{
    private const float SideMargin = 24f;
    private const float PanelWidth = 1032f;
    private const float Gap = 16f;
    private const float ListTop = 120f;
    private const float BottomMargin = 40f;
    private const float TileHeight = 168f;
    private const float LobbyWidth = 360f;
    private const float LobbyFontSize = 42f;
    private const float ClaimAllFontSize = 46f;

    [SerializeField] private TextMeshProUGUI _summaryText;
    [SerializeField] private AchievementListView _list;
    [SerializeField] private LobbyMenuTileView _lobbyTile;
    [SerializeField] private LobbyMenuTileView _claimAllTile;

    private Action _onBack;
    //받은 보상을 알리는 창. 처음 열 때 만든다
    private RewardPopupView _rewardPopup;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action onBack)
    {
        _onBack = onBack;
        _list.Initialize(OnClaimClicked);
    }

    /// <summary>
    /// 열려 있는 보상 창을 먼저 닫는다
    /// </summary>
    public override bool HandleBack()
    {
        if (_rewardPopup == null || !_rewardPopup.IsOpen)
            return false;

        _rewardPopup.Close();

        return true;
    }

    protected override void OnShown()
    {
        if (AchievementManager.Instance == null)
        {
            Debug.LogError("[AchievementScreen]: AchievementManager가 씬에 없습니다");
            return;
        }

        Refresh();
        _list.ScrollToTop();
    }

    protected override void OnHidden()
    {
        if (_rewardPopup != null)
            _rewardPopup.CloseImmediately();
    }

    protected override void BindEvents()
    {
        Bind(_lobbyTile.Button, OnBackClicked);
        Bind(_claimAllTile.Button, OnClaimAllClicked);
    }

    protected override void Build()
    {
        TextMeshProUGUI title = UiBuilder.CreateText(Root, "Title", 48f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, 32f, 36f, 400f, 56f);
        title.text = "업적";
        title.fontStyle = FontStyles.Bold;

        _summaryText = UiBuilder.CreateText(Root, "Summary", 32f, UiPalette.Text2, TextAlignmentOptions.MidlineRight);
        UiBuilder.PlaceRight(_summaryText.rectTransform, 32f, 42f, 500f, 48f);

        _list = AchievementListView.Bake(Root);
        UiBuilder.Stretch(_list.Root, SideMargin, ListTop, SideMargin, BottomMargin + TileHeight + Gap);

        float claimAllWidth = PanelWidth - LobbyWidth - Gap;

        _lobbyTile = CreateTile("LobbyButton", "로비로", "lobby", SideMargin, LobbyWidth, LobbyFontSize, false, OnBackClicked);
        _claimAllTile = CreateTile("ClaimAllButton", "모두 받기", "achievement", SideMargin + LobbyWidth + Gap, claimAllWidth,
            ClaimAllFontSize, true, OnClaimAllClicked);
    }

    //아래 줄 칸 하나 (세로가 긴 기기에서도 바닥에 붙는다)
    private LobbyMenuTileView CreateTile(string name, string label, string icon, float x, float width, float fontSize,
        bool primary, UnityEngine.Events.UnityAction onClick)
    {
        LobbyMenuTileView tile = LobbyMenuTileView.Create(Root, name, label, icon,
            new Vector2(width, TileHeight), fontSize, primary, onClick, true);

        tile.Root.anchorMin = tile.Root.anchorMax = tile.Root.pivot = Vector2.zero;
        tile.Root.anchoredPosition = new Vector2(x, BottomMargin);
        tile.Root.sizeDelta = new Vector2(width, TileHeight);

        return tile;
    }

    //목록 · 받은 보상 수 · 모두 받기 버튼을 지금 기록으로 맞춘다
    private void Refresh()
    {
        AchievementManager achievements = AchievementManager.Instance;
        int claimedTotal = 0;
        int stepTotal = 0;

        for (int i = 0; i < achievements.Series.Count; i++)
        {
            claimedTotal += achievements.GetClaimedStepCount(i);
            stepTotal += achievements.Series[i].Steps.Count;
        }

        _list.Refresh();
        _summaryText.text = $"받은 보상 {claimedTotal} / {stepTotal}";
        _claimAllTile.SetInteractable(achievements.HasClaimable());
    }

    //한 줄의 받기. 한 단계만 받는다
    private void OnClaimClicked(int seriesIndex)
    {
        CurrencyCost? reward = AchievementManager.Instance.Claim(seriesIndex);

        if (!reward.HasValue)
            return;

        string currencyName = CurrencyNames.Get(reward.Value.Type);

        Refresh();
        ShowReward($"{KoreanParticles.WithObject(currencyName)} 받았습니다", new[] { reward.Value });
    }

    //모두 받기. 받은 재화를 종류별로 합쳐 창으로 알린다
    private void OnClaimAllClicked()
    {
        List<CurrencyCost> rewards = AchievementManager.Instance.ClaimAll();

        if (rewards.Count == 0)
            return;

        Refresh();
        ShowReward("업적 보상을 모두 받았습니다", rewards);
    }

    //받은 재화를 아이콘과 함께 가운데 창으로 알린다
    private void ShowReward(string title, IReadOnlyList<CurrencyCost> rewards)
    {
        RewardLine[] lines = new RewardLine[rewards.Count];

        for (int i = 0; i < lines.Length; i++)
            lines[i] = new RewardLine(CurrencyIcons.GetPath(rewards[i].Type), rewards[i].Amount);

        if (_rewardPopup == null)
            _rewardPopup = RewardPopupView.Create(Root);

        _rewardPopup.Show(title, lines);
    }

    //로비로
    private void OnBackClicked()
    {
        _onBack?.Invoke();
    }
}
