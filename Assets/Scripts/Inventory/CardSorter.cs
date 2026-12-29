using System;
using System.Collections.Generic;

/// <summary>
/// 카드 목록 정렬. 카드마다 비교할 값을 한 번만 구해 두고 정렬한다 (비교할 때마다 OVR 을 다시 계산하지 않는다).
/// 기준 값이 같으면 OVR 높은 순 → 이름 → 최근 연도 → 카드 번호 순이라 언제 열어도 순서가 같다
/// </summary>
public static class CardSorter
{
    //카드 데이터의 연도는 두 자리다. 이 값부터는 1900년대 (프로야구 원년 1982)
    private const int FirstTwoDigitYear = 82;

    //정렬할 때마다 다시 쓰는 버퍼. 도감은 모든 카드를 한 번에 늘어놓는다
    private static readonly List<Entry> Entries = new List<Entry>(256);
    private static readonly Comparison<Entry> Ascending = (left, right) => Compare(left, right, 1);
    private static readonly Comparison<Entry> Descending = (left, right) => Compare(left, right, -1);

    /// <summary>
    /// 보유 카드를 정렬해 instanceId 를 instanceIds 뒤에 잇는다
    /// </summary>
    public static void AppendOwned(IReadOnlyList<CardInstance> cards, CardSortOrder order, List<int> instanceIds)
    {
        Entries.Clear();

        for (int i = 0; i < cards.Count; i++)
        {
            CardInstance card = cards[i];
            CardMasterData master = CardDataManager.Instance.GetCardMasterData(card.CardId);

            if (master == null)
                continue;

            int ovr = CardStatsCalculator.CalculateFinalOVR(master.OVR, card.EnhanceLevel, card.TrainDelta);
            int rank = order.Key switch
            {
                CardSortKey.Acquired => card.InstanceId,
                CardSortKey.Enhance => card.EnhanceLevel,
                CardSortKey.Train => card.TrainLevel,
                _ => GetMasterRank(order.Key, master, ovr)
            };

            Entries.Add(new Entry(card.InstanceId, rank, ovr, master, order.Key == CardSortKey.Name));
        }

        AppendSorted(order, instanceIds);
    }

    /// <summary>
    /// 보유하지 않은 카드까지 정렬해 cardId 를 cardIds 뒤에 잇는다 (도감 · 골든글러브 목록). 얻은 순서는 도감 기록을 따른다
    /// </summary>
    public static void AppendMaster(IReadOnlyList<CardMasterData> cards, CardSortOrder order, List<int> cardIds)
    {
        Entries.Clear();

        for (int i = 0; i < cards.Count; i++)
        {
            CardMasterData master = cards[i];
            int rank = order.Key == CardSortKey.Acquired
                ? CardCollectionManager.Instance.GetOrder(master.CardId)
                : GetMasterRank(order.Key, master, master.OVR);

            Entries.Add(new Entry(master.CardId, rank, master.OVR, master, order.Key == CardSortKey.Name));
        }

        AppendSorted(order, cardIds);
    }

    //버퍼를 정렬해 번호만 옮긴다. 카드 데이터를 붙잡고 있지 않게 버퍼를 비운다
    private static void AppendSorted(CardSortOrder order, List<int> ids)
    {
        Entries.Sort(order.IsDescending ? Descending : Ascending);

        foreach (Entry entry in Entries)
            ids.Add(entry.Id);

        Entries.Clear();
    }

    //카드 데이터만으로 정해지는 기준 값. 이름은 숫자가 아니라 글자로 비교하므로 모두 0 이다
    private static int GetMasterRank(CardSortKey key, CardMasterData master, int ovr)
    {
        return key switch
        {
            CardSortKey.Ovr => ovr,
            CardSortKey.Grade => (int)master.CardGrade * 10 + (int)master.CardType,
            CardSortKey.Year => GetFullYear(master.Year),
            CardSortKey.Team => GetTeamRank(master.TeamName),
            _ => 0
        };
    }

    //두 자리 연도를 네 자리로 (82 → 1982, 26 → 2026)
    private static int GetFullYear(int year)
    {
        return year >= FirstTwoDigitYear ? 1900 + year : 2000 + year;
    }

    //구단을 늘어놓는 공용 순서에서의 자리. 목록에 없는 팀은 맨 뒤
    private static int GetTeamRank(string teamName)
    {
        for (int i = 0; i < LeagueTeams.Names.Count; i++)
        {
            if (LeagueTeams.Names[i] == teamName)
                return i;
        }

        return LeagueTeams.Names.Count;
    }

    //direction 은 고른 기준에만 곱한다. 같은 값끼리의 순서는 방향을 뒤집어도 그대로다
    private static int Compare(Entry left, Entry right, int direction)
    {
        int result = left.Rank.CompareTo(right.Rank) * direction;

        if (result == 0 && left.ComparesName)
            result = string.CompareOrdinal(left.Master.Name, right.Master.Name) * direction;

        if (result == 0)
            result = right.Ovr.CompareTo(left.Ovr);

        if (result == 0)
            result = string.CompareOrdinal(left.Master.Name, right.Master.Name);

        if (result == 0)
            result = GetFullYear(right.Master.Year).CompareTo(GetFullYear(left.Master.Year));

        if (result == 0)
            result = left.Master.CardId.CompareTo(right.Master.CardId);

        return result != 0 ? result : left.Id.CompareTo(right.Id);
    }

    //카드 1장과 미리 구한 비교 값
    private readonly struct Entry
    {
        public readonly int Id;
        public readonly int Rank;
        public readonly int Ovr;
        public readonly CardMasterData Master;
        public readonly bool ComparesName;

        public Entry(int id, int rank, int ovr, CardMasterData master, bool comparesName)
        {
            Id = id;
            Rank = rank;
            Ovr = ovr;
            Master = master;
            ComparesName = comparesName;
        }
    }
}
