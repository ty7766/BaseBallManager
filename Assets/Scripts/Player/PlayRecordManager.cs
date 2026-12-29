using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 경기 · 육성 · 뽑기 횟수 같은 누적 기록 보관. 숫자만 쌓고, 그것으로 무엇을 할지(업적)는 모른다
/// </summary>
public class PlayRecordManager : SingletonBehaviour<PlayRecordManager>
{
    private static readonly int TypeCount = Enum.GetValues(typeof(PlayRecordType)).Length;

    /// <summary>
    /// 세이브 저장용 읽기 전용 뷰. 자리 번호가 (int)PlayRecordType 이다
    /// </summary>
    public IReadOnlyList<int> Values => _values;

    private readonly int[] _values = new int[TypeCount];

    /// <summary>
    /// 지금까지 쌓인 값
    /// </summary>
    public static int Get(PlayRecordType type)
    {
        return IsReady(type) ? Instance._values[(int)type] : 0;
    }

    /// <summary>
    /// 기록을 더한다. 행동이 성공한 뒤에 부른다
    /// </summary>
    public static void Add(PlayRecordType type, int amount = 1)
    {
        if (!IsReady(type))
            return;

        if (amount <= 0)
        {
            Debug.LogWarning($"[PlayRecordManager]: 더할 양이 {amount}입니다 ({type})");
            return;
        }

        int current = Instance._values[(int)type];

        Instance._values[(int)type] = current > int.MaxValue - amount ? int.MaxValue : current + amount;
    }

    /// <summary>
    /// 최고 기록을 갱신한다. 지금 값보다 낮으면 그대로 둔다
    /// </summary>
    public static void RaiseTo(PlayRecordType type, int value)
    {
        if (IsReady(type) && value > Instance._values[(int)type])
            Instance._values[(int)type] = value;
    }

    /// <summary>
    /// 이어지던 기록(연승)이 끊겼을 때 0 으로 되돌린다
    /// </summary>
    public static void Clear(PlayRecordType type)
    {
        if (IsReady(type))
            Instance._values[(int)type] = 0;
    }

    /// <summary>
    /// 세이브 복원. 두 배열은 같은 길이이며 인덱스가 서로 대응한다. 기록이 생기기 전 세이브(null)는 모두 0 이다
    /// </summary>
    public void Restore(int[] types, int[] values)
    {
        Array.Clear(_values, 0, _values.Length);

        if (types == null || values == null)
            return;

        for (int i = 0; i < types.Length; i++)
        {
            if (IsKnownType(types[i]))
                _values[types[i]] = values[i];
            else
                Debug.LogWarning($"[PlayRecordManager]: 세이브의 알 수 없는 기록({types[i]})을 건너뜁니다");
        }
    }

    //매니저가 씬에 있고 셀 수 있는 종류인지
    private static bool IsReady(PlayRecordType type)
    {
        if (Instance == null)
        {
            Debug.LogError($"[PlayRecordManager]: 씬에 없어 {type} 기록을 다룰 수 없습니다");
            return false;
        }

        if (IsKnownType((int)type))
            return true;

        Debug.LogError($"[PlayRecordManager]: 알 수 없는 기록 종류입니다 ({(int)type})");
        return false;
    }

    //None 을 뺀 enum 범위 안인지
    private static bool IsKnownType(int type)
    {
        return type > (int)PlayRecordType.None && type < TypeCount;
    }
}
