using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 시작 시그니쳐 선택 화면. 팀을 고른 뒤 그 팀 후보 카드(최대 3장) 중 1장을 고르면 새 게임이 시작된다.
/// 후보는 함께 부드럽게 떠오르고, 고른 카드는 가운데 크게 올라가고 나머지는 그 아래로 작게 내려간다. 다시 고르면 두 카드가 자리를 맞바꾼다
/// </summary>
public class StartingSignatureScreen : UiScreenBehaviour
{
    private const float CardGap = 18f;
    private const float CardRowOffsetY = 80f;
    private const float BottomInset = 60f;
    private const float BottomButtonHeight = 128f;
    private const float SideMargin = 40f;
    //고른 뒤 배치: 고른 카드 폭 · 나머지 카드 배율 · 위아래 간격 · 나머지끼리의 간격
    private const float SelectedWidth = 640f;
    private const float RestScale = 0.68f;
    private const float RestTopGap = 60f;
    private const float RestSideGap = 64f;
    private const float MoveSeconds = 0.55f;
    //등장: 모두 함께 이만큼 아래에서 떠오르며 제 크기로 커진다. 또렷해지는 것은 앞쪽 구간에서 끝낸다
    private const float EnterSeconds = 0.7f;
    private const float EnterRise = 70f;
    private const float EnterStartScale = 0.92f;
    private const float EnterFadeRatio = 0.6f;
    //두 버튼 경계 (화면 폭 비율). 왼쪽이 팀 다시 고르기, 오른쪽이 시작
    private const float ButtonSplit = 0.38f;

    [SerializeField] private TextMeshProUGUI _guideText;
    [SerializeField] private RectTransform _cardRow;
    [SerializeField] private Button _backButton;
    [SerializeField] private Button _confirmButton;

    private Action<string, int> _onConfirm;
    private Action _onBack;
    private readonly List<int> _candidateCardIds = new List<int>(StartingSignatureTable.CandidateSlotCount);
    //화면이 보이는 동안만 공용 풀에서 빌려 온 칸
    private readonly List<CardCellView> _cells = new List<CardCellView>(StartingSignatureTable.CandidateSlotCount);
    //칸마다 도는 등장 · 이동 연출과, 고른 뒤 배치에서 그 칸이 선 자리 (0 = 가운데 큰 자리, 1 부터 아래 왼쪽부터)
    private readonly List<UiTween> _motions = new List<UiTween>(StartingSignatureTable.CandidateSlotCount);
    private readonly List<int> _slots = new List<int>(StartingSignatureTable.CandidateSlotCount);
    private string _teamName;
    private int _selectedIndex = -1;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. onConfirm 은 (팀, 고른 cardId), onBack 은 팀 다시 고르기
    /// </summary>
    public void Initialize(Action<string, int> onConfirm, Action onBack)
    {
        _onConfirm = onConfirm;
        _onBack = onBack;
    }

    /// <summary>
    /// 고른 팀과 후보 카드를 넘긴다. 화면을 띄우기 전에 호출한다
    /// </summary>
    public void SetCandidates(string teamName, IReadOnlyList<int> candidateCardIds)
    {
        _teamName = teamName;
        _candidateCardIds.Clear();

        if (candidateCardIds == null)
            return;

        for (int i = 0; i < candidateCardIds.Count && i < StartingSignatureTable.CandidateSlotCount; i++)
            _candidateCardIds.Add(candidateCardIds[i]);
    }

    protected override void BindEvents()
    {
        Bind(_backButton, OnBackClicked);
        Bind(_confirmButton, OnConfirmClicked);
    }

    protected override void Build()
    {
        TextMeshProUGUI title = UiBuilder.CreateText(Root, "Title", 56f, UiPalette.Text1);
        UiBuilder.Place(title.rectTransform, 40f, 60f, 800f, 70f);
        title.text = "시작 시그니쳐";

        _guideText = UiBuilder.CreateText(Root, "Guide", 32f, UiPalette.Text3);
        UiBuilder.Place(_guideText.rectTransform, 40f, 140f, 1000f, 44f);

        _cardRow = UiBuilder.CreateRect(Root, "CardRow");
        PlaceCentered(_cardRow, 0f, CardCellView.CellHeight);

        _backButton = UiBuilder.CreateButton(Root, "BackButton", "팀 다시 고르기", 36f, false, OnBackClicked);
        PlaceBottomButton(_backButton, 0f, ButtonSplit);

        _confirmButton = UiBuilder.CreateButton(Root, "ConfirmButton", "이 카드로 시작", 42f, true, OnConfirmClicked);
        PlaceBottomButton(_confirmButton, ButtonSplit, 1f);
    }

