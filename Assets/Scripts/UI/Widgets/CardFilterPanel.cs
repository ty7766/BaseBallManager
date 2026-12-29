using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 필터 창. 선수 · 등급 · 종류 · 포지션 · 팀 중 화면이 정한 항목을 체크박스로 골라 조합한다 (팀은 로고 + 이름 타일).
/// 고르는 동안은 사본을 바꾸고, 적용을 눌러야 대상 필터에 옮긴다. 바깥을 누르거나 닫으면 바꾼 것을 버린다
/// </summary>
public class CardFilterPanel : UiWidgetBehaviour
{
    private const float WindowWidth = 960f;
    private const float Padding = 40f;
    private const float ContentWidth = WindowWidth - Padding * 2f;
    private const float TitleTop = 36f;
    private const float TitleHeight = 64f;
    private const float HeaderHeight = 44f;
    private const float HeaderGap = 4f;
    private const float SectionGap = 28f;
    private const float ChipHeight = 84f;
    private const float ChipGap = 16f;
    private const int ChipColumns = 3;
    private const float CheckSize = 40f;
    private const float TeamTileHeight = 132f;
    private const int TeamColumns = 5;
    private const float TeamLogoSize = 158f;
    private const float TeamCheckSize = 32f;
    private const float TeamCheckInset = 10f;
    private const float FooterHeight = 100f;
    private const string CheckOffSprite = "Common/checkbox_off";
    private const string CheckOnSprite = "Common/checkbox_on";

    //팀 타일 = 리그 구단 순서
    private static readonly IReadOnlyList<string> TeamNames = LeagueTeams.Names;
    //포지션 칸 이름과 카드 데이터의 포지션 값 (같은 순서)
    private static readonly string[] PositionLabels =
        { "투수", "포수", "1루수", "2루수", "3루수", "유격수", "좌익수", "중견수", "우익수" };
    private static readonly string[] PositionValues =
        { CardFilter.PitcherPosition, "C", "1B", "2B", "3B", "SS", "LF", "CF", "RF" };

    private readonly CardFilter _working = new CardFilter();
    private readonly List<FilterOption> _options = new List<FilterOption>(24);

    private CanvasGroup _fade;
    private RectTransform _window;
    private CardFilter _target;
    private Action _onApplied;

    /// <summary>
    /// 화면 위에 덮을 필터 창을 고른 항목만 넣어 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static CardFilterPanel Create(Transform parent, CardFilterSections sections)
    {
        CardFilterPanel panel = CreateNode<CardFilterPanel>(parent, "CardFilterPanel");

        panel.BuildPanel(sections);
        panel.SetVisible(false);

        return panel;
    }

    /// <summary>
    /// 지금 필터를 사본으로 받아 연다. 적용하면 target 에 옮기고 onApplied 를 부른다
    /// </summary>
    public void Open(CardFilter target, Action onApplied)
    {
        _target = target;
        _onApplied = onApplied;
        _working.CopyFrom(target);

        Root.SetAsLastSibling();
        SetVisible(true);
        RefreshOptions();

        UiEffects.FadeIn(_fade, 0.16f);
        UiEffects.Pop(_window, 0.94f, 0.22f);
    }

    /// <summary>
    /// 고르던 것을 버리고 닫는다
    /// </summary>
    public void Close()
    {
        SetVisible(false);
    }

    //적용. 고르던 사본을 대상 필터에 옮기고 닫는다
    private void Apply()
    {
        _target.CopyFrom(_working);
        Close();
        _onApplied?.Invoke();
    }

    //초기화. 고르던 사본만 비운다 (적용 전까지 대상은 그대로)
    private void ResetAll()
    {
        _working.Clear();
        RefreshOptions();
    }

    //켜진 칸은 체크 + 밝은 바탕(글자 칸)이나 흰 테두리(팀 칸), 꺼진 칸은 흐리게
    private void RefreshOptions()
    {
        foreach (FilterOption option in _options)
        {
            bool on = option.IsOn();

            option.Check.sprite = UiSprites.Get(on ? CheckOnSprite : CheckOffSprite);
            option.Check.color = on ? Color.white : UiPalette.Text3;
            option.Paint(on);
        }
    }

