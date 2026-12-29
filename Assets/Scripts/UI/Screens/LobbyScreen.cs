using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 로비 허브. 메뉴 칸은 화면 아래에 붙어 쌓이고(맨 아래 한 줄 = 리그 입장), 뒤에는 내 팀 입체 엠블럼이 크고 옅게 떠 돈다.
/// 왼쪽 위에 구단 레벨 배지, 그 오른쪽에 뽑기권을 뺀 재화 줄을 둔다 (뽑기권은 뽑기 화면에서)
/// </summary>
public class LobbyScreen : UiScreenBehaviour
{
    private const int MenuCount = 11;
    private const int LineUpIndex = 1;
    private const int AchievementIndex = 9;
    //칸 배치: 좌우 여백 · 칸 사이 · 바닥 여백
    private const float SideMargin = 32f;
    private const float Gap = 16f;
    private const float BottomMargin = 40f;
    private const float ContentWidth = 1080f - SideMargin * 2f;
    //위쪽 머리: 구단 레벨 배지 · 재화 줄
    private const float ClubLevelTop = 72f;
    private const float ClubLevelSize = 140f;
    private const float CurrencyLeft = 188f;
    private const float CurrencyTop = 96f;
    private const float CurrencyWidth = 1080f - CurrencyLeft - SideMargin;
    private const float HeaderBottom = 230f;
    //입체 엠블럼: 머리와 메뉴 사이 빈 칸 가운데에 놓는 정사각형 크기. 화면 폭을 살짝 넘겨 메뉴 뒤로 깔린다
    private const float TokenSize = 990f;
    private const float TokenMargin = 12f;

    //줄마다 높이 · 글자 크기 (아래 줄부터)
    private static readonly float[] RowHeights = { 168f, 120f, 184f, 184f, 208f };
    private static readonly float[] RowFontSizes = { 46f, 32f, 34f, 34f, 40f };

    //AppFlowController 가 넘기는 동작 순서와 같다 (0 = 리그 입장)
    private static readonly MenuSlot[] Slots =
    {
        new MenuSlot("리그 입장", "league", 0, 0, 1),
        new MenuSlot("라인업", "lineup", 4, 0, 2),
        new MenuSlot("뽑기", "gacha", 4, 1, 2),
        new MenuSlot("인벤토리", "inventory", 3, 0, 3),
        new MenuSlot("강화", "enhance", 3, 1, 3),
        new MenuSlot("훈련 · 돌파", "train", 3, 2, 3),
        new MenuSlot("카드 조합", "combine", 2, 0, 3),
        new MenuSlot("카드 분해", "dismantle", 2, 1, 3),
        new MenuSlot("골든글러브 제작", "goldenglove", 2, 2, 3),
        new MenuSlot("업적", "achievement", 1, 1, 2),
        new MenuSlot("도감", "collection", 1, 0, 2)
    };

    [SerializeField] private CurrencyBarView _currencyBar;
    [SerializeField] private ClubLevelRingView _clubLevelRing;
    [SerializeField] private Button _clubLevelButton;
    [SerializeField] private TeamEmblemTokenView _emblemToken;
    [SerializeField] private LobbyMenuTileView _lineUpTile;
    [SerializeField] private LobbyMenuTileView _achievementTile;
    [SerializeField] private List<Button> _menuButtons = new List<Button>(MenuCount);

