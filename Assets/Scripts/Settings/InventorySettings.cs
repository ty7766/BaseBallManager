using UnityEngine;

/// <summary>
/// 카드 보유 한도와 골드 확장
/// </summary>
[SettingsPanel("인벤토리", "카드 보유 한도. 시작 시그니쳐도 한도에 들어간다. 골드로 칸을 늘린다", "#93C1F5")]
public class InventorySettings : GameSettingsBehaviour
{
    public int BaseCapacity => _baseCapacity;
    public int ExpandUnit => _expandUnit;
    public int ExpandGoldCost => _expandGoldCost;

    [Header("보유 한도")]
    [SerializeField, Min(1), Setting("기본 보유 한도", "장"), Tooltip("새 게임의 한도. 확장분은 여기에 더해진다 (게임을 시작할 때 읽는다)")]
    private int _baseCapacity = 200;

    [Header("확장")]
    [SerializeField, Min(1), Setting("1회 확장", "칸")]
    private int _expandUnit = 10;

    [SerializeField, Min(0), Setting("1회 확장 비용", "골드")]
    private int _expandGoldCost = 1000;
}
