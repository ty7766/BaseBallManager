using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 꼬리가 남는 불꽃 층. 불꽃마다 위치를 시각의 함수로 구하고, 지나온 자리를 이어 띠로 그린다 (모션 블러).
/// 전부 메시 하나라 불꽃 수와 상관없이 한 번에 그린다. 좌표는 이 층의 가운데가 원점이다
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class SparkFieldGraphic : MaskableGraphic
{
    private const string TexturePath = "UI/Fx/spark_streak";
    private const string MaterialPath = "UI/Materials/AdditiveFlare";
    private const int Capacity = 96;
    //꼬리를 나누는 마디 수 · 꼬리 끝 굵기(머리 대비)
    private const int Segments = 5;
    private const float TailWidth = 0.25f;
    //태어나 밝아지는 데 걸리는 수명 비율
    private const float FadeInPortion = 0.1f;

    /// <summary>
    /// 불꽃 한 줄기 그림
    /// </summary>
    public override Texture mainTexture => _streak != null ? _streak : base.mainTexture;

    private readonly List<Spark> _sparks = new List<Spark>(Capacity);
    private Texture _streak;
    private float _clock;

    /// <summary>
    /// 빈 불꽃 층을 만든다. 자리는 부른 쪽이 잡는다
    /// </summary>
    public static SparkFieldGraphic Create(Transform parent)
    {
        SparkFieldGraphic field = UiBuilder.CreateRect(parent, "Sparks").gameObject.AddComponent<SparkFieldGraphic>();

        field._streak = Resources.Load<Texture>(TexturePath);
        field.material = Resources.Load<Material>(MaterialPath);
        field.raycastTarget = false;

        return field;
    }

    /// <summary>
    /// from 에서 velocity 로 튀어 나가 공기 저항으로 느려진다. lift 는 초당 위로 붙는 속도 (음수면 떨어진다)
    /// </summary>
    public void Shoot(Vector2 from, Vector2 velocity, float drag, float lift, in SparkLook look)
    {
        _sparks.Add(new Spark(false, from, velocity, new Vector2(0f, lift), drag, look));
    }

    /// <summary>
    /// from 에서 control 쪽으로 휘어 to 까지 점점 빠르게 날아간다
    /// </summary>
    public void Fly(Vector2 from, Vector2 control, Vector2 to, in SparkLook look)
    {
        _sparks.Add(new Spark(true, from, control, to, 0f, look));
    }

    /// <summary>
    /// 지금 시각. 다 탄 불꽃은 걷어내고, 남은 것이 없으면 false
    /// </summary>
    public bool Advance(float clock)
    {
        if (_sparks.Count == 0)
            return false;

        _clock = clock;

        for (int i = _sparks.Count - 1; i >= 0; i--)
        {
            if (clock < _sparks[i].Look.Birth + _sparks[i].Look.Life)
                continue;

            _sparks[i] = _sparks[_sparks.Count - 1];
            _sparks.RemoveAt(_sparks.Count - 1);
        }

        SetVerticesDirty();

        return _sparks.Count > 0;
    }

    /// <summary>
    /// 모두 지운다
    /// </summary>
    public void Clear()
    {
        _sparks.Clear();
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper helper)
    {
        helper.Clear();

        for (int i = 0; i < _sparks.Count; i++)
        {
            float age = _clock - _sparks[i].Look.Birth;

            if (age > 0f)
                AddStrip(helper, _sparks[i], age);
        }
    }

    //머리에서 꼬리까지 지나온 자리를 따라 가늘어지는 띠 하나
    private static void AddStrip(VertexHelper helper, in Spark spark, float age)
    {
        Vector2 head = spark.GetPosition(age);
        Vector2 heading = head - spark.GetPosition(Mathf.Max(0f, age - spark.Look.Trail / Segments));

        if (heading.sqrMagnitude < 0.0001f)
            return;

        Vector2 direction = heading.normalized;
        Vector2 ahead = head + direction * (spark.Look.Width * 0.5f);
        Color32 color = spark.GetColor(age);
        int first = helper.currentVertCount;

        for (int i = 0; i <= Segments; i++)
        {
            float back = (float)i / Segments;
            Vector2 point = i == 0 ? ahead : spark.GetPosition(Mathf.Max(0f, age - spark.Look.Trail * back));

            if (i > 0 && (ahead - point).sqrMagnitude > 0.0001f)
                direction = (ahead - point).normalized;

            Vector2 side = new Vector2(-direction.y, direction.x) * (spark.Look.Width * 0.5f * Mathf.Lerp(1f, TailWidth, back));

            helper.AddVert(point + side, color, new Vector4(1f - back, 1f, 0f, 0f));
            helper.AddVert(point - side, color, new Vector4(1f - back, 0f, 0f, 0f));

            if (i == 0)
                continue;

            int corner = first + i * 2;

            helper.AddTriangle(corner - 2, corner - 1, corner);
            helper.AddTriangle(corner, corner - 1, corner + 1);
        }
    }

    /// <summary>
    /// 불꽃 하나의 생김새: 태어나는 시각 · 수명 · 굵기 · 꼬리 길이(초) · 색
    /// </summary>
    public readonly struct SparkLook
    {
        public float Birth { get; }
        public float Life { get; }
        public float Width { get; }
        public float Trail { get; }
        public Color Color { get; }

        public SparkLook(float birth, float life, float width, float trail, Color color)
        {
            Birth = birth;
            Life = life;
            Width = width;
            Trail = trail;
            Color = color;
        }
    }

    //튀어 나가는 불꽃은 (출발점 · 속도 · 가속), 날아가는 불꽃은 (출발점 · 휘는 점 · 도착점)
    private readonly struct Spark
    {
        public SparkLook Look { get; }

        private readonly bool _flies;
        private readonly Vector2 _from;
        private readonly Vector2 _middle;
        private readonly Vector2 _last;
        private readonly float _drag;

        public Spark(bool flies, Vector2 from, Vector2 middle, Vector2 last, float drag, in SparkLook look)
        {
            Look = look;
            _flies = flies;
            _from = from;
            _middle = middle;
            _last = last;
            _drag = drag;
        }

        //태어난 지 age 초 뒤 위치
        public Vector2 GetPosition(float age)
        {
            if (_flies)
            {
                float t = Mathf.Pow(Mathf.Clamp01(age / Look.Life), 1.7f);
                float rest = 1f - t;

                return _from * (rest * rest) + _middle * (2f * rest * t) + _last * (t * t);
            }

            return _from + _middle * ((1f - Mathf.Exp(-_drag * age)) / _drag) + _last * (0.5f * age * age);
        }

        //태어날 때 밝아지고, 튀는 불꽃은 수명 끝으로 갈수록 꺼진다
        public Color GetColor(float age)
        {
            float spent = age / Look.Life;
            float alpha = Mathf.Clamp01(spent / FadeInPortion) * (_flies ? 1f : 1f - spent * spent);

            return UiPalette.WithAlpha(Look.Color, Look.Color.a * alpha);
        }
    }
}
