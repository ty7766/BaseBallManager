using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 보유 카드로 라인업을 자동 편성한다. 기준은 역할별 편성 점수 내림차순이고, 같은 선수는 연도 · 팀이 달라도 한 번만 쓴다.
/// 모든 칸을 채울 수 있을 때만 바꾸므로 편성에 실패해도 지금 라인업이 그대로 남는다
/// </summary>
public static class LineUpAutoFill
{
    //포지션을 따지지 않는다는 표시 (DH · 벤치)
    private const int AnyPosition = -1;

    //DH를 뺀 수비 8자리
    private static readonly HitterPosition[] DefensePositions =
    {
        HitterPosition.C, HitterPosition.FB, HitterPosition.SB, HitterPosition.TB,
        HitterPosition.SS, HitterPosition.LF, HitterPosition.CF, HitterPosition.RF
    };

    /// <summary>
    /// 라인업을 다시 편성한다. 벤치까지 모든 칸을 채울 수 없으면 아무것도 바꾸지 않고 false
    /// </summary>
    public static bool Fill()
    {
        if (InventoryManager.Instance == null || CardDataManager.Instance == null || LineUpManager.Instance == null)
        {
            Debug.LogError("[LineUpAutoFill]: 필요한 매니저가 씬에 없습니다 (Inventory / CardData / LineUp)");
            return false;
        }

        List<Candidate> hitters = new List<Candidate>();
        List<Candidate> pitchers = new List<Candidate>();

        CollectCandidates(hitters, pitchers);

        hitters.Sort(CompareByScoreDescending);
        pitchers.Sort(CompareByScoreDescending);

        HashSet<string> usedHitters = new HashSet<string>();
        List<(HitterPosition slot, Candidate candidate)> fielders =
            new List<(HitterPosition slot, Candidate candidate)>(LineUpManager.HitterSlotCount);
        List<Candidate> bench = new List<Candidate>(LineUpManager.BenchSlotCount);
        List<Candidate> staff = new List<Candidate>(LineUpManager.StartingPitcherCount
            + LineUpManager.RelieverCount + LineUpManager.CloserCount);

        bool complete = SelectFielders(hitters, usedHitters, fielders)
            && SelectMany(hitters, usedHitters, AnyPosition, LineUpManager.BenchSlotCount, bench)
            && SelectPitchers(pitchers, staff);

        if (!complete)
        {
            Debug.LogWarning("[LineUpAutoFill]: 보유 카드로 모든 칸을 채울 수 없어 라인업을 그대로 둡니다");
            return false;
        }

        Apply(fielders, bench, staff);
        GrowthRecorder.RecordTeamOvr();

        return LineUpManager.Instance.IsLineupComplete();
    }

    //인벤토리를 훑어 타자·투수 후보를 만든다
    private static void CollectCandidates(List<Candidate> hitters, List<Candidate> pitchers)
    {
        foreach (CardInstance card in InventoryManager.Instance.GetAllCards())
        {
            CardMasterData masterData = CardDataManager.Instance.GetCardMasterData(card.CardId);

            if (masterData == null)
                continue;

            if (masterData is HitterMasterData hitterData)
            {
                if (HitterPositionParser.TryParse(masterData.Position, out HitterPosition hitterPosition))
                    hitters.Add(new Candidate(card.InstanceId, PlayerIdentity.GetKey(masterData), ScoreHitter(hitterData, card), (int)hitterPosition));
            }
            else if (masterData is PitcherMasterData pitcherData
                && PitcherPositionParser.TryParse(masterData.Position, out PitcherPosition pitcherPosition))
            {
                pitchers.Add(new Candidate(card.InstanceId, PlayerIdentity.GetKey(masterData),
                    ScorePitcher(pitcherData, card, pitcherPosition), (int)pitcherPosition));
            }
        }
    }

    //수비 8자리를 먼저 고르고, 포지션 제약이 없는 DH를 마지막에 고른다
    private static bool SelectFielders(List<Candidate> hitters, HashSet<string> usedPlayers,
        List<(HitterPosition slot, Candidate candidate)> selected)
    {
        foreach (HitterPosition position in DefensePositions)
        {
            if (!TryTakeBest(hitters, usedPlayers, (int)position, out Candidate fielder))
                return false;

            selected.Add((position, fielder));
        }

        if (!TryTakeBest(hitters, usedPlayers, AnyPosition, out Candidate designatedHitter))
            return false;

        selected.Add((HitterPosition.DH, designatedHitter));

        return true;
    }

    //선발 · 중계 · 마무리 순으로 고른다 (Apply 가 같은 순서로 꺼내 쓴다)
    private static bool SelectPitchers(List<Candidate> pitchers, List<Candidate> selected)
    {
        HashSet<string> usedPlayers = new HashSet<string>();

        return SelectMany(pitchers, usedPlayers, (int)PitcherPosition.SP, LineUpManager.StartingPitcherCount, selected)
            && SelectMany(pitchers, usedPlayers, (int)PitcherPosition.RP, LineUpManager.RelieverCount, selected)
            && SelectMany(pitchers, usedPlayers, (int)PitcherPosition.CP, LineUpManager.CloserCount, selected);
    }

