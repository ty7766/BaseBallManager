/// <summary>
/// 게임을 하는 동안 계속 쌓이는 기록의 종류. 값이 세이브에 남으므로 새 종류는 맨 끝에 이어지는 번호로만 더한다
/// </summary>
public enum PlayRecordType
{
    None = 0,                    //미지정 - 초기화 누락을 잡기 위한 센티넬

    GamePlayed = 1,              //치른 경기 (정규시즌 + 포스트시즌, 연속 경기 포함)
    GameWon = 2,                 //이긴 경기
    LeagueEntered = 3,           //입장한 가장 높은 리그. 횟수가 아니라 (int)LeagueTier
    RegularSeasonWon = 4,        //정규시즌 1위
    ChampionshipWon = 5,         //한국시리즈 우승

    CardTrained = 6,             //훈련으로 올린 레벨
    CardEnhanced = 7,            //강화로 올린 레벨
    CardBrokenThrough = 8,       //훈련돌파
    CardRolled = 9,              //뽑은 카드 (일반 + 시그니쳐)
    CardCombined = 10,           //카드 조합
    CardDismantled = 11,         //분해한 카드
    GoldenGloveCrafted = 12,     //골든글러브 제작

    ClubLevelReached = 13        //오른 구단 레벨. 횟수가 아니라 레벨
}