    private Action[] _menuActions;
    //구단 레벨 창. 배지를 처음 누를 때 만든다
    private ClubLevelPopupView _clubLevelPopup;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action[] menuActions)
    {
        _menuActions = menuActions;
    }

    /// <summary>
    /// 구단 레벨 · 재화 · 라인업과 업적 알림 점 · 입체 엠블럼을 다시 읽는다
    /// </summary>
    public void Refresh()
    {
        if (PlayerDataManager.Instance != null)
            _emblemToken.SetTeam(PlayerDataManager.Instance.PlayerTeamName);

        if (ClubLevelManager.Instance != null)
            _clubLevelRing.SetProgress(ClubLevelManager.Instance.Progress);

        _lineUpTile.SetBadgeVisible(LineUpProblem.Describe().Length > 0);
        _achievementTile.SetBadgeVisible(AchievementManager.Instance != null && AchievementManager.Instance.HasClaimable());

        _currencyBar.Refresh();
    }

    /// <summary>
    /// 열려 있는 구단 레벨 창을 먼저 닫는다
    /// </summary>
    public override bool HandleBack()
    {
        if (_clubLevelPopup == null || !_clubLevelPopup.IsOpen)
            return false;

        _clubLevelPopup.Close();

        return true;
    }

    protected override void BindEvents()
    {
        Bind(_clubLevelButton, OnClubLevelClicked);

        for (int i = 0; i < _menuButtons.Count; i++)
        {
            int index = i;

            Bind(_menuButtons[i], () => OnMenuClicked(index));
        }
    }

    protected override void Build()
    {
        BuildEmblemToken();

        _clubLevelRing = ClubLevelRingView.Bake(Root, ClubLevelSize);
        UiBuilder.Place(_clubLevelRing.Root, SideMargin, ClubLevelTop, ClubLevelSize, ClubLevelSize);
        UiBuilder.CenterPivot(_clubLevelRing.Root);
        _clubLevelButton = _clubLevelRing.AddButton();
        _clubLevelButton.onClick.AddListener(OnClubLevelClicked);

        _currencyBar = CurrencyBarView.Bake(Root, CurrencyBarView.WithoutTickets, CurrencyWidth);
        UiBuilder.Place(_currencyBar.Root, CurrencyLeft, CurrencyTop, CurrencyWidth, CurrencyBarView.BarHeight);

        for (int i = 0; i < Slots.Length; i++)
        {
            int index = i;
            LobbyMenuTileView tile = CreateTile(Slots[i], () => OnMenuClicked(index));

            _menuButtons.Add(tile.Button);

            if (i == LineUpIndex)
                _lineUpTile = tile;

            if (i == AchievementIndex)
                _achievementTile = tile;
        }

        _lineUpTile.AddBadge();
        _achievementTile.AddBadge();
    }

    protected override void OnShown()
    {
        Refresh();

        for (int i = 0; i < _menuButtons.Count; i++)
            UiEffects.Pop(_menuButtons[i].transform, 0.9f, 0.22f, i * 0.03f);
    }

    protected override void OnHidden()
    {
        if (_clubLevelPopup != null)
            _clubLevelPopup.CloseImmediately();
    }

    //머리 아래 ~ 메뉴 위 빈 칸을 늘어나는 영역으로 잡고 그 가운데에 토큰을 둔다. 맨 먼저 만들어 모든 요소 뒤에 깔린다
    private void BuildEmblemToken()
    {
        RectTransform area = UiBuilder.CreateRect(Root, "EmblemArea");
        UiBuilder.Stretch(area, 0f, HeaderBottom + TokenMargin, 0f, MenuTop() + TokenMargin);

        _emblemToken = TeamEmblemTokenView.Bake(area);

        RectTransform token = _emblemToken.Root;
        token.anchorMin = token.anchorMax = new Vector2(0.5f, 0.5f);
        token.pivot = new Vector2(0.5f, 0.5f);
        token.anchoredPosition = Vector2.zero;
        token.sizeDelta = new Vector2(TokenSize, TokenSize);
    }

    //칸 하나를 줄 · 열 자리에 놓는다. 화면 아래 기준이라 세로가 긴 기기에서도 바닥에 붙는다
    private LobbyMenuTileView CreateTile(MenuSlot slot, UnityAction onClick)
    {
        float width = (ContentWidth - Gap * (slot.Columns - 1)) / slot.Columns;
        float height = RowHeights[slot.Row];
        Vector2 size = new Vector2(width, height);

        LobbyMenuTileView tile = LobbyMenuTileView.Create(Root, "Menu" + slot.IconName, slot.Label, slot.IconName,
            size, RowFontSizes[slot.Row], slot.Row == 0, onClick);

        RectTransform rect = tile.Root;
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(SideMargin + slot.Column * (width + Gap) + width * 0.5f,
            RowBottom(slot.Row) + height * 0.5f);

        return tile;
    }

    //아래에서 row 번째 줄의 바닥 높이
    private static float RowBottom(int row)
    {
        float bottom = BottomMargin;

        for (int i = 0; i < row; i++)
            bottom += RowHeights[i] + Gap;

        return bottom;
    }

    //맨 위 줄의 윗변 높이 (화면 아래 기준)
    private static float MenuTop()
    {
        int topRow = RowHeights.Length - 1;

        return RowBottom(topRow) + RowHeights[topRow];
    }

    //구단 레벨 창을 연다
    private void OnClubLevelClicked()
    {
        if (_clubLevelPopup == null)
            _clubLevelPopup = ClubLevelPopupView.Create(Root);

        _clubLevelPopup.Show();
    }

    //메뉴 칸 번호에 맞는 동작을 부른다 (0 = 리그 입장)
    private void OnMenuClicked(int index)
    {
        if (_menuActions == null || index < 0 || index >= _menuActions.Length)
            return;

        _menuActions[index]?.Invoke();
    }

    //메뉴 칸 하나의 자리: 이름 · 아이콘 · 아래에서 몇 번째 줄 · 몇 번째 열 · 그 줄의 열 수
    private readonly struct MenuSlot
    {
        public readonly string Label;
        public readonly string IconName;
        public readonly int Row;
        public readonly int Column;
        public readonly int Columns;

        public MenuSlot(string label, string iconName, int row, int column, int columns)
        {
            Label = label;
            IconName = iconName;
            Row = row;
            Column = column;
            Columns = columns;
        }
    }
}
