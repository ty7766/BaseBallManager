using UnityEngine;

/// <summary>
/// 리그 운영 · 경기 배속 · 경기 MVP · 리그 종료 보상 · 경기당 강화 카드 등급 · 포스트시즌 보상
/// </summary>
[SettingsPanel("리그 보상 · 운영", "티어 해금 · 경기 배속 · 경기 MVP · 우승 보상 · 경기당 강화 카드 등급 · 포스트시즌 단계 보상. 티어별 경기 수 · 보상은 \"리그 티어 · 난이도\"", "#5EC8F2")]
public class LeagueSettings : GameSettingsBehaviour
{
    public int UnlockRankThreshold => _unlockRankThreshold;
    public int ChampionGoldenGloveEnhanceCard => _championGoldenGloveEnhanceCard;
    public int EnhanceCardStar3Percent => _enhanceCardStar3Percent;
    public int EnhanceCardStar4Percent => _enhanceCardStar4Percent;
    public int PitcherPullThreshold => _pitcherPullThreshold;
    public float SecondsPerAtBat => _secondsPerAtBat;
    public int FastSpeed => _fastSpeed;
    public int FastestSpeed => _fastestSpeed;
    public MvpScoreWeights MvpWeights => _mvpWeights;
    public PostSeasonReward WildCardReward => _wildCardReward;
    public PostSeasonReward SemiPlayOffReward => _semiPlayOffReward;
    public PostSeasonReward PlayOffReward => _playOffReward;
    public PostSeasonReward KoreanSeriesReward => _koreanSeriesReward;
    public PostSeasonReward ChampionReward => _championReward;

    [Header("리그 종료")]
    [SerializeField, Min(1), Setting("다음 티어 해금 순위", "위 이내")]
    private int _unlockRankThreshold = 2;

    [SerializeField, Min(0), Setting("우승 시 골글 강화 전용 카드", "장")]
    private int _championGoldenGloveEnhanceCard = 1;

    [Header("경기당 강화 전용 카드 등급")]
    [SerializeField, Range(0, 100), Setting("3성", "%"), Share("강화 카드 등급", "#3D8BFF")]
    private int _enhanceCardStar3Percent = 60;

    [SerializeField, Range(0, 100), Setting("4성", "%"), Share("강화 카드 등급", "#2FD06A", RemainderLabel = "5성", RemainderColorHex = "#A85CFF")]
    private int _enhanceCardStar4Percent = 30;

    [Header("포스트시즌 보상 — 오른 가장 높은 단계 하나만")]
    [SerializeField, Setting("와일드카드")]
    private PostSeasonReward _wildCardReward;

    [SerializeField, Setting("준플레이오프")]
    private PostSeasonReward _semiPlayOffReward;

    [SerializeField, Setting("플레이오프")]
    private PostSeasonReward _playOffReward;

    [SerializeField, Setting("한국시리즈")]
    private PostSeasonReward _koreanSeriesReward;

    [SerializeField, Setting("우승"), Tooltip("한국시리즈 우승. 진출 보상 대신 이것을 준다")]
    private PostSeasonReward _championReward;

    [Header("경기 운영")]
    [SerializeField, Min(1), Setting("투수 교체 기준 점수", "점"), Tooltip("이닝 실점 + 체력 · 주자 상황 가산점이 이 점수 이상이면 투수를 바꾼다 (AI · 자동 교체)")]
    private int _pitcherPullThreshold = 3;

    [Header("경기 배속 — 버튼을 누를 때마다 1배속 → 빠르게 → 더 빠르게")]
    [SerializeField, Min(0f), Setting("1배속 타석 간격", "초"), Tooltip("타석 하나를 보여 주는 시간. 2배속이면 이 값의 절반이다")]
    private float _secondsPerAtBat = 1.2f;

    [SerializeField, Min(2), Setting("빠르게", "배속")]
    private int _fastSpeed = 2;

    [SerializeField, Min(2), Setting("더 빠르게", "배속"), Tooltip("빠르게보다 커야 한다. 같거나 작으면 이 단계는 건너뛴다")]
    private int _fastestSpeed = 4;

    [Header("경기 MVP — 이긴 경기에서 점수 합이 가장 높은 내 선수")]
    [SerializeField, Setting("기록별 점수")]
    private MvpScoreWeights _mvpWeights = new MvpScoreWeights();
}
