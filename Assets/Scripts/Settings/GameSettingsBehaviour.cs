using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 게임 설정 한 묶음. 씬의 "게임 설정" 아래 자식 오브젝트에 붙고, 매니저는 이 값을 읽기만 한다.
/// 플레이 중 인스펙터에서 바꾼 값은 매번 읽는 값이면 바로 반영된다
/// </summary>
public abstract class GameSettingsBehaviour : MonoBehaviour
{
    /// <summary>
    /// 값끼리 맞지 않는 곳을 문장으로 담는다. 인스펙터가 패널 위쪽에 경고로 띄운다
    /// </summary>
    public virtual void CollectWarnings(List<string> warnings)
    {
    }
}
