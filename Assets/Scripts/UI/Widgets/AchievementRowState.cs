/// <summary>
/// 업적 한 줄의 상태. 목록은 이 순서로 늘어놓는다
/// </summary>
public enum AchievementRowState
{
    Claimable,     //달성해 보상을 받을 수 있음
    InProgress,    //진행 중
    Cleared        //보상까지 받음
}
