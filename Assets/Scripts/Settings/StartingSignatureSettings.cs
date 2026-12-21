using UnityEngine;

/// <summary>
/// 시작 시그니쳐 후보 표 연결. 팀을 고른 플레이어가 그 팀 후보 중 1장을 골라 받는다
/// </summary>
[SettingsPanel("시작 시그니쳐", "팀을 고른 플레이어가 그 팀 후보 3장 중 1장을 골라 받는다. 칸을 눌러 후보를 고른다", "#FF6FA0")]
public class StartingSignatureSettings : GameSettingsBehaviour
{
    /// <summary>
    /// 팀별 후보 표. 비워 두면 모든 팀이 카드 없이 시작한다
    /// </summary>
    public StartingSignatureTable Table => _table;

    [Header("후보 표")]
    [SerializeField, InlineAsset, Setting("후보 표 에셋")]
    private StartingSignatureTable _table;
}
