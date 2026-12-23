using UnityEngine;

/// <summary>
/// 카드 조합 재료 수 · 노말 승급 확률
/// </summary>
[SettingsPanel("조합", "같은 종류 카드를 모아 무작위 1장으로 바꾼다. 노말은 확률로 한 등급씩 오른다 (시그 · 골글은 5성 고정)", "#8EC5FF")]
public class CombineSettings : GameSettingsBehaviour
{
    public int MaterialCount => _materialCount;
    public float UpgradeChanceStar3 => _upgradeChanceStar3;
    public float UpgradeChanceStar4 => _upgradeChanceStar4;

    [Header("재료")]
    [SerializeField, Min(2), Setting("조합 재료", "장")]
    private int _materialCount = 3;

    [Header("노말 승급 확률")]
    [SerializeField, Percent, Setting("3성 → 4성"), Tooltip("기준 등급이 3성일 때 4성으로 오를 확률")]
    private float _upgradeChanceStar3 = 0.25f;

    [SerializeField, Percent, Setting("4성 → 5성"), Tooltip("기준 등급이 4성일 때 5성으로 오를 확률. 3성에서 4성으로 오른 뒤에도 한 번 더 적용된다")]
    private float _upgradeChanceStar4 = 0.1f;
}
