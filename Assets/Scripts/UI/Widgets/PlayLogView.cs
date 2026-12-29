using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 타석·도루 결과가 한 줄씩 흐르는 중계 영역 (명세 1-5 · 6-4). 이닝이 바뀌면 구분 헤더를 스스로 끼워 넣는다.
/// 줄 내용은 목록으로 들고, 뷰포트에 걸친 줄만 줄 칸 몇 개를 돌려 그린다
/// </summary>
public class PlayLogView : UiWidgetBehaviour
{
    private const float RowHeight = 68f;
    private const float HeaderHeight = 56f;
    private const float RowGap = 4f;
    //베이크 때 만들어 둘 줄 칸 수. 20:9 화면(뷰포트 약 1600)을 가장 낮은 줄로 채우고 위아래 여유까지 담는다
    private const int BakedSlotCount = 32;
    //뷰포트 위아래로 더 그려 둘 줄 수. 빠르게 끌어도 빈 칸이 비치지 않게 한다
    private const int BufferRows = 2;
    //맨 아래에서 이만큼(px, 줄 반 개) 넘게 올라가면 사용자가 위로 올린 것으로 보고 최신 따라가기를 푼다
    private const float ScrolledUpDistance = 40f;
    //줄 칸이 아무 항목도 그리지 않는 상태
    private const int NoEntry = -1;
    //등장 연출을 붙일 새 항목이 없을 때 넘기는 값 (스크롤로 다시 그릴 때)
    private const int NoNewEntry = int.MaxValue;

    [SerializeField] private ScrollRect _scroll;
    [SerializeField] private RectTransform _content;
    [SerializeField] private Button _jumpToLatestButton;
    [SerializeField] private List<PlayLogRowView> _slots = new List<PlayLogRowView>(BakedSlotCount);

    //한 경기의 중계 줄 내용. 줄 칸은 이 중 뷰포트에 걸친 것만 비춘다
    private readonly List<PlayLogEntry> _entries = new List<PlayLogEntry>(128);
    //줄 칸마다 지금 그리고 있는 항목 번호
    private readonly List<int> _slotEntryIndices = new List<int>(BakedSlotCount);

    private string _awayTeamName = string.Empty;
    private string _homeTeamName = string.Empty;
    //지금 반 이닝의 이닝 칩 글자. 같은 반 이닝의 줄은 문자열 하나를 같이 쓴다
    private string _inningChipText = string.Empty;
    private float _contentHeight;
    private int _lastInning;
    private bool _lastIsTopInning;
    private bool _hasLastInning;
    private bool _autoScroll = true;

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static PlayLogView Bake(Transform parent)
    {
        PlayLogView view = CreateNode<PlayLogView>(parent, "PlayLog");

        view.BuildWidget();

        return view;
    }

    /// <summary>
    /// 이닝 헤더에 쓸 팀 이름. 경기 시작 시 한 번 넣는다
    /// </summary>
    public void SetTeams(string awayTeamName, string homeTeamName)
    {
        _awayTeamName = awayTeamName;
        _homeTeamName = homeTeamName;
    }

    /// <summary>
    /// 모든 줄을 비운다 (다음 경기 재사용)
    /// </summary>
    public void Clear()
    {
        SyncSlotIndices();

        for (int slot = 0; slot < _slots.Count; slot++)
            HideSlot(slot);

        _entries.Clear();
        _contentHeight = 0f;
        _inningChipText = string.Empty;
        _hasLastInning = false;
        _autoScroll = true;

        _jumpToLatestButton.gameObject.SetActive(false);
        _scroll.StopMovement();
        _content.sizeDelta = new Vector2(0f, 0f);
        _content.anchoredPosition = new Vector2(0f, 0f);
    }

    /// <summary>
    /// 타석 로그 1건을 추가한다. 이닝이 바뀌면 구분 헤더가 먼저 들어간다
    /// </summary>
    public void AppendBatterLog(SimulationBatterLog log)
    {
        if (log == null)
            return;

        int firstNewEntry = _entries.Count;

        EnsureInningHeader(log.Inning, log.IsTopInning);
        AddEntry(PlayLogEntryKind.Batter, PlayLogTextProvider.BuildBatterSentence(log),
            PlayLogTextProvider.GetOutcomeColor(log.Outcome), log.RunsScored,
            log.Outcome == BatterOutcome.HomeRun, RowHeight);
        ShowNewEntries(firstNewEntry);
    }

