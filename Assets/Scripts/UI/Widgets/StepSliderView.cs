using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 1 ~ 최대 단계를 고르는 가로 줄 [ - | 슬라이더 | + ]. 끌어서 크게 옮기고 양옆 버튼으로 한 단계씩 맞춘다.
/// 손잡이는 양옆 버튼과 같은 모양의 흰 버튼이고 그 안에 고른 단계를 적는다
/// </summary>
public class StepSliderView : UiWidgetBehaviour
{
    /// <summary>
    /// 줄 높이 (양옆 버튼 높이)
    /// </summary>
    public const float Height = 76f;

    private const float ButtonGap = 20f;
    private const float IconSize = 34f;
    private const float BarHeight = 18f;
    private const float ValueFontSize = 44f;
    private const float DisabledAlpha = 0.35f;
    private const string MinusSprite = "Common/icon_minus";
    private const string PlusSprite = "Common/icon_plus";

    /// <summary>
    /// 지금 고른 단계 (1 이상)
    /// </summary>
    public int Value => Mathf.RoundToInt(_slider.value);

    [SerializeField] private Slider _slider;
    [SerializeField] private Button _minusButton;
    [SerializeField] private Button _plusButton;
    [SerializeField] private CanvasGroup _minusGroup;
    [SerializeField] private CanvasGroup _plusGroup;
    [SerializeField] private TextMeshProUGUI _valueText;

    private Action<int> _onChanged;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static StepSliderView Bake(Transform parent, string name, float width)
    {
        StepSliderView view = CreateNode<StepSliderView>(parent, name);

        view.BuildWidget(width);

        return view;
    }

    /// <summary>
    /// 끌거나 버튼을 눌러 단계가 바뀌었을 때 부를 동작
    /// </summary>
    public void SetChangedHandler(Action<int> onChanged)
    {
        _onChanged = onChanged;
    }

    /// <summary>
    /// 고를 수 있는 범위를 1 ~ max 로 하고 value 를 고른다. 바뀐 동작은 부르지 않는다
    /// </summary>
    public void SetRange(int max, int value)
    {
        int last = Mathf.Max(1, max);

        _slider.SetValueWithoutNotify(1f);
        _slider.maxValue = last;
        _slider.interactable = last > 1;
        _slider.SetValueWithoutNotify(Mathf.Clamp(value, 1, last));
        RefreshValue();
    }

    protected override void BindEvents()
    {
        Bind(_minusButton, OnMinusClicked);
        Bind(_plusButton, OnPlusClicked);
        _slider.onValueChanged.AddListener(OnSliderChanged);
    }

    //왼쪽 - · 가운데 슬라이더(금색 채움 · 숫자 손잡이) · 오른쪽 +
    private void BuildWidget(float width)
    {
        UiBuilder.Place(Root, 0f, 0f, width, Height);

        _minusButton = CreateStepButton("MinusButton", MinusSprite, 0f, out _minusGroup);
        _plusButton = CreateStepButton("PlusButton", PlusSprite, width - Height, out _plusGroup);

        _slider = UiBuilder.CreateSlider(Root, "StepSlider", UiPalette.AccentGold, BarHeight, Height);
        UiBuilder.Place((RectTransform)_slider.transform, Height + ButtonGap, 0f, width - (Height + ButtonGap) * 2f, Height);
        _slider.minValue = 1f;
        _slider.maxValue = 1f;
        _slider.wholeNumbers = true;
        _valueText = BuildHandle((Image)_slider.targetGraphic);

        BindEvents();
        RefreshValue();
    }

    //손잡이를 양옆 버튼과 같은 모양 · 크기로 바꾸고 숫자를 얹는다. 흰 바탕에 짙은 글자라 어두운 양옆 버튼과 구분된다
    private static TextMeshProUGUI BuildHandle(Image handle)
    {
        handle.sprite = UiSprites.Get(UiSprites.ButtonPrimary);
        handle.type = Image.Type.Sliced;
        handle.preserveAspect = false;
        handle.color = UiPalette.ButtonPrimary;

        TextMeshProUGUI value = BroadcastPanel.CreateNumber(handle.transform, "Value", ValueFontSize, UiPalette.ButtonPrimaryText);

        UiBuilder.Stretch(value.rectTransform, 0f, 0f, 0f, 0f);

        return value;
    }

    //아이콘만 있는 정사각 보조 버튼
    private Button CreateStepButton(string name, string iconSprite, float left, out CanvasGroup group)
    {
        Button button = UiBuilder.CreateButton(Root, name, string.Empty, IconSize, false, null);
        UiBuilder.Place((RectTransform)button.transform, left, 0f, Height, Height);

        Image icon = UiBuilder.CreateImage(button.transform, "Icon", UiPalette.Text1, iconSprite);
        UiBuilder.Place(icon.rectTransform, (Height - IconSize) * 0.5f, (Height - IconSize) * 0.5f, IconSize, IconSize);
        icon.preserveAspect = true;

        group = button.gameObject.AddComponent<CanvasGroup>();

        return button;
    }

    //손잡이 숫자를 맞추고, 양 끝에 닿은 쪽 버튼은 흐리게 막는다
    private void RefreshValue()
    {
        _valueText.text = CardNumberTexts.Get(Value);
        SetButton(_minusButton, _minusGroup, Value > 1);
        SetButton(_plusButton, _plusGroup, Value < Mathf.RoundToInt(_slider.maxValue));
    }

    //버튼 하나의 켜짐 상태
    private static void SetButton(Button button, CanvasGroup group, bool enabled)
    {
        button.interactable = enabled;
        group.alpha = enabled ? 1f : DisabledAlpha;
    }

    //한 단계 내린다
    private void OnMinusClicked()
    {
        _slider.value = Value - 1;
    }

    //한 단계 올린다
    private void OnPlusClicked()
    {
        _slider.value = Value + 1;
    }

    //끌기 · 버튼 모두 여기로 모인다
    private void OnSliderChanged(float value)
    {
        RefreshValue();
        _onChanged?.Invoke(Value);
    }
}
