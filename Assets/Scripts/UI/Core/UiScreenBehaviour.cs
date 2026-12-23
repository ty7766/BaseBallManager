using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

/// <summary>
/// 화면 한 장. 프리팹으로 구워 두고 런타임에는 Instantiate만 한다.
/// Build는 프리팹을 굽는 에디터 도구에서만 호출된다. 버튼 묶기 · 루트는 위젯과 같이 UiWidgetBehaviour 가 맡는다
/// </summary>
public abstract class UiScreenBehaviour : UiWidgetBehaviour
{
    /// <summary>
    /// 프리팹이 놓이는 Resources 하위 폴더
    /// </summary>
    public const string PrefabResourceRoot = "UI/Screens/";

    private const float FadeInSeconds = 0.16f;

    //프로파일러 계측 이름. 화면별 이름(BBM.Show.InventoryScreen)은 종류마다 처음 띄울 때 한 번 만든다
    private static readonly Dictionary<Type, ProfilerMarker> ShowMarkers = new Dictionary<Type, ProfilerMarker>(24);
    private static readonly ProfilerMarker ActivateMarker = new ProfilerMarker("BBM.Screen.Activate");
    private static readonly ProfilerMarker OnShownMarker = new ProfilerMarker("BBM.Screen.OnShown");

    [SerializeField] private CanvasGroup _fadeGroup;

    /// <summary>
    /// 화면 표시 여부. 보여질 때마다 OnShown으로 데이터를 다시 채우고, 떠날 때 OnHidden으로 잠깐 상태를 비운다.
    /// 이미 떠 있는 화면은 나타나는 연출 없이 내용만 갱신한다 (화면이 깜빡이지 않게)
    /// </summary>
    public override void SetVisible(bool visible)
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

        if (!wasVisible)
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

    /// <summary>
    /// 프리팹을 거치지 않고 코드로 화면을 조립한다. 프리팹을 굽는 도구와 미리보기가 쓴다
    /// </summary>
    public static T CreateFromCode<T>(RectTransform parent, string screenName) where T : UiScreenBehaviour
    {
        RectTransform rect = UiBuilder.CreateRect(parent, screenName);

        rect.gameObject.SetActive(false);

        T screen = rect.gameObject.AddComponent<T>();

        screen.SkipEventBinding();
        screen.BakeHierarchy();

        rect.gameObject.SetActive(true);

        return screen;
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
    /// 뒤로가기(ESC)를 화면이 먼저 받는다. 열린 창을 닫았으면 true — 그러면 화면은 그대로 남는다
    /// </summary>
    public virtual bool HandleBack()
    {
        return false;
    }

    /// <summary>
    /// 화면 요소를 조립한다. 베이크 시점에 한 번만 돈다
    /// </summary>
    protected abstract void Build();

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
}
