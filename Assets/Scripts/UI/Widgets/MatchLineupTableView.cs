using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 경기 전 화면 양 팀 타순 판. 가운데 타순 숫자 한 줄을 두고 왼쪽 원정 · 오른쪽 홈이 거울처럼 마주 선다.
/// 머리줄에는 두 팀 로고 · 이름이 팀 색 위에 놓이고, 9줄이 판 높이를 나눠 갖는다
/// </summary>
public class MatchLineupTableView : UiWidgetBehaviour
{
    private const float HeaderHeight = 80f;
    private const float LogoSize = 62f;
    private const float LogoInset = 4f;
    private const float TeamInset = 80f;
    private const float OrderWidth = 72f;
    private const float RowsBottomPadding = 6f;
    private const float RowPopDelay = 0.035f;
    //선형 색 공간에서 흰 저알파는 생각보다 밝게 뜬다
    private const float StripeAlpha = 0.015f;

    [SerializeField] private Image _awayField;
    [SerializeField] private Image _homeField;
    [SerializeField] private TeamEmblemView _awayLogo;
    [SerializeField] private TeamEmblemView _homeLogo;
    [SerializeField] private TextMeshProUGUI _awayTeamText;
    [SerializeField] private TextMeshProUGUI _homeTeamText;
    [SerializeField] private MatchLineupRowView[] _awayRows;
    [SerializeField] private MatchLineupRowView[] _homeRows;

    /// <summary>
    /// 판을 만든다. 위치 · 크기는 호출부가 잡는다 (프리팹 베이크 시점)
    /// </summary>
    public static MatchLineupTableView Bake(Transform parent, float width)
    {
        MatchLineupTableView view = CreateNode<MatchLineupTableView>(parent, "Lineup");

        view.BuildWidget(width);

        return view;
    }

    /// <summary>
    /// 선수 줄을 눌렀을 때의 동작 (선수 번호 · 내 카드인지)
    /// </summary>
    public void SetSelectHandler(Action<int, bool> onSelected)
    {
        for (int i = 0; i < _awayRows.Length; i++)
        {
            _awayRows[i].SetSelectHandler(onSelected);
            _homeRows[i].SetSelectHandler(onSelected);
        }
    }

    /// <summary>
    /// 두 팀과 타순을 채운다
    /// </summary>
    public void Fill(string awayTeamName, string homeTeamName, SimulationContext context)
    {
        FillTeam(awayTeamName, _awayTeamText, _awayLogo, _awayField);
        FillTeam(homeTeamName, _homeTeamText, _homeLogo, _homeField);
        FillRows(_awayRows, context.AwayLineup, !context.IsPlayerHome);
        FillRows(_homeRows, context.HomeLineup, context.IsPlayerHome);
    }

