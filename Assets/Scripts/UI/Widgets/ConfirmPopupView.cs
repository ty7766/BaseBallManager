using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 확인 · 취소를 묻는 가운데 어두운 판. 확인을 눌렀을 때만 넘겨받은 동작을 부른다.
/// 취소 · 판 밖 · 뒤로가기는 아무 일 없이 닫는다
/// </summary>
public class ConfirmPopupView : BlurPopupView
{
    private const float WindowWidth = 840f;
    private const float Padding = 48f;
    private const float ContentWidth = WindowWidth - Padding * 2f;
    private const float TitleTop = 56f;
    private const float TitleHeight = 60f;
    private const float MessageTop = TitleTop + TitleHeight + 28f;
    private const float MessageHeight = 104f;
    private const float NoteTop = MessageTop + MessageHeight + 12f;
    private const float NoteHeight = 36f;
    private const float ButtonTop = NoteTop + NoteHeight + 44f;
    private const float ButtonHeight = 112f;
    private const float ButtonGap = 24f;
    private const float ButtonWidth = (ContentWidth - ButtonGap) * 0.5f;
    private const float ButtonFontSize = 38f;
    private const float WindowHeight = ButtonTop + ButtonHeight + Padding;

    private TextMeshProUGUI _title;
    private TextMeshProUGUI _message;
    private TextMeshProUGUI _note;
    private Action _onConfirm;

    /// <summary>
    /// 화면 위에 덮을 확인 창을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static ConfirmPopupView Create(Transform parent)
    {
        return CreateClosed<ConfirmPopupView>(parent, "ConfirmPopup");
    }

    /// <summary>
    /// 질문 · 내용(여러 줄 가능) · 작은 안내(없으면 null)로 연다. 확인을 누르면 onConfirm 을 부른다
    /// </summary>
    public void Show(string title, string message, string note, Action onConfirm)
    {
        _onConfirm = onConfirm;
        _title.text = title;
        _message.text = message;
        _note.text = note ?? string.Empty;

        Open();
    }

    protected override void OnClosed()
    {
        _onConfirm = null;
    }

    //가운데 깎인 판 [질문 · 내용 · 안내 · 취소 | 확인]
    protected override RectTransform BuildWindow()
    {
        RectTransform window = CreateCutWindow(WindowWidth, WindowHeight);

        _title = UiBuilder.CreateText(window, "Title", 44f, UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Place(_title.rectTransform, Padding, TitleTop, ContentWidth, TitleHeight);
        _title.fontStyle = FontStyles.Bold;

        _message = UiBuilder.CreateText(window, "Message", 36f, UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Place(_message.rectTransform, Padding, MessageTop, ContentWidth, MessageHeight);

        _note = UiBuilder.CreateText(window, "Note", 28f, UiPalette.Text2, TextAlignmentOptions.Center);
        UiBuilder.Place(_note.rectTransform, Padding, NoteTop, ContentWidth, NoteHeight);

        Button cancelButton = UiBuilder.CreateButton(window, "CancelButton", "취소", ButtonFontSize, false, Close);
        BroadcastPanel.ApplyButtonStyle(cancelButton, false);
        UiBuilder.Place((RectTransform)cancelButton.transform, Padding, ButtonTop, ButtonWidth, ButtonHeight);

        Button confirmButton = UiBuilder.CreateButton(window, "ConfirmButton", "확인", ButtonFontSize, true, OnConfirmClicked);
        BroadcastPanel.ApplyButtonStyle(confirmButton, true);
        UiBuilder.Place((RectTransform)confirmButton.transform, Padding + ButtonWidth + ButtonGap, ButtonTop, ButtonWidth,
            ButtonHeight);

        return window;
    }

    //넘겨받은 동작은 창을 닫은 뒤 부른다. 닫으면서 비워질 수 있어 먼저 잡아 둔다
    private void OnConfirmClicked()
    {
        Action onConfirm = _onConfirm;

        Close();
        onConfirm?.Invoke();
    }
}
