using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 닉네임을 정하는 창. 규칙에 맞는 이름으로 확인을 누르면 onConfirm 을 부르고, 취소하거나 창 밖을 누르면 아무 일 없이 닫힌다.
/// 휴대폰 자판이 올라와도 가리지 않도록 화면 가운데보다 위에 둔다
/// </summary>
public class NicknamePopupView : BlurPopupView
{
    private const float WindowWidth = 840f;
    private const float WindowRaise = 240f;
    private const float Padding = 48f;
    private const float ContentWidth = WindowWidth - Padding * 2f;
    private const float TitleTop = 48f;
    private const float InputTop = 140f;
    private const float InputHeight = 132f;
    private const float NoteTop = 292f;
    private const float ButtonTop = 366f;
    private const float ButtonHeight = 112f;
    private const float ButtonGap = 24f;
    private const float ButtonWidth = (ContentWidth - ButtonGap) * 0.5f;
    private const float WindowHeight = ButtonTop + ButtonHeight + Padding;

    private static readonly string RuleText = $"한글 · 영문 · 숫자로 {PlayerNickname.MinLength} ~ {PlayerNickname.MaxLength}자";

    private TMP_InputField _input;
    private Image _inputFrame;
    private TextMeshProUGUI _noteText;
    private TextMeshProUGUI _cancelText;
    private Action<string> _onConfirm;
    //조합 중이라 아직 입력 칸에 들어가지 않은 한글. PC 에서는 칸을 벗어나면 사라지므로 따로 들고 있다가 붙인다
    private string _composingText = string.Empty;

    //조합 중인 글자를 매 프레임 받아 둔다 (열려 있는 동안만 돈다)
    private void Update()
    {
        if (!_input.isFocused)
            return;

        BaseInputModule inputModule = EventSystem.current == null ? null : EventSystem.current.currentInputModule;

        _composingText = inputModule == null || inputModule.input == null ? string.Empty : inputModule.input.compositionString;
    }

    /// <summary>
    /// 화면 위에 덮을 창을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static NicknamePopupView Create(Transform parent)
    {
        return CreateClosed<NicknamePopupView>(parent, "NicknamePopup");
    }

    /// <summary>
    /// 닉네임을 정하게 한다. initial 은 처음부터 적어 둘 이름, cancelLabel 은 왼쪽 버튼 글자
    /// </summary>
    public void Show(string initial, string cancelLabel, Action<string> onConfirm)
    {
        _onConfirm = onConfirm;
        _composingText = string.Empty;
        _input.SetTextWithoutNotify(initial);
        _cancelText.text = cancelLabel;
        SetNote(false);
        Open();
    }

    //창이 뜨면 바로 칠 수 있게 입력 칸을 잡는다
    protected override void PlayOpenEffect(RectTransform window)
    {
        base.PlayOpenEffect(window);
        _input.ActivateInputField();
    }

    protected override void OnClosed()
    {
        _onConfirm = null;
    }

    //제목 · 입력 칸 · 규칙 · 취소 | 확인
    protected override RectTransform BuildWindow()
    {
        RectTransform window = CreateCutWindow(WindowWidth, WindowHeight);
        window.anchoredPosition = new Vector2(0f, WindowRaise);

        TextMeshProUGUI title = CreateCenterLine(window, "Title", 44f, UiPalette.Text1, TitleTop, 60f);
        title.text = "닉네임을 정해 주세요";
        title.fontStyle = FontStyles.Bold;

        _input = UiBuilder.CreateTextInput(window, "NicknameInput", 56f, PlayerNickname.MaxLength, PlayerNickname.IsAllowed);
        UiBuilder.Place((RectTransform)_input.transform, Padding, InputTop, ContentWidth, InputHeight);
        _input.onValueChanged.AddListener(OnInputChanged);
        _input.onEndEdit.AddListener(OnInputEnded);
        _input.onSubmit.AddListener(_ => OnConfirmClicked());
        _input.onSelect.AddListener(_ => _inputFrame.color = UiPalette.AccentGold);
        _input.onDeselect.AddListener(_ => _inputFrame.color = UiPalette.LineBorder);

        _inputFrame = UiBuilder.CreateImage(_input.transform, "Frame", UiPalette.LineBorder, UiSprites.CutOutline, Image.Type.Sliced);
        UiBuilder.Stretch(_inputFrame.rectTransform, 0f, 0f, 0f, 0f);

        _noteText = CreateCenterLine(window, "Note", 28f, UiPalette.Text2, NoteTop, 42f);
        _noteText.text = RuleText;

        Button cancelButton = UiBuilder.CreateButton(window, "CancelButton", "취소", 38f, false, Close, out _cancelText);
        BroadcastPanel.ApplyButtonStyle(cancelButton, false);
        UiBuilder.Place((RectTransform)cancelButton.transform, Padding, ButtonTop, ButtonWidth, ButtonHeight);

        Button confirmButton = UiBuilder.CreateButton(window, "ConfirmButton", "확인", 38f, true, OnConfirmClicked);
        BroadcastPanel.ApplyButtonStyle(confirmButton, true);
        UiBuilder.Place((RectTransform)confirmButton.transform, Padding + ButtonWidth + ButtonGap, ButtonTop, ButtonWidth,
            ButtonHeight);

        return window;
    }

    //글자가 들어왔으면 조합 중이던 글자는 이미 칸에 있다
    private void OnInputChanged(string text)
    {
        _composingText = string.Empty;
        SetNote(false);
    }

    //칸을 벗어날 때 조합 중이던 마지막 글자를 살린다
    private void OnInputEnded(string text)
    {
        if (_composingText.Length == 0)
            return;

        string completed = text + _composingText;

        _composingText = string.Empty;
        _input.SetTextWithoutNotify(completed.Length > PlayerNickname.MaxLength ? completed.Substring(0, PlayerNickname.MaxLength) : completed);
    }

    //규칙 안내. 어긴 채로 확인을 누르면 붉게
    private void SetNote(bool isWrong)
    {
        _noteText.color = isWrong ? UiPalette.StateOut : UiPalette.Text2;
    }

    //규칙에 맞으면 창을 닫고 이름을 넘긴다
    private void OnConfirmClicked()
    {
        string nickname = _input.text;

        if (!PlayerNickname.IsValid(nickname))
        {
            SetNote(true);
            return;
        }

        Action<string> onConfirm = _onConfirm;

        Close();
        onConfirm?.Invoke(nickname);
    }
}
