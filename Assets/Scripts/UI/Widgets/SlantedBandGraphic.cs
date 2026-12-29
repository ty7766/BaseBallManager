using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 양 끝이 비스듬한 단색 가로 띠 (중계 화면이 바뀔 때 쓸고 지나가는 면). 윗변이 아랫변보다 _slant 만큼 오른쪽에 있다
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class SlantedBandGraphic : MaskableGraphic
{
    [SerializeField] private float _slant;

    /// <summary>
    /// 띠 하나를 만든다. 자리는 부른 쪽이 잡는다
    /// </summary>
    public static SlantedBandGraphic Create(Transform parent, string name, float slant)
    {
        SlantedBandGraphic band = UiBuilder.CreateRect(parent, name).gameObject.AddComponent<SlantedBandGraphic>();

        band._slant = slant;
        band.raycastTarget = false;

        return band;
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        Rect rect = GetPixelAdjustedRect();
        Color32 bandColor = color;

        mesh.Clear();
        mesh.AddVert(new Vector3(rect.xMin, rect.yMin), bandColor, Vector4.zero);
        mesh.AddVert(new Vector3(rect.xMin + _slant, rect.yMax), bandColor, Vector4.zero);
        mesh.AddVert(new Vector3(rect.xMax, rect.yMax), bandColor, Vector4.zero);
        mesh.AddVert(new Vector3(rect.xMax - _slant, rect.yMin), bandColor, Vector4.zero);
        mesh.AddTriangle(0, 1, 2);
        mesh.AddTriangle(2, 3, 0);
    }
}
