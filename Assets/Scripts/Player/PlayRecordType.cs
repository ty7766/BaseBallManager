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

    ClubLevelReached = 13,       //오른 구단 레벨. 횟수가 아니라 레벨

    CardEnhanceReached = 14,     //카드 한 장을 올린 가장 높은 강화 단계
    CardTrainReached = 15,       //카드 한 장을 올린 가장 높은 훈련 레벨
    TeamOvrReached = 16,         //가장 높았던 팀 OVR (소수점 아래 버림)
    SignatureCardRolled = 17,    //뽑은 시그니쳐 카드

    ShutoutWon = 18,             //한 점도 주지 않고 이긴 경기
    GameRunsReached = 19,        //한 경기에서 낸 가장 많은 점수
    CurrentWinStreak = 20,       //지금 이어지는 연승. 이기지 못하면 0 으로 돌아간다
    WinStreakReached = 21        //가장 길었던 연승
}
