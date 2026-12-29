using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 카드 상세 보기 오버레이. 카드를 누르면 뒤집히고, 카드 왼쪽 아래 자물쇠로 잠금을 토글한다
/// </summary>
public class CardDetailScreen : UiScreenBehaviour
{
    private const float CardWidth = 700f;
    private const float CardHeight = CardWidth * CardView.BaseHeight / CardView.BaseWidth;
    private const float CardTop = 180f;
    //안내 문구는 카드 바로 아래. 시그니쳐 · 골든글러브 카드의 둘레 빛과 겹치지 않게 띄운다
    private const float HintTop = CardTop + CardHeight + 48f;
    //뽑기 결과 카드가 문구 뒤에 비치므로 거의 다 가린다
    private const float DimAlpha = 0.985f;
    private const string HintFront = "카드를 누르면 뒷면 · 왼쪽 아래 자물쇠로 잠금";
    private const string HintFrontUnowned = "카드를 누르면 뒷면을 볼 수 있습니다";
    private const string HintBack = "다시 누르면 앞면으로 돌아갑니다";

    [SerializeField] private CardView _cardView;
    [SerializeField] private TextMeshProUGUI _hintText;

    private Action _onClose;
    private Action<string, bool> _onNotify;
    private int _instanceId = InventoryManager.InvalidInstanceId;
    private string _frontHint = HintFront;
    private bool _showBack;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action onClose, Action<string, bool> onNotify)
    {
        _onClose = onClose;
        _onNotify = onNotify;
    }

    /// <summary>
    /// 보유 카드 1장을 띄운다. 조회에 실패하면 아무것도 하지 않는다
    /// </summary>
    public void Open(int instanceId)
    {
        if (!CardDisplayInfo.TryCreate(instanceId, out CardDisplayInfo info))
            return;

        _cardView.SetLockToggleHandler(ToggleLock);
        ShowCard(info, HintFront, false);
    }

    /// <summary>
    /// 보유하지 않은 카드 1장을 강화 · 훈련 없는 기본 상태로 띄운다. 자물쇠는 없다. grayscale 이면 흑백 (도감의 얻지 못한 카드)
    /// </summary>
    public void OpenFromMaster(int cardId, bool grayscale = false)
    {
        if (!CardDisplayInfo.TryCreateFromMaster(cardId, out CardDisplayInfo info))
            return;

        _cardView.SetLockToggleHandler(null);
        ShowCard(info, HintFrontUnowned, grayscale);
    }

    protected override void BindEvents()
    {
        _cardView.SetClickHandler(Flip);
        BindButton("CloseButton", OnCloseClicked);
        BindButton("BackButton", OnCloseClicked);
    }

    protected override void Build()
    {
        Image dim = UiBuilder.CreateImage(Root, "Dim", UiPalette.WithAlpha(UiPalette.BgApp, DimAlpha));
        UiBuilder.Stretch(dim.rectTransform, 0f, 0f, 0f, 0f);
        dim.raycastTarget = true;

        _cardView = CardView.Bake(Root, CardWidth);
        UiBuilder.Place(_cardView.Root, (UiBuilder.DesignSize.x - CardWidth) * 0.5f, CardTop, CardWidth, CardHeight);
        _cardView.SetClickHandler(Flip);

        _hintText = UiBuilder.CreateText(Root, "Hint", 30f, UiPalette.Text2, TextAlignmentOptions.Center);
        UiBuilder.Place(_hintText.rectTransform, 40f, HintTop, 1000f, 44f);
        _hintText.text = HintFront;

        Button backButton = UiBuilder.CreateButton(Root, "BackButton", "←", 44f, false, OnCloseClicked);
        UiBuilder.Place(backButton.GetComponent<RectTransform>(), 24f, 24f, 96f, 96f);

        Button closeButton = UiBuilder.CreateButton(Root, "CloseButton", "닫기", 34f, true, OnCloseClicked);
        RectTransform closeRect = closeButton.GetComponent<RectTransform>();

        closeRect.anchorMin = new Vector2(0f, 0f);
        closeRect.anchorMax = new Vector2(1f, 0f);
        closeRect.pivot = new Vector2(0.5f, 0f);
        closeRect.offsetMin = new Vector2(40f, 40f);
        closeRect.offsetMax = new Vector2(-40f, 140f);
    }

    //앞면부터 보이며 나타난다
    private void ShowCard(in CardDisplayInfo info, string frontHint, bool grayscale)
    {
        _instanceId = info.InstanceId;
        _frontHint = frontHint;
        _showBack = false;

        _cardView.SetFlipped(false);
        _hintText.text = frontHint;
        _cardView.SetGrayscale(grayscale);
        _cardView.SetCard(info);
        _cardView.PlayAppear();
    }

    //카드를 누르면 뒤집고 안내 문구를 바꾼다
    private void Flip()
    {
        _showBack = !_showBack;
        _cardView.PlayFlip(_showBack);
        _hintText.text = _showBack ? HintBack : _frontHint;
    }

    //자물쇠. 잠금을 뒤집어 저장하고 결과를 알린다
    private void ToggleLock()
    {
        if (!CardDisplayInfo.TryCreate(_instanceId, out CardDisplayInfo info))
            return;

        bool nextLocked = !info.IsLocked;

        if (InventoryManager.Instance == null || !InventoryManager.Instance.SetLocked(_instanceId, nextLocked))
        {
            _onNotify?.Invoke("잠금 상태를 바꾸지 못했습니다", false);
            return;
        }

        _cardView.SetLocked(nextLocked);
        _onNotify?.Invoke(nextLocked ? "카드를 잠갔습니다" : "잠금을 풀었습니다", true);
    }

    //닫기 · 뒤로
    private void OnCloseClicked()
    {
        _onClose?.Invoke();
    }
}
