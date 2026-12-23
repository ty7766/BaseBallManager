using UnityEngine;

/// <summary>
/// 뽑기 등급 확률 · 천장 · 기록 보관 수
/// </summary>
[SettingsPanel("뽑기", "일반 · 시그니쳐 뽑기 등급 확률과 천장. 등급 확률은 합이 100% 가 되어야 한다", "#A85CFF")]
public class GachaSettings : GameSettingsBehaviour
{
    public float NormalStar3Chance => _normalStar3Chance;
    public float NormalStar4Chance => _normalStar4Chance;
    public float NormalStar5Chance => _normalStar5Chance;
    public float SignatureStar4Chance => _signatureStar4Chance;
    public float SignatureStar5Chance => _signatureStar5Chance;
    public float SignatureCardChanceOnStar5 => _signatureCardChanceOnStar5;
    public int PityLimit => _pityLimit;
    public int HistoryLimit => _historyLimit;

    [Header("일반 뽑기 등급")]
    [SerializeField, Percent, Setting("3성"), Share("일반 뽑기", "#3D8BFF")]
    private float _normalStar3Chance = 0.70f;

    [SerializeField, Percent, Setting("4성"), Share("일반 뽑기", "#2FD06A")]
    private float _normalStar4Chance = 0.25f;

    [SerializeField, Percent, Setting("5성"), Share("일반 뽑기", "#A85CFF")]
    private float _normalStar5Chance = 0.05f;

    [Header("시그니쳐 뽑기 등급")]
    [SerializeField, Percent, Setting("4성"), Share("시그니쳐 뽑기", "#2FD06A")]
    private float _signatureStar4Chance = 0.80f;

    [SerializeField, Percent, Setting("5성"), Share("시그니쳐 뽑기", "#A85CFF")]
    private float _signatureStar5Chance = 0.20f;

    [SerializeField, Percent, Setting("5성이 시그니쳐 카드일 확률"), Tooltip("시그니쳐 뽑기에서 5성이 나왔을 때 노말 5성 대신 시그니쳐 카드가 나올 확률")]
    private float _signatureCardChanceOnStar5 = 0.15f;

    [Header("천장 · 기록")]
    [SerializeField, Min(0), Setting("천장 발동 횟수", "회"), Tooltip("일반 · 시그니쳐 각각 이 횟수째 뽑기에서 자기 팀 카드로 확정된다. 0 이면 천장 없음")]
    private int _pityLimit = 50;

    [SerializeField, Min(1), Setting("뽑기 기록 보관", "개"), Tooltip("기록 보기 10쪽 × 10줄. 넘으면 오래된 기록부터 지운다")]
    private int _historyLimit = 100;
}