    //한 포지션에서 점수 순으로 count 명을 고른다. 모자라면 false
    private static bool SelectMany(List<Candidate> candidates, HashSet<string> usedPlayers, int position, int count,
        List<Candidate> selected)
    {
        for (int i = 0; i < count; i++)
        {
            if (!TryTakeBest(candidates, usedPlayers, position, out Candidate best))
                return false;

            selected.Add(best);
        }

        return true;
    }

    //고른 선수를 라인업에 놓는다. 타순은 편성 점수 순, 선발 로테이션은 고른 순서대로
    private static void Apply(List<(HitterPosition slot, Candidate candidate)> fielders, List<Candidate> bench,
        List<Candidate> staff)
    {
        LineUpManager lineUp = LineUpManager.Instance;

        lineUp.ClearAll();
        fielders.Sort((left, right) => right.candidate.Score.CompareTo(left.candidate.Score));

        for (int i = 0; i < fielders.Count; i++)
            lineUp.AssignHitter(fielders[i].slot, fielders[i].candidate.InstanceId, i + 1);

        for (int i = 0; i < bench.Count; i++)
            lineUp.AssignBench(i, bench[i].InstanceId);

        int next = 0;

        for (int i = 0; i < LineUpManager.StartingPitcherCount; i++)
            lineUp.AssignPitcher(PitcherPosition.SP, i, staff[next++].InstanceId);

        for (int i = 0; i < LineUpManager.RelieverCount; i++)
            lineUp.AssignPitcher(PitcherPosition.RP, i, staff[next++].InstanceId);

        for (int i = 0; i < LineUpManager.CloserCount; i++)
            lineUp.AssignPitcher(PitcherPosition.CP, i, staff[next++].InstanceId);
    }

    //타자 편성 점수 - 타격(파워·정확)에 2배 가중. OVR로 고르면 타격이 나쁜 선수가 올라온다
    private static int ScoreHitter(HitterMasterData data, CardInstance card)
    {
        int power = CardStatsCalculator.CalculateFinalStat(data.Power, card.EnhanceLevel, card.TrainDelta[0]);
        int contact = CardStatsCalculator.CalculateFinalStat(data.Contact, card.EnhanceLevel, card.TrainDelta[1]);
        int run = CardStatsCalculator.CalculateFinalStat(data.Run, card.EnhanceLevel, card.TrainDelta[2]);
        int defense = CardStatsCalculator.CalculateFinalStat(data.Defense, card.EnhanceLevel, card.TrainDelta[3]);

        return (power + contact) * 2 + run + defense;
    }

    //투수 편성 점수 - 구위·제구 중심. 지구력은 선발에만 가중
    private static int ScorePitcher(PitcherMasterData data, CardInstance card, PitcherPosition position)
    {
        int velo = CardStatsCalculator.CalculateFinalStat(data.Velocity, card.EnhanceLevel, card.TrainDelta[0]);
        int stuff = CardStatsCalculator.CalculateFinalStat(data.Stuff, card.EnhanceLevel, card.TrainDelta[1]);
        int control = CardStatsCalculator.CalculateFinalStat(data.Control, card.EnhanceLevel, card.TrainDelta[2]);
        int stamina = CardStatsCalculator.CalculateFinalStat(data.Stamina, card.EnhanceLevel, card.TrainDelta[3]);

        int score = (stuff + control) * 2 + velo;

        if (position == PitcherPosition.SP)
            score += stamina;

        return score;
    }

    //아직 쓰지 않은 선수 중 점수가 가장 높은 1명을 고르고 쓴 것으로 표시한다. AnyPosition이면 포지션을 따지지 않는다
    private static bool TryTakeBest(List<Candidate> candidates, HashSet<string> usedPlayers, int position,
        out Candidate best)
    {
        foreach (Candidate candidate in candidates)
        {
            if (position != AnyPosition && candidate.Position != position)
                continue;

            if (!usedPlayers.Add(candidate.PlayerKey))
                continue;

            best = candidate;
            return true;
        }

        best = default;
        return false;
    }

    //편성 점수 내림차순
    private static int CompareByScoreDescending(Candidate left, Candidate right)
    {
        return right.Score.CompareTo(left.Score);
    }

    //편성 후보 1명. 포지션은 타자면 HitterPosition, 투수면 PitcherPosition을 int로 담는다
    private readonly struct Candidate
    {
        public int InstanceId { get; }
        public string PlayerKey { get; }
        public int Score { get; }
        public int Position { get; }

        public Candidate(int instanceId, string playerKey, int score, int position)
        {
            InstanceId = instanceId;
            PlayerKey = playerKey;
            Score = score;
            Position = position;
        }
    }
}
