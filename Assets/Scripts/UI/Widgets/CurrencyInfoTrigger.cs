using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 재화를 보여 주는 칸에 붙인다. 누르면 그 재화의 설명 창을 띄워 달라고 알린다.
/// 누르기에 이미 다른 동작이 있는 칸은 길게 눌러야 알린다
/// </summary>
[DisallowMultipleComponent]
public class CurrencyInfoTrigger : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler,
    IPointerExitHandler
{
    /// <summary>
    /// 설명 창을 띄워 달라는 알림. 창은 화면마다 두지 않고 AppFlowController 가 하나만 갖고 띄운다
    /// </summary>
    public static event Action<CurrencyType> Requested;

    [SerializeField] private CurrencyType _type;
    [SerializeField] private bool _requiresHold;

    private UiTween _holdTween;

    private void OnDisable()
    {
        CancelHold();
    }

    /// <summary>
    /// 칸 전체를 누를 수 있게 하고 붙인다. 재화가 바뀌는 칸은 채울 때마다 SetType 을 부른다
    /// </summary>
    public static CurrencyInfoTrigger Attach(RectTransform cell, CurrencyType type = CurrencyType.None)
    {
        CurrencyInfoTrigger trigger = AttachTo(cell, type);

        cell.gameObject.AddComponent<UiPressFeedback>();

        return trigger;
    }

    /// <summary>
    /// 누르기에 다른 동작이 있는 칸에 붙인다. 카드를 길게 눌러 상세를 보는 것과 같은 시간을 눌러야 한다
    /// </summary>
    public static CurrencyInfoTrigger AttachForHold(RectTransform cell)
    {
        CurrencyInfoTrigger trigger = AttachTo(cell, CurrencyType.None);

        trigger._requiresHold = true;

        return trigger;
    }

    /// <summary>
    /// 이 칸이 보여 주는 재화
    /// </summary>
    public void SetType(CurrencyType type)
    {
        _type = type;
    }

    void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
    {
        if (!_requiresHold)
            Request();
    }

    void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
    {
        if (!_requiresHold)
            return;

        CancelHold();
        _holdTween = UiAnimator.Play(CardView.LongPressSeconds, _ => { }, OnHeld, UiEase.Linear);
    }

    void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
    {
        CancelHold();
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        CancelHold();
    }

    //그림이 없는 칸에는 보이지 않는 면을 깔아 빈 곳을 눌러도 받게 한다
    private static CurrencyInfoTrigger AttachTo(RectTransform cell, CurrencyType type)
    {
        if (!cell.TryGetComponent(out Image hitArea))
        {
            hitArea = cell.gameObject.AddComponent<Image>();
            hitArea.color = Color.clear;
            hitArea.canvasRenderer.cullTransparentMesh = true;
        }

        hitArea.raycastTarget = true;

        CurrencyInfoTrigger trigger = cell.gameObject.AddComponent<CurrencyInfoTrigger>();

        trigger._type = type;

        return trigger;
    }

    //다 눌렀을 때
    private void OnHeld()
    {
        _holdTween = null;
        Request();
    }

    //세던 시간을 끊는다
    private void CancelHold()
    {
        UiAnimator.Cancel(_holdTween);
        _holdTween = null;
    }

    //아직 재화를 채우지 않은 칸은 알리지 않는다
    private void Request()
    {
        if (_type != CurrencyType.None)
            Requested?.Invoke(_type);
    }
}
