using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 이름 열은 고정하고 숫자 열만 가로 스크롤되는 기록 표 (명세 ③). 줄마다 번갈아 깔린 바탕이 이름부터 숫자 끝까지 이어진다.
/// 타자·투수 기록이 컬럼 수와 폭만 다르므로 같은 표를 재사용한다
/// </summary>
public class StatTableView : UiWidgetBehaviour
{
    private const float MaxRowHeight = 92f;
    private const float HeaderHeight = 64f;
    private const float NumberSize = 42f;
    private const float NameSize = 36f;
    private const float HeaderSize = 28f;
    private const float NameLeft = 20f;
    private const float NumberRight = 12f;
    private const float TextHeight = 52f;
    private const float EvenRowAlpha = 0.55f;
    private const float OddRowAlpha = 0.18f;

    [SerializeField] private RectTransform _stripes;
    [SerializeField] private RectTransform _nameColumn;
    [SerializeField] private RectTransform _numberContent;
    [SerializeField] private float[] _cellWidths;
    [SerializeField] private float _nameWidth;
    [SerializeField] private float _numberWidth;

    private readonly List<Row> _rows = new List<Row>(16);

    /// <summary>
    /// 위젯을 조립한다. cellWidths 는 숫자 열마다의 폭 (프리팹 베이크 시점)
    /// </summary>
    public static StatTableView Bake(Transform parent, string[] numericHeaders, float[] cellWidths, float nameWidth)
    {
        StatTableView view = CreateNode<StatTableView>(parent, "StatTable");

        view.BuildWidget(numericHeaders, cellWidths, nameWidth);

        return view;
    }

    /// <summary>
    /// 행 전체를 교체하고 표가 차지하는 높이를 돌려준다. 행이 많아 maxHeight 를 넘으면 줄 높이를 줄여 맞춘다
    /// </summary>
    public float SetRows(IReadOnlyList<string> names, IReadOnlyList<string[]> cells, float maxHeight)
    {
        if (names == null || cells == null || names.Count != cells.Count)
        {
            Debug.LogError("[StatTableView]: 이름과 셀 목록의 길이가 맞지 않습니다");
            return HeaderHeight;
        }

        while (_rows.Count < names.Count)
            _rows.Add(CreateRow(_rows.Count));

        float rowHeight = Mathf.Min(MaxRowHeight, (maxHeight - HeaderHeight) / Mathf.Max(1, names.Count));

        for (int i = 0; i < _rows.Count; i++)
        {
            bool used = i < names.Count;

            _rows[i].SetVisible(used);

            if (!used)
                continue;

            _rows[i].Place(HeaderHeight + i * rowHeight, rowHeight);
            _rows[i].Fill(names[i], cells[i]);
        }

        float height = HeaderHeight + names.Count * rowHeight;

        _numberContent.sizeDelta = new Vector2(_numberWidth, height);

        return height;
    }

