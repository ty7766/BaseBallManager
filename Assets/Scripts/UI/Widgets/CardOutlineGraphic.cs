using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 카드 모양(오른쪽 위 · 왼쪽 아래를 깎은 꼴) 테두리 선. 그림이 아니라 메시라 크기를 키워도 선이 또렷하다.
/// 카드가 자리에 앉을 때 카드에서 한 겹 떨어져 나와 퍼지며 사라지는 메아리로 쓴다
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class CardOutlineGraphic : MaskableGraphic
{
    private const int CornerCount = 6;
    private const int RingCount = 4;
    //깎인 귀퉁이 다리 ÷ 카드 폭 (card_shape.py 와 같은 비율) · 선을 밖으로 밀 때 다리가 길어지는 비율 (2 - √2)
    private const float ChamferRatio = 72f / CardView.BaseWidth;
    private const float ChamferGrowth = 0.5858f;
    //계단이 보이지 않게 선 안팎을 녹이는 폭
    private const float Feather = 1.5f;

    [SerializeField] private float _thickness = 6f;

    private UiTween _echoTween;

    /// <summary>
    /// 가운데를 축으로 커지는 숨은 테두리를 만든다. 크기는 카드 폭으로 정한다
    /// </summary>
    public static CardOutlineGraphic Create(Transform parent, string name, float cardWidth, float thickness)
    {
        RectTransform rect = UiBuilder.CreateRect(parent, name);
        CardOutlineGraphic outline = rect.gameObject.AddComponent<CardOutlineGraphic>();

        rect.sizeDelta = new Vector2(cardWidth, cardWidth * CardView.BaseHeight / CardView.BaseWidth);
        outline._thickness = thickness;
        outline.raycastTarget = false;
        rect.gameObject.SetActive(false);

        return outline;
    }

    /// <summary>
    /// 카드 크기에서 growth 배까지 퍼지며 옅어진다. 끝나면 숨는다
    /// </summary>
    public void PlayEcho(Color echoColor, float growth, float duration)
    {
        StopEcho();
        gameObject.SetActive(true);

        _echoTween = UiAnimator.Play(duration, t =>
        {
            float scale = Mathf.LerpUnclamped(1f, growth, t);

            rectTransform.localScale = new Vector3(scale, scale, 1f);
            color = UiPalette.WithAlpha(echoColor, echoColor.a * (1f - t));
        }, StopEcho);
    }

    /// <summary>
    /// 퍼지던 것을 멈추고 숨긴다
    /// </summary>
    public void StopEcho()
    {
        UiAnimator.Cancel(_echoTween);
        _echoTween = null;
        rectTransform.localScale = Vector3.one;
        gameObject.SetActive(false);
    }

    //바깥 녹임 → 선 바깥 → 선 안쪽 → 안쪽 녹임 네 겹을 이어 띠로 만든다
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        Rect rect = GetPixelAdjustedRect();
        Color32 solid = color;
        Color32 clear = UiPalette.WithAlpha(color, 0f);

        mesh.Clear();
        AddRing(mesh, rect, Feather, clear);
        AddRing(mesh, rect, 0f, solid);
        AddRing(mesh, rect, -_thickness, solid);
        AddRing(mesh, rect, -_thickness - Feather, clear);

        for (int ring = 0; ring < RingCount - 1; ring++)
        {
            for (int corner = 0; corner < CornerCount; corner++)
            {
                int next = (corner + 1) % CornerCount;
                int outer = ring * CornerCount;
                int inner = outer + CornerCount;

                mesh.AddTriangle(outer + corner, outer + next, inner + next);
                mesh.AddTriangle(inner + next, inner + corner, outer + corner);
            }
        }
    }

    //카드 모양을 offset 만큼 밖으로(음수면 안으로) 민 여섯 꼭짓점. 왼쪽 위부터 시계 방향
    private static void AddRing(VertexHelper mesh, Rect rect, float offset, Color32 ringColor)
    {
        float chamfer = Mathf.Max(0f, rect.width * ChamferRatio + offset * ChamferGrowth);
        float left = rect.xMin - offset;
        float right = rect.xMax + offset;
        float bottom = rect.yMin - offset;
        float top = rect.yMax + offset;

        mesh.AddVert(new Vector3(left, top), ringColor, Vector4.zero);
        mesh.AddVert(new Vector3(right - chamfer, top), ringColor, Vector4.zero);
        mesh.AddVert(new Vector3(right, top - chamfer), ringColor, Vector4.zero);
        mesh.AddVert(new Vector3(right, bottom), ringColor, Vector4.zero);
        mesh.AddVert(new Vector3(left + chamfer, bottom), ringColor, Vector4.zero);
        mesh.AddVert(new Vector3(left, bottom + chamfer), ringColor, Vector4.zero);
    }
}
