using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

/// <summary>
/// Resources/UI 아래 납품 스프라이트를 이름으로 캐시 로드한다.
/// 없는 이름은 null을 돌려주고 호출부는 단색 사각형으로 떨어진다
/// </summary>
public static class UiSprites
{
    public const string PanelLarge = "Match/panel_large";
    public const string PanelSmall = "Match/panel_small";
    public const string RowNormal = "Match/row_normal";
    public const string RowSelected = "Match/row_selected";
    public const string RowUsed = "Match/row_used";
    public const string RowEmpty = "Match/row_empty";
    public const string RowPitching = "Match/row_pitching";
    public const string ButtonNormal = "Match/button_normal";
    public const string ButtonNormalFill = "Match/button_normal_fill";
    public const string ButtonPrimary = "Match/button_primary";
    public const string ButtonDisabled = "Match/button_disabled";
    public const string BaseDiamondEmpty = "Match/base_diamond_empty";
    public const string BaseDiamondOccupied = "Match/base_diamond_occupied";
    public const string BaseHome = "Match/base_home";
    public const string OutDotEmpty = "Match/out_dot_empty";
    public const string OutDotFilled = "Match/out_dot_filled";
    public const string StaminaFrame = "Match/stamina_bar_frame";
    public const string StaminaFill = "Match/stamina_bar_fill";
    public const string StaminaTick = "Match/stamina_bar_tick";
    public const string LogInningChip = "Match/log_inning_chip";
    public const string LogInningHeader = "Match/log_inning_header";
    public const string LogRowOffense = "Match/log_row_offense";
    public const string LogRowScore = "Match/log_row_score";
    public const string LogRowHomeRun = "Match/log_row_homerun";
    public const string BadgeScore = "Match/badge_score";
    public const string TagOutline = "Match/tag_outline";
    public const string TabOn = "Match/tab_on";
    //중계 그래픽 판 (리그 화면 공용). 카드처럼 오른쪽 위 · 왼쪽 아래를 사선으로 깎았다
    public const string CutPanel = "Match/cut_panel";
    public const string CutFill = "Match/cut_fill";
    public const string CutOutline = "Match/cut_outline";
    public const string CutFillSmall = "Match/cut_fill_small";
    public const string IconPause = "Match/icon_pause";
    public const string IconResume = "Match/icon_resume";
    public const string IconSwap = "Match/icon_swap";
    public const string IconInning = "Match/icon_inning";
    public const string IconBack = "Match/icon_back";
    public const string IconStar = "Card/icon_star";
    public const string IconClub = "Lobby/Icons/icon_club";
    public const string CardStarBack = "Card/card_star_back";
    public const string CardStarFill = "Card/card_star_fill";
    public const string LockClosed = "Card/lock_closed";
    public const string CardSlotEmpty = "Card/card_slot_empty";
    public const string CardFill = "Card/card_fill";
    public const string CardFrame = "Card/card_frame";
    public const string Spinner = "Common/spinner_00";
    public const string ScrollHandle = "Common/scroll_handle";
    public const string Disc = "Common/press_disc";
    public const string ProgressRing = "Common/progress_ring";
    //왼쪽 위가 직각인 세모. 칸 모서리에 색을 표시한다
    public const string CornerTriangle = "Common/corner_triangle";
    //배속 단계 아이콘 경로 앞부분 (뒤에 옆세모 수 1 ~ 3)
    public const string IconSpeedPrefix = "Common/icon_speed_";
    //팀 로고 · 엠블럼 그림 경로 앞부분 (뒤에 팀 이름). 둘 다 공개 저장소에 없는 로컬 파일이다
    public const string TeamLogoPrefix = "Team/logo_";
    public const string TeamEmblemPrefix = "Emblems/emblem_";

    private const string ResourceRoot = "UI/";

    private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>(32);
    private static readonly HashSet<string> Warned = new HashSet<string>();
    //미리 읽기를 걸어 두고 아직 끝나지 않은 경로
    private static readonly HashSet<string> Pending = new HashSet<string>();
    private static readonly ProfilerMarker LoadMarker = new ProfilerMarker("BBM.Sprite.Load");
    //팀 로고 · 엠블럼 경로. 카드 그리드가 칸마다 찾으므로 팀마다 한 번만 만든다
    private static readonly Dictionary<string, string> TeamLogoPaths = new Dictionary<string, string>(16);
    private static readonly Dictionary<string, string> TeamEmblemPaths = new Dictionary<string, string>(16);

    /// <summary>
    /// 스프라이트 1장. 경로는 Resources/UI 기준 상대 경로다 ("Match/panel_large")
    /// </summary>
    public static Sprite Get(string relativePath)
    {
        if (string.IsNullOrEmpty(relativePath))
            return null;

        if (Cache.TryGetValue(relativePath, out Sprite cached))
            return cached;

        Sprite loaded;

        using (LoadMarker.Auto())
            loaded = Resources.Load<Sprite>(ResourceRoot + relativePath);

        if (loaded == null && Warned.Add(relativePath))
            Debug.LogWarning($"[UiSprites]: '{ResourceRoot}{relativePath}' 스프라이트를 찾지 못했습니다");

        Cache[relativePath] = loaded;

        return loaded;
    }

    /// <summary>
    /// 팀 로고 경로. 팀 이름이 비었으면 null
    /// </summary>
    public static string GetTeamLogoPath(string teamName)
    {
        return GetTeamPath(TeamLogoPaths, TeamLogoPrefix, teamName);
    }

    /// <summary>
    /// 팀 로고 1장. 로고 파일이 없는 환경이면 null
    /// </summary>
    public static Sprite GetTeamLogo(string teamName)
    {
        return Get(GetTeamLogoPath(teamName));
    }

    /// <summary>
    /// 팀 엠블럼 1장. 엠블럼 파일이 없는 환경이거나 팀 이름이 비었으면 null
    /// </summary>
    public static Sprite GetTeamEmblem(string teamName)
    {
        return Get(GetTeamPath(TeamEmblemPaths, TeamEmblemPrefix, teamName));
    }

    /// <summary>
    /// 스프라이트를 백그라운드에서 미리 읽어 캐시에 넣는다. 새로 읽기 시작했으면 그 요청을(코루틴이 기다릴 수 있다),
    /// 이미 있거나 읽는 중이면 null 을 돌려준다. 다 읽기 전에 Get 이 불리면 그 자리에서 마저 읽는다 (같은 에셋)
    /// </summary>
    public static ResourceRequest PreloadAsync(string relativePath)
    {
        if (string.IsNullOrEmpty(relativePath) || Cache.ContainsKey(relativePath) || !Pending.Add(relativePath))
            return null;

        ResourceRequest request = Resources.LoadAsync<Sprite>(ResourceRoot + relativePath);

        request.completed += _ => OnPreloaded(relativePath, request);

        return request;
    }

    //Get 이 먼저 동기로 읽어 캐시에 넣었으면 같은 에셋이므로 그대로 둔다
    private static void OnPreloaded(string relativePath, ResourceRequest request)
    {
        Pending.Remove(relativePath);

        if (!Cache.ContainsKey(relativePath))
            Cache[relativePath] = request.asset as Sprite;
    }

    //팀 그림 경로. 팀 이름이 비었으면 null. 팀마다 한 번만 만든다
    private static string GetTeamPath(Dictionary<string, string> cache, string prefix, string teamName)
    {
        if (string.IsNullOrEmpty(teamName))
            return null;

        if (cache.TryGetValue(teamName, out string path))
            return path;

        path = prefix + teamName;
        cache[teamName] = path;

        return path;
    }
}
