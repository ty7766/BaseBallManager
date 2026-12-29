using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 강화 재료 목록 맨 앞의 강화 전용 카드 칸. 왼쪽 위에 보유 장수, 아래에 1장이 채우는 포인트. 누를 때마다 1장씩 넣고, 왼쪽 위 − 로 하나씩 뺀다. 길게 누르면 설명 창이 뜬다.
/// 카드 타일(CardCellView)과 같은 규격으로 조립해 카드 목록 칸에 그대로 끼운다
/// </summary>
public class EnhanceCardTileView
{
    private const float IconSize = 250f;
    private const float IconTop = 30f;
    //넣은 장수 글자는 가운데 체크 아래
    private const float SelectedTextTop = 330f;
    private const float MinusSize = 92f;
    private const float MinusMargin = 14f;
    private const float MinusIconSize = 52f;
    private const string MinusSprite = "Common/icon_minus";
    private const string DiscSprite = "Common/press_disc";
    //보유 장수는 옆 카드의 OVR 과 같은 자리 · 같은 크기
    private const float OwnedFontSize = 51f;
    private const float OwnedWidth = 92f;
    private const float PointFontSize = 50f;
    private static readonly Color PlateColor = UiPalette.BgPanel;

    /// <summary>
    /// 타일 루트. 카드 목록이 자기 칸으로 옮겨 놓는다
    /// </summary>
    public RectTransform Root => _root;

    private readonly RectTransform _root;
    private readonly Image _frame;
    private readonly Image _icon;
    private readonly TextMeshProUGUI _nameText;
    private readonly TextMeshProUGUI _ownedText;
    private readonly TextMeshProUGUI _pointText;
    private readonly GameObject _selectedLayer;
    private readonly Image _checkMark;
    private readonly TextMeshProUGUI _selectedText;
    private readonly GameObject _minusButton;
    private readonly CurrencyInfoTrigger _info;

    private Action _onAdd;
    private Action _onRemove;
    private int _count;

    public EnhanceCardTileView(Transform parent)
    {
        _root = UiBuilder.CreateRect(parent, "EnhanceCardTile");
        UiBuilder.Place(_root, 0f, 0f, CardCellView.CellWidth, CardCellView.CellHeight);

        Image plate = UiBuilder.CreateImage(_root, "Plate", PlateColor, UiSprites.CardFill, Image.Type.Sliced);
        UiBuilder.Stretch(plate.rectTransform, 0f, 0f, 0f, 0f);
        plate.raycastTarget = true;

        Button addButton = plate.gameObject.AddComponent<Button>();
        addButton.transition = Selectable.Transition.None;
        addButton.onClick.AddListener(OnAddClicked);
        plate.gameObject.AddComponent<UiPressFeedback>();
        _info = CurrencyInfoTrigger.AttachForHold(plate.rectTransform);

        _frame = UiBuilder.CreateImage(plate.transform, "Frame", Color.white, UiSprites.CardFrame, Image.Type.Sliced);
        UiBuilder.Stretch(_frame.rectTransform, 0f, 0f, 0f, 0f);
        _frame.raycastTarget = false;

        _icon = UiBuilder.CreateImage(plate.transform, "Icon", Color.white);
        UiBuilder.Place(_icon.rectTransform, (CardCellView.CellWidth - IconSize) * 0.5f, IconTop, IconSize, IconSize);
        _icon.preserveAspect = true;
        _icon.raycastTarget = false;

        _nameText = CreateCenteredText(plate.transform, "Name", 32f, UiPalette.Text1, 290f, 48f);
        _nameText.enableAutoSizing = true;
        _nameText.fontSizeMin = 22f;
        _nameText.fontSizeMax = 32f;

        _pointText = CreateCenteredText(plate.transform, "Point", PointFontSize, UiPalette.AccentGold, 344f, 64f);
        _pointText.font = UiFontProvider.Card;

        _ownedText = BroadcastPanel.CreateNumber(plate.transform, "Owned", OwnedFontSize, UiPalette.Text1,
            TextAlignmentOptions.MidlineLeft);
        UiBuilder.Place(_ownedText.rectTransform, 18f, 12f, OwnedWidth, 60f);
        _ownedText.raycastTarget = false;
        _ownedText.enableAutoSizing = true;
        _ownedText.fontSizeMin = 20f;
        _ownedText.fontSizeMax = OwnedFontSize;

        Image dim = CardCellView.CreateCheckOverlay(_root, out _checkMark);
        _selectedLayer = dim.gameObject;

        _selectedText = CreateCenteredText(dim.transform, "Count", 38f, UiPalette.Text1, SelectedTextTop, 56f);

        _minusButton = CreateMinusButton();
        _selectedLayer.SetActive(false);
        _minusButton.SetActive(false);
    }

