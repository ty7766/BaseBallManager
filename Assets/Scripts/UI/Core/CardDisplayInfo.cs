using UnityEngine;

/// <summary>
/// 보유 카드 1장을 화면에 그리는 데 필요한 값을 한 번에 모은다.
/// 마스터 데이터 + 인스턴스 + 최종 스탯 계산을 UI가 매번 조립하지 않도록 한 곳에 둔다
/// </summary>
public readonly struct CardDisplayInfo
{
    /// <summary>
    /// 타자 스탯 표기 순서
    /// </summary>
    public static readonly string[] HitterStatLabels = { "파워", "컨택", "주루", "수비" };

    /// <summary>
    /// 투수 스탯 표기 순서
    /// </summary>
    public static readonly string[] PitcherStatLabels = { "구속", "구위", "제어", "지구력" };

    public int InstanceId { get; }
    public int CardId { get; }
    public string Name { get; }
    public string TeamName { get; }
    public string Position { get; }
    public string PhotoKey { get; }
    public int Year { get; }
    public CardType CardType { get; }
    public CardGrade CardGrade { get; }
    public bool IsHitter { get; }

    public int EnhanceLevel { get; }
    public int EnhancePoint { get; }
    public int TrainLevel { get; }
    public bool BreakthroughUsed { get; }
    public bool IsLocked { get; }

    public int BaseOvr { get; }
    public int FinalOvr { get; }

    /// <summary>
    /// 스탯 표기 라벨 4개 (타자/투수에 따라 다르다)
    /// </summary>
    public string[] StatLabels => IsHitter ? HitterStatLabels : PitcherStatLabels;

    //보유하지 않은 카드(AI 팀 선수)용 빈 카드. 강화 · 훈련 없는 새 카드 상태만 빌려 쓰고 카드 번호는 보지 않는다
    private static readonly CardInstance UnownedCard = new CardInstance(InventoryManager.InvalidInstanceId, 0);

    private readonly int _base0;
    private readonly int _base1;
    private readonly int _base2;
    private readonly int _base3;
    private readonly int _delta0;
    private readonly int _delta1;
    private readonly int _delta2;
    private readonly int _delta3;

    private CardDisplayInfo(CardInstance card, CardMasterData master, bool isHitter,
        int base0, int base1, int base2, int base3)
    {
        InstanceId = card.InstanceId;
        CardId = master.CardId;
        Name = master.Name;
        TeamName = master.TeamName;
        Position = master.Position;
        PhotoKey = master.PhotoKey;
        Year = master.Year;
        CardType = master.CardType;
        CardGrade = master.CardGrade;
        IsHitter = isHitter;

        EnhanceLevel = card.EnhanceLevel;
        EnhancePoint = card.EnhancePoint;
        TrainLevel = card.TrainLevel;
        BreakthroughUsed = card.BreakthroughUsed;
        IsLocked = card.IsLocked;

        _base0 = base0;
        _base1 = base1;
        _base2 = base2;
        _base3 = base3;

        _delta0 = card.TrainDelta.Count > 0 ? card.TrainDelta[0] : 0;
        _delta1 = card.TrainDelta.Count > 1 ? card.TrainDelta[1] : 0;
        _delta2 = card.TrainDelta.Count > 2 ? card.TrainDelta[2] : 0;
        _delta3 = card.TrainDelta.Count > 3 ? card.TrainDelta[3] : 0;

        BaseOvr = master.OVR;
        FinalOvr = CardStatsCalculator.CalculateFinalOVR(master.OVR, card.EnhanceLevel, card.TrainDelta);
    }

    /// <summary>
    /// 보유 카드 1장의 표시 정보. 인벤토리나 마스터에 없으면 false
    /// </summary>
    public static bool TryCreate(int instanceId, out CardDisplayInfo info)
    {
        info = default;

        if (instanceId == InventoryManager.InvalidInstanceId)
            return false;

        if (!HasManagers())
            return false;

        CardInstance card = InventoryManager.Instance.GetCard(instanceId);

        return card != null && TryCreate(card.CardId, card, out info);
    }

    /// <summary>
    /// 보유하지 않은 카드(AI 팀 선수)를 강화 · 훈련 없는 기본 상태로 보여 줄 표시 정보. 마스터에 없으면 false
    /// </summary>
    public static bool TryCreateFromMaster(int cardId, out CardDisplayInfo info)
    {
        info = default;

        if (!HasManagers())
            return false;

        return TryCreate(cardId, UnownedCard, out info);
    }

    /// <summary>
    /// 매니저 없이 마스터 데이터만으로 만드는 표시 정보 (에디터 미리보기용)
    /// </summary>
    public static bool TryCreateFromMaster(CardMasterData master, out CardDisplayInfo info)
    {
        return TryCreate(master, UnownedCard, out info);
    }

    /// <summary>
    /// 경기 스냅샷 선수의 표시 정보. 내 카드는 보유 번호, AI 카드는 카드 번호가 스냅샷 번호다
    /// </summary>
    public static bool TryCreateForSnapshot(int snapshotId, bool isPlayerCard, out CardDisplayInfo info)
    {
        return isPlayerCard ? TryCreate(snapshotId, out info) : TryCreateFromMaster(snapshotId, out info);
    }

    /// <summary>
    /// 강화·훈련 전 기본 스탯 (index 0~3)
    /// </summary>
    public int GetBaseStat(int index)
    {
        return index switch
        {
            0 => _base0,
            1 => _base1,
            2 => _base2,
            3 => _base3,
            _ => 0
        };
    }

    /// <summary>
    /// 훈련으로 더해진 값 (index 0~3)
    /// </summary>
    public int GetTrainDelta(int index)
    {
        return index switch
        {
            0 => _delta0,
            1 => _delta1,
            2 => _delta2,
            3 => _delta3,
            _ => 0
        };
    }

    /// <summary>
    /// 강화·훈련이 반영된 최종 스탯 (index 0~3)
    /// </summary>
    public int GetFinalStat(int index)
    {
        return CardStatsCalculator.CalculateFinalStat(GetBaseStat(index), EnhanceLevel, GetTrainDelta(index));
    }

    /// <summary>
    /// 훈련 상한 (종류 · 등급 · 돌파 여부에 따라 다르다). TrainManager가 없으면 0
    /// </summary>
    public int GetMaxTrainLevel()
    {
        return TrainManager.Instance == null
            ? 0
            : TrainManager.Instance.GetMaxTrainLevel(CardType, CardGrade, BreakthroughUsed);
    }

    //카드 번호의 마스터 + 카드 상태로 표시 정보를 만든다
    private static bool TryCreate(int cardId, CardInstance card, out CardDisplayInfo info)
    {
        info = default;

        CardMasterData master = CardDataManager.Instance.GetCardMasterData(cardId);

        return master != null && TryCreate(master, card, out info);
    }

    //마스터 + 카드 상태로 표시 정보를 만든다. 스탯 4개의 뜻은 타자 · 투수가 다르다
    private static bool TryCreate(CardMasterData master, CardInstance card, out CardDisplayInfo info)
    {
        info = default;

        if (master is HitterMasterData hitter)
        {
            info = new CardDisplayInfo(card, master, true,
                hitter.Power, hitter.Contact, hitter.Run, hitter.Defense);
            return true;
        }

        if (master is PitcherMasterData pitcher)
        {
            info = new CardDisplayInfo(card, master, false,
                pitcher.Velocity, pitcher.Stuff, pitcher.Control, pitcher.Stamina);
            return true;
        }

        Debug.LogError($"[CardDisplayInfo]: 타자도 투수도 아닌 카드입니다 (cardId {master.CardId})");

        return false;
    }

    //표시 정보에 필요한 매니저가 씬에 있는지
    private static bool HasManagers()
    {
        if (InventoryManager.Instance != null && CardDataManager.Instance != null)
            return true;

        Debug.LogError("[CardDisplayInfo]: InventoryManager 또는 CardDataManager가 씬에 없습니다");

        return false;
    }
}
