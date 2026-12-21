using UnityEngine;

/// <summary>
/// 리그 티어 표 연결. 티어마다 AI 능력치 보정 · 경기 수 · 리그 보상이 들어 있다
/// </summary>
[SettingsPanel("리그 티어 · 난이도", "티어(베이직 1 ~ 레전드 3)마다 AI 능력치 보정 · 경기 수 · 보상. 묶음을 펼쳐 1 · 2 · 3 단계를 나란히 비교한다", "#FFA24C")]
public class LeagueTierSettings : GameSettingsBehaviour
{
    /// <summary>
    /// 티어 표. 리그 진행과 AI 로스터가 같은 표를 쓴다
    /// </summary>
    public LeagueTierTable Table => _table;

    [Header("티어 표")]
    [SerializeField, InlineAsset, Setting("티어 표 에셋")]
    private LeagueTierTable _table;
}
