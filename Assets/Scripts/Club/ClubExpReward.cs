using System;
using UnityEngine;

/// <summary>
/// 내 경기 1건에 받는 구단 경험치 (이겼을 때 · 지거나 비겼을 때)
/// </summary>
[Serializable]
public struct ClubExpReward
{
    public int Win => _win;
    public int NotWin => _notWin;

    [SerializeField, Min(0), Setting("승리"), Tooltip("이긴 경기 1건의 경험치")]
    private int _win;

    [SerializeField, Min(0), Setting("패배 · 무승부"), Tooltip("지거나 비긴 경기 1건의 경험치")]
    private int _notWin;

    public ClubExpReward(int win, int notWin)
    {
        _win = win;
        _notWin = notWin;
    }
}
