using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 화면 요소를 코드로 조립하는 공용 팩토리.
/// 좌표는 전부 1080×1920 기준 왼쪽 위 원점이라 시안 값을 그대로 옮긴다
/// </summary>
public static class UiBuilder
{
    /// <summary>
    /// 설계 기준 해상도. CanvasScaler의 Reference Resolution과 같아야 한다
    /// </summary>
    public static readonly Vector2 DesignSize = new Vector2(1080f, 1920f);

    //슬라이더 바탕 줄. 판 위에서 옅게 보인다
    private static readonly Color WhiteTrack = new Color(1f, 1f, 1f, 0.12f);
    //스크롤바 손잡이를 위아래로 이만큼 늘린다. 목록이 아주 길어도(도감 2,000장) 손잡이가 점처럼 작아지지 않는다
    private const float ScrollHandleOverhang = 20f;

    /// <summary>
    /// RectTransform만 가진 빈 노드
    /// </summary>
    public static RectTransform CreateRect(Transform parent, string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        RectTransform rect = go.GetComponent<RectTransform>();

        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;

        return rect;
    }

    /// <summary>
    /// 왼쪽 위 원점 기준으로 위치·크기를 지정한다 (시안 좌표를 그대로 넣는다)
    /// </summary>
    public static RectTransform Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);

        return rect;
    }

    /// <summary>
    /// 자리는 그대로 두고 피벗만 가운데로 옮긴다. 크기 연출(Pop)이 가운데를 축으로 일어나게 한다
    /// </summary>
    public static RectTransform CenterPivot(RectTransform rect)
    {
        Vector2 center = new Vector2(0.5f, 0.5f);
        Vector2 shift = Vector2.Scale(center - rect.pivot, rect.sizeDelta);

        rect.pivot = center;
        rect.anchoredPosition += shift;

        return rect;
    }

    /// <summary>
    /// 부모를 가득 채우되 네 변에 여백을 둔다. 세로가 긴 기기에서 늘어나는 영역에 쓴다
    /// </summary>
    public static RectTransform Stretch(RectTransform rect, float left, float top, float right, float bottom)
    {
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);

        return rect;
    }

    /// <summary>
    /// 부모 폭에 맞춰 늘어나는 목록 행. y는 위에서부터의 거리다
    /// </summary>
    public static RectTransform PlaceRow(RectTransform rect, float y, float height, float sideMargin = 0f)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.offsetMin = new Vector2(sideMargin, -(y + height));
        rect.offsetMax = new Vector2(-sideMargin, -y);

        return rect;
    }

    /// <summary>
    /// 부모의 오른쪽 위를 기준으로 배치한다 (폭이 가변인 행 안에서 오른쪽 정렬)
    /// </summary>
    public static RectTransform PlaceRight(RectTransform rect, float rightOffset, float y, float width, float height)
    {
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-rightOffset, -y);
        rect.sizeDelta = new Vector2(width, height);

        return rect;
    }

    /// <summary>
    /// 세로 가운데 기준 배치. 부모 높이가 늘어도 가운데에 머문다 (x 는 왼쪽에서, offsetY 는 가운데에서 위로 +)
    /// </summary>
    public static RectTransform PlaceMiddle(RectTransform rect, float x, float offsetY, float width, float height)
    {
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = new Vector2(x, offsetY);
        rect.sizeDelta = new Vector2(width, height);

        return rect;
    }

    /// <summary>
    /// 오른쪽 끝 · 세로 가운데 기준 배치 (rightOffset 은 오른쪽 변에서 안쪽으로)
    /// </summary>
    public static RectTransform PlaceMiddleRight(RectTransform rect, float rightOffset, float offsetY, float width, float height)
    {
        rect.anchorMin = new Vector2(1f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = new Vector2(1f, 0.5f);
        rect.anchoredPosition = new Vector2(-rightOffset, offsetY);
        rect.sizeDelta = new Vector2(width, height);

        return rect;
    }

    /// <summary>
    /// 부모 높이를 count 줄로 나눈 index 번째 줄 (위에서부터). 세로가 긴 기기에서 줄도 함께 늘어난다
    /// </summary>
    public static RectTransform PlaceRowSlot(RectTransform rect, int index, int count)
    {
        float top = 1f - index / (float)count;
        float bottom = 1f - (index + 1) / (float)count;

        rect.anchorMin = new Vector2(0f, bottom);
        rect.anchorMax = new Vector2(1f, top);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return rect;
    }

    /// <summary>
    /// 단색 또는 스프라이트 이미지. 스프라이트가 없으면 단색 사각형이 된다
    /// </summary>
    public static Image CreateImage(Transform parent, string name, Color color,
        string spritePath = null, Image.Type type = Image.Type.Simple)
    {
        RectTransform rect = CreateRect(parent, name);
        Image image = rect.gameObject.AddComponent<Image>();

        image.color = color;
        image.raycastTarget = false;

        Sprite sprite = UiSprites.Get(spritePath);

        if (sprite != null)
        {
            image.sprite = sprite;
            image.type = type;
        }

        return image;
    }

    /// <summary>
    /// 버튼 모양 그림으로 자식을 잘라 내는 틀. 틀은 그리지 않고 누름만 받는다 (팀 선택 칸 · 로비 칸이 팀 색 · 아이콘을 모서리 안에 가둔다)
    /// </summary>
    public static Image CreateShapeMask(RectTransform parent, string spritePath)
    {
        Image shape = CreateImage(parent, "Shape", Color.white, spritePath, Image.Type.Sliced);

        Stretch(shape.rectTransform, 0f, 0f, 0f, 0f);
        shape.raycastTarget = true;
        shape.gameObject.AddComponent<Mask>().showMaskGraphic = false;

        return shape;
    }

    /// <summary>
    /// 글자 하나. 폰트는 UiFontProvider가 만든 한글 동적 폰트를 쓴다
    /// </summary>
    public static TextMeshProUGUI CreateText(Transform parent, string name, float fontSize,
        Color color, TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft)
    {
        RectTransform rect = CreateRect(parent, name);
        TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();

        text.font = UiFontProvider.Korean;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;
        text.text = string.Empty;

        return text;
    }

    /// <summary>
    /// 영문 라벨(AWAY · HOME · FINAL 등). 자간을 벌려 6-1 지침을 맞춘다
    /// </summary>
    public static TextMeshProUGUI CreateLabel(Transform parent, string name, string label,
        float fontSize, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft)
    {
        TextMeshProUGUI text = CreateText(parent, name, fontSize, color, alignment);

        text.text = label;
        text.characterSpacing = 3.5f;

        return text;
    }

    /// <summary>
    /// 주 버튼(흰 채움 + 남색 글자) 또는 보조 버튼(테두리만). 누르면 살짝 눌리는 반응이 붙는다
    /// </summary>
    public static Button CreateButton(Transform parent, string name, string label,
        float fontSize, bool primary, UnityAction onClick)
    {
        return CreateButton(parent, name, label, fontSize, primary, onClick, out TextMeshProUGUI _);
    }

    /// <summary>
    /// 라벨까지 함께 돌려주는 버튼 (글자를 상태에 따라 바꿔야 할 때)
    /// </summary>
    public static Button CreateButton(Transform parent, string name, string label,
        float fontSize, bool primary, UnityAction onClick, out TextMeshProUGUI labelText)
    {
        RectTransform rect = CreateRect(parent, name);
        Image background = rect.gameObject.AddComponent<Image>();

        background.color = primary ? UiPalette.ButtonPrimary : UiPalette.BgRow;
        background.raycastTarget = true;

        Sprite sprite = UiSprites.Get(primary ? UiSprites.ButtonPrimary : UiSprites.ButtonNormalFill);

        if (sprite != null)
        {
            background.sprite = sprite;
            background.type = Image.Type.Sliced;
        }

        Button button = rect.gameObject.AddComponent<Button>();

        button.targetGraphic = background;
        button.transition = Selectable.Transition.None;
        rect.gameObject.AddComponent<UiPressFeedback>();

        if (onClick != null)
            button.onClick.AddListener(onClick);

        TextMeshProUGUI text = CreateText(rect, name + "Label", fontSize,
            primary ? UiPalette.ButtonPrimaryText : UiPalette.Text1, TextAlignmentOptions.Center);

        Stretch(text.rectTransform, 0f, 0f, 0f, 0f);
        text.text = label;
        labelText = text;

        return button;
    }

    /// <summary>
    /// 가로 구분선 1줄
    /// </summary>
    public static Image CreateDivider(Transform parent, float x, float y, float width)
    {
        Image divider = CreateImage(parent, "Divider", UiPalette.LineHair);

        Place(divider.rectTransform, x, y, width, 2f);

        return divider;
    }

    /// <summary>
    /// 세로 스크롤 영역. content의 pivot은 위쪽이라 아래로 쌓아 내려간다
    /// </summary>
    public static ScrollRect CreateVerticalScroll(Transform parent, string name, out RectTransform content)
    {
        RectTransform viewport = CreateRect(parent, name);
        Image mask = viewport.gameObject.AddComponent<Image>();

        mask.color = UiPalette.WithAlpha(UiPalette.BgPanel, 0f);
        mask.raycastTarget = true;
        viewport.gameObject.AddComponent<RectMask2D>();

        content = CreateRect(viewport, "Content");
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = new Vector2(0f, 0f);

        ScrollRect scroll = viewport.gameObject.AddComponent<ScrollRect>();

        scroll.content = content;
        scroll.viewport = viewport;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 40f;

        return scroll;
    }

    /// <summary>
    /// 가로 스크롤 영역. content의 pivot은 왼쪽이라 오른쪽으로 이어 놓는다
    /// </summary>
    public static ScrollRect CreateHorizontalScroll(Transform parent, string name, out RectTransform content)
    {
        ScrollRect scroll = CreateVerticalScroll(parent, name, out content);

        scroll.horizontal = true;
        scroll.vertical = false;
        content.anchorMin = new Vector2(0f, 0f);
        content.anchorMax = new Vector2(0f, 1f);
        content.pivot = new Vector2(0f, 0.5f);

        return scroll;
    }

    /// <summary>
    /// 세로 스크롤 영역 오른쪽 바깥(gap 만큼 띄워)에 스크롤바를 붙인다. 내용이 영역보다 짧으면 숨는다
    /// </summary>
    public static Scrollbar AddVerticalScrollbar(ScrollRect scroll, float gap, float width)
    {
        RectTransform viewport = (RectTransform)scroll.transform;
        RectTransform bar = CreateRect(viewport.parent, "Scrollbar");

        bar.anchorMin = new Vector2(1f, 0f);
        bar.anchorMax = new Vector2(1f, 1f);
        bar.pivot = new Vector2(0f, 0.5f);
        bar.offsetMin = new Vector2(gap, viewport.offsetMin.y);
        bar.offsetMax = new Vector2(gap + width, viewport.offsetMax.y);

        Image track = bar.gameObject.AddComponent<Image>();

        track.sprite = UiSprites.Get(UiSprites.ScrollHandle);
        track.type = Image.Type.Sliced;
        track.color = UiPalette.WithAlpha(Color.white, 0.08f);

        RectTransform slidingArea = CreateRect(bar, "SlidingArea");
        Stretch(slidingArea, 0f, ScrollHandleOverhang, 0f, ScrollHandleOverhang);

        Image handle = CreateImage(slidingArea, "Handle", UiPalette.WithAlpha(Color.white, 0.5f),
            UiSprites.ScrollHandle, Image.Type.Sliced);
        Stretch(handle.rectTransform, 0f, -ScrollHandleOverhang, 0f, -ScrollHandleOverhang);

        Scrollbar scrollbar = bar.gameObject.AddComponent<Scrollbar>();

        scrollbar.handleRect = handle.rectTransform;
        scrollbar.targetGraphic = handle;
        scrollbar.direction = Scrollbar.Direction.BottomToTop;
        scrollbar.transition = Selectable.Transition.None;

        scroll.verticalScrollbar = scrollbar;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

        return scrollbar;
    }

    /// <summary>
    /// 가로 슬라이더 (얇은 바 + 채움 + 둥근 손잡이). 바깥 사각형 전체가 끌기를 받아 손가락으로 잡기 쉽다
    /// </summary>
    public static Slider CreateSlider(Transform parent, string name, Color fillColor, float barHeight, float handleSize)
    {
        Image touchArea = CreateImage(parent, name, Color.clear);
        touchArea.raycastTarget = true;

        float radius = handleSize * 0.5f;
        RectTransform root = touchArea.rectTransform;

        Image track = CreateImage(root, "Track", WhiteTrack, UiSprites.ScrollHandle, Image.Type.Sliced);
        StretchBar(track.rectTransform, barHeight);

        RectTransform fillArea = CreateRect(root, "FillArea");
        StretchBar(fillArea, barHeight);
        fillArea.offsetMin += new Vector2(radius, 0f);
        fillArea.offsetMax -= new Vector2(radius, 0f);

        Image fill = CreateImage(fillArea, "Fill", fillColor, UiSprites.ScrollHandle, Image.Type.Sliced);
        Stretch(fill.rectTransform, -radius, 0f, 0f, 0f);

        RectTransform handleArea = CreateRect(root, "HandleArea");
        Stretch(handleArea, radius, 0f, radius, 0f);

        Image handle = CreateImage(handleArea, "Handle", Color.white, UiSprites.Disc);
        handle.preserveAspect = true;
        handle.rectTransform.sizeDelta = new Vector2(handleSize, 0f);

        Slider slider = touchArea.gameObject.AddComponent<Slider>();

        slider.transition = Selectable.Transition.None;
        slider.navigation = new Navigation { mode = Navigation.Mode.None };
        slider.targetGraphic = handle;
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;

        return slider;
    }

    /// <summary>
    /// 0 이상 정수만 받는 입력 칸 (숫자 자판). 누르면 전체가 선택돼 바로 새 숫자를 칠 수 있다
    /// </summary>
    public static TMP_InputField CreateNumberInput(Transform parent, string name, float fontSize, int maxDigits)
    {
        TMP_InputField input = CreateInput(parent, name, fontSize, maxDigits,
            viewport => BroadcastPanel.CreateNumber(viewport, "Text", fontSize, UiPalette.Text1));

        input.characterValidation = TMP_InputField.CharacterValidation.Digit;
        input.keyboardType = TouchScreenKeyboardType.NumberPad;
        input.onFocusSelectAll = true;
        input.gameObject.SetActive(true);

        return input;
    }

    /// <summary>
    /// 글자를 받는 한 줄 입력 칸. isAllowed 가 false 인 글자는 받지 않는다
    /// </summary>
    public static TMP_InputField CreateTextInput(Transform parent, string name, float fontSize, int maxLength,
        Func<char, bool> isAllowed)
    {
        TMP_InputField input = CreateInput(parent, name, fontSize, maxLength,
            viewport => CreateText(viewport, "Text", fontSize, UiPalette.Text1, TextAlignmentOptions.Center));
        input.onFocusSelectAll = false;
        input.onValidateInput = (_, _, character) => isAllowed(character) ? character : '\0';
        input.gameObject.SetActive(true);

        return input;
    }

    //입력 칸의 바탕 · 글자 자리 · 커서. 글자 만들기는 호출부가 정하고, 설정을 마치면 호출부가 켠다
    private static TMP_InputField CreateInput(Transform parent, string name, float fontSize, int characterLimit,
        Func<RectTransform, TextMeshProUGUI> createText)
    {
        Image background = CreateImage(parent, name, UiPalette.BgApp, UiSprites.CutFill, Image.Type.Sliced);
        background.raycastTarget = true;
        background.gameObject.SetActive(false);

        RectTransform viewport = CreateRect(background.transform, "Viewport");
        Stretch(viewport, 12f, 0f, 12f, 0f);
        viewport.gameObject.AddComponent<RectMask2D>();

        TextMeshProUGUI text = createText(viewport);
        Stretch(text.rectTransform, 0f, 0f, 0f, 0f);

        TMP_InputField input = background.gameObject.AddComponent<TMP_InputField>();

        input.transition = Selectable.Transition.None;
        input.navigation = new Navigation { mode = Navigation.Mode.None };
        input.targetGraphic = background;
        input.textViewport = viewport;
        input.textComponent = text;
        input.fontAsset = text.font;
        input.pointSize = fontSize;
        input.lineType = TMP_InputField.LineType.SingleLine;
        input.characterLimit = characterLimit;
        input.shouldHideMobileInput = true;
        input.customCaretColor = true;
        input.caretColor = UiPalette.AccentGold;
        input.caretWidth = 4;
        input.selectionColor = UiPalette.WithAlpha(UiPalette.AccentGold, 0.35f);

        return input;
    }

    /// <summary>
    /// 가로·세로 둘 다 스크롤되는 영역 (박스스코어 표)
    /// </summary>
    public static ScrollRect CreateTableScroll(Transform parent, string name, out RectTransform content)
    {
        ScrollRect scroll = CreateVerticalScroll(parent, name, out content);

        scroll.horizontal = true;
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(0f, 1f);
        content.pivot = new Vector2(0f, 1f);

        return scroll;
    }

    //부모 폭을 채우고 세로 가운데에 놓이는 얇은 바
    private static void StretchBar(RectTransform rect, float height)
    {
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(0f, height);
    }
}
