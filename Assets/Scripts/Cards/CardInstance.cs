using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// CSV 파일에서 뽑아온 카드들의 속성과 잠금/훈련/강화/돌파 속성
/// </summary>
public class CardInstance
{
    /// <summary>
    /// 훈련으로 오르는 세부 스탯 수. 훈련 분배 배열의 길이 계약이다
    /// </summary>
    public const int TrainStatCount = 4;

    public int InstanceId { get; private set; }              //인스턴스ID
    public int CardId { get; private set; }                  //카드 ID - CSV와 연결
    public int EnhanceLevel { get; private set; }            //강화 레벨
    public int EnhancePoint { get; private set; }            //다음 강화 레벨까지 모은 포인트
    public int TrainLevel { get; private set; }              //훈련 레벨
    public bool IsLocked { get; private set; }               //잠금 상태
    public bool BreakthroughUsed { get; private set; }       //훈련 돌파 사용 여부
    public IReadOnlyList<int> TrainDelta => _trainDelta;     //훈련 스탯 분배값

    private readonly int[] _trainDelta;

    /// <summary>
    /// 신규 카드 획득 시 초기 값 생성자
    /// </summary>
    public CardInstance(int instanceId, int cardId)
    {
        InstanceId = instanceId;
        CardId = cardId;
        TrainLevel = 1;
        EnhanceLevel = 0;
        EnhancePoint = 0;
        IsLocked = false;
        BreakthroughUsed = false;
        _trainDelta = new int[TrainStatCount];
    }

    /// <summary>
    /// 세이브 복원 전용 생성자 - 저장된 상태를 그대로 되살린다
    /// </summary>
    public CardInstance(int instanceId, int cardId, int enhanceLevel, int enhancePoint, int trainLevel,
        bool breakthroughUsed, int[] trainDelta, bool isLocked)
        :this(instanceId, cardId)
    {
        EnhanceLevel = enhanceLevel;
        EnhancePoint = enhancePoint;
        TrainLevel = trainLevel;
        BreakthroughUsed = breakthroughUsed;
        IsLocked = isLocked;

        if (trainDelta == null || trainDelta.Length != TrainStatCount)
        {
            Debug.LogError($"[CardInstance]: 복원할 훈련 분배값이 올바르지 않습니다 (instanceId {instanceId})");
            return;
        }

        Array.Copy(trainDelta, _trainDelta, TrainStatCount);
    }

    /// <summary>
    /// 카드 잠금 설정
    /// </summary>
    public void SetLocked(bool locked)
    {
        IsLocked = locked;
    }

    /// <summary>
    /// 강화 결과(레벨 · 모은 포인트) 반영
    /// </summary>
    public void ApplyEnhance(EnhanceProgress progress)
    {
        EnhanceLevel = progress.Level;
        EnhancePoint = progress.Point;
    }

    /// <summary>
    /// 훈련 레벨을 levels 만큼 올리고 스탯 분배를 반영한다
    /// </summary>
    public bool ApplyTrain(int[] increasedStat, int levels)
    {
        if (increasedStat == null || increasedStat.Length != TrainStatCount)
        {
            Debug.LogError($"[CardInstance]: 훈련 분배 값이 올바르지 않습니다. (instanceId) = {InstanceId}");
            return false;
        }

        for (int i = 0; i < TrainStatCount; i++)
            _trainDelta[i] += increasedStat[i];

        TrainLevel += levels;
        return true;
    }

    /// <summary>
    /// 돌파 완료 표시
    /// </summary>
    public void ApplyBreakthrough()
    {
        BreakthroughUsed = true;
    }
}