    protected override void OnShown()
    {
        RentCells();

        _selectedIndex = _candidateCardIds.Count == 1 ? 0 : -1;
        _guideText.text = $"{_teamName} 시그니쳐 {_candidateCardIds.Count}장 중 1장을 받습니다";
        _confirmButton.interactable = _selectedIndex >= 0;

        StartCoroutine(EnterAfterLoading());
    }

    protected override void OnHidden()
    {
        foreach (UiTween motion in _motions)
            UiAnimator.Cancel(motion);

        foreach (CardCellView cell in _cells)
            CardCellPool.Return(cell);

        _motions.Clear();
        _slots.Clear();
        _cells.Clear();
        _selectedIndex = -1;
    }

    //그릴 수 없는 후보를 빼고, 남은 수만큼 칸을 빌린다 (칸 순서 = 후보 순서). 커질 때 끊기지 않게 원본 사진을 미리 올려 둔다
    private void RentCells()
    {
        _candidateCardIds.RemoveAll(cardId => !CardDisplayInfo.TryCreateFromMaster(cardId, out _));

        for (int i = 0; i < _candidateCardIds.Count; i++)
        {
            CardDisplayInfo.TryCreateFromMaster(_candidateCardIds[i], out CardDisplayInfo info);

            int index = i;
            CardCellView cell = CardCellPool.Rent(_cardRow);

            cell.SetCard(info);
            cell.SetCheckStyle(false);
            cell.SetLongPressHandler(null);
            cell.SetClickHandler(_ => OnCardClicked(index));
            cell.SetDisplayWidth(CardCellView.CellWidth);
            PlayerPhotoProvider.Get(info.PhotoKey, false);

            _cells.Add(cell);
            _motions.Add(null);
            _slots.Add(i);
        }
    }

    //카드를 누르면 그 카드를 고른다. 등장이 덜 끝났으면 남은 카드는 바로 제자리로 간다
    private void OnCardClicked(int index)
    {
        if (index < 0 || index >= _cells.Count || index == _selectedIndex)
            return;

        if (_selectedIndex < 0)
            AssignFirstSlots(index);
        else
            (_slots[index], _slots[_selectedIndex]) = (_slots[_selectedIndex], _slots[index]);

        _selectedIndex = index;
        _confirmButton.interactable = true;
        _cells[index].Root.SetAsLastSibling();

        for (int i = 0; i < _cells.Count; i++)
            PlayMove(i);
    }

    //처음 고르면 그 카드가 큰 자리, 나머지는 왼쪽부터 차례로 아래 자리
    private void AssignFirstSlots(int selectedIndex)
    {
        int nextSlot = 1;

        for (int i = 0; i < _slots.Count; i++)
            _slots[i] = i == selectedIndex ? 0 : nextSlot++;
    }

    //카드를 투명하게 깔아 두고 두 프레임 뒤에 함께 등장시킨다. 사진을 읽는 긴 첫 프레임이 연출 시간을 먹어 앞부분이 건너뛰는 것을 막는다
    private IEnumerator EnterAfterLoading()
    {
        for (int i = 0; i < _cells.Count; i++)
        {
            Pose2D pose = GetPose(i);

            _cells[i].SetAlpha(0f);
            _cells[i].SetCenterPose(pose.Center, pose.Scale);
            _cells[i].SetDisplayWidth(pose.Scale * CardCellView.CellWidth);
            _cells[i].SetVisible(true);
        }

        yield return null;
        yield return null;

        for (int i = 0; i < _cells.Count; i++)
        {
            if (_motions[i] == null)
                PlayEnter(i);
        }
    }

    //살짝 아래에서 떠오르며 커지고 또렷해진다. 모든 카드가 같은 박자로 움직인다
    private void PlayEnter(int index)
    {
        CardCellView cell = _cells[index];
        Pose2D pose = GetPose(index);

        _motions[index] = UiAnimator.Play(EnterSeconds, t =>
        {
            cell.SetAlpha(Mathf.Clamp01(t / EnterFadeRatio));
            cell.SetCenterPose(pose.Center + new Vector2(0f, -EnterRise * (1f - t)), pose.Scale * Mathf.Lerp(EnterStartScale, 1f, t));
        }, null, UiEase.OutCubic);
    }

