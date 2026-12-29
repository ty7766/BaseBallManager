using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 도감. 한 번이라도 얻은 카드 종류를 얻은 순서와 함께 기억한다. 분해하거나 재료로 써서 없어져도 기록은 남는다
/// </summary>
public class CardCollectionManager : SingletonBehaviour<CardCollectionManager>
{
    /// <summary>
    /// 아직 얻지 못한 카드의 순번
    /// </summary>
    public const int NotCollected = -1;

    //카드 번호 → 처음 얻은 순번 (0부터). 지우는 일이 없어 순번이 비지 않는다
    private readonly Dictionary<int, int> _orders = new Dictionary<int, int>(256);
    //목록을 만들 때마다 다시 쓰는 버퍼
    private readonly List<CardMasterData> _listBuffer = new List<CardMasterData>();

    /// <summary>
    /// 얻은 카드를 적는다. 이미 있으면 처음 순번을 그대로 둔다
    /// </summary>
    public static void Register(int cardId)
    {
        if (Instance == null)
        {
            Debug.LogError($"[CardCollectionManager]: 씬에 없어 카드 {cardId}를 도감에 적지 못했습니다");
            return;
        }

        Instance._orders.TryAdd(cardId, Instance._orders.Count);
    }

    /// <summary>
    /// 한 번이라도 얻은 카드인가
    /// </summary>
    public bool IsCollected(int cardId)
    {
        return _orders.ContainsKey(cardId);
    }

    /// <summary>
    /// 처음 얻은 순번. 얻지 못했으면 NotCollected
    /// </summary>
    public int GetOrder(int cardId)
    {
        return _orders.TryGetValue(cardId, out int order) ? order : NotCollected;
    }

    /// <summary>
    /// 게임에 있는 모든 카드 중 필터를 통과한 카드 번호를 order 대로 cardIds 에 채운다. 그중 얻은 카드 수를 돌려준다
    /// </summary>
    public int CollectCards(CardFilter filter, CardSortOrder order, List<int> cardIds)
    {
        cardIds.Clear();
        _listBuffer.Clear();

        if (CardDataManager.Instance == null)
        {
            Debug.LogError("[CardCollectionManager]: CardDataManager 가 씬에 없습니다");
            return 0;
        }

        int collectedCount = 0;

        foreach (HitterMasterData hitter in CardDataManager.Instance.GetAllHitters())
            collectedCount += AddIfMatches(hitter, filter);

        foreach (PitcherMasterData pitcher in CardDataManager.Instance.GetAllPitchers())
            collectedCount += AddIfMatches(pitcher, filter);

        CardSorter.AppendMaster(_listBuffer, order, cardIds);

        return collectedCount;
    }

    /// <summary>
    /// 얻은 카드 번호를 얻은 순서대로 담은 배열 (세이브 저장용)
    /// </summary>
    public int[] GetCollectedCardIds()
    {
        int[] cardIds = new int[_orders.Count];

        foreach (KeyValuePair<int, int> pair in _orders)
            cardIds[pair.Value] = pair.Key;

        return cardIds;
    }

    /// <summary>
    /// 세이브 복원. 도감이 생기기 전 세이브(null)도 지금 보유한 카드는 얻은 것으로 채운다
    /// </summary>
    public void Restore(int[] collectedCardIds, IReadOnlyList<CardInstance> ownedCards)
    {
        _orders.Clear();

        if (collectedCardIds != null)
        {
            foreach (int cardId in collectedCardIds)
                Register(cardId);
        }

        foreach (CardInstance card in ownedCards)
            Register(card.CardId);
    }

    //필터를 통과하면 버퍼에 담는다. 담은 카드가 얻은 카드면 1, 아니면 0
    private int AddIfMatches(CardMasterData card, CardFilter filter)
    {
        if (!filter.Matches(card))
            return 0;

        _listBuffer.Add(card);

        return IsCollected(card.CardId) ? 1 : 0;
    }
}
