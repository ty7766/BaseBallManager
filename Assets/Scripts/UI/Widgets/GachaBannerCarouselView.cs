using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 뽑기 배너를 옆으로 넘기는 자리. 뽑기마다 배너를 한 장씩 깔아 두고, 화살표를 누르거나 손가락으로 밀면
/// 지금 배너가 그 방향으로 빠지며 다음 배너가 따라 들어온다. 끝에서 넘기면 처음으로 돈다
/// </summary>
public class GachaBannerCarouselView : UiWidgetBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private const string ArrowSprite = "Gacha/swipe_arrow";
    private const float SlideSeconds = 0.38f;
    //넘기는 동안 두 배너 사이가 벌어지는 간격. 빠진 배너가 화면 밖으로 완전히 나가는 거리이기도 하다
    private const float BannerGap = 48f;
    //이만큼 옆으로 밀고 놓으면 넘어가고, 덜 밀면 제자리로 돌아온다
    private const float SwipeThreshold = 120f;
    //화살표 그림과, 그보다 넉넉한 누르는 자리
    private const float ArrowWidth = 100f;
    private const float ArrowHeight = ArrowWidth * 164f / 330f;
    private const float ArrowInset = 16f;
    private const float ArrowTouchWidth = 190f;
    private const float ArrowTouchHeight = 200f;
    //오른쪽 위 기록 · 확률 보기. 물든 무대 위에서도 또렷하도록 흰 버튼을 쓴다
    private const float TopButtonInset = 24f;
    private const float TopButtonGap = 14f;
    private const float TopButtonHeight = 80f;
    private const float TopButtonFontSize = 34f;
    private const float HistoryWidth = 156f;
    private const float OddsWidth = 216f;

    /// <summary>
    /// 지금 배너 번호. 넘기기 시작하는 순간 바뀐다
    /// </summary>
    public int Index { get; private set; }

    /// <summary>
    /// 기록 버튼 (화면이 핸들러를 건다)
    /// </summary>
    public Button HistoryButton => _historyButton;

    /// <summary>
    /// 확률 보기 버튼 (화면이 핸들러를 건다)
    /// </summary>
    public Button OddsButton => _oddsButton;

    [SerializeField] private GachaBannerView[] _banners = Array.Empty<GachaBannerView>();
    [SerializeField] private Button _previousButton;
    [SerializeField] private Button _nextButton;
    [SerializeField] private Button _historyButton;
    [SerializeField] private Button _oddsButton;

    private Action<int> _onAppearing;
    private Action _onIndexChanged;
    private UiTween _slideTween;
    //지금 배너가 제자리에서 벗어난 거리 (왼쪽 -, 오른쪽 +)
    private float _offset;

    //배너 하나를 넘기는 거리
    private float Step => Root.rect.width + BannerGap;

    /// <summary>
    /// 배너 bannerCount 장과 화살표 · 기록 · 확률 보기 버튼을 조립한다 (프리팹 베이크 시점). 크기는 부모가 Stretch 로 정한다
    /// </summary>
    public static GachaBannerCarouselView Bake(Transform parent, int bannerCount)
    {
        GachaBannerCarouselView view = CreateNode<GachaBannerCarouselView>(parent, "GachaBanners");

        view.BuildWidget(bannerCount);

        return view;
    }

    /// <summary>
    /// 배너가 화면에 들어오기 직전 onAppearing(번호), 지금 배너가 바뀌면 onIndexChanged 를 부른다
    /// </summary>
    public void Initialize(Action<int> onAppearing, Action onIndexChanged)
    {
        _onAppearing = onAppearing;
        _onIndexChanged = onIndexChanged;
    }

    /// <summary>
    /// 배너 한 장 (내용을 채울 때)
    /// </summary>
    public GachaBannerView GetBanner(int index)
    {
        return _banners[index];
    }

    /// <summary>
    /// 넘기던 것을 끊고 첫 배너를 제자리에 둔다
    /// </summary>
    public void ResetToFirst()
    {
        UiAnimator.Cancel(_slideTween);
        _slideTween = null;
        Index = 0;
        SetOffset(0f);
    }

    /// <summary>
    /// 밀기 시작. 넘어가던 중이면 그 자리에서 잡는다
    /// </summary>
    public void OnBeginDrag(PointerEventData eventData)
    {
        UiAnimator.Cancel(_slideTween);
        _slideTween = null;
    }

    /// <summary>
    /// 손가락을 따라 배너가 움직인다
    /// </summary>
    public void OnDrag(PointerEventData eventData)
    {
        float moved = eventData.delta.x / Root.lossyScale.x;

        SetOffset(Mathf.Clamp(_offset + moved, -Step, Step));
    }

    /// <summary>
    /// 충분히 밀었으면 넘기고 (왼쪽으로 밀면 다음), 아니면 제자리로 돌아온다
    /// </summary>
    public void OnEndDrag(PointerEventData eventData)
    {
        if (_offset <= -SwipeThreshold)
            Move(1);
        else if (_offset >= SwipeThreshold)
            Move(-1);
        else
            SlideHome();
    }

    protected override void BindEvents()
    {
        Bind(_previousButton, () => Move(-1));
        Bind(_nextButton, () => Move(1));
    }

    //direction 쪽 배너를 지금 배너로 삼고, 한 칸 떨어진 자리에서 제자리로 미끄러뜨린다
    private void Move(int direction)
    {
        Index = Wrap(Index + direction);
        SetOffset(_offset + direction * Step);
        _onIndexChanged?.Invoke();
        SlideHome();
    }

    //지금 자리에서 제자리까지. 남은 거리가 짧으면 빨리 끝난다
    private void SlideHome()
    {
        float from = _offset;
        float duration = SlideSeconds * Mathf.Clamp(Mathf.Abs(from) / Step, 0.4f, 1f);

        UiAnimator.Cancel(_slideTween);
        _slideTween = UiAnimator.Play(duration, t => SetOffset(from * (1f - t)), () =>
        {
            _slideTween = null;
            SetOffset(0f);
        }, UiEase.OutCubic);
    }

    //지금 배너를 offset 에 두고, 벌어진 쪽 빈 곳에 이웃 배너를 붙인다. 나머지는 끈다
    private void SetOffset(float offset)
    {
        int side = offset < 0f ? 1 : -1;
        int neighbor = Mathf.Approximately(offset, 0f) ? Index : Wrap(Index + side);

        _offset = offset;

        for (int i = 0; i < _banners.Length; i++)
        {
            bool shown = i == Index || i == neighbor;

            ShowBanner(i, shown);

            if (shown)
                _banners[i].Root.anchoredPosition = new Vector2(i == Index ? offset : offset + side * Step, 0f);
        }
    }

    //꺼져 있던 배너를 켤 때는 내용을 채울 기회를 준다
    private void ShowBanner(int index, bool shown)
    {
        if (_banners[index].gameObject.activeSelf == shown)
            return;

        _banners[index].SetVisible(shown);

        if (shown)
            _onAppearing?.Invoke(index);
    }

    //끝을 넘으면 반대쪽 끝으로
    private int Wrap(int index)
    {
        return (index + _banners.Length) % _banners.Length;
    }

    //배너는 옆으로 미끄러지고, 화살표 · 기록 · 확률 보기는 그 위에 고정된다. 첫 배너만 켜 둔다
    private void BuildWidget(int bannerCount)
    {
        _banners = new GachaBannerView[bannerCount];

        for (int i = 0; i < bannerCount; i++)
        {
            _banners[i] = GachaBannerView.Bake(Root);
            UiBuilder.Stretch(_banners[i].Root, 0f, 0f, 0f, 0f);
            _banners[i].gameObject.SetActive(i == 0);
        }

        _previousButton = CreateArrow("PreviousButton", true);
        _nextButton = CreateArrow("NextButton", false);

        _historyButton = CreateTopButton("HistoryButton", "기록", TopButtonInset, HistoryWidth);
        _oddsButton = CreateTopButton("OddsButton", "확률 보기", TopButtonInset + HistoryWidth + TopButtonGap, OddsWidth);
    }

    //배너 오른쪽 위에 놓는 흰 버튼
    private Button CreateTopButton(string name, string label, float rightOffset, float width)
    {
        Button button = UiBuilder.CreateButton(Root, name, label, TopButtonFontSize, true, null);

        UiBuilder.PlaceRight(button.GetComponent<RectTransform>(), rightOffset, TopButtonInset, width, TopButtonHeight);

        return button;
    }

    //무대 끝선 양끝의 넘김 화살표. 투명한 누르는 자리를 그림보다 넉넉히 깐다. 왼쪽은 오른쪽 화살표를 뒤집어 쓴다
    private Button CreateArrow(string name, bool left)
    {
        float direction = left ? 1f : -1f;
        Image touchArea = UiBuilder.CreateImage(Root, name, Color.clear);
        RectTransform touchRect = touchArea.rectTransform;

        touchArea.raycastTarget = true;
        touchRect.anchorMin = touchRect.anchorMax = new Vector2(left ? 0f : 1f, 1f);
        touchRect.pivot = new Vector2(0.5f, 0.5f);
        touchRect.anchoredPosition = new Vector2(direction * (ArrowInset + ArrowWidth * 0.5f), -GachaBannerView.StageEdgeTop);
        touchRect.sizeDelta = new Vector2(ArrowTouchWidth, ArrowTouchHeight);

        Image arrow = UiBuilder.CreateImage(touchRect, "Arrow", UiPalette.Text1, ArrowSprite);
        arrow.preserveAspect = true;
        arrow.rectTransform.anchorMin = arrow.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        arrow.rectTransform.sizeDelta = new Vector2(ArrowWidth, ArrowHeight);
        arrow.rectTransform.localEulerAngles = new Vector3(0f, 0f, left ? 180f : 0f);

        Button button = touchArea.gameObject.AddComponent<Button>();
        button.targetGraphic = arrow;
        button.transition = Selectable.Transition.None;
        touchArea.gameObject.AddComponent<UiPressFeedback>();

        return button;
    }
}
