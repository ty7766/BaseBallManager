using UnityEngine;

/// <summary>
/// 카드와 라인업이 지금까지 닿은 최고 기록(강화 단계 · 훈련 레벨 · 팀 OVR)을 누적 기록에 올린다.
/// 카드를 재료로 쓰거나 라인업을 낮춰도 한 번 오른 기록은 내려가지 않는다
/// </summary>
public static class GrowthRecorder
{
    /// <summary>
    /// 카드 한 장을 키운 뒤에 부른다. 라인업에 있는 카드일 수 있어 팀 OVR 도 다시 본다
    /// </summary>
    public static void RecordCard(CardInstance card)
    {
        RaiseCard(card);
        RecordTeamOvr();
    }

    /// <summary>
    /// 라인업이 바뀐 뒤에 부른다. 빈칸이 남아 있으면 아직 팀 전체의 평균이 아니라서 세지 않는다
    /// </summary>
    public static void RecordTeamOvr()
    {
        if (LineUpManager.Instance == null || LineUpManager.Instance.HasEmptySlot())
            return;

        PlayRecordManager.RaiseTo(PlayRecordType.TeamOvrReached, ToWholeOvr(LineUpCards.GetAverageOvr()));
    }

    /// <summary>
    /// 가진 카드 전부와 라인업을 본다. 이 기록이 생기기 전 저장도 지금 상태만큼은 인정한다
    /// </summary>
    public static void RecordAll()
    {
        if (InventoryManager.Instance == null)
            return;

        foreach (CardInstance card in InventoryManager.Instance.GetAllCards())
            RaiseCard(card);

        RecordTeamOvr();
    }

    //카드 한 장의 강화 단계와 훈련 레벨을 최고 기록과 견준다
    private static void RaiseCard(CardInstance card)
    {
        PlayRecordManager.RaiseTo(PlayRecordType.CardEnhanceReached, card.EnhanceLevel);
        PlayRecordManager.RaiseTo(PlayRecordType.CardTrainReached, card.TrainLevel);
    }

    //라인업 화면이 보여 주는 소수 첫째 자리까지 맞춘 뒤 버린다. 화면에 80.0 으로 보이면 80 이다
    private static int ToWholeOvr(float averageOvr)
    {
        return Mathf.RoundToInt(averageOvr * 10f) / 10;
    }
}