    /// <summary>
    /// 줄이 위에서부터 차례로 튀어 오른다
    /// </summary>
    public void PlayEntrance(float delay)
    {
        for (int i = 0; i < _awayRows.Length; i++)
        {
            UiEffects.Pop(_awayRows[i].Root, 0.94f, 0.22f, delay + i * RowPopDelay);
            UiEffects.Pop(_homeRows[i].Root, 0.94f, 0.22f, delay + i * RowPopDelay);
        }
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget(float width)
    {
        float sideWidth = (width - OrderWidth) * 0.5f;
        RectTransform panel = BroadcastPanel.Create(Root, "Panel", true).rectTransform;

        UiBuilder.Stretch(panel, 0f, 0f, 0f, 0f);

        RectTransform header = UiBuilder.PlaceRow(UiBuilder.CreateRect(panel, "Header"), 0f, HeaderHeight);

        BuildAwayHeader(header, sideWidth);
        BuildHomeHeader(header, sideWidth);

        RectTransform rows = UiBuilder.CreateRect(panel, "Rows");
        UiBuilder.Stretch(rows, 0f, HeaderHeight, 0f, RowsBottomPadding);

        _awayRows = new MatchLineupRowView[SimulationContext.LineupSize];
        _homeRows = new MatchLineupRowView[SimulationContext.LineupSize];

        for (int i = 0; i < SimulationContext.LineupSize; i++)
            BuildRow(rows, i, sideWidth);
    }

    //원정 머리줄. 로고가 가운데 쪽에 서고 이름은 그 왼쪽으로
    private void BuildAwayHeader(RectTransform header, float sideWidth)
    {
        RectTransform side = PlaceSide(UiBuilder.CreateRect(header, "AwayHeader"), false, sideWidth);

        _awayField = BroadcastPanel.CreateTeamField(side, "AwayField", false, 1f);

        _awayLogo = TeamEmblemView.Bake(side, LogoSize);
        UiBuilder.PlaceMiddleRight(_awayLogo.Root, LogoInset, 0f, LogoSize, LogoSize);

        _awayTeamText = CreateTeamText(side, "AwayTeam", TextAlignmentOptions.MidlineRight);
        UiBuilder.PlaceMiddleRight(_awayTeamText.rectTransform, TeamInset, 0f, 260f, 48f);
    }

    //홈 머리줄. 원정을 뒤집은 모양
    private void BuildHomeHeader(RectTransform header, float sideWidth)
    {
        RectTransform side = PlaceSide(UiBuilder.CreateRect(header, "HomeHeader"), true, sideWidth);

        _homeField = BroadcastPanel.CreateTeamField(side, "HomeField", true, 1f);

        _homeLogo = TeamEmblemView.Bake(side, LogoSize);
        UiBuilder.PlaceMiddle(_homeLogo.Root, LogoInset, 0f, LogoSize, LogoSize);

        _homeTeamText = CreateTeamText(side, "HomeTeam", TextAlignmentOptions.MidlineLeft);
        UiBuilder.PlaceMiddle(_homeTeamText.rectTransform, TeamInset, 0f, 260f, 48f);
    }

    //타순 한 줄: 원정 선수 · 가운데 숫자 · 홈 선수
    private void BuildRow(RectTransform rows, int index, float sideWidth)
    {
        RectTransform row = UiBuilder.PlaceRowSlot(UiBuilder.CreateRect(rows, "Row"), index, SimulationContext.LineupSize);

        if (index % 2 == 1)
        {
            Image stripe = UiBuilder.CreateImage(row, "Stripe", UiPalette.WithAlpha(Color.white, StripeAlpha));
            UiBuilder.Stretch(stripe.rectTransform, 0f, 0f, 0f, 0f);
        }

        TextMeshProUGUI order = BroadcastPanel.CreateNumber(row, "Order", 38f, UiPalette.Text2);
        RectTransform orderRect = order.rectTransform;

        orderRect.anchorMin = orderRect.anchorMax = orderRect.pivot = new Vector2(0.5f, 0.5f);
        orderRect.anchoredPosition = Vector2.zero;
        orderRect.sizeDelta = new Vector2(OrderWidth, 48f);
        order.text = NumberTexts.Get(index + 1);

        _awayRows[index] = MatchLineupRowView.Bake(row, "Away", sideWidth, true);
        PlaceSide(_awayRows[index].Root, false, sideWidth);

        _homeRows[index] = MatchLineupRowView.Bake(row, "Home", sideWidth, false);
        PlaceSide(_homeRows[index].Root, true, sideWidth);
    }

    //머리줄 팀 이름
    private static TextMeshProUGUI CreateTeamText(RectTransform side, string name, TextAlignmentOptions alignment)
    {
        TextMeshProUGUI text = UiBuilder.CreateText(side, name, 34f, UiPalette.Text1, alignment);

        text.fontStyle = FontStyles.Bold;

        return text;
    }

    //부모 높이를 채우는 왼쪽(원정) · 오른쪽(홈) 자리
    private static RectTransform PlaceSide(RectTransform rect, bool isHome, float sideWidth)
    {
        float edge = isHome ? 1f : 0f;

        rect.anchorMin = new Vector2(edge, 0f);
        rect.anchorMax = new Vector2(edge, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(sideWidth, 0f);
        rect.anchoredPosition = new Vector2((isHome ? -0.5f : 0.5f) * sideWidth, 0f);

        return rect;
    }

    //한 팀의 이름 · 로고 · 팀 색
    private static void FillTeam(string teamName, TextMeshProUGUI teamText, TeamEmblemView logo, Image field)
    {
        teamText.text = teamName;
        logo.SetTeam(teamName);
        BroadcastPanel.PaintTeamField(field, teamName);
    }

    //한 팀의 9줄. 타순이 모자라면 남는 줄을 비운다
    private static void FillRows(MatchLineupRowView[] rows, HitterSnapshot[] lineup, bool isPlayerSide)
    {
        for (int i = 0; i < rows.Length; i++)
        {
            if (i < lineup.Length)
                rows[i].SetHitter(lineup[i], isPlayerSide);
            else
                rows[i].SetEmpty();
        }
    }
}
