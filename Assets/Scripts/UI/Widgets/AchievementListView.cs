using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 업적 목록. 받을 수 있는 단계 → 진행 중인 단계 → 이미 깬 단계 순으로 늘어놓는다.
/// 깬 단계는 업적마다 가장 마지막 것 하나만 남긴다. 줄은 화면에 보이는 만큼만 만들고 스크롤하면 돌려쓴다
/// </summary>
public class AchievementListView : UiWidgetBehaviour
{
    private const float RowGap = 12f;
    private const float RowPitch = AchievementRowView.RowHeight + RowGap;
    private const int NotBound = -1;

    [SerializeField] private ScrollRect _scroll;
    [SerializeField] private RectTransform _content;

    private readonly List<Entry> _entries = new List<Entry>();
    private readonly List<AchievementRowView> _rows = new List<AchievementRowView>();
    //줄마다 지금 보이는 항목 번호. _rows 와 같은 순서
    private readonly List<int> _boundEntries = new List<int>();
    private UnityAction<int> _onClaim;

    /// <summary>
    /// 목록을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static AchievementListView Bake(Transform parent)
    {
        AchievementListView list = CreateNode<AchievementListView>(parent, "List");

        list._scroll = UiBuilder.CreateVerticalScroll(list.Root, "Scroll", out list._content);
        UiBuilder.Stretch((RectTransform)list._scroll.transform, 0f, 0f, 0f, 0f);

        return list;
    }

    /// <summary>
    /// 받기를 누르면 업적 번호를 넘길 곳을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(UnityAction<int> onClaim)
    {
        _onClaim = onClaim;
        _scroll.onValueChanged.AddListener(_ => ShowVisibleRows());
    }

    /// <summary>
    /// 지금 기록으로 목록을 다시 짠다. 스크롤 자리는 그대로 둔다
    /// </summary>
    public void Refresh()
    {
        BuildEntries();
        _content.sizeDelta = new Vector2(0f, Mathf.Max(0f, _entries.Count * RowPitch - RowGap));
        EnsureRows();

        for (int i = 0; i < _boundEntries.Count; i++)
            _boundEntries[i] = NotBound;

        ShowVisibleRows();
    }

    /// <summary>
    /// 맨 위로 되돌린다
    /// </summary>
    public void ScrollToTop()
    {
        _scroll.StopMovement();
        _content.anchoredPosition = Vector2.zero;
        ShowVisibleRows();
    }

    //업적마다 도전 중인 단계 하나와 마지막으로 깬 단계 하나. 같은 상태 안에서는 표 순서를 지킨다
    private void BuildEntries()
    {
        AchievementManager achievements = AchievementManager.Instance;

        _entries.Clear();
        AddCurrentSteps(achievements, AchievementRowState.Claimable);
        AddCurrentSteps(achievements, AchievementRowState.InProgress);

        for (int i = 0; i < achievements.Series.Count; i++)
        {
            int claimedSteps = achievements.GetClaimedStepCount(i);

            if (claimedSteps > 0)
                _entries.Add(new Entry(i, claimedSteps - 1, AchievementRowState.Cleared));
        }
    }

    //도전 중인 단계 가운데 주어진 상태인 것만 더한다. 마지막 단계까지 받은 업적은 도전 중인 단계가 없다
    private void AddCurrentSteps(AchievementManager achievements, AchievementRowState state)
    {
        for (int i = 0; i < achievements.Series.Count; i++)
        {
            int step = achievements.GetClaimedStepCount(i);

            if (step >= achievements.Series[i].Steps.Count)
                continue;

            if (achievements.CanClaim(i) == (state == AchievementRowState.Claimable))
                _entries.Add(new Entry(i, step, state));
        }
    }

    //화면을 채우고 위아래로 걸치는 줄까지만 만든다
    private void EnsureRows()
    {
        int visibleCount = Mathf.CeilToInt(_scroll.viewport.rect.height / RowPitch) + 1;
        int needed = Mathf.Min(visibleCount, _entries.Count);

        while (_rows.Count < needed)
        {
            _rows.Add(AchievementRowView.Create(_content, OnClaimClicked));
            _boundEntries.Add(NotBound);
        }
    }

    //보이는 자리의 항목을 줄에 채운다. 이미 그 항목을 보이고 있는 줄은 건드리지 않는다
    private void ShowVisibleRows()
    {
        if (_rows.Count == 0)
            return;

        int last = Mathf.Max(0, _entries.Count - _rows.Count);
        int first = Mathf.Clamp(Mathf.FloorToInt(_content.anchoredPosition.y / RowPitch), 0, last);

        for (int i = first; i < first + _rows.Count; i++)
            ShowEntry(i % _rows.Count, i);
    }

    //줄 하나를 항목 자리로 옮기고 채운다. 항목이 줄보다 적으면 남는 줄은 끈다
    private void ShowEntry(int rowIndex, int entryIndex)
    {
        if (_boundEntries[rowIndex] == entryIndex)
            return;

        AchievementRowView row = _rows[rowIndex];
        bool used = entryIndex < _entries.Count;

        _boundEntries[rowIndex] = entryIndex;
        row.SetVisible(used);

        if (!used)
            return;

        Entry entry = _entries[entryIndex];
        AchievementSeries series = AchievementManager.Instance.Series[entry.SeriesIndex];

        UiBuilder.PlaceRow(row.Root, entryIndex * RowPitch, AchievementRowView.RowHeight);
        row.Fill(entry.SeriesIndex, series, entry.StepIndex, PlayRecordManager.Get(series.Record), entry.State);
    }

    //줄에서 누른 업적 번호를 넘긴다
    private void OnClaimClicked(int seriesIndex)
    {
        _onClaim?.Invoke(seriesIndex);
    }

    //목록 한 칸 — 어느 업적의 몇 번째 단계인지
    private readonly struct Entry
    {
        public readonly int SeriesIndex;
        public readonly int StepIndex;
        public readonly AchievementRowState State;

        public Entry(int seriesIndex, int stepIndex, AchievementRowState state)
        {
            SeriesIndex = seriesIndex;
            StepIndex = stepIndex;
            State = state;
        }
    }
}