    //지금 자리 · 크기에서 새 자리까지 부드럽게 옮긴다. 작아지는 카드는 다 줄어든 뒤 썸네일로 돌아간다
    private void PlayMove(int index)
    {
        CardCellView cell = _cells[index];
        Pose2D target = GetPose(index);
        Vector2 fromCenter = cell.Root.anchoredPosition;
        float fromScale = cell.Root.localScale.x;
        float targetWidth = target.Scale * CardCellView.CellWidth;

        UiAnimator.Cancel(_motions[index]);
        cell.SetAlpha(1f);

        if (target.Scale > fromScale)
            cell.SetDisplayWidth(targetWidth);

        _motions[index] = UiAnimator.Play(MoveSeconds, t => cell.SetCenterPose(Vector2.LerpUnclamped(fromCenter, target.Center, t),
            Mathf.LerpUnclamped(fromScale, target.Scale, t)), () => cell.SetDisplayWidth(targetWidth), UiEase.InOutSine);
    }

    //지금 배치에서 칸이 설 자리. 고르기 전에는 가운데 한 줄, 고른 뒤에는 위에 큰 한 장과 아래 나머지 한 줄
    private Pose2D GetPose(int index)
    {
        if (_selectedIndex < 0)
            return new Pose2D(new Vector2(GetRowOffset(index, _cells.Count, CardCellView.CellWidth + CardGap), CardRowOffsetY), 1f);

        float selectedScale = SelectedWidth / CardCellView.CellWidth;
        float selectedHeight = CardCellView.CellHeight * selectedScale;
        float restHeight = CardCellView.CellHeight * RestScale;
        int restCount = _cells.Count - 1;
        float groupHeight = restCount > 0 ? selectedHeight + RestTopGap + restHeight : selectedHeight;
        float groupTop = groupHeight * 0.5f;

        if (_slots[index] == 0)
            return new Pose2D(new Vector2(0f, groupTop - selectedHeight * 0.5f), selectedScale);

        return new Pose2D(new Vector2(GetRowOffset(_slots[index] - 1, restCount, CardCellView.CellWidth * RestScale + RestSideGap),
            groupTop - groupHeight + restHeight * 0.5f), RestScale);
    }

    //count 장을 step 간격으로 가운데 정렬했을 때 order 번째의 가로 자리
    private static float GetRowOffset(int order, int count, float step)
    {
        return (order - (count - 1) * 0.5f) * step;
    }

    //팀 다시 고르기
    private void OnBackClicked()
    {
        _onBack?.Invoke();
    }

    //이 카드로 시작
    private void OnConfirmClicked()
    {
        if (_selectedIndex < 0 || _selectedIndex >= _candidateCardIds.Count)
            return;

        _onConfirm?.Invoke(_teamName, _candidateCardIds[_selectedIndex]);
    }

    //화면 세로 가운데를 기준으로 가로 가득 놓는다. 긴 기기에서도 카드 줄이 가운데에 머문다
    private static void PlaceCentered(RectTransform rect, float offsetY, float height)
    {
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, offsetY);
        rect.sizeDelta = new Vector2(0f, height);
    }

    //아래 버튼 줄. 가운데 경계 쪽은 좁게 띄운다
    private static void PlaceBottomButton(Button button, float anchorLeft, float anchorRight)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        float leftInset = anchorLeft > 0f ? 12f : SideMargin;
        float rightInset = anchorRight < 1f ? 12f : SideMargin;

        rect.anchorMin = new Vector2(anchorLeft, 0f);
        rect.anchorMax = new Vector2(anchorRight, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.offsetMin = new Vector2(leftInset, BottomInset);
        rect.offsetMax = new Vector2(-rightInset, BottomInset + BottomButtonHeight);
    }

    //칸 하나가 설 자리(카드 줄 가운데 기준)와 규격 대비 배율
    private readonly struct Pose2D
    {
        public readonly Vector2 Center;
        public readonly float Scale;

        public Pose2D(Vector2 center, float scale)
        {
            Center = center;
            Scale = scale;
        }
    }
}
