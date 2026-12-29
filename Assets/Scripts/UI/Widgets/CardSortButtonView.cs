using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 정렬 버튼 한 벌. 왼쪽은 기준(누르면 아래로 목록이 열린다), 오른쪽 화살표는 방향(누르면 바로 뒤집힌다)
/// </summary>
public class CardSortButtonView : UiWidgetBehaviour
{
    /// <summary>
    /// 한 벌 크기. 높이는 필터 버튼과 같다
    /// </summary>
    public const float ButtonWidth = KeyWidth + Gap + DirectionWidth;
    public const float ButtonHeight = CardFilterButtonView.ButtonHeight;

    private const float KeyWidth = 212f;
    private const float DirectionWidth = 80f;
    private const float Gap = 8f;
    private const float IconSize = 40f;
    private const float IconLeft = 24f;
    private const string IconSprite = "Common/icon_sort";
    private const string DirectionSprite = "Common/icon_sort_direction";

    /// <summary>
    /// 지금 정렬. 고르지 않았으면 그 목록의 기본 정렬
    /// </summary>
    public CardSortOrder CurrentOrder => _order ?? CardSortOrder.CreateDefault(_keys[0]);

    [SerializeField] private Button _keyButton;
    [SerializeField] private TextMeshProUGUI _keyLabel;
    [SerializeField] private Button _directionButton;
    [SerializeField] private RectTransform _directionIcon;
    //고를 수 있는 기준. 맨 앞이 기본 정렬이다
    [SerializeField] private CardSortKey[] _keys;

    private CardSortOrder? _order;
    private Action _onChanged;
    private CardSortMenuView _menu;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점). keys 의 맨 앞이 기본 정렬
    /// </summary>
    public static CardSortButtonView Bake(Transform parent, CardSortKey[] keys)
    {
        CardSortButtonView view = CreateNode<CardSortButtonView>(parent, "CardSortButton");

        view._keys = keys;
        view.BuildWidget();

        return view;
    }

    /// <summary>
    /// 정렬 기준 이름
    /// </summary>
    public static string GetLabel(CardSortKey key)
    {
        return key switch
        {
            CardSortKey.Acquired => "획득순",
            CardSortKey.Ovr => "OVR순",
            CardSortKey.Grade => "등급순",
            CardSortKey.Enhance => "강화순",
            CardSortKey.Train => "훈련순",
            CardSortKey.Year => "연도순",
            CardSortKey.Team => "팀순",
            CardSortKey.Name => "이름순",
            _ => throw new ArgumentException($"알 수 없는 정렬 기준: {key}")
        };
    }

    /// <summary>
    /// 정렬이 바뀔 때 호출할 동작
    /// </summary>
    public void SetChangedHandler(Action onChanged)
    {
        _onChanged = onChanged;
    }

    /// <summary>
    /// 기본 정렬로 되돌리고 열린 목록을 닫는다 (화면을 떠날 때)
    /// </summary>
    public void ResetOrder()
    {
        _order = null;
        CloseMenu();
        RefreshLabel();
    }

    /// <summary>
    /// 열린 기준 목록을 닫는다. 열려 있었으면 true (뒤로가기)
    /// </summary>
    public bool CloseMenu()
    {
        if (_menu == null || !_menu.gameObject.activeSelf)
            return false;

        _menu.Close();

        return true;
    }

    protected override void BindEvents()
    {
        Bind(_keyButton, OpenMenu);
        Bind(_directionButton, ReverseDirection);
    }

    //기준 버튼(막대 아이콘 + 이름)과 방향 버튼(화살표)
    private void BuildWidget()
    {
        UiBuilder.Place(Root, 0f, 0f, ButtonWidth, ButtonHeight);

        _keyButton = UiBuilder.CreateButton(Root, "SortKeyButton", string.Empty, 32f, false, OpenMenu, out _keyLabel);
        UiBuilder.Place((RectTransform)_keyButton.transform, 0f, 0f, KeyWidth, ButtonHeight);
        _keyLabel.rectTransform.offsetMin = new Vector2(IconLeft + IconSize, 0f);

        Image icon = UiBuilder.CreateImage(_keyButton.transform, "Icon", UiPalette.Text1, IconSprite);
        UiBuilder.Place(icon.rectTransform, IconLeft, (ButtonHeight - IconSize) * 0.5f, IconSize, IconSize);

        _directionButton = UiBuilder.CreateButton(Root, "SortDirectionButton", string.Empty, 32f, false, ReverseDirection);
        UiBuilder.Place((RectTransform)_directionButton.transform, KeyWidth + Gap, 0f, DirectionWidth, ButtonHeight);

        Image direction = UiBuilder.CreateImage(_directionButton.transform, "Icon", UiPalette.Text1, DirectionSprite);
        _directionIcon = UiBuilder.CenterPivot(UiBuilder.Place(direction.rectTransform, (DirectionWidth - IconSize) * 0.5f,
            (ButtonHeight - IconSize) * 0.5f, IconSize, IconSize));

        RefreshLabel();
    }

    //목록은 처음 열 때 화면 맨 위에 만들고 버튼 바로 아래에 편다
    private void OpenMenu()
    {
        if (_menu == null)
        {
            UiScreenBehaviour screen = GetComponentInParent<UiScreenBehaviour>();

            _menu = CardSortMenuView.Create(screen != null ? screen.Root : Root.parent, _keys, SelectKey);
        }

        _menu.Open(Root, CurrentOrder.Key);
    }

    //다른 기준을 고르면 그 기준의 기본 방향부터
    private void SelectKey(CardSortKey key)
    {
        if (key != CurrentOrder.Key)
            Apply(CardSortOrder.CreateDefault(key));
    }

    //화살표. 기준은 그대로 두고 방향만 뒤집는다
    private void ReverseDirection()
    {
        Apply(CurrentOrder.Reversed());
    }

    //새 정렬을 버튼에 보이고 목록에 알린다
    private void Apply(CardSortOrder order)
    {
        _order = order;
        RefreshLabel();
        _onChanged?.Invoke();
    }

    //화살표는 높은 것부터면 아래, 낮은 것부터면 위를 본다
    private void RefreshLabel()
    {
        CardSortOrder order = CurrentOrder;

        _keyLabel.text = GetLabel(order.Key);
        _directionIcon.localScale = new Vector3(1f, order.IsDescending ? 1f : -1f, 1f);
    }
}
