using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 경기 전 화면 타순 한 줄의 한 팀 쪽. 가운데 타순 숫자에서 바깥으로 포지션 · 얼굴 사진 · 이름 '연도 · 별 · OVR.
/// 원정(왼쪽)은 홈을 거울처럼 뒤집은 모양이다. 누르면 그 선수의 카드를 넘긴다
/// </summary>
public class MatchLineupRowView : UiWidgetBehaviour
{
    private const int MaxStars = 5;
    private const float StarSize = 22f;
    private const float StarGap = 3f;
    private const float FaceWidth = 74f;
    private const float FaceHeight = 92f;
    //가운데 타순 숫자 쪽 끝에서 잰 자리
    private const float PositionInset = 4f;
    private const float FaceInset = 64f;
    private const float NameInset = 154f;
    private const float OvrWidth = 92f;
    private const float OvrMargin = 20f;

    [SerializeField] private bool _mirrored;
    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _positionText;
    [SerializeField] private PlayerFaceView _face;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _ovrText;
    [SerializeField] private RectTransform _starRow;
    [SerializeField] private Image[] _stars = new Image[MaxStars];

    private Action<int, bool> _onSelected;
    private int _snapshotId = SimulationContext.NoHitter;
    private bool _isPlayerCard;

    /// <summary>
    /// 위젯을 조립한다. mirrored 면 오른쪽 끝(가운데 숫자 쪽)에서 왼쪽으로 늘어놓는다 (프리팹 베이크 시점)
    /// </summary>
    public static MatchLineupRowView Bake(Transform parent, string name, float width, bool mirrored)
    {
        MatchLineupRowView view = CreateNode<MatchLineupRowView>(parent, name);

        view._mirrored = mirrored;
        view.BuildWidget(width);

        return view;
    }

    /// <summary>
    /// 줄을 눌렀을 때의 동작 (선수 번호 · 내 카드인지)
    /// </summary>
    public void SetSelectHandler(Action<int, bool> onSelected)
    {
        _onSelected = onSelected;
    }

    /// <summary>
    /// 타자 1명. 내 카드만 별 · 카드 종류 색 OVR 을 보여 준다
    /// </summary>
    public void SetHitter(HitterSnapshot snapshot, bool isPlayerCard)
    {
        _snapshotId = snapshot.InstanceId;
        _isPlayerCard = isPlayerCard;
        _button.interactable = true;
        _positionText.text = snapshot.Position;
        _nameText.text = PlayerLabelFormat.NameWithSmallYear(snapshot.Name, snapshot.Year);
        _ovrText.text = NumberTexts.Get(snapshot.OVR);
        _ovrText.color = UiPalette.Text1;
        HideStars();

        if (!CardDisplayInfo.TryCreateForSnapshot(snapshot.InstanceId, isPlayerCard, out CardDisplayInfo info))
        {
            _face.SetEmpty();
            return;
        }

        _face.SetCard(info);

        if (isPlayerCard)
            ShowCardGrade(info);
    }

    /// <summary>
    /// 타순이 비었을 때
    /// </summary>
    public void SetEmpty()
    {
        _snapshotId = SimulationContext.NoHitter;
        _button.interactable = false;
        _positionText.text = string.Empty;
        _nameText.text = "—";
        _ovrText.text = string.Empty;
        _face.SetEmpty();
        HideStars();
    }

    protected override void BindEvents()
    {
        Bind(_button, OnClicked);
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget(float width)
    {
        Image touchArea = UiBuilder.CreateImage(Root, "TouchArea", Color.clear);
        UiBuilder.Stretch(touchArea.rectTransform, 0f, 0f, 0f, 0f);
        touchArea.raycastTarget = true;

        _button = gameObject.AddComponent<Button>();
        _button.targetGraphic = touchArea;
        _button.transition = Selectable.Transition.None;
        _button.onClick.AddListener(OnClicked);
        gameObject.AddComponent<UiPressFeedback>();

        TextAlignmentOptions inner = _mirrored ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.MidlineLeft;
        TextAlignmentOptions outer = _mirrored ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.MidlineRight;

        _positionText = UiBuilder.CreateText(Root, "Position", 26f, UiPalette.Text2, TextAlignmentOptions.Center);
        PlaceFromCenter(_positionText.rectTransform, PositionInset, 0f, 56f, 36f);

        _face = PlayerFaceView.Bake(Root, FaceWidth, FaceHeight);
        PlaceFromCenter(_face.Root, FaceInset, 0f, FaceWidth, FaceHeight);

        float nameWidth = width - NameInset - OvrWidth - OvrMargin;

        _nameText = UiBuilder.CreateText(Root, "Name", 34f, UiPalette.Text1, inner);
        PlaceFromCenter(_nameText.rectTransform, NameInset, 12f, nameWidth, 44f);
        _nameText.overflowMode = TextOverflowModes.Ellipsis;

        _starRow = UiBuilder.CreateRect(Root, "Stars");
        PlaceFromCenter(_starRow, NameInset, -22f, MaxStars * (StarSize + StarGap) - StarGap, StarSize);

        for (int i = 0; i < MaxStars; i++)
        {
            float x = i * (StarSize + StarGap);

            _stars[i] = UiBuilder.CreateImage(_starRow, "Star", UiPalette.CardNormal, UiSprites.IconStar);

            if (_mirrored)
                UiBuilder.PlaceRight(_stars[i].rectTransform, x, 0f, StarSize, StarSize);
            else
                UiBuilder.Place(_stars[i].rectTransform, x, 0f, StarSize, StarSize);

            _stars[i].gameObject.SetActive(false);
        }

        _ovrText = BroadcastPanel.CreateNumber(Root, "Ovr", 46f, UiPalette.Text1, outer);
        PlaceFromCenter(_ovrText.rectTransform, width - OvrMargin - OvrWidth, 0f, OvrWidth, 54f);
    }

    //가운데 타순 숫자 쪽 끝에서 inset 만큼 바깥으로 놓는다
    private void PlaceFromCenter(RectTransform rect, float inset, float offsetY, float width, float height)
    {
        if (_mirrored)
            UiBuilder.PlaceMiddleRight(rect, inset, offsetY, width, height);
        else
            UiBuilder.PlaceMiddle(rect, inset, offsetY, width, height);
    }

    //줄 누르기
    private void OnClicked()
    {
        if (_snapshotId != SimulationContext.NoHitter)
            _onSelected?.Invoke(_snapshotId, _isPlayerCard);
    }

    //카드 종류 색으로 별 개수 · OVR 을 칠한다
    private void ShowCardGrade(CardDisplayInfo info)
    {
        Color typeColor = CardVisualLookup.GetTypeColor(info.CardType);
        int starCount = (int)info.CardGrade;

        _ovrText.color = typeColor;

        for (int i = 0; i < MaxStars; i++)
        {
            bool shown = i < starCount;

            _stars[i].gameObject.SetActive(shown);

            if (shown)
                _stars[i].color = typeColor;
        }
    }

    //별을 모두 끈다 (AI 카드 · 빈 줄)
    private void HideStars()
    {
        for (int i = 0; i < MaxStars; i++)
            _stars[i].gameObject.SetActive(false);
    }
}
