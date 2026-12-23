using System;
using UnityEngine;

/// <summary>
/// 포스트시즌 단계 1개의 보상 수량 (보너스 콘텐츠)
/// </summary>
[Serializable]
public struct PostSeasonReward
{
    public int Gold => _gold;
    public int GoldenGlovePoint => _goldenGlovePoint;
    public int SignatureTicket => _signatureTicket;
    public int GoldenGloveEnhanceCard => _goldenGloveEnhanceCard;

    [SerializeField, Min(0), Setting("골드"), Tooltip("골드")]
    private int _gold;

    [SerializeField, Min(0), Setting("골글 포인트"), Tooltip("골든글러브 포인트")]
    private int _goldenGlovePoint;

    [SerializeField, Min(0), Setting("시그 뽑기권"), Tooltip("시그니쳐 뽑기권")]
    private int _signatureTicket;

    [SerializeField, Min(0), Setting("골글 강화"), Tooltip("골든글러브 강화 전용 카드")]
    private int _goldenGloveEnhanceCard;
}