    /// <summary>
    /// 숫자 열 가로 스크롤을 맨 왼쪽으로 되돌린다
    /// </summary>
    public void ResetScroll()
    {
        _numberContent.anchoredPosition = Vector2.zero;
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget(string[] numericHeaders, float[] cellWidths, float nameWidth)
    {
        _cellWidths = cellWidths;
        _nameWidth = nameWidth;
        _numberWidth = 0f;

        foreach (float cellWidth in cellWidths)
            _numberWidth += cellWidth;

        _stripes = UiBuilder.CreateRect(Root, "Stripes");
        UiBuilder.Stretch(_stripes, 0f, 0f, 0f, 0f);

        _nameColumn = UiBuilder.CreateRect(Root, "NameColumn");
        _nameColumn.anchorMin = new Vector2(0f, 0f);
        _nameColumn.anchorMax = new Vector2(0f, 1f);
        _nameColumn.pivot = new Vector2(0f, 1f);
        _nameColumn.offsetMin = new Vector2(0f, 0f);
        _nameColumn.offsetMax = new Vector2(nameWidth, 0f);

        TextMeshProUGUI nameHeader = UiBuilder.CreateText(_nameColumn, "NameHeader", HeaderSize, UiPalette.Text3);
        UiBuilder.Place(nameHeader.rectTransform, NameLeft, 14f, nameWidth - NameLeft, 36f);
        nameHeader.text = "선수";

        ScrollRect scroll = UiBuilder.CreateTableScroll(Root, "NumberScroll", out _numberContent);
        RectTransform scrollRect = scroll.GetComponent<RectTransform>();

        scrollRect.anchorMin = new Vector2(0f, 0f);
        scrollRect.anchorMax = new Vector2(1f, 1f);
        scrollRect.pivot = new Vector2(0f, 1f);
        scrollRect.offsetMin = new Vector2(nameWidth, 0f);
        scrollRect.offsetMax = new Vector2(-NumberRight, 0f);
        scroll.vertical = false;

        float x = 0f;

        for (int i = 0; i < numericHeaders.Length; i++)
        {
            TextMeshProUGUI header = UiBuilder.CreateText(_numberContent, "Header", HeaderSize,
                UiPalette.Text3, TextAlignmentOptions.Center);

            UiBuilder.Place(header.rectTransform, x, 14f, cellWidths[i], 36f);
            header.text = numericHeaders[i];
            x += cellWidths[i];
        }

        _numberContent.sizeDelta = new Vector2(_numberWidth, HeaderHeight);
    }

    //줄 하나를 만든다 (행 수는 경기마다 바뀐다)
    private Row CreateRow(int index)
    {
        Image stripe = UiBuilder.CreateImage(_stripes, "Stripe",
            UiPalette.WithAlpha(UiPalette.BgRow, index % 2 == 0 ? EvenRowAlpha : OddRowAlpha));
        RectTransform nameRow = UiBuilder.CreateRect(_nameColumn, "NameRow");
        RectTransform numberRow = UiBuilder.CreateRect(_numberContent, "NumberRow");

        TextMeshProUGUI name = UiBuilder.CreateText(nameRow, "Name", NameSize, UiPalette.Text1);
        UiBuilder.PlaceMiddle(name.rectTransform, NameLeft, 0f, _nameWidth - NameLeft - 4f, TextHeight);
        name.overflowMode = TextOverflowModes.Ellipsis;

        TextMeshProUGUI[] numbers = new TextMeshProUGUI[_cellWidths.Length];
        float x = 0f;

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = BroadcastPanel.CreateNumber(numberRow, "Cell", NumberSize, UiPalette.Text1);
            UiBuilder.PlaceMiddle(numbers[i].rectTransform, x, 0f, _cellWidths[i], TextHeight);
            x += _cellWidths[i];
        }

        return new Row(stripe.rectTransform, nameRow, numberRow, name, numbers);
    }

    //표 한 줄 (바탕 · 이름 · 숫자들)
    private sealed class Row
    {
        private readonly RectTransform _stripe;
        private readonly RectTransform _nameRow;
        private readonly RectTransform _numberRow;
        private readonly TextMeshProUGUI _name;
        private readonly TextMeshProUGUI[] _numbers;

        public Row(RectTransform stripe, RectTransform nameRow, RectTransform numberRow, TextMeshProUGUI name, TextMeshProUGUI[] numbers)
        {
            _stripe = stripe;
            _nameRow = nameRow;
            _numberRow = numberRow;
            _name = name;
            _numbers = numbers;
        }

        //줄을 켜고 끈다
        public void SetVisible(bool visible)
        {
            _stripe.gameObject.SetActive(visible);
            _nameRow.gameObject.SetActive(visible);
            _numberRow.gameObject.SetActive(visible);
        }

        //세 부분을 같은 높이에 놓는다
        public void Place(float y, float height)
        {
            UiBuilder.PlaceRow(_stripe, y, height);
            UiBuilder.PlaceRow(_nameRow, y, height);
            UiBuilder.PlaceRow(_numberRow, y, height);
        }

        //이름과 숫자를 채운다
        public void Fill(string name, string[] values)
        {
            _name.text = name;

            for (int i = 0; i < _numbers.Length; i++)
                _numbers[i].text = i < values.Length ? values[i] : string.Empty;
        }
    }
}
