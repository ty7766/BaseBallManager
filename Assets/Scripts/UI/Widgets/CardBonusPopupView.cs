using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 카드 보너스 상세 창. 팀 · 시그니쳐 · 골든글러브 보너스마다 받는 능력치와, 그 보너스에 들어간 라인업 카드를 보인다.
/// 카드는 보너스마다 한 줄이고 넘치면 옆으로 민다. 창 밖이나 확인을 누르면 닫힌다
/// </summary>
public class CardBonusPopupView : BlurPopupView
{
    private const float WindowWidth = 960f;
    private const float Padding = 40f;
    private const float ContentWidth = WindowWidth - Padding * 2f;
    private const float TitleTop = 44f;
    private const float TotalTop = 110f;
    private const float SectionTop = 192f;
    private const float SectionGap = 30f;
    private const float HeaderHeight = 88f;
    private const float TrayGap = 8f;
    private const float TrayPadding = 14f;
    private const float CardGap = 12f;
    //한 줄에 6장 반이 보이는 폭. 잘린 카드가 옆으로 더 있다는 표시가 된다
    private const float CardWidth = 122f;
    private const float CardHeight = CardWidth * CardView.BaseHeight / CardView.BaseWidth;
    private const float TrayHeight = CardHeight + TrayPadding * 2f;
    private const float SectionHeight = HeaderHeight + TrayGap + TrayHeight;
    private const float ButtonHeight = 108f;

    private readonly List<CardInstance> _countedCards = new List<CardInstance>(LineUpManager.HitterSlotCount + LineUpManager.BenchSlotCount);

    private Section[] _sections;
    private TextMeshProUGUI _title;
    private TextMeshProUGUI _totalText;

    /// <summary>
    /// 화면 위에 덮을 창을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static CardBonusPopupView Create(Transform parent)
    {
        return CreateClosed<CardBonusPopupView>(parent, "CardBonusPopup");
    }

    /// <summary>
    /// 지금 라인업의 타자 또는 투수가 받는 카드 보너스로 채워 연다
    /// </summary>
    public void Show(LineUpRole role)
    {
        CardBonusManager cardBonus = CardBonusManager.Instance;

        if (cardBonus == null)
        {
            Debug.LogError("[CardBonusPopupView]: CardBonusManager 가 씬에 없습니다");
            return;
        }

        string roleName = role == LineUpRole.Hitter ? "타자" : "투수";

        _title.text = $"{roleName} 카드 보너스";
        _totalText.text = $"라인업 {roleName} 전원의 능력치  {FormatBonus(cardBonus.GetTotalStatBonus(role))}";

        foreach (Section section in _sections)
        {
            cardBonus.CollectCards(section.Kind, role, _countedCards);
            section.Fill(_countedCards, cardBonus.GetStatBonus(section.Kind, role));
        }

        Open();
    }

    //제목 · 합계 · 보너스 세 칸 · 확인
    protected override RectTransform BuildWindow()
    {
        int sectionCount = CardBonusManager.Kinds.Length;
        float buttonTop = SectionTop + sectionCount * (SectionHeight + SectionGap);
        RectTransform window = CreateCutWindow(WindowWidth, buttonTop + ButtonHeight + Padding);

        _title = CreateCenterLine(window, "Title", 44f, UiPalette.Text1, TitleTop, 60f);
        _title.fontStyle = FontStyles.Bold;
        _totalText = CreateCenterLine(window, "Total", 32f, UiPalette.Text2, TotalTop, 54f);

        _sections = new Section[sectionCount];

        for (int i = 0; i < sectionCount; i++)
            _sections[i] = new Section(window, CardBonusManager.Kinds[i], SectionTop + i * (SectionHeight + SectionGap));

        Button closeButton = UiBuilder.CreateButton(window, "CloseButton", "확인", 38f, true, Close);
        BroadcastPanel.ApplyButtonStyle(closeButton, true);
        UiBuilder.Place((RectTransform)closeButton.transform, Padding, buttonTop, ContentWidth, ButtonHeight);

        return window;
    }

    //"+7". 받는 능력치가 있을 때만 금색
    private static string FormatBonus(int statBonus)
    {
        Color color = statBonus > 0 ? UiPalette.AccentGold : UiPalette.Text3;

        return $"<size=44><color=#{ColorUtility.ToHtmlStringRGB(color)}>{UiFontProvider.WrapCardFont($"+{statBonus}")}</color></size>";
    }

    //보너스 한 칸. 머리(왼쪽 위 색 세모 · 이름 · 카드 장수 · 받는 능력치)와 그 아래 카드 한 줄이 놓이는 짙은 칸
    private sealed class Section
    {
        private const float CornerSize = 64f;
        private const float SideInset = 54f;
        private const float NameWidth = 340f;

        public CardBonusKind Kind { get; }

        private readonly TextMeshProUGUI _countText;
        private readonly TextMeshProUGUI _bonusText;
        private readonly ScrollRect _cardScroll;
        private readonly RectTransform _cardRow;
        private readonly GameObject _emptyMessage;
        //모자랄 때만 더 만든다
        private readonly List<CardView> _cardViews = new List<CardView>(LineUpManager.HitterSlotCount + LineUpManager.BenchSlotCount);

