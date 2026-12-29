using System;

/// <summary>
/// 보유 카드 1장의 저장 형태 (B 인스턴스)
/// </summary>
[Serializable]
public class CardInstanceSaveData
{
    public int InstanceId;
    public int CardId;
    public int EnhanceLevel;
    public int EnhancePoint;             //다음 강화 레벨까지 모은 포인트
    public int TrainLevel;
    public bool BreakthroughUsed;

    /// <summary>
    /// 훈련 랜덤 분배값 4칸. 레벨만으로는 복원할 수 없다
    /// </summary>
    public int[] TrainDelta;

    public bool IsLocked;
}

/// <summary>
/// 뽑기 기록 1줄의 저장 형태
/// </summary>
[Serializable]
public class GachaHistorySaveData
{
    public int CardId;
    public int GachaType;                //(int)GachaType
    public long RolledAtUtcTicks;
}

/// <summary>
/// 라인업 편성의 저장 형태
/// </summary>
[Serializable]
public class LineUpSaveData
{
    /// <summary>
    /// 아래 3개 배열은 같은 길이이며 인덱스가 서로 대응한다
    /// </summary>
    public int[] HitterPositions;        //(int)HitterPosition
    public int[] HitterInstanceIds;      //빈 슬롯은 -1
    public int[] HitterBattingOrders;    //빈 슬롯은 0

    public int[] BenchInstanceIds;       //5칸, 빈 칸 -1
    public int[] StartingPitcherIds;     //SP 5칸
    public int[] RelieverPitcherIds;     //RP 5칸
    public int[] CloserPitcherIds;       //CP 1칸
}

/// <summary>
/// 플레이어 진행 데이터의 저장 형태
/// </summary>
[Serializable]
public class PlayerSaveData
{
    public string PlayerTeamName;

    /// <summary>
    /// 닉네임. 닉네임이 생기기 전 세이브는 비어 있다
    /// </summary>
    public string Nickname;

    public int HighestUnlockedTier;
    public bool TutorialCompleted;

    /// <summary>
    /// 경기 중 교체 방식 (SubstitutionMode)
    /// </summary>
    public int SubstitutionMode;

    /// <summary>
    /// 경기 배속. 배속이 생기기 전 세이브는 0 이다
    /// </summary>
    public int PlaybackSpeed;

    /// <summary>
    /// 아래 2개 배열은 같은 길이이며 인덱스가 서로 대응한다 (Dictionary 직렬화 불가 회피)
    /// </summary>
    public int[] CurrencyTypes;          //(int)CurrencyType
    public int[] CurrencyAmounts;

    public CardInstanceSaveData[] Cards;
    public int NextInstanceId;
    public int MaxCapacity;

    /// <summary>
    /// 도감. 한 번이라도 얻은 카드 번호 (얻은 순서). 도감이 생기기 전 세이브는 비어 있고 보유 카드로 채운다
    /// </summary>
    public int[] CollectedCardIds;

    /// <summary>
    /// 구단 경험치 누적. 레벨은 설정 수치로 다시 구한다. 구단 레벨이 생기기 전 세이브는 0 이다
    /// </summary>
    public int ClubExp;

    /// <summary>
    /// 연도 보너스로 고른 연도. 고르지 않았거나 연도 보너스가 생기기 전 세이브는 0 이다
    /// </summary>
    public int HitterBonusYear;
    public int PitcherBonusYear;

    /// <summary>
    /// 누적 기록. 아래 2개 배열은 인덱스가 서로 대응한다. 기록이 생기기 전 세이브는 비어 있다
    /// </summary>
    public int[] PlayRecordTypes;        //(int)PlayRecordType
    public int[] PlayRecordValues;

    /// <summary>
    /// 업적 수령 기록. 표의 줄 순서가 바뀌어도 되도록 id 로 적는다. 아래 2개 배열은 인덱스가 서로 대응한다
    /// </summary>
    public string[] AchievementIds;
    public int[] AchievementClaimedSteps;

    /// <summary>
    /// 천장 카운터는 세션을 넘어가도 유지
    /// </summary>
    public int NormalPityCount;
    public int SignaturePityCount;

    /// <summary>
    /// 뽑기 기록 (오래된 순). 기록이 생기기 전 세이브는 null 이다
    /// </summary>
    public GachaHistorySaveData[] GachaHistory;

    public LineUpSaveData LineUp;
}
