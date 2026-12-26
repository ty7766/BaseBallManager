using UnityEngine;

/// <summary>
/// 플레이어 팀, 닉네임, 해금 티어, 튜토리얼, 교체 방식, 경기 배속 같은 진행 정보를 들고 있는다
/// </summary>
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    /// <summary>
    /// 처음 시작할 때의 경기 배속
    /// </summary>
    public const int NormalPlaybackSpeed = 1;

    public string PlayerTeamName { get; private set; }

    /// <summary>
    /// 플레이어 닉네임. 닉네임이 생기기 전 세이브를 이어하면 정할 때까지 빈 문자열이다
    /// </summary>
    public string Nickname { get; private set; } = string.Empty;

    /// <summary>
    /// 해금된 가장 높은 리그 티어 (직전 리그 정규시즌 2등 이상이면 다음 티어 해금)
    /// </summary>
    public LeagueTier HighestUnlockedTier { get; private set; } = LeagueTier.Basic1;

    /// <summary>
    /// 튜토리얼 완료 여부 (완료 보상인 뽑기권 50개가 중복 지급되지 않도록 저장한다)
    /// </summary>
    public bool TutorialCompleted { get; private set; }

    /// <summary>
    /// 경기 중 교체 방식. 수동이어야 일시정지 인터럽트를 쓸 수 있다
    /// </summary>
    public SubstitutionMode CurrentSubstitutionMode { get; private set; } = SubstitutionMode.Auto;

    /// <summary>
    /// 경기 중계 배속. 다음 경기와 다음 실행까지 유지된다
    /// </summary>
    public int PlaybackSpeed { get; private set; } = NormalPlaybackSpeed;

    public bool SetPlayerTeam(string teamName)
    {
        if (string.IsNullOrEmpty(teamName))
        {
            Debug.LogWarning("[PlayerDataManager] : 팀 이름이 유효하지 않습니다");
            return false;
        }
        PlayerTeamName = teamName;
        return true;
    }

    /// <summary>
    /// 닉네임을 정한다. 규칙(PlayerNickname)에 맞지 않으면 바꾸지 않는다
    /// </summary>
    public bool SetNickname(string nickname)
    {
        if (!PlayerNickname.IsValid(nickname))
        {
            Debug.LogWarning($"[PlayerDataManager] : 쓸 수 없는 닉네임입니다 ({nickname})");
            return false;
        }

        Nickname = nickname;
        return true;
    }

    /// <summary>
    /// 해당 티어에 입장할 수 있는지
    /// </summary>
    public bool IsTierUnlocked(LeagueTier tier)
    {
        return tier <= HighestUnlockedTier;
    }

    /// <summary>
    /// 티어 해금. 이미 더 높은 티어가 열려 있으면 되돌리지 않는다
    /// </summary>
    public bool UnlockTier(LeagueTier tier)
    {
        if (tier <= HighestUnlockedTier)
            return false;

        HighestUnlockedTier = tier;
        Debug.Log($"[PlayerDataManager] : {tier} 리그가 해금되었습니다");

        return true;
    }

    /// <summary>
    /// 교체 방식 변경. 진행 중인 경기에는 적용되지 않는다
    /// </summary>
    public bool SetSubstitutionMode(SubstitutionMode mode)
    {
        if (!IsValidSubstitutionMode(mode))
        {
            Debug.LogError($"[PlayerDataManager] : 알 수 없는 교체 방식입니다 ({(int)mode})");
            return false;
        }

        CurrentSubstitutionMode = mode;
        return true;
    }

    /// <summary>
    /// 경기 배속 변경. 진행 중인 경기에도 바로 적용된다
    /// </summary>
    public bool SetPlaybackSpeed(int speed)
    {
        if (speed < NormalPlaybackSpeed)
        {
            Debug.LogWarning($"[PlayerDataManager] : 배속은 {NormalPlaybackSpeed} 이상이어야 합니다 ({speed})");
            return false;
        }

        PlaybackSpeed = speed;
        return true;
    }

    /// <summary>
    /// 튜토리얼 완료 표시. 이미 완료된 상태면 false (보상 중복 지급 차단)
    /// </summary>
    public bool CompleteTutorial()
    {
        if (TutorialCompleted)
            return false;

        TutorialCompleted = true;
        return true;
    }

    /// <summary>
    /// 세이브 복원용 일괄 주입. 배속이 없던 시절의 세이브(0)는 1배속, 닉네임이 없던 시절의 세이브는 빈 닉네임으로 읽는다
    /// </summary>
    public bool Restore(string teamName, string nickname, LeagueTier highestUnlockedTier, bool tutorialCompleted,
        SubstitutionMode substitutionMode, int playbackSpeed)
    {
        if (!LeagueTierTable.IsValidTier(highestUnlockedTier))
        {
            Debug.LogError($"[PlayerDataManager] : 알 수 없는 리그 티어입니다 ({(int)highestUnlockedTier})");
            return false;
        }

        if (!IsValidSubstitutionMode(substitutionMode))
        {
            Debug.LogError($"[PlayerDataManager] : 알 수 없는 교체 방식입니다 ({(int)substitutionMode})");
            return false;
        }

        if (!SetPlayerTeam(teamName))
            return false;

        Nickname = PlayerNickname.IsValid(nickname) ? nickname : string.Empty;
        HighestUnlockedTier = highestUnlockedTier;
        TutorialCompleted = tutorialCompleted;
        CurrentSubstitutionMode = substitutionMode;
        PlaybackSpeed = Mathf.Max(NormalPlaybackSpeed, playbackSpeed);
        return true;
    }

    //enum 범위 검사. 세이브에서 읽은 값을 캐스팅한 뒤에 쓴다
    private static bool IsValidSubstitutionMode(SubstitutionMode mode)
    {
        return mode == SubstitutionMode.Auto || mode == SubstitutionMode.Manual;
    }
}
