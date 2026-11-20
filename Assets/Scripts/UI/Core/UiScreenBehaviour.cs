using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 화면 한 장. 프리팹으로 구워 두고 런타임에는 Instantiate만 한다.
/// Build는 프리팹을 굽는 에디터 도구에서만 호출된다
/// </summary>
public abstract class UiScreenBehaviour : MonoBehaviour
{
    private const float FadeInSeconds = 0.16f;

    /// <summary>
    /// 프리팹이 놓이는 Resources 하위 폴더
    /// </summary>
    public const string PrefabResourceRoot = "UI/Screens/";

    //프로파일러 계측 이름. 화면별 이름(BBM.Show.InventoryScreen)은 종류마다 처음 띄울 때 한 번 만든다
    private static readonly Dictionary<Type, ProfilerMarker> ShowMarkers = new Dictionary<Type, ProfilerMarker>(24);
    private static readonly ProfilerMarker ActivateMarker = new ProfilerMarker("BBM.Screen.Activate");
    private static readonly ProfilerMarker OnShownMarker = new ProfilerMarker("BBM.Screen.OnShown");

    [SerializeField] private CanvasGroup _fadeGroup;

    //직렬화하지 않는다. 프리팹 인스턴스는 항상 false 로 깨어나 한 번만 묶인다
    private bool _eventsBound;

    /// <summary>
    /// 화면의 루트. 자기 자신이다
    /// </summary>
    public RectTransform Root => (RectTransform)transform;

    //런타임 AddListener 는 프리팹에 직렬화되지 않아 인스턴스마다 새로 걸어야 한다.
    //씬에 꺼진 채로 깔아 둔 화면은 Awake 가 돌지 않으므로 처음 켜질 때 묶는다
    private void OnEnable()
    {
        if (_eventsBound)
            return;

        _eventsBound = true;
        BindEvents();
    }

    /// <summary>
    /// 프리팹 인스턴스의 버튼에 핸들러를 건다. 베이크로 만든 화면은 이것으로만 동작한다
    /// </summary>
    protected virtual void BindEvents()
    {
    }

    /// <summary>
    /// 자식에서 이름으로 버튼을 찾아 핸들러를 건다 (지역변수로만 잡던 버튼)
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
    /// 화면 표시 여부. 보여질 때마다 OnShown으로 데이터를 다시 채우고, 떠날 때 OnHidden으로 잠깐 상태를 비운다
    /// </summary>
    public void SetVisible(bool visible)
    {
        bool wasVisible = gameObject.activeSelf;

        if (!visible)
        {
            gameObject.SetActive(false);

            if (wasVisible)
                OnHidden();

            return;
        }

        using (GetShowMarker().Auto())
        {
            using (ActivateMarker.Auto())
                gameObject.SetActive(true);

            using (OnShownMarker.Auto())
                OnShown();
        }

        UiEffects.FadeIn(_fadeGroup, FadeInSeconds);
    }

    /// <summary>
    /// 화면 하나를 확보한다. 씬에 이미 깔려 있으면 그것을, 없으면 구운 프리팹을, 그것도 없으면 코드로 조립한다
    /// </summary>
    public static T CreateRuntime<T>(RectTransform parent, string screenName) where T : UiScreenBehaviour
    {
        T placed = FindPlaced<T>(parent, screenName);

        if (placed != null)
            return placed;

        GameObject prefab = Resources.Load<GameObject>(PrefabResourceRoot + screenName);

        if (prefab != null)
        {
            GameObject spawned = Instantiate(prefab, parent, false);

            spawned.name = screenName;

            return spawned.GetComponent<T>();
        }

        return CreateFromCode<T>(parent, screenName);
    }

    //씬에 미리 깔아 둔 화면을 찾는다. 꺼져 있을 수 있으므로 비활성 자식까지 본다
    private static T FindPlaced<T>(RectTransform parent, string screenName) where T : UiScreenBehaviour
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);

            if (child.name != screenName)
                continue;

            T screen = child.GetComponent<T>();

            if (screen != null)
                return screen;
        }

        return null;
    }

    /// <summary>
    /// 프리팹을 거치지 않고 코드로 화면을 조립한다. 프리팹을 굽는 도구와 미리보기가 쓴다
    /// </summary>
    public static T CreateFromCode<T>(RectTransform parent, string screenName) where T : UiScreenBehaviour
    {
        RectTransform rect = UiBuilder.CreateRect(parent, screenName);

        rect.gameObject.SetActive(false);

        T screen = rect.gameObject.AddComponent<T>();

        screen.MarkEventsBound();
        screen.BakeHierarchy();

        rect.gameObject.SetActive(true);

        return screen;
    }

    //코드로 조립한 화면은 Build 가 리스너를 직접 걸므로 OnEnable 의 재바인딩을 막는다
    private void MarkEventsBound()
    {
        _eventsBound = true;
    }

    //화면 종류별 계측 이름을 처음 쓸 때 만든다
    private ProfilerMarker GetShowMarker()
    {
        Type screenType = GetType();

        if (ShowMarkers.TryGetValue(screenType, out ProfilerMarker marker))
            return marker;

        marker = new ProfilerMarker("BBM.Show." + screenType.Name);
        ShowMarkers[screenType] = marker;

        return marker;
    }

    /// <summary>
    /// 프리팹을 굽는 에디터 도구가 호출한다. 본문을 코드로 조립하고 참조를 채운다.
    /// 바탕은 화면마다 두지 않고 캔버스 맨 뒤의 공용 배경(AppBackdrop)이 비친다
    /// </summary>
    public void BakeHierarchy()
    {
        _fadeGroup = gameObject.GetComponent<CanvasGroup>();

        if (_fadeGroup == null)
            _fadeGroup = gameObject.AddComponent<CanvasGroup>();

        UiBuilder.Stretch(Root, 0f, 0f, 0f, 0f);

        Build();
    }

    /// <summary>
    /// 화면 요소를 조립한다. 베이크 시점에 한 번만 돈다
    /// </summary>
    protected abstract void Build();

    /// <summary>
    /// 뒤로가기(ESC)를 화면이 먼저 받는다. 열린 창을 닫았으면 true — 그러면 화면은 그대로 남는다
    /// </summary>
    public virtual bool HandleBack()
    {
        return false;
    }

    /// <summary>
    /// 화면이 보여질 때마다 호출된다. 데이터 갱신 지점
    /// </summary>
    protected virtual void OnShown()
    {
    }

    /// <summary>
    /// 화면을 떠날 때마다 호출된다. 고르던 필터 · 열린 창 · 스크롤 같은 잠깐 상태를 비워 다시 들어오면 처음 상태로 둔다
    /// </summary>
    protected virtual void OnHidden()
    {
    }
}
