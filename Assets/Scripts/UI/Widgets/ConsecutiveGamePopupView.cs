using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 연속 경기 수를 고르는 창. 숫자 입력 칸과 슬라이더가 같은 값을 보이고, 시작을 누르면 고른 경기 수를 넘긴다.
/// 숫자 칸을 위쪽에 두어 휴대폰 숫자 자판이 올라와도 가리지 않는다
/// </summary>
public class ConsecutiveGamePopupView : BlurPopupView
{
    private const int DefaultGameCount = 10;
    private const int MaxDigits = 3;
    private const float WindowWidth = 840f;
    private const float Padding = 48f;
    private const float ContentWidth = WindowWidth - Padding * 2f;
    private const float TitleTop = 48f;
    private const float RemainingTop = 112f;
    private const float InputTop = 184f;
    private const float InputWidth = 300f;
    private const float InputHeight = 150f;
    private const float InputFontSize = 104f;
    private const float UnitGap = 22f;
    private const float UnitWidth = 84f;
    private const float SliderTop = 370f;
    private const float SliderHeight = 88f;
    private const float SliderBarHeight = 16f;
    private const float SliderHandleSize = 60f;
    private const float RangeTop = 456f;
    private const float NoteTop = 520f;
    private const float ButtonTop = 594f;
    private const float ButtonHeight = 112f;
    private const float ButtonGap = 24f;
    private const float ButtonWidth = (ContentWidth - ButtonGap) * 0.5f;
    private const float ButtonFontSize = 38f;
    private const float WindowHeight = ButtonTop + ButtonHeight + Padding;

    private TextMeshProUGUI _remainingText;
    private TextMeshProUGUI _maxText;
    private TMP_InputField _input;
    private Image _inputFrame;
    private Slider _slider;
    private Action<int> _onConfirm;
    private int _maxCount;
    private int _count;

    /// <summary>
    /// 화면 위에 덮을 경기 수 창을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static ConsecutiveGamePopupView Create(Transform parent)
    {
        return CreateClosed<ConsecutiveGamePopupView>(parent, "ConsecutiveGamePopup");
    }

    /// <summary>
    /// 1 ~ maxCount 경기 중에서 고르게 한다. 시작을 누르면 고른 수로 onConfirm 을 부른다
    /// </summary>
    public void Show(int maxCount, Action<int> onConfirm)
    {
        _maxCount = Mathf.Max(1, maxCount);
        _onConfirm = onConfirm;
        _remainingText.text = $"이번 시즌 남은 경기 {_maxCount}";
        _maxText.text = $"{_maxCount}경기";

        _slider.minValue = 1f;
        _slider.maxValue = _maxCount;
        _slider.interactable = _maxCount > 1;

        SetCount(Mathf.Min(DefaultGameCount, _maxCount));
        WriteInput();
        Open();
    }

    protected override void OnClosed()
    {
        _onConfirm = null;
    }

    //가운데 깎인 판 [제목 · 남은 경기 · 숫자 칸 · 슬라이더 · 안내 · 취소 | 시작]
    protected override RectTransform BuildWindow()
    {
        RectTransform window = CreateCutWindow(WindowWidth, WindowHeight);

        TextMeshProUGUI title = CreateLine(window, "Title", 44f, UiPalette.Text1, TitleTop, TextAlignmentOptions.Center);
        title.text = "연속 경기";
        title.fontStyle = FontStyles.Bold;

        _remainingText = CreateLine(window, "Remaining", 28f, UiPalette.Text2, RemainingTop, TextAlignmentOptions.Center);

        BuildInput(window);
        BuildSlider(window);

        TextMeshProUGUI note = CreateLine(window, "Note", 26f, UiPalette.Text3, NoteTop, TextAlignmentOptions.Center);
        note.text = "선수 교체는 자동으로 진행됩니다";

        Button cancelButton = UiBuilder.CreateButton(window, "CancelButton", "취소", ButtonFontSize, false, Close);
        BroadcastPanel.ApplyButtonStyle(cancelButton, false);
        UiBuilder.Place((RectTransform)cancelButton.transform, Padding, ButtonTop, ButtonWidth, ButtonHeight);

        Button startButton = UiBuilder.CreateButton(window, "StartButton", "시작", ButtonFontSize, true, OnStartClicked);
        BroadcastPanel.ApplyButtonStyle(startButton, true);
        UiBuilder.Place((RectTransform)startButton.transform, Padding + ButtonWidth + ButtonGap, ButtonTop, ButtonWidth,
            ButtonHeight);

        return window;
    }

