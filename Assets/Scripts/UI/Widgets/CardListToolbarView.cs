using System;
using UnityEngine;

/// <summary>
/// 카드 목록 위 오른쪽에 붙는 정렬 · 필터 버튼 묶음. 카드 목록이 있는 화면은 모두 이것 하나로 조건을 받는다
/// </summary>
public class CardListToolbarView : UiWidgetBehaviour
{
    /// <summary>
    /// 묶음 크기
    /// </summary>
    public const float Width = CardSortButtonView.ButtonWidth + Gap + CardFilterButtonView.ButtonWidth;
    public const float Height = CardFilterButtonView.ButtonHeight;

    //정렬 묶음과 필터 사이. 정렬 버튼 두 개 사이보다 넓게 띄워 따로 읽히게 한다
    private const float Gap = 20f;

    /// <summary>
    /// 지금 적용된 필터 · 정렬
    /// </summary>
    public CardFilter CurrentFilter => _filterButton.CurrentFilter;
    public CardSortOrder CurrentOrder => _sortButton.CurrentOrder;

    [SerializeField] private CardSortButtonView _sortButton;
    [SerializeField] private CardFilterButtonView _filterButton;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점). sections 는 필터 창에 넣을 항목, sortKeys 는 정렬 기준(맨 앞이 기본)
    /// </summary>
    public static CardListToolbarView Bake(Transform parent, CardFilterSections sections, CardSortKey[] sortKeys)
    {
        CardListToolbarView view = CreateNode<CardListToolbarView>(parent, "CardListToolbar");

        UiBuilder.Place(view.Root, 0f, 0f, Width, Height);

        view._sortButton = CardSortButtonView.Bake(view.Root, sortKeys);
        view._filterButton = CardFilterButtonView.Bake(view.Root, sections);
        UiBuilder.Place(view._filterButton.Root, CardSortButtonView.ButtonWidth + Gap, 0f,
            CardFilterButtonView.ButtonWidth, CardFilterButtonView.ButtonHeight);

        return view;
    }

    /// <summary>
    /// 정렬이나 필터가 바뀔 때 호출할 동작
    /// </summary>
    public void SetChangedHandler(Action onChanged)
    {
        _sortButton.SetChangedHandler(onChanged);
        _filterButton.SetChangedHandler(onChanged);
    }

    /// <summary>
    /// 기본 정렬 · 필터 없음으로 되돌리고 열린 창을 닫는다 (화면을 떠날 때)
    /// </summary>
    public void ResetConditions()
    {
        _sortButton.ResetOrder();
        _filterButton.ResetFilter();
    }

    /// <summary>
    /// 열린 정렬 목록이나 필터 창을 닫는다. 열려 있었으면 true (뒤로가기)
    /// </summary>
    public bool ClosePanel()
    {
        return _sortButton.CloseMenu() || _filterButton.ClosePanel();
    }
}
