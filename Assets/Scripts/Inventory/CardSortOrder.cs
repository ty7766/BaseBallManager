/// <summary>
/// 정렬 기준과 방향
/// </summary>
public readonly struct CardSortOrder
{
    public CardSortKey Key { get; }
    public bool IsDescending { get; }

    public CardSortOrder(CardSortKey key, bool isDescending)
    {
        Key = key;
        IsDescending = isDescending;
    }

    /// <summary>
    /// 기준을 처음 골랐을 때의 방향. 구단 · 이름은 앞에서부터, 나머지는 높은 것 · 최근 것부터
    /// </summary>
    public static CardSortOrder CreateDefault(CardSortKey key)
    {
        return new CardSortOrder(key, key != CardSortKey.Team && key != CardSortKey.Name);
    }

    /// <summary>
    /// 기준은 그대로, 방향만 반대
    /// </summary>
    public CardSortOrder Reversed()
    {
        return new CardSortOrder(Key, !IsDescending);
    }
}
