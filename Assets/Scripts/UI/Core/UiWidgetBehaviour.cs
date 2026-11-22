using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 프리팹에 직렬화되는 UI 위젯 · 화면의 공통 부모. 버튼 핸들러를 처음 켜질 때 한 번 묶는다.
/// 플레인 클래스로 두면 화면 프리팹이 위젯 참조를 저장하지 못해 MonoBehaviour로 둔다
/// </summary>
public abstract class UiWidgetBehaviour : MonoBehaviour
{
    /// <summary>
    /// 위젯의 RectTransform. 자기 자신이다
    /// </summary>
    public RectTransform Root => (RectTransform)transform;

    //직렬화하지 않는다. 프리팹 인스턴스는 항상 false 로 깨어나 한 번만 묶인다
    private bool _eventsBound;

    //런타임 AddListener 는 프리팹에 직렬화되지 않아 인스턴스마다 새로 걸어야 한다. 꺼진 채로 깔린 것은 Awake 가 돌지 않으므로 처음 켜질 때 묶는다
    private void OnEnable()
    {
        if (_eventsBound)
            return;

        _eventsBound = true;
        BindEvents();
    }

    /// <summary>
    /// 표시 여부
    /// </summary>
    public virtual void SetVisible(bool visible)
    {
        gameObject.SetActive(visible);
    }

    /// <summary>
    /// 프리팹 인스턴스의 버튼에 핸들러를 건다
    /// </summary>
    protected virtual void BindEvents()
    {
    }

    /// <summary>
    /// 자식에서 이름으로 버튼을 찾아 핸들러를 건다
    /// </summary>
    protected void BindButton(string buttonName, UnityAction handler)
    {
        UiEventBinder.ClickByName(this, buttonName, handler);
    }

    /// <summary>
    /// 직렬화된 버튼 참조에 핸들러를 건다
    /// </summary>
    protected static void Bind(Button button, UnityAction handler)
    {
        UiEventBinder.Click(button, handler);
    }

    /// <summary>
    /// 버튼 배열마다 인덱스를 넘기는 핸들러를 건다
    /// </summary>
    protected static void BindEach(Button[] buttons, UnityAction<int> handler)
    {
        UiEventBinder.ClickEach(buttons, handler);
    }

    /// <summary>
    /// 코드로 조립한 것은 조립하면서 리스너를 직접 걸므로 처음 켜질 때의 묶기를 건너뛴다
    /// </summary>
    protected void SkipEventBinding()
    {
        _eventsBound = true;
    }

    /// <summary>
    /// 위젯 노드를 만들어 컴포넌트를 붙인다. 베이크(에디터)와 런타임 생성이 함께 쓴다
    /// </summary>
    protected static T CreateNode<T>(Transform parent, string name) where T : UiWidgetBehaviour
    {
        RectTransform rect = UiBuilder.CreateRect(parent, name);

        rect.gameObject.SetActive(false);

        T widget = rect.gameObject.AddComponent<T>();

        widget.SkipEventBinding();

        rect.gameObject.SetActive(true);

        return widget;
    }
}
