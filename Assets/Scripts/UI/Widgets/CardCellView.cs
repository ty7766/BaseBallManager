using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 목록·그리드에 깔리는 카드 1장. 실제 카드 그림(<see cref="CardView"/>)을 그대로 쓰고 선택 테두리 · 흐리게만 더한다.
/// 첫 칸만 코드로 조립해 원본으로 꺼 두고, 칸은 원본을 복제해 만든다 (AddComponent 수십 번 대신 엔진 복제 한 번)
/// </summary>
public class CardCellView
{
    /// <summary>
    /// 타일 규격 (3열 기준). 카드 비율 1398:1957 을 그대로 따른다
    /// </summary>
    public const float CellWidth = 328f;
    public const float CellHeight = CellWidth * CardView.BaseHeight / CardView.BaseWidth;

    private const float BorderThickness = 5f;
    private const float BlockedDimAlpha = 0.68f;
    //체크 방식 선택 표시 — 카드를 어둡게 덮고 가운데 흰 선 동그라미 체크
    private const float CheckDimAlpha = 0.75f;
    private const float CheckSize = 150f;
    private const string CheckSprite = "Common/check_circle";
    private const string CellName = "CardCell";
    private const string BorderName = "Border";
    private const string BlockedDimName = "BlockedDim";
    private const string BlockedTextName = "BlockedText";
    //쪽지 띠 — 이름 띠 바로 위에 가로로 깔린다
    private const float NoteTop = 296f;
    private const float NoteHeight = 58f;
    private const float NoteFontSize = 34f;
    private const float NoteAlpha = 0.82f;

    public RectTransform Root => _root;
    public int InstanceId { get; private set; }

    //복제 원본. 캔버스 밖 꺼진 보관 노드 아래에 한 번만 조립한다 (씬이 바뀌어 사라지면 다시 만든다)
    private static RectTransform _template;

    private readonly RectTransform _root;
    private readonly CardView _card;
    private readonly CanvasGroup _group;
    private readonly Image _border;
    private readonly Image _blockedDim;
    private readonly TextMeshProUGUI _blockedText;
    //카드에 넘길 누름 · 길게 누름 동작. 칸을 다시 붙일 때마다 대리자를 새로 만들지 않도록 한 번만 만든다
    private readonly Action _clickAction;
    private readonly Action _longPressAction;

    private Action<int> _onClick;
    private Action<int> _onLongPress;
    //누르면 넘기는 번호. 보유 카드는 instanceId, 보유하지 않은 카드는 cardId
    private int _pressId;
    private Image _checkDim;
    private Image _checkMark;
    private Image _noteBand;
    private TextMeshProUGUI _noteText;
    private bool _checkStyle;
    private bool _selected;

    /// <summary>
    /// 원본을 복제해 parent 아래에 꺼진 칸을 만든다. 버튼 핸들러는 복제본이 켜질 때 스스로 다시 건다
    /// </summary>
    public CardCellView(Transform parent)
    {
        _root = UnityEngine.Object.Instantiate(GetTemplate(), parent, false);
        _root.name = CellName;

        _group = _root.GetComponent<CanvasGroup>();
        _card = _root.GetComponentInChildren<CardView>(true);
        _border = _root.Find(BorderName).GetComponent<Image>();
        _blockedDim = _root.Find(BlockedDimName).GetComponent<Image>();
        _blockedText = _blockedDim.transform.Find(BlockedTextName).GetComponent<TextMeshProUGUI>();

        _clickAction = OnClicked;
        _longPressAction = OnLongPressed;
    }

    /// <summary>
    /// 고를 수 없는 카드에 반투명 필터와 사유를 덮는다. reason 이 비면 걷어낸다
    /// </summary>
    public void SetBlocked(string reason)
    {
        bool blocked = !string.IsNullOrEmpty(reason);

        _blockedDim.gameObject.SetActive(blocked);
        _blockedText.text = reason;
        _card.SetClickHandler(blocked || _onClick == null ? null : _clickAction);
    }

    /// <summary>
    /// 고를 수 있는 카드 위에 짧은 쪽지를 얹는다 (교체할 라인업 자리). note 가 비면 걷어낸다
    /// </summary>
    public void SetNote(string note)
    {
        bool visible = !string.IsNullOrEmpty(note);

        if (visible && _noteBand == null)
            CreateNoteBand();

        if (_noteBand == null)
            return;

        _noteBand.gameObject.SetActive(visible);
        _noteText.text = note;
    }

    /// <summary>
    /// 그리드 안의 위치 (열·행 번호로 배치)
    /// </summary>
    public void SetGridPosition(int column, int row, float columnGap, float rowGap,
        float width, float offsetX, float offsetY)
    {
        _card.SetDisplayWidth(width);
        PlaceInGrid(_root, column, row, columnGap, rowGap, width, offsetX, offsetY);
    }

