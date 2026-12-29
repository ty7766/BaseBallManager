using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

/// <summary>
/// 선수 누끼 사진을 필요할 때만 올린다. 작은 카드는 썸네일(320×400, 백그라운드로 읽기 가능), 큰 카드는 원본(768×960)을 쓴다.
/// 원본은 동시에 들고 있는 장수를 제한하고, 썸네일은 화면을 떠날 때 한꺼번에 내린다(도감만 최근 것 몇 장으로 제한한다).
/// 사진이 없는 선수(옛날 골든글러브 수상자 등)는 모두 실루엣 한 장을 같이 쓴다
/// </summary>
public static class PlayerPhotoProvider
{
    private const string PhotoRoot = "Photos/";
    private const string ThumbRoot = "Photos/Thumb/";
    private const string SilhouetteSprite = "Card/player_silhouette";
    private const int MaxFullCount = 12;
    //썸네일을 제한하는 화면에서 이 장수를 넘으면 최근에 찾은 것만 남긴다. 위아래로 훑는 동안 화면에 걸친 카드(최대 약 80장)는 늘 남는다
    private const int MaxThumbCount = 160;
    private const int KeptThumbCount = 120;

    private static readonly Dictionary<string, Sprite> FullLoaded = new Dictionary<string, Sprite>(MaxFullCount);
    private static readonly List<string> FullOrder = new List<string>(MaxFullCount);
    private static readonly Dictionary<string, Sprite> ThumbLoaded = new Dictionary<string, Sprite>(64);
    //사진마다 마지막으로 찾은 차례. 클수록 최근이다
    private static readonly Dictionary<string, int> ThumbRequestOrder = new Dictionary<string, int>(64);
    private static readonly List<string> ThumbEvictionBuffer = new List<string>(MaxThumbCount);
    private static int _thumbRequestCount;
    private static readonly HashSet<string> Missing = new HashSet<string>();
    //백그라운드로 읽는 중인 썸네일과, 다 읽히면 알려 줄 곳 (같은 사진을 여러 칸이 기다려도 읽기는 한 번)
    private static readonly Dictionary<string, List<Action<string, Sprite>>> PendingThumbs =
        new Dictionary<string, List<Action<string, Sprite>>>(32);
    //프로파일러 계측 이름 (썸네일 · 원본을 디스크에서 읽는 구간)
    private static readonly ProfilerMarker LoadThumbMarker = new ProfilerMarker("BBM.Photo.LoadThumb");
    private static readonly ProfilerMarker LoadFullMarker = new ProfilerMarker("BBM.Photo.LoadFull");

    /// <summary>
    /// 썸네일을 최근에 찾은 것만 남길지. 모든 카드를 훑는 도감은 다 올리면 600MB 를 넘는다.
    /// 다른 카드 목록이 뒤에 깔려 있으면 그 사진이 내려가므로 카드 목록이 하나만 보이는 화면에서만 켠다
    /// </summary>
    public static bool LimitsThumbs { get; set; }

    /// <summary>
    /// 사진 대신 세우는 선수 실루엣. 사진과 같은 틀(768×960)이라 자리를 따로 맞추지 않는다
    /// </summary>
    public static Sprite Silhouette => UiSprites.Get(SilhouetteSprite);

    /// <summary>
    /// 사진 1장. 썸네일이 없으면 원본으로, 원본도 없으면 실루엣으로 대신한다. 키가 비었으면 null
    /// </summary>
    public static Sprite Get(string photoKey, bool thumbnail)
    {
        if (string.IsNullOrEmpty(photoKey))
            return null;

        if (Missing.Contains(photoKey))
            return Silhouette;

        if (thumbnail)
        {
            Sprite thumb = GetThumb(photoKey);

            if (thumb != null)
                return thumb;
        }

        return GetFullOrSilhouette(photoKey);
    }

    /// <summary>
    /// 썸네일이 올라와 있으면 바로 돌려주고, 없으면 백그라운드로 읽기 시작하고 null 을 돌려준다.
    /// 다 읽히면 onLoaded(사진 키, 사진)를 부른다 — 썸네일이 없으면 원본, 원본도 없으면 실루엣을 넘긴다
    /// </summary>
    public static Sprite RequestThumb(string photoKey, Action<string, Sprite> onLoaded)
    {
        if (string.IsNullOrEmpty(photoKey))
            return null;

        if (Missing.Contains(photoKey))
            return Silhouette;

        ThumbRequestOrder[photoKey] = ++_thumbRequestCount;

        if (ThumbLoaded.TryGetValue(photoKey, out Sprite cached))
            return cached;

        BeginThumbLoad(photoKey, onLoaded);

        return null;
    }

    /// <summary>
    /// 곧 보일 썸네일을 백그라운드로 미리 읽는다. 이미 올라와 있거나 읽는 중이면 아무것도 하지 않는다
    /// </summary>
    public static void PreloadThumb(string photoKey)
    {
        if (string.IsNullOrEmpty(photoKey) || Missing.Contains(photoKey) || ThumbLoaded.ContainsKey(photoKey))
            return;

        BeginThumbLoad(photoKey, null);
    }

    /// <summary>
    /// 올려둔 사진을 모두 내린다. 카드가 하나도 안 보이는 화면(로비)으로 갈 때만 부른다
    /// </summary>
    public static void UnloadAll()
    {
        foreach (Sprite sprite in FullLoaded.Values)
            Unload(sprite);

        foreach (Sprite sprite in ThumbLoaded.Values)
            Unload(sprite);

        FullLoaded.Clear();
        FullOrder.Clear();
        ThumbLoaded.Clear();
        ThumbRequestOrder.Clear();
    }

