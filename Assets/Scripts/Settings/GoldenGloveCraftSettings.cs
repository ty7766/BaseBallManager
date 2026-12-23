using UnityEngine;

/// <summary>
/// 골든글러브 제작 비용 — 일반 제작 · 팀 선택 제작
/// </summary>
[SettingsPanel("골든글러브 제작", "재료 3종을 한꺼번에 쓴다. 하나라도 모자라면 아무것도 쓰지 않는다", "#E8B93A")]
public class GoldenGloveCraftSettings : GameSettingsBehaviour
{
    public int RandomGoldenGlovePoint => _randomGoldenGlovePoint;
    public int RandomPoint => _randomPoint;
    public int RandomTrainCard => _randomTrainCard;
    public int TeamSelectGoldenGlovePoint => _teamSelectGoldenGlovePoint;
    public int TeamSelectPoint => _teamSelectPoint;
    public int TeamSelectTrainCard => _teamSelectTrainCard;

    [Header("일반 제작 — 전체 골글 중 무작위")]
    [SerializeField, Min(0), Setting("골든글러브 포인트", "P")]
    private int _randomGoldenGlovePoint = 50000;

    [SerializeField, Min(0), Setting("포인트", "P")]
    private int _randomPoint = 2000000;

    [SerializeField, Min(0), Setting("훈련 카드", "장")]
    private int _randomTrainCard = 100;

    [Header("팀 선택 제작 — 고른 팀 골글 중 무작위")]
    [SerializeField, Min(0), Setting("골든글러브 포인트", "P")]
    private int _teamSelectGoldenGlovePoint = 100000;

    [SerializeField, Min(0), Setting("포인트", "P")]
    private int _teamSelectPoint = 5000000;

    [SerializeField, Min(0), Setting("훈련 카드", "장")]
    private int _teamSelectTrainCard = 300;
}