        public Section(RectTransform window, CardBonusKind kind, float top)
        {
            Kind = kind;

            RectTransform root = UiBuilder.CreateRect(window, kind + "Bonus");
            UiBuilder.Place(root, Padding, top, ContentWidth, SectionHeight);

            Image header = UiBuilder.CreateImage(root, "Header", UiPalette.BgRow);
            UiBuilder.Place(header.rectTransform, 0f, 0f, ContentWidth, HeaderHeight);

            Image corner = UiBuilder.CreateImage(header.transform, "Corner", GetColor(kind), UiSprites.CornerTriangle);
            UiBuilder.Place(corner.rectTransform, 0f, 0f, CornerSize, CornerSize);

            TextMeshProUGUI nameText = UiBuilder.CreateText(header.transform, "Name", 36f, UiPalette.Text1);
            nameText.fontStyle = FontStyles.Bold;
            nameText.text = GetName(kind);
            UiBuilder.PlaceMiddle(nameText.rectTransform, SideInset, 0f, NameWidth, 50f);

            _countText = UiBuilder.CreateText(header.transform, "Count", 28f, UiPalette.Text2);
            UiBuilder.PlaceMiddle(_countText.rectTransform, SideInset + NameWidth, 0f, 340f, 44f);

            _bonusText = UiBuilder.CreateText(header.transform, "Bonus", 44f, UiPalette.AccentGold, TextAlignmentOptions.MidlineRight);
            UiBuilder.PlaceMiddleRight(_bonusText.rectTransform, 28f, 0f, 140f, 60f);

            Image tray = UiBuilder.CreateImage(root, "Tray", UiPalette.WithAlpha(UiPalette.BgApp, 0.5f));
            UiBuilder.Place(tray.rectTransform, 0f, HeaderHeight + TrayGap, ContentWidth, TrayHeight);

            _cardScroll = UiBuilder.CreateHorizontalScroll(tray.transform, "Cards", out _cardRow);
            UiBuilder.Stretch((RectTransform)_cardScroll.transform, 0f, 0f, 0f, 0f);

            TextMeshProUGUI message = UiBuilder.CreateText(tray.transform, "Empty", 30f, UiPalette.Text3, TextAlignmentOptions.Center);
            UiBuilder.Stretch(message.rectTransform, 0f, 0f, 0f, 0f);
            message.text = "카드 미보유";
            _emptyMessage = message.gameObject;
        }

        /// <summary>
        /// 들어간 카드와 받는 능력치를 채운다. 카드 줄은 맨 앞으로 되돌린다
        /// </summary>
        public void Fill(List<CardInstance> cards, int statBonus)
        {
            _countText.text = $"{GetCardName(Kind)} {cards.Count}장";
            _bonusText.text = FormatBonus(statBonus);

            _cardScroll.gameObject.SetActive(cards.Count > 0);
            _emptyMessage.SetActive(cards.Count == 0);

            for (int i = 0; i < cards.Count; i++)
                SetCard(i, cards[i]);

            for (int i = cards.Count; i < _cardViews.Count; i++)
                _cardViews[i].gameObject.SetActive(false);

            _cardRow.sizeDelta = new Vector2(TrayPadding * 2f + cards.Count * (CardWidth + CardGap) - CardGap, 0f);
            _cardRow.anchoredPosition = Vector2.zero;
            _cardScroll.StopMovement();
        }

        //줄의 index 번째 자리에 카드를 그린다
        private void SetCard(int index, CardInstance card)
        {
            if (index == _cardViews.Count)
            {
                CardView created = CardView.Bake(_cardRow, CardWidth, false);

                created.SetClickHandler(null);
                UiBuilder.Place(created.Root, TrayPadding + index * (CardWidth + CardGap), TrayPadding, CardWidth, CardHeight);
                _cardViews.Add(created);
            }

            CardView view = _cardViews[index];

            view.gameObject.SetActive(true);

            if (CardDisplayInfo.TryCreate(card.InstanceId, out CardDisplayInfo info))
                view.SetCard(info);
        }

        private static string GetName(CardBonusKind kind) => kind switch
        {
            CardBonusKind.Team => "팀 보너스",
            CardBonusKind.Signature => "시그니쳐 보너스",
            CardBonusKind.GoldenGlove => "골든글러브 보너스",
            _ => throw new ArgumentException($"알 수 없는 카드 보너스: {kind}")
        };

        private static string GetCardName(CardBonusKind kind) => kind switch
        {
            CardBonusKind.Team => "내 구단 카드",
            CardBonusKind.Signature => "시그니쳐 카드",
            CardBonusKind.GoldenGlove => "골든글러브 카드",
            _ => throw new ArgumentException($"알 수 없는 카드 보너스: {kind}")
        };

        private static Color GetColor(CardBonusKind kind) => kind switch
        {
            CardBonusKind.Team => UiPalette.StateReserved,
            CardBonusKind.Signature => UiPalette.CardSignature,
            CardBonusKind.GoldenGlove => UiPalette.CardGoldenGlove,
            _ => throw new ArgumentException($"알 수 없는 카드 보너스: {kind}")
        };
    }
}
