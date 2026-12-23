/// <summary>
/// 드롭다운에 표시할 카드 1장의 정보
/// </summary>

public readonly struct CardEntry
{
    public int CardId { get; }
    public string Name { get; }
    public string TeamName { get; }
    public int Year { get; }
    public CardType CardType { get; }
    public string Position { get; }     //CSV 표기 그대로 ("LF", "1B", "SP" ...)
    public int OVR { get; }
    public string PhotoKey { get; }
    public string Label { get; }

    public CardEntry(CardMasterData data, string label)
    {
        CardId = data.CardId;
        Name = data.Name;
        TeamName = data.TeamName;
        Year = data.Year;
        CardType = data.CardType;
        Position = data.Position;
        OVR = data.OVR;
        PhotoKey = data.PhotoKey;
        Label = label;
    }
}