    //썸네일을 그 자리에서 읽어 들고 있는다. 장수 제한이 켜진 화면(도감)에서는 EvictOldThumbs 가 오래된 것부터 내린다
    private static Sprite GetThumb(string photoKey)
    {
        if (ThumbLoaded.TryGetValue(photoKey, out Sprite cached))
            return cached;

        Sprite loaded;

        using (LoadThumbMarker.Auto())
            loaded = Resources.Load<Sprite>(ThumbRoot + photoKey);

        if (loaded != null)
            ThumbLoaded[photoKey] = loaded;

        return loaded;
    }

    //읽는 중이면 기다리는 곳만 더하고, 아니면 백그라운드 읽기를 건다
    private static void BeginThumbLoad(string photoKey, Action<string, Sprite> onLoaded)
    {
        if (PendingThumbs.TryGetValue(photoKey, out List<Action<string, Sprite>> waiting))
        {
            if (onLoaded != null)
                waiting.Add(onLoaded);

            return;
        }

        waiting = new List<Action<string, Sprite>>(2);

        if (onLoaded != null)
            waiting.Add(onLoaded);

        PendingThumbs[photoKey] = waiting;

        ResourceRequest request = Resources.LoadAsync<Sprite>(ThumbRoot + photoKey);

        request.completed += _ => OnThumbLoaded(photoKey, request);
    }

    //읽힌 썸네일을 올려 두고 기다리던 칸에 넘긴다. 그 사이 동기로 먼저 읽혔으면 같은 에셋이다
    private static void OnThumbLoaded(string photoKey, ResourceRequest request)
    {
        if (!PendingThumbs.TryGetValue(photoKey, out List<Action<string, Sprite>> waiting))
            return;

        PendingThumbs.Remove(photoKey);

        Sprite photo = request.asset as Sprite;

        if (photo != null)
            ThumbLoaded[photoKey] = photo;
        else
            photo = GetFullOrSilhouette(photoKey);

        foreach (Action<string, Sprite> callback in waiting)
            callback(photoKey, photo);

        if (LimitsThumbs && ThumbLoaded.Count > MaxThumbCount)
            EvictOldThumbs();
    }

    //찾은 지 오래된 썸네일부터 내려 KeptThumbCount 장만 남긴다. 매번 한 장씩 내리지 않고 모아서 내린다
    private static void EvictOldThumbs()
    {
        ThumbEvictionBuffer.Clear();
        ThumbEvictionBuffer.AddRange(ThumbLoaded.Keys);
        ThumbEvictionBuffer.Sort((left, right) => GetThumbRequestOrder(left).CompareTo(GetThumbRequestOrder(right)));

        int evictCount = ThumbEvictionBuffer.Count - KeptThumbCount;

        for (int i = 0; i < evictCount; i++)
        {
            string photoKey = ThumbEvictionBuffer[i];

            Unload(ThumbLoaded[photoKey]);
            ThumbLoaded.Remove(photoKey);
            ThumbRequestOrder.Remove(photoKey);
        }
    }

    //마지막으로 찾은 차례. 미리 읽기만 하고 찾은 적이 없으면 가장 오래된 것으로 본다
    private static int GetThumbRequestOrder(string photoKey)
    {
        return ThumbRequestOrder.TryGetValue(photoKey, out int order) ? order : 0;
    }

    //실루엣은 여러 카드가 같이 쓰므로 내릴 사진 목록(FullLoaded · ThumbLoaded)에 넣지 않는다
    private static Sprite GetFullOrSilhouette(string photoKey)
    {
        Sprite photo = GetFull(photoKey);

        return photo != null ? photo : Silhouette;
    }

    //원본은 큰 카드 몇 장에만 쓰이므로 오래 안 쓴 것부터 내린다
    private static Sprite GetFull(string photoKey)
    {
        if (FullLoaded.TryGetValue(photoKey, out Sprite cached))
        {
            FullOrder.Remove(photoKey);
            FullOrder.Add(photoKey);
            return cached;
        }

        Sprite loaded;

        using (LoadFullMarker.Auto())
            loaded = Resources.Load<Sprite>(PhotoRoot + photoKey);

        if (loaded == null)
        {
            Missing.Add(photoKey);
            return null;
        }

        EvictFullIfNeeded();

        FullLoaded[photoKey] = loaded;
        FullOrder.Add(photoKey);

        return loaded;
    }

    //가장 오래 전에 쓴 원본부터 내린다
    private static void EvictFullIfNeeded()
    {
        while (FullOrder.Count >= MaxFullCount)
        {
            string oldest = FullOrder[0];

            FullOrder.RemoveAt(0);

            if (FullLoaded.TryGetValue(oldest, out Sprite sprite))
            {
                Unload(sprite);
                FullLoaded.Remove(oldest);
            }
        }
    }

    //스프라이트만 내리면 텍스처가 메모리에 남는다. 텍스처까지 내린다
    private static void Unload(Sprite sprite)
    {
        if (sprite == null)
            return;

        Texture2D texture = sprite.texture;

        Resources.UnloadAsset(sprite);

        if (texture != null)
            Resources.UnloadAsset(texture);
    }
}
