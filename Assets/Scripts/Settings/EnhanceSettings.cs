using UnityEngine;

/// <summary>
/// 강화 최대 레벨 · 레벨당 전용 카드 수
/// </summary>
[SettingsPanel("강화", "강화 전용 카드로 카드 레벨을 올린다. 확률 없이 장 수만큼 오른다", "#2FD06A")]
public class EnhanceSettings : GameSettingsBehaviour
{
    public int MaxEnhanceLevel => _maxEnhanceLevel;
    public int MaterialCountPerLevel => _materialCountPerLevel;

    [Header("강화")]
    [SerializeField, Min(1), Setting("최대 강화 레벨", "레벨")]
    private int _maxEnhanceLevel = 10;

    [SerializeField, Min(1), Setting("1레벨당 전용 카드", "장"), Tooltip("카드 등급 · 종류에 맞는 강화 전용 카드를 이만큼 써서 1레벨 올린다")]
    private int _materialCountPerLevel = 5;
}
