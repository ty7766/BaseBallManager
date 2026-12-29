using System;
using TMPro;
using UnityEngine;

/// <summary>
/// 새 리그를 시작하기 전에 리그 · 난이도를 고르는 화면. 앞 난이도를 깨지 않은 칸은 자물쇠로 잠긴다.
/// 들어올 때마다 열린 것 중 가장 높은 난이도를 골라 둔다
/// </summary>
public class LeagueSelectScreen : UiScreenBehaviour
{
    private const float SideMargin = 24f;
    private const float PanelWidth = 1032f;
    private const float Gap = 16f;
    private const float ListTop = 112f;
    private const float ButtonBottom = 40f;
    private const float ButtonHeight = 168f;
    private const float LobbyWidth = 320f;

    [SerializeField] private LeagueGroupRowView[] _rows;
    [SerializeField] private LobbyMenuTileView _startTile;
    [SerializeField] private LobbyMenuTileView _lobbyTile;

    private Action<LeagueTier> _onStart;
    private Action _onBack;
    private LeagueTier _selectedTier;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action<LeagueTier> onStart, Action onBack)
    {
        _onStart = onStart;
        _onBack = onBack;

        foreach (LeagueGroupRowView row in _rows)
            row.SetSelectHandler(OnTierSelected);
    }

    /// <summary>
    /// 난이도마다 경기 수 · 잠김을 채우고 열린 것 중 가장 높은 난이도를 고른다
    /// </summary>
    public void Refresh(LeagueTier highestUnlocked, Func<LeagueTier, int> getGameCount)
    {
        foreach (LeagueGroupRowView row in _rows)
            row.Fill(highestUnlocked, getGameCount);

        Select(highestUnlocked);
    }

    protected override void BindEvents()
    {
        Bind(_startTile.Button, OnStartClicked);
        Bind(_lobbyTile.Button, OnBackClicked);
    }

    protected override void Build()
    {
        TextMeshProUGUI title = UiBuilder.CreateText(Root, "Title", 48f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, 32f, 36f, 600f, 56f);
        title.text = "리그 선택";
        title.fontStyle = FontStyles.Bold;

        RectTransform list = UiBuilder.CreateRect(Root, "Leagues");
        UiBuilder.Stretch(list, SideMargin, ListTop, SideMargin, ButtonBottom + ButtonHeight + Gap);

        _rows = new LeagueGroupRowView[LeagueTierNames.GroupCount];

        for (int i = 0; i < _rows.Length; i++)
            _rows[i] = LeagueGroupRowView.Bake(list, i);

        float startWidth = PanelWidth - LobbyWidth - Gap;

        _lobbyTile = LobbyMenuTileView.Create(Root, "LobbyButton", "로비로", "lobby",
            new Vector2(LobbyWidth, ButtonHeight), 42f, false, OnBackClicked, true);
        PlaceBottom(_lobbyTile.Root, SideMargin);

        _startTile = LobbyMenuTileView.Create(Root, "StartButton", "리그 시작", "league",
            new Vector2(startWidth, ButtonHeight), 50f, true, OnStartClicked, true);
        PlaceBottom(_startTile.Root, SideMargin + LobbyWidth + Gap);
    }

    //화면 아래 기준 배치 (세로가 긴 기기에서도 버튼은 아래에 붙는다). 크기는 칸이 이미 들고 있다
    private static void PlaceBottom(RectTransform rect, float x)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
        rect.anchoredPosition = new Vector2(x, ButtonBottom);
    }

    //고른 난이도 칸만 켠다
    private void Select(LeagueTier tier)
    {
        _selectedTier = tier;

        foreach (LeagueGroupRowView row in _rows)
            row.SetSelected(tier);
    }

    //난이도 칸. 이미 고른 칸이면 그대로 둔다
    private void OnTierSelected(LeagueTier tier)
    {
        if (tier == _selectedTier)
            return;

        Select(tier);
        _rows[LeagueTierNames.GetGroup(tier)].PlaySelectEffect();
    }

    //리그 시작 칸
    private void OnStartClicked()
    {
        _onStart?.Invoke(_selectedTier);
    }

    //로비로 칸
    private void OnBackClicked()
    {
        _onBack?.Invoke();
    }
}
