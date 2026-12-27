using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 연도 보너스의 연도를 고르는 창. 원년부터 올해까지 모든 연도를 한 판에 깔고, 지금 라인업에 있는 그 연도 카드 수를 함께 보인다.
/// 누르면 바로 바뀌고, 창 밖이나 확인을 누르면 닫힌다
/// </summary>
public class YearBonusPopupView : BlurPopupView
{
    private const int ColumnCount = 5;
    private const float WindowWidth = 960f;
    private const float Padding = 40f;
    private const float ContentWidth = WindowWidth - Padding * 2f;
    private const float TitleTop = 44f;
    private const float StatusTop = 112f;
    private const float GridTop = 196f;
    private const float CellGap = 14f;
    private const float CellWidth = (ContentWidth - CellGap * (ColumnCount - 1)) / ColumnCount;
    private const float CellHeight = 106f;
    private const float ButtonGap = 38f;
    private const float ButtonHeight = 108f;

    private YearCell[] _cells;
    private TextMeshProUGUI _title;
    private TextMeshProUGUI _statusText;
    private LineUpRole _role;
    private Action _onChanged;

    /// <summary>
    /// 화면 위에 덮을 창을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static YearBonusPopupView Create(Transform parent)
    {
        return CreateClosed<YearBonusPopupView>(parent, "YearBonusPopup");
    }

    /// <summary>
    /// 타자 또는 투수의 연도를 고르게 한다. 바꿀 때마다 onChanged 를 부른다
    /// </summary>
    public void Show(LineUpRole role, Action onChanged)
    {
        _role = role;
        _onChanged = onChanged;
        _title.text = role == LineUpRole.Hitter ? "타자 연도 보너스" : "투수 연도 보너스";

        Refresh();
        Open();
    }

    protected override void OnClosed()
    {
        _onChanged = null;
    }

    //제목 · 지금 받는 보너스 · 연도판(최근 연도부터) · 확인
    protected override RectTransform BuildWindow()
    {
        int yearCount = YearBonusManager.LastYear - YearBonusManager.FirstYear + 1;
        int rowCount = (yearCount + ColumnCount - 1) / ColumnCount;
        float gridHeight = rowCount * (CellHeight + CellGap) - CellGap;
        float buttonTop = GridTop + gridHeight + ButtonGap;
        RectTransform window = CreateCutWindow(WindowWidth, buttonTop + ButtonHeight + Padding);

        _title = CreateCenterLine(window, "Title", 44f, UiPalette.Text1, TitleTop, 60f);
        _title.fontStyle = FontStyles.Bold;
        _statusText = CreateCenterLine(window, "Status", 30f, UiPalette.Text2, StatusTop, 44f);

        _cells = new YearCell[yearCount];

        for (int i = 0; i < yearCount; i++)
        {
            float x = Padding + i % ColumnCount * (CellWidth + CellGap);
            float y = GridTop + i / ColumnCount * (CellHeight + CellGap);

            _cells[i] = new YearCell(window, YearBonusManager.LastYear - i, x, y, SelectYear);
        }

        Button closeButton = UiBuilder.CreateButton(window, "CloseButton", "확인", 38f, true, Close);
        BroadcastPanel.ApplyButtonStyle(closeButton, true);
        UiBuilder.Place((RectTransform)closeButton.transform, Padding, buttonTop, ContentWidth, ButtonHeight);

        return window;
    }

    //고른 연도로 바꾸고 창과 뒤 화면을 함께 다시 그린다
    private void SelectYear(int year)
    {
        if (YearBonusManager.Instance == null || !YearBonusManager.Instance.SelectYear(_role, year))
            return;

        Refresh();
        _onChanged?.Invoke();
    }

    //연도마다 라인업에 있는 카드 수, 고른 연도, 받는 보너스
    private void Refresh()
    {
        YearBonusManager yearBonus = YearBonusManager.Instance;

        if (yearBonus == null)
        {
            Debug.LogError("[YearBonusPopupView]: YearBonusManager 가 씬에 없습니다");
            return;
        }

        int selected = yearBonus.GetYear(_role);

        foreach (YearCell cell in _cells)
            cell.Set(yearBonus.CountCards(_role, cell.Year), cell.Year == selected);

        if (selected == YearBonusManager.NoYear)
        {
            _statusText.text = "고른 연도의 카드가 많을수록 능력치가 오릅니다";
            return;
        }

        int statBonus = yearBonus.GetStatBonus(_role);
        Color bonusColor = statBonus > 0 ? UiPalette.AccentGold : UiPalette.Text3;

        _statusText.text = $"{selected}년  능력치 <size=40><color=#{ColorUtility.ToHtmlStringRGB(bonusColor)}>"
            + $"{UiFontProvider.WrapCardFont($"+{statBonus}")}</color></size>";
    }

    //연도 한 칸. 라인업에 그 연도 카드가 있으면 아래에 장수를 적는다
    private sealed class YearCell
    {
        public int Year { get; }

        private readonly Image _fill;
        private readonly TextMeshProUGUI _yearText;
        private readonly TextMeshProUGUI _countText;

        public YearCell(RectTransform parent, int year, float x, float y, Action<int> onClick)
        {
            Year = year;

            Button button = UiBuilder.CreateButton(parent, "Year" + year, NumberTexts.Get(year), 38f, false, () => onClick(year), out _yearText);
            UiBuilder.Place((RectTransform)button.transform, x, y, CellWidth, CellHeight);
            _fill = (Image)button.targetGraphic;

            _countText = UiBuilder.CreateText(button.transform, "Count", 26f, UiPalette.AccentGold, TextAlignmentOptions.Center);
            UiBuilder.Stretch(_countText.rectTransform, 0f, 58f, 0f, 10f);
        }

        /// <summary>
        /// 카드 수와 고른 표시를 맞춘다
        /// </summary>
        public void Set(int cardCount, bool selected)
        {
            bool hasCards = cardCount > 0;

            _countText.text = hasCards ? $"{cardCount}장" : string.Empty;
            _yearText.rectTransform.offsetMin = new Vector2(0f, hasCards ? 34f : 0f);
            _fill.color = selected ? UiPalette.ButtonPrimary : UiPalette.WithAlpha(UiPalette.BgRow, hasCards ? 1f : 0.55f);
            _yearText.color = selected ? UiPalette.ButtonPrimaryText : hasCards ? UiPalette.Text1 : UiPalette.Text2;
            _countText.color = selected ? UiPalette.ButtonPrimaryText : UiPalette.AccentGold;
        }
    }
}