    /// <summary>
    /// 그리드 없이 부모 가운데에서 center 만큼 떨어진 자리에 놓는다. 크기는 규격 대비 배율 (자리 · 크기를 움직이는 연출)
    /// </summary>
    public void SetCenterPose(Vector2 center, float scale)
    {
        Vector2 middle = new Vector2(0.5f, 0.5f);

        _root.anchorMin = middle;
        _root.anchorMax = middle;
        _root.pivot = middle;
        _root.sizeDelta = new Vector2(CellWidth, CellHeight);
        _root.anchoredPosition = center;
        _root.localScale = new Vector3(scale, scale, 1f);
    }

    /// <summary>
    /// 실제 화면 폭을 알린다. 사진 해상도(썸네일 · 원본)를 고르는 데 쓴다
    /// </summary>
    public void SetDisplayWidth(float width)
    {
        _card.SetDisplayWidth(width);
    }

    /// <summary>
    /// 칸 전체 투명도 (등장 연출)
    /// </summary>
    public void SetAlpha(float alpha)
    {
        _group.alpha = alpha;
    }

    /// <summary>
    /// 타일 규격(CellWidth)으로 조립한 칸을 그리드 자리에 놓는다. 카드 속 좌표는 조립할 때 굳으므로 크기는 스케일로 바꾼다
    /// </summary>
    public static void PlaceInGrid(RectTransform root, int column, int row, float columnGap, float rowGap,
        float width, float offsetX, float offsetY)
    {
        float scale = width / CellWidth;
        float height = CellHeight * scale;

        root.localScale = new Vector3(scale, scale, 1f);

        UiBuilder.Place(root,
            offsetX + column * (width + columnGap),
            offsetY + row * (height + rowGap),
            CellWidth, CellHeight);
    }

    /// <summary>
    /// 카드 내용을 채운다. grayscale 이면 흑백으로 그린다 (도감의 얻지 못한 카드)
    /// </summary>
    public void SetCard(in CardDisplayInfo info, bool grayscale = false)
    {
        InstanceId = info.InstanceId;
        _pressId = info.InstanceId == InventoryManager.InvalidInstanceId ? info.CardId : info.InstanceId;

        _card.SetGrayscale(grayscale);
        _card.SetCard(info);
        _card.SetLongPressHandler(_onLongPress == null ? null : _longPressAction);

        SetSelected(false);
        SetDimmed(false);
        SetBlocked(null);
        SetNote(null);
    }

    /// <summary>
    /// 선택 표시. animate 면 새로 골라졌을 때 체크가 튀어나온다
    /// </summary>
    public void SetSelected(bool selected, bool animate = false)
    {
        bool turnedOn = selected && !_selected;

        _selected = selected;
        ApplySelection(animate && turnedOn);
    }

    /// <summary>
    /// 선택 표시 방식. true 면 테두리 대신 어둡게 덮고 가운데 체크 (강화 재료)
    /// </summary>
    public void SetCheckStyle(bool checkStyle)
    {
        _checkStyle = checkStyle;
        ApplySelection(false);
    }

    /// <summary>
    /// 고를 수 없는 카드는 흐리게 그린다 (라인업에 이미 들어간 카드 등)
    /// </summary>
    public void SetDimmed(bool dimmed)
    {
        _group.alpha = dimmed ? 0.4f : 1f;
    }

    /// <summary>
    /// 카드를 눌렀을 때 instanceId 를 넘긴다 (보유하지 않은 카드면 cardId). null 이면 누를 수 없다
    /// </summary>
    public void SetClickHandler(Action<int> onClick)
    {
        _onClick = onClick;
        _card.SetClickHandler(onClick == null ? null : _clickAction);
    }

    /// <summary>
    /// 길게 누르면 부를 콜백 (카드 상세 보기)
    /// </summary>
    public void SetLongPressHandler(Action<int> onLongPress)
    {
        _onLongPress = onLongPress;
        _card.SetLongPressHandler(onLongPress == null ? null : _longPressAction);
    }

    /// <summary>
    /// 칸을 켜고 끈다 (그리드가 보이는 자리만 켠다)
    /// </summary>
    public void SetVisible(bool visible)
    {
        _root.gameObject.SetActive(visible);
    }