    /// <summary>
    /// 칸을 눌러 넣기 · − 로 빼기 동작
    /// </summary>
    public void SetHandlers(Action onAdd, Action onRemove)
    {
        _onAdd = onAdd;
        _onRemove = onRemove;
    }

    /// <summary>
    /// 대상 카드에 맞는 전용 카드 종류 · 보유 장수 · 1장이 채우는 포인트
    /// </summary>
    public void SetCard(CurrencyType enhanceCardType, int owned, int pointPerCard)
    {
        bool known = TryGetCardKind(enhanceCardType, out CardType cardType, out CardGrade cardGrade);
        Color rarityColor = known ? CardStyle.GetRarityColor(cardType, cardGrade) : UiPalette.LineBorder;
        string rarityLabel = known ? CardStyle.GetRarityLabel(cardType, cardGrade) : string.Empty;

        _icon.sprite = UiSprites.Get(CurrencyIcons.GetPath(enhanceCardType));
        _info.SetType(enhanceCardType);
        _frame.color = UiPalette.WithAlpha(rarityColor, 0.9f);
        _nameText.text = $"{rarityLabel} 강화 카드";
        _ownedText.text = CardNumberTexts.Get(owned);
        _pointText.text = $"+{pointPerCard:N0}";
    }

    /// <summary>
    /// 넣은 장수. 0 이면 선택 표시를 걷는다
    /// </summary>
    public void SetSelectedCount(int count)
    {
        bool selected = count > 0;

        _selectedLayer.SetActive(selected);
        _minusButton.SetActive(selected);
        _nameText.gameObject.SetActive(!selected);
        _ownedText.gameObject.SetActive(!selected);
        _pointText.gameObject.SetActive(!selected);
        _selectedText.text = $"{count}장";

        if (count > _count)
            UiEffects.Pop(_checkMark.transform, 0.5f, 0.22f);

        _count = count;
    }

    //타일 폭 가운데 정렬 글자 한 줄. 누름은 타일이 받는다
    private TextMeshProUGUI CreateCenteredText(Transform parent, string name, float fontSize, Color color,
        float top, float height)
    {
        TextMeshProUGUI text = UiBuilder.CreateText(parent, name, fontSize, color, TextAlignmentOptions.Center);

        UiBuilder.Place(text.rectTransform, 8f, top, CardCellView.CellWidth - 16f, height);
        text.raycastTarget = false;

        return text;
    }

    //흰 원판 위 남색 − . 선택 표시 위에 얹는다
    private GameObject CreateMinusButton()
    {
        Image disc = UiBuilder.CreateImage(_root, "MinusButton", UiPalette.Text1, DiscSprite);
        UiBuilder.Place(disc.rectTransform, MinusMargin, MinusMargin, MinusSize, MinusSize);
        disc.raycastTarget = true;

        Button button = disc.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(OnRemoveClicked);
        disc.gameObject.AddComponent<UiPressFeedback>();

        Image icon = UiBuilder.CreateImage(disc.transform, "Icon", UiPalette.ButtonPrimaryText, MinusSprite);
        UiBuilder.Place(icon.rectTransform, (MinusSize - MinusIconSize) * 0.5f, (MinusSize - MinusIconSize) * 0.5f,
            MinusIconSize, MinusIconSize);
        icon.raycastTarget = false;

        return disc.gameObject;
    }

    //타일을 누르면 한 장 더
    private void OnAddClicked()
    {
        _onAdd?.Invoke();
    }

    //− 버튼
    private void OnRemoveClicked()
    {
        _onRemove?.Invoke();
    }

    //전용 카드가 강화하는 카드의 종류 · 등급. 전용 카드가 아니면 false
    private static bool TryGetCardKind(CurrencyType type, out CardType cardType, out CardGrade cardGrade)
    {
        (cardType, cardGrade) = type switch
        {
            CurrencyType.EnhanceCardStar3 => (CardType.Normal, CardGrade.Star3),
            CurrencyType.EnhanceCardStar4 => (CardType.Normal, CardGrade.Star4),
            CurrencyType.EnhanceCardStar5 => (CardType.Normal, CardGrade.Star5),
            CurrencyType.EnhanceCardSignature => (CardType.Signature, CardGrade.None),
            CurrencyType.EnhanceCardGoldenGlove => (CardType.GoldenGlove, CardGrade.None),
            _ => (CardType.None, CardGrade.None)
        };

        return cardType != CardType.None;
    }
}
