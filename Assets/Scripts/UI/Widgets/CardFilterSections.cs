using System;

/// <summary>
/// 필터 창에 넣을 항목. 목록마다 고를 의미가 있는 항목만 보여 준다
/// </summary>
[Flags]
public enum CardFilterSections
{
    None = 0,
    PlayerType = 1 << 0,
    Grade = 1 << 1,
    CardType = 1 << 2,
    Position = 1 << 3,
    Team = 1 << 4,

    //보유 카드 목록
    Owned = PlayerType | Grade | CardType | Team,
    //골든글러브 카드는 모두 5성 골든글러브라 포지션 · 팀만 고른다
    GoldenGlove = Position | Team
}