    //Dim(누르면 닫힘) > Window > [제목 · 닫기, 고른 항목들, 초기화 · 적용]
    private void BuildPanel(CardFilterSections sections)
    {
        UiBuilder.Stretch(Root, 0f, 0f, 0f, 0f);
        _fade = gameObject.AddComponent<CanvasGroup>();

        Image dim = UiBuilder.CreateImage(Root, "Dim", UiPalette.WithAlpha(UiPalette.BgApp, 0.86f));
        UiBuilder.Stretch(dim.rectTransform, 0f, 0f, 0f, 0f);
        dim.raycastTarget = true;

        Button dimButton = dim.gameObject.AddComponent<Button>();
        dimButton.transition = Selectable.Transition.None;
        dimButton.onClick.AddListener(Close);

        Image window = UiBuilder.CreateImage(Root, "Window", UiPalette.BgPanel, UiSprites.PanelLarge, Image.Type.Sliced);
        _window = window.rectTransform;
        _window.anchorMin = new Vector2(0.5f, 0.5f);
        _window.anchorMax = new Vector2(0.5f, 0.5f);
        _window.pivot = new Vector2(0.5f, 0.5f);
        window.raycastTarget = true;

        TextMeshProUGUI title = UiBuilder.CreateText(_window, "Title", 44f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, Padding, TitleTop, 500f, TitleHeight);
        title.text = "필터";

        Button closeButton = UiBuilder.CreateButton(_window, "CloseButton", "닫기", 30f, false, Close);
        UiBuilder.PlaceRight(closeButton.GetComponent<RectTransform>(), Padding, TitleTop, 140f, 72f);

        float top = AddSections(sections, TitleTop + TitleHeight + 12f);

        float footerWidth = (ContentWidth - ChipGap) * 0.5f;

        Button resetButton = UiBuilder.CreateButton(_window, "ResetButton", "초기화", 34f, false, ResetAll);
        UiBuilder.Place(resetButton.GetComponent<RectTransform>(), Padding, top, footerWidth, FooterHeight);

        Button applyButton = UiBuilder.CreateButton(_window, "ApplyButton", "적용", 34f, true, Apply);
        UiBuilder.Place(applyButton.GetComponent<RectTransform>(), Padding + footerWidth + ChipGap, top,
            footerWidth, FooterHeight);

        _window.sizeDelta = new Vector2(WindowWidth, top + FooterHeight + Padding);
    }

    //고른 항목만 위에서부터 쌓는다. 아래 버튼이 시작할 높이를 돌려준다
    private float AddSections(CardFilterSections sections, float top)
    {
        if (sections.HasFlag(CardFilterSections.PlayerType))
        {
            top = AddChipSection("선수", top, new[] { "타자", "투수" },
                new[] { PlayerTypeFilter.HitterOnly, PlayerTypeFilter.PitcherOnly }, _working.PlayerTypes);
        }

        if (sections.HasFlag(CardFilterSections.Grade))
        {
            top = AddChipSection("등급", top, new[] { "3성", "4성", "5성" },
                new[] { CardGrade.Star3, CardGrade.Star4, CardGrade.Star5 }, _working.Grades);
        }

        if (sections.HasFlag(CardFilterSections.CardType))
        {
            top = AddChipSection("종류", top, new[] { "노말", "시그니쳐", "골든글러브" },
                new[] { CardType.Normal, CardType.Signature, CardType.GoldenGlove }, _working.Types);
        }

        if (sections.HasFlag(CardFilterSections.Position))
            top = AddChipSection("포지션", top, PositionLabels, PositionValues, _working.Positions);

        return sections.HasFlag(CardFilterSections.Team) ? AddTeamSection(top) : top;
    }