    /// <summary>
    /// 도루 로그 1건을 추가한다 (타석 로그보다 먼저 들어온다)
    /// </summary>
    public void AppendStealLog(SimulationStealLog log)
    {
        if (log == null)
            return;

        int firstNewEntry = _entries.Count;

        EnsureInningHeader(log.Inning, log.IsTopInning);
        AddEntry(PlayLogEntryKind.Steal, PlayLogTextProvider.BuildStealSentence(log),
            PlayLogTextProvider.GetStealColor(log), 0, log.IsSuccess, RowHeight);
        ShowNewEntries(firstNewEntry);
    }

    protected override void BindEvents()
    {
        Bind(_jumpToLatestButton, JumpToLatest);
        _scroll.onValueChanged.AddListener(OnScrolled);
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget()
    {
        Image background = BroadcastPanel.Create(Root, "Background");
        UiBuilder.Stretch(background.rectTransform, 0f, 0f, 0f, 0f);

        TextMeshProUGUI header = UiBuilder.CreateText(Root, "Header", 30f, UiPalette.Text2);
        UiBuilder.Place(header.rectTransform, 28f, 12f, 200f, 40f);
        header.text = "중계";
        header.fontStyle = FontStyles.Bold;

        _scroll = UiBuilder.CreateVerticalScroll(Root, "LogScroll", out _content);
        UiBuilder.Stretch(_scroll.GetComponent<RectTransform>(), 12f, 58f, 12f, 12f);
        _scroll.onValueChanged.AddListener(OnScrolled);

        _jumpToLatestButton = UiBuilder.CreateButton(Root, "JumpToLatest", "최신으로", 28f, false, JumpToLatest);
        BroadcastPanel.ApplyButtonStyle(_jumpToLatestButton, false);

        RectTransform jumpRect = _jumpToLatestButton.GetComponent<RectTransform>();

        jumpRect.anchorMin = new Vector2(1f, 0f);
        jumpRect.anchorMax = new Vector2(1f, 0f);
        jumpRect.pivot = new Vector2(1f, 0f);
        jumpRect.anchoredPosition = new Vector2(-24f, 24f);
        jumpRect.sizeDelta = new Vector2(200f, 64f);
        _jumpToLatestButton.gameObject.SetActive(false);

        for (int i = 0; i < BakedSlotCount; i++)
            _slots.Add(PlayLogRowView.Bake(_content));
    }

    //이닝·공수가 바뀌는 지점에 구분 헤더를 넣는다. 이닝 칩 글자도 이때 한 번만 만든다
    private void EnsureInningHeader(int inning, bool isTopInning)
    {
        if (_hasLastInning && _lastInning == inning && _lastIsTopInning == isTopInning)
            return;

        _lastInning = inning;
        _lastIsTopInning = isTopInning;
        _hasLastInning = true;
        _inningChipText = PlayLogTextProvider.GetInningChipText(inning, isTopInning);

        string attackTeam = isTopInning ? _awayTeamName : _homeTeamName;

        AddEntry(PlayLogEntryKind.InningHeader,
            PlayLogTextProvider.BuildInningHeader(inning, isTopInning, attackTeam),
            UiPalette.Text1, 0, false, HeaderHeight, attackTeam);
    }

    //항목 하나를 맨 아래에 쌓고 내용 높이를 늘린다
    private void AddEntry(PlayLogEntryKind kind, string sentence, Color sentenceColor, int runsScored,
        bool isHighlight, float height, string attackTeamName = "")
    {
        _entries.Add(new PlayLogEntry(kind, _inningChipText, sentence, sentenceColor, attackTeamName,
            runsScored, isHighlight, _contentHeight, height));

        _contentHeight += height + RowGap;
        _content.sizeDelta = new Vector2(0f, _contentHeight);
    }

    //방금 쌓은 항목을 보여 준다. 최신을 따라가는 중이면 맨 아래로 내린다
    private void ShowNewEntries(int firstNewEntry)
    {
        if (_autoScroll)
            _scroll.verticalNormalizedPosition = 0f;

        RefreshVisibleRows(firstNewEntry);
    }

    //사용자가 위로 올리면 최신 따라가기를 멈추고 "최신으로" 버튼을 띄운다
    private void OnScrolled(Vector2 position)
    {
        if (_entries.Count == 0)
            return;

        bool scrolledUp = GetDistanceFromBottom() > ScrolledUpDistance;

        if (scrolledUp == _autoScroll)
        {
            _autoScroll = !scrolledUp;
            _jumpToLatestButton.gameObject.SetActive(scrolledUp);
        }

        RefreshVisibleRows(NoNewEntry);
    }

    //맨 아래에서 올라간 거리. 정규화 위치는 내용이 뷰포트보다 짧으면 소수점 오차만으로 1(맨 위)이 돼서 거리로 판정한다
    private float GetDistanceFromBottom()
    {
        float scrollRange = _contentHeight - _scroll.viewport.rect.height;

        return scrollRange - _content.anchoredPosition.y;
    }

    //"최신으로" 버튼. 맨 아래로 내리고 따라가기를 다시 켠다
    private void JumpToLatest()
    {
        _autoScroll = true;
        _jumpToLatestButton.gameObject.SetActive(false);
        _scroll.verticalNormalizedPosition = 0f;
        RefreshVisibleRows(NoNewEntry);
    }

    //뷰포트에 걸친 항목만 줄 칸에 그린다. 항목 e 는 늘 (e % 칸 수) 번 칸이 맡아 이미 그린 칸은 건드리지 않는다
    private void RefreshVisibleRows(int firstNewEntry)
    {
        float viewHeight = _scroll.viewport.rect.height;

        if (_entries.Count == 0 || viewHeight <= 0f)
            return;

        float scrollTop = Mathf.Max(0f, _content.anchoredPosition.y);
        int first = Mathf.Max(0, FindEntryAt(scrollTop) - BufferRows);
        int last = Mathf.Min(_entries.Count - 1, FindEntryAt(scrollTop + viewHeight) + BufferRows);

        EnsureSlotCount(last - first + 1);

        int slotCount = _slots.Count;

        for (int slot = 0; slot < slotCount; slot++)
        {
            int entryIndex = first + (slot - first % slotCount + slotCount) % slotCount;

            if (entryIndex > last)
            {
                HideSlot(slot);
                continue;
            }

            if (_slotEntryIndices[slot] == entryIndex)
                continue;

            _slotEntryIndices[slot] = entryIndex;
            _slots[slot].Show(_entries[entryIndex], entryIndex >= firstNewEntry);
        }
    }

    //y 위치에 걸친 항목 번호. 항목은 위에서부터 차례로 쌓이므로 이진 탐색한다
    private int FindEntryAt(float y)
    {
        int low = 0;
        int high = _entries.Count - 1;

        while (low < high)
        {
            int mid = (low + high + 1) / 2;

            if (_entries[mid].Top <= y)
                low = mid;
            else
                high = mid - 1;
        }

        return low;
    }

    //필요한 줄 칸 수를 맞춘다. 베이크한 칸보다 화면이 길면 그때 더 만든다
    private void EnsureSlotCount(int needed)
    {
        while (_slots.Count < needed)
            _slots.Add(PlayLogRowView.Bake(_content));

        SyncSlotIndices();
    }

    //줄 칸 번호표를 줄 칸 수에 맞춘다. 새 칸은 아무것도 그리지 않은 상태다
    private void SyncSlotIndices()
    {
        while (_slotEntryIndices.Count < _slots.Count)
            _slotEntryIndices.Add(NoEntry);
    }

    //줄 칸 하나를 비운다
    private void HideSlot(int slot)
    {
        if (_slotEntryIndices[slot] == NoEntry)
            return;

        _slotEntryIndices[slot] = NoEntry;
        _slots[slot].Hide();
    }
}
