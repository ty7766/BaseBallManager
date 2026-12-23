using System;
using UnityEngine;

/// <summary>
/// 지금 저장된 사진에서 얼마나 키우고 옮겼는지. 좌표는 사진 틀(768×960) 비율 — 왼쪽 위 (0, 0) · 오른쪽 아래 (1, 1).
/// 틀의 점 q 는 Zoom × q + Offset 으로 간다
/// </summary>
[Serializable]
public struct PhotoPlacement
{
    public const float MinZoom = 0.5f;
    public const float MaxZoom = 2f;

    /// <summary>
    /// 아무것도 옮기지 않은 상태
    /// </summary>
    public static PhotoPlacement Identity => new PhotoPlacement(1f, Vector2.zero);

    public float Zoom => _zoom;
    public Vector2 Offset => _offset;
    public bool IsIdentity => Mathf.Approximately(_zoom, 1f) && _offset.sqrMagnitude < 1e-9f;

    //이보다 멀리 옮기면 선수가 틀 밖으로 사라져 되찾기 어렵다
    private const float MaxOffset = 1.5f;

    [SerializeField] private float _zoom;
    [SerializeField] private Vector2 _offset;

    private PhotoPlacement(float zoom, Vector2 offset)
    {
        _zoom = zoom;
        _offset = new Vector2(Mathf.Clamp(offset.x, -MaxOffset, MaxOffset), Mathf.Clamp(offset.y, -MaxOffset, MaxOffset));
    }

    /// <summary>
    /// delta 만큼 옮긴다 (틀 비율, 아래가 +)
    /// </summary>
    public PhotoPlacement Move(Vector2 delta)
    {
        return new PhotoPlacement(_zoom, _offset + delta);
    }

    /// <summary>
    /// 틀의 pivot 자리에 보이던 것이 그대로 있도록 크기를 바꾼다
    /// </summary>
    public PhotoPlacement ZoomAt(Vector2 pivot, float zoom)
    {
        float clamped = Mathf.Clamp(zoom, MinZoom, MaxZoom);

        return new PhotoPlacement(clamped, pivot - (pivot - _offset) * (clamped / _zoom));
    }

    /// <summary>
    /// 저장된 사진에서 cell 에 있던 것이 옮겨 간 칸
    /// </summary>
    public Rect Apply(Rect cell)
    {
        return new Rect(cell.position * _zoom + _offset, cell.size * _zoom);
    }
}