    //제목 + 체크박스 칸(한 줄에 ChipColumns 개). 누르면 그 값을 넣었다 뺐다 한다. 다음 항목이 시작할 높이를 돌려준다
    private float AddChipSection<T>(string title, float top, string[] labels, T[] values, HashSet<T> selected)
    {
        float chipTop = AddHeader(title, top);
        float chipWidth = (ContentWidth - ChipGap * (ChipColumns - 1)) / ChipColumns;

        for (int i = 0; i < values.Length; i++)
        {
            T value = values[i];
            Button chip = UiBuilder.CreateButton(_window, "Option", labels[i], 30f, false,
                () => Toggle(selected, value), out TextMeshProUGUI chipLabel);
            RectTransform chipRect = chip.GetComponent<RectTransform>();

            UiBuilder.Place(chipRect, Padding + i % ChipColumns * (chipWidth + ChipGap),
                chipTop + i / ChipColumns * (ChipHeight + ChipGap), chipWidth, ChipHeight);

            Image check = AddOption(chip.transform, () => selected.Contains(value), on => PaintChip(chip, chipLabel, on));

            UiBuilder.Place(check.rectTransform, 20f, (ChipHeight - CheckSize) * 0.5f, CheckSize, CheckSize);
            UiBuilder.Place(chipLabel.rectTransform, 20f + CheckSize + 12f, 0f, chipWidth - CheckSize - 40f, ChipHeight);
            chipLabel.alignment = TextAlignmentOptions.MidlineLeft;
        }

        int rows = (values.Length + ChipColumns - 1) / ChipColumns;

        return chipTop + rows * (ChipHeight + ChipGap) - ChipGap + SectionGap;
    }

    //팀 로고 칸 5열 2줄. 오른쪽 위 체크박스
    private float AddTeamSection(float top)
    {
        float tileTop = AddHeader("팀", top);
        float tileWidth = (ContentWidth - ChipGap * (TeamColumns - 1)) / TeamColumns;

        for (int i = 0; i < TeamNames.Count; i++)
        {
            string team = TeamNames[i];
            float x = Padding + i % TeamColumns * (tileWidth + ChipGap);
            float y = tileTop + i / TeamColumns * (TeamTileHeight + ChipGap);
            TeamLogoTileView tile = TeamLogoTileView.Create(_window, team, new Rect(x, y, tileWidth, TeamTileHeight),
                TeamLogoSize, () => Toggle(_working.TeamNames, team));

            tile.LoadLogo();

            Image check = AddOption(tile.Root, () => _working.TeamNames.Contains(team),
                on => tile.SetSelected(on, UiPalette.Text1));

            UiBuilder.PlaceRight(check.rectTransform, TeamCheckInset, TeamCheckInset, TeamCheckSize, TeamCheckSize);
        }

        int rows = (TeamNames.Count + TeamColumns - 1) / TeamColumns;

        return tileTop + rows * (TeamTileHeight + ChipGap) - ChipGap + SectionGap;
    }

    //항목 제목 한 줄. 다음 칸이 시작할 높이를 돌려준다
    private float AddHeader(string title, float top)
    {
        TextMeshProUGUI header = UiBuilder.CreateText(_window, "Header", 28f, UiPalette.Text3);
        UiBuilder.Place(header.rectTransform, Padding, top, ContentWidth, HeaderHeight);
        header.text = title;

        return top + HeaderHeight + HeaderGap;
    }

    //칸에 체크 그림을 얹고, 켜졌는지 묻는 법 · 칠하는 법과 함께 기억한다
    private Image AddOption(Transform tile, Func<bool> isOn, Action<bool> paint)
    {
        Image check = UiBuilder.CreateImage(tile, "Check", Color.white, CheckOffSprite);

        _options.Add(new FilterOption { Check = check, IsOn = isOn, Paint = paint });

        return check;
    }

    //글자 칸의 바탕 · 글자색. 고른 칸은 바탕이 밝아지므로 글자는 진하고 굵게
    private static void PaintChip(Button chip, TextMeshProUGUI label, bool on)
    {
        chip.targetGraphic.color = on ? UiPalette.Text1 : UiPalette.LineBorder;
        label.color = on ? UiPalette.ButtonPrimaryText : UiPalette.Text2;
        label.fontStyle = on ? FontStyles.Bold : FontStyles.Normal;
    }

    //체크 칸을 누르면 그 값을 넣었다 뺐다 한다
    private void Toggle<T>(HashSet<T> selected, T value)
    {
        if (!selected.Remove(value))
            selected.Add(value);

        RefreshOptions();
    }

    //체크박스 하나. 켜졌는지 묻고 · 켜짐에 맞춰 칸을 칠하는 동작을 함께 들고 있다
    private sealed class FilterOption
    {
        public Image Check;
        public Func<bool> IsOn;
        public Action<bool> Paint;
    }
}
