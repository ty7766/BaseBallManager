/// <summary>
/// 카드 목록을 늘어놓는 기준. 화면 프리팹에 값으로 저장되므로 새 기준은 이어지는 번호로 더한다
/// </summary>
public enum CardSortKey
{
    Acquired = 0,        //얻은 순서
    Ovr = 1,
    Grade = 2,           //등급. 같은 5성은 노말 → 시그니쳐 → 골든글러브
    Enhance = 3,
    Train = 4,
    Year = 5,
    Team = 6,            //구단을 늘어놓는 공용 순서
    Name = 7             //가나다
}