    /// <summary>
    /// 타일(CellWidth 규격) 위에 선택 표시를 만든다 — 어둡게 덮고 가운데 흰 선 체크.
    /// 카드 칸과 강화 전용 카드 칸이 같은 위치 · 같은 모양을 쓰도록 여기서만 만든다
    /// </summary>
    public static Image CreateCheckOverlay(RectTransform tile, out Image checkMark)
    {
        Image dim = UiBuilder.CreateImage(tile, "CheckDim", UiPalette.WithAlpha(Color.black, CheckDimAlpha),
            UiSprites.CardFill, Image.Type.Sliced);
        UiBuilder.Stretch(dim.rectTransform, 0f, 0f, 0f, 0f);
        dim.raycastTarget = false;

        checkMark = UiBuilder.CreateImage(dim.transform, "Check", Color.white, CheckSprite);
        UiBuilder.CenterPivot(UiBuilder.Place(checkMark.rectTransform, (CellWidth - CheckSize) * 0.5f,
            (CellHeight - CheckSize) * 0.5f, CheckSize, CheckSize));
        checkMark.raycastTarget = false;

        return dim;
    }

    //원본이 없으면 꺼진 보관 노드 아래에 조립한다. 원본 자신도 꺼 두어 복제본이 꺼진 채로 나온다
    private static RectTransform GetTemplate()
    {
        if (_template != null)
            return _template;

        GameObject holder = new GameObject("CardCellTemplateHolder");

        holder.SetActive(false);
        _template = BuildTemplate(holder.transform);
        _template.gameObject.SetActive(false);

        return _template;
    }

    //칸 하나를 코드로 조립한다. 원본을 만들 때 한 번만 돈다
    private static RectTransform BuildTemplate(Transform parent)
    {
        RectTransform root = UiBuilder.CreateRect(parent, CellName);
        UiBuilder.Place(root, 0f, 0f, CellWidth, CellHeight);

        root.gameObject.AddComponent<CanvasGroup>();

        CardView card = CardView.Bake(root, CellWidth, false);
        UiBuilder.Stretch(card.Root, 0f, 0f, 0f, 0f);

        Image border = UiBuilder.CreateImage(root, BorderName, UiPalette.ButtonPrimary,
            UiSprites.CardFrame, Image.Type.Sliced);
        UiBuilder.Stretch(border.rectTransform,
            -BorderThickness, -BorderThickness, -BorderThickness, -BorderThickness);
        border.raycastTarget = false;
        border.gameObject.SetActive(false);

        Image blockedDim = UiBuilder.CreateImage(root, BlockedDimName,
            UiPalette.WithAlpha(Color.black, BlockedDimAlpha), UiSprites.CardFill, Image.Type.Sliced);
        UiBuilder.Stretch(blockedDim.rectTransform, 0f, 0f, 0f, 0f);
        blockedDim.raycastTarget = false;

        TextMeshProUGUI blockedText = UiBuilder.CreateText(blockedDim.transform, BlockedTextName, 40f,
            UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Stretch(blockedText.rectTransform, 8f, 0f, 8f, 0f);

        blockedDim.gameObject.SetActive(false);

        return root;
    }

    //길게 누른 카드 번호를 넘긴다
    private void OnLongPressed()
    {
        _onLongPress?.Invoke(_pressId);
    }

    //선택 표시. 테두리 방식이면 테두리, 체크 방식이면 어둡게 덮고 체크를 띄운다
    private void ApplySelection(bool animate)
    {
        bool check = _selected && _checkStyle;

        _border.gameObject.SetActive(_selected && !_checkStyle);

        if (check)
            EnsureCheckMark();

        if (_checkDim != null)
            _checkDim.gameObject.SetActive(check);

        if (check && animate)
            UiEffects.Pop(_checkMark.transform, 0.5f, 0.22f);
    }

    //체크 표시는 체크 방식 목록에서 처음 고를 때 만든다
    private void EnsureCheckMark()
    {
        if (_checkDim != null)
            return;

        _checkDim = CreateCheckOverlay(_root, out _checkMark);
    }

    //쪽지는 카드 선택 창에서만 쓰므로 처음 필요할 때 만든다
    private void CreateNoteBand()
    {
        _noteBand = UiBuilder.CreateImage(_root, "Note", UiPalette.WithAlpha(UiPalette.BgApp, NoteAlpha));
        UiBuilder.Place(_noteBand.rectTransform, 0f, NoteTop, CellWidth, NoteHeight);
        _noteBand.raycastTarget = false;

        _noteText = UiBuilder.CreateText(_noteBand.transform, "NoteText", NoteFontSize, UiPalette.AccentGold,
            TextAlignmentOptions.Center);
        UiBuilder.Stretch(_noteText.rectTransform, 0f, 0f, 0f, 0f);
    }

    //누른 카드 번호를 넘긴다
    private void OnClicked()
    {
        _onClick?.Invoke(_pressId);
    }
}