    //숫자 칸 + "경기". 둘을 묶어 창 가운데에 둔다
    private void BuildInput(RectTransform window)
    {
        float left = (WindowWidth - InputWidth - UnitGap - UnitWidth) * 0.5f;

        _input = UiBuilder.CreateNumberInput(window, "CountInput", InputFontSize, MaxDigits);
        UiBuilder.Place((RectTransform)_input.transform, left, InputTop, InputWidth, InputHeight);
        _input.onValueChanged.AddListener(OnInputChanged);
        _input.onEndEdit.AddListener(OnInputEnded);
        _input.onSelect.AddListener(_ => _inputFrame.color = UiPalette.AccentGold);
        _input.onDeselect.AddListener(_ => _inputFrame.color = UiPalette.LineBorder);

        _inputFrame = UiBuilder.CreateImage(_input.transform, "Frame", UiPalette.LineBorder, UiSprites.CutOutline, Image.Type.Sliced);
        UiBuilder.Stretch(_inputFrame.rectTransform, 0f, 0f, 0f, 0f);

        TextMeshProUGUI unit = UiBuilder.CreateText(window, "Unit", 42f, UiPalette.Text1);
        UiBuilder.Place(unit.rectTransform, left + InputWidth + UnitGap, InputTop, UnitWidth, InputHeight);
        unit.text = "경기";
    }

    //슬라이더와 양 끝 글자
    private void BuildSlider(RectTransform window)
    {
        _slider = UiBuilder.CreateSlider(window, "CountSlider", UiPalette.AccentGold, SliderBarHeight, SliderHandleSize);
        UiBuilder.Place((RectTransform)_slider.transform, Padding, SliderTop, ContentWidth, SliderHeight);
        _slider.wholeNumbers = true;
        _slider.onValueChanged.AddListener(OnSliderChanged);

        TextMeshProUGUI minText = CreateLine(window, "Min", 26f, UiPalette.Text2, RangeTop, TextAlignmentOptions.MidlineLeft);
        minText.text = "1경기";

        _maxText = CreateLine(window, "Max", 26f, UiPalette.Text2, RangeTop, TextAlignmentOptions.MidlineRight);
    }

    //창 폭을 채우는 글자 한 줄
    private static TextMeshProUGUI CreateLine(RectTransform window, string name, float fontSize, Color color, float top,
        TextAlignmentOptions alignment)
    {
        TextMeshProUGUI line = UiBuilder.CreateText(window, name, fontSize, color, alignment);
        UiBuilder.Place(line.rectTransform, Padding, top, ContentWidth, fontSize * 1.4f);

        return line;
    }

    //값을 범위 안으로 맞추고 슬라이더를 옮긴다
    private void SetCount(int count)
    {
        _count = Mathf.Clamp(count, 1, _maxCount);
        _slider.SetValueWithoutNotify(_count);
    }

    //고른 값을 숫자 칸에 적는다
    private void WriteInput()
    {
        _input.SetTextWithoutNotify(_count.ToString(CultureInfo.InvariantCulture));
    }

    //치는 동안에는 빈 칸을 두고, 최대를 넘었을 때만 바로 최대로 고친다
    private void OnInputChanged(string text)
    {
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int typed);
        SetCount(typed);

        if (typed > _maxCount)
            WriteInput();
    }

    //입력을 마치면 빈 칸 · 0 을 고른 값(1)으로 고쳐 적는다
    private void OnInputEnded(string text)
    {
        WriteInput();
    }

    //슬라이더를 끌면 숫자 칸이 따라온다
    private void OnSliderChanged(float value)
    {
        _count = Mathf.RoundToInt(value);
        WriteInput();
    }

    //창을 닫고 고른 경기 수를 넘긴다
    private void OnStartClicked()
    {
        Action<int> onConfirm = _onConfirm;

        Close();
        onConfirm?.Invoke(_count);
    }
}
