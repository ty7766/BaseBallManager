using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 카드 한 장을 둘러싼 강화 · 훈련 연출. 카드 뒤에 기운, 카드 앞에 충격파와 불꽃을 그린다.
/// 모든 층을 시계 하나로 움직이고, 다 끝나면 스스로 멈춰 아무것도 그리지 않는다. 프리팹에 굽지 않고 런타임에만 만든다
/// </summary>
public sealed class CardUpgradeFxView : UiWidgetBehaviour
{
    private const string NoisePath = "UI/Fx/energy_noise";
    private const string AuraMaterialPath = "UI/Materials/EnergyAura";
    private const string ImpactMaterialPath = "UI/Materials/UpgradeImpact";
    //기운 칸이 카드 밖으로 나가는 여백 · 충격파 칸 한 변 (카드 폭 비율)
    private const float AuraSideMargin = 0.45f;
    private const float AuraTopMargin = 0.8f;
    private const float AuraBottomMargin = 0.3f;
    private const float ImpactSize = 2.1f;
    //모으기: 기운이 차오르는 세기 · 끝나고 꺼지는 시간 · 빨려 드는 불꽃
    private const float ChargeStrength = 0.45f;
    private const float ChargeRelease = 0.35f;
    private const float GatherPerSecond = 26f;
    private const float GatherLife = 0.42f;
    //성공: 기운이 확 올랐다 꺼지는 세기와 시간 · 충격파 세기와 길이 · 튀는 불꽃 수
    private const float ImpactStrength = 0.68f;
    private const float ImpactAttack = 0.05f;
    private const float ImpactRelease = 0.75f;
    private const float ImpactAlpha = 0.7f;
    private const float ImpactSeconds = 0.55f;
    private const int BurstCount = 26;
    //훈련: 기운이 짧게 솟는 세기와 시간 · 카드 옆으로 솟는 불꽃 수
    private const float RiseStrength = 0.5f;
    private const float RiseAttack = 0.1f;
    private const float RiseRelease = 0.55f;
    private const int RiseCount = 16;
    //능력치로 날아가는 빛줄기: 처음 뜨는 시각 · 줄기 간격 · 나는 시간
    private const float FlyDelay = 0.06f;
    private const float FlyStagger = 0.05f;
    private const float FlySeconds = 0.3f;
    //한 프레임이 길어도 연출이 건너뛰지 않게 한다
    private const float MaxStep = 0.05f;

    private static readonly int TipColorId = Shader.PropertyToID("_TipColor");
    private static readonly int ClockId = Shader.PropertyToID("_Clock");
    private static readonly int SpanId = Shader.PropertyToID("_Span");
    private static readonly int ProgressId = Shader.PropertyToID("_Progress");
    private static readonly int SeedId = Shader.PropertyToID("_Seed");

    private RectTransform _front;
    private RawImage _aura;
    private RawImage _impact;
    private SparkFieldGraphic _sparks;
    private Material _auraMaterial;
    private Material _impactMaterial;
    private UpgradeFxStyle _style;
    private Vector2 _cardSize;
    private float _clock;
    private float _impactStart;
    private bool _impactRunning;
    private Envelope _auraEnvelope;

    //시계를 돌리고, 남은 연출이 없으면 멈춘다
    private void Update()
    {
        _clock += Mathf.Min(Time.unscaledDeltaTime, MaxStep);

        bool auraAlive = DrawAura();
        bool impactAlive = DrawImpact();
        bool sparksAlive = _sparks.Advance(_clock);

        if (!auraAlive && !impactAlive && !sparksAlive)
            Stop();
    }

    private void OnDestroy()
    {
        Destroy(_auraMaterial);
        Destroy(_impactMaterial);
    }

    /// <summary>
    /// panel 안의 카드 앞뒤에 층을 끼운다
    /// </summary>
    public static CardUpgradeFxView Create(RectTransform panel, RectTransform card)
    {
        CardUpgradeFxView view = CreateNode<CardUpgradeFxView>(panel, "UpgradeFxBack");

        view.BuildLayers(panel, card);
        view.Stop();

        return view;
    }

    /// <summary>
    /// 빛 색을 정한다. 연출을 시작하기 전에 부른다
    /// </summary>
    public void SetStyle(UpgradeFxStyle style)
    {
        _style = style;
        _aura.color = style.Core;
        _impact.color = UiPalette.WithAlpha(style.Core, ImpactAlpha);
        _auraMaterial.SetColor(TipColorId, style.Tip);
        _impactMaterial.SetColor(TipColorId, style.Tip);
    }

    /// <summary>
    /// seconds 동안 불꽃이 카드로 빨려 들며 기운이 차오른다 (강화 막대가 차는 동안)
    /// </summary>
    public void PlayCharge(float seconds)
    {
        Begin();
        _auraEnvelope = new Envelope(_clock, 0f, ChargeStrength, seconds, ChargeRelease);

        int count = Mathf.RoundToInt(GatherPerSecond * seconds);

        for (int i = 0; i < count; i++)
        {
            Vector2 direction = RandomDirection();
            Vector2 from = direction * (_cardSize.y * Random.Range(0.75f, 1.05f));
            Vector2 bend = new Vector2(-direction.y, direction.x) * (_cardSize.x * 0.35f);

            _sparks.Fly(from, from * 0.55f + bend, direction * (_cardSize.x * 0.3f),
                CreateLook(Random.Range(0f, Mathf.Max(0f, seconds - GatherLife)), GatherLife, Random.Range(8f, 14f), 0.13f));
        }
    }

    /// <summary>
    /// 섬광 · 얇은 충격파가 한 번 퍼지고 불꽃이 튄다 (강화 · 돌파 성공)
    /// </summary>
    public void PlayImpact()
    {
        Begin();
        _auraEnvelope = new Envelope(_clock, _auraEnvelope.Evaluate(_clock), ImpactStrength, ImpactAttack, ImpactRelease);
        _impactStart = _clock;
        _impactRunning = true;
        _impactMaterial.SetFloat(SeedId, Random.value);
        _impact.gameObject.SetActive(true);

        for (int i = 0; i < BurstCount; i++)
        {
            Vector2 direction = RandomDirection();
            Vector2 from = new Vector2(direction.x * _cardSize.x, direction.y * _cardSize.y) * 0.46f;

            _sparks.Shoot(from, direction * Random.Range(450f, 1250f), 3.6f, -420f,
                CreateLook(0f, Random.Range(0.4f, 0.8f), Random.Range(8f, 16f), 0.06f));
        }
    }

    /// <summary>
    /// 기운이 짧게 솟고 카드 옆으로 불꽃이 올라간다 (훈련 · 포인트만 채운 강화)
    /// </summary>
    public void PlayRise()
    {
        Begin();
        _auraEnvelope = new Envelope(_clock, _auraEnvelope.Evaluate(_clock), RiseStrength, RiseAttack, RiseRelease);

        for (int i = 0; i < RiseCount; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            Vector2 from = new Vector2(side * _cardSize.x * Random.Range(0.44f, 0.6f), _cardSize.y * Random.Range(-0.5f, 0.1f));

            _sparks.Shoot(from, new Vector2(0f, Random.Range(420f, 900f)), 2.4f, 0f,
                CreateLook(Random.Range(0f, 0.2f), Random.Range(0.3f, 0.55f), Random.Range(7f, 12f), 0.1f));
        }
    }

    /// <summary>
    /// 카드에서 target 으로 빛줄기 하나를 날리고 닿기까지 걸리는 시간을 돌려준다. order 만큼 늦게 뜬다
    /// </summary>
    public float PlayFlight(RectTransform target, int order)
    {
        Begin();

        Vector2 to = _front.InverseTransformPoint(target.TransformPoint(target.rect.center));
        Vector2 from = new Vector2(_cardSize.x * 0.42f, Mathf.Lerp(to.y, 0f, 0.5f));
        Vector2 bend = new Vector2(Mathf.Lerp(from.x, to.x, 0.4f), Mathf.Max(from.y, to.y) + _cardSize.y * 0.16f);
        float birth = FlyDelay + FlyStagger * order;

        _sparks.Fly(from, bend, to, CreateLook(birth, FlySeconds, 24f, 0.12f));

        return birth + FlySeconds;
    }

    /// <summary>
    /// 바로 멈추고 모두 지운다 (대상 카드를 바꾸거나 화면을 떠날 때)
    /// </summary>
    public void Stop()
    {
        enabled = false;
        _clock = 0f;
        _auraEnvelope = default;
        _impactRunning = false;
        _sparks.Clear();
        _aura.gameObject.SetActive(false);
        _impact.gameObject.SetActive(false);
        _front.gameObject.SetActive(false);
    }

    //카드 뒤 기운 · 카드 앞 충격파와 불꽃. 카드와 같은 자리에 둔다
    private void BuildLayers(RectTransform panel, RectTransform card)
    {
        Texture noise = Resources.Load<Texture>(NoisePath);

        _cardSize = card.sizeDelta;
        CopyPlace(Root, card);
        Root.SetAsFirstSibling();

        _front = UiBuilder.CreateRect(panel, "UpgradeFxFront");
        CopyPlace(_front, card);
        _front.SetAsLastSibling();

        Vector2 auraSpan = new Vector2(1f + AuraSideMargin * 2f, _cardSize.y / _cardSize.x + AuraTopMargin + AuraBottomMargin);
        float auraCenter = (_cardSize.y / _cardSize.x * 0.5f + AuraBottomMargin) / auraSpan.y;

        _aura = CreateLayer(Root, "Aura", noise, AuraMaterialPath, auraSpan * _cardSize.x, new Vector2(0.5f, auraCenter), out _auraMaterial);
        _auraMaterial.SetVector(SpanId, new Vector4(auraSpan.x, auraSpan.y, 0.5f, auraCenter));

        _impact = CreateLayer(_front, "Impact", noise, ImpactMaterialPath, Vector2.one * (ImpactSize * _cardSize.x),
            new Vector2(0.5f, 0.5f), out _impactMaterial);

        _sparks = SparkFieldGraphic.Create(_front);
        UiBuilder.Stretch(_sparks.rectTransform, 0f, 0f, 0f, 0f);
    }

    //노이즈를 입힌 칸 하나. 머티리얼은 진행값을 따로 넣어야 하므로 복제한다
    private static RawImage CreateLayer(RectTransform parent, string name, Texture noise, string materialPath, Vector2 size,
        Vector2 pivot, out Material material)
    {
        RectTransform rect = UiBuilder.CreateRect(parent, name);
        RawImage layer = rect.gameObject.AddComponent<RawImage>();

        material = new Material(Resources.Load<Material>(materialPath));
        layer.texture = noise;
        layer.material = material;
        layer.raycastTarget = false;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = pivot;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;

        return layer;
    }

    //카드와 같은 자리 · 크기
    private static void CopyPlace(RectTransform rect, RectTransform source)
    {
        rect.anchorMin = source.anchorMin;
        rect.anchorMax = source.anchorMax;
        rect.pivot = source.pivot;
        rect.sizeDelta = source.sizeDelta;
        rect.anchoredPosition = source.anchoredPosition;
    }

    //멈춰 있었으면 시계를 다시 돌린다
    private void Begin()
    {
        enabled = true;
        _front.gameObject.SetActive(true);
    }

    //기운 세기를 입힌다. 꺼졌으면 false
    private bool DrawAura()
    {
        bool alive = _clock < _auraEnvelope.End;

        _aura.gameObject.SetActive(alive);

        if (!alive)
            return false;

        _aura.color = UiPalette.WithAlpha(_style.Core, _auraEnvelope.Evaluate(_clock));
        _auraMaterial.SetFloat(ClockId, _clock);

        return true;
    }

    //충격파 진행을 넘긴다. 끝났으면 false
    private bool DrawImpact()
    {
        if (!_impactRunning)
            return false;

        float progress = (_clock - _impactStart) / ImpactSeconds;

        _impactRunning = progress < 1f;
        _impact.gameObject.SetActive(_impactRunning);
        _impactMaterial.SetFloat(ProgressId, Mathf.Clamp01(progress));

        return _impactRunning;
    }

    //지금부터 delay 뒤에 태어나는 불꽃. 색은 안쪽 색 · 끝 색 사이에서 고른다
    private SparkFieldGraphic.SparkLook CreateLook(float delay, float life, float width, float trail)
    {
        return new SparkFieldGraphic.SparkLook(_clock + delay, life, width, trail, Color.Lerp(_style.Core, _style.Tip, Random.value * 0.7f));
    }

    //임의 방향
    private static Vector2 RandomDirection()
    {
        float angle = Random.value * Mathf.PI * 2f;

        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    }

    //기운 세기 곡선: from 에서 attack 동안 peak 까지 오르고 release 동안 꺼진다
    private readonly struct Envelope
    {
        public float End { get; }

        private readonly float _start;
        private readonly float _from;
        private readonly float _peak;
        private readonly float _attack;
        private readonly float _release;

        public Envelope(float start, float from, float peak, float attack, float release)
        {
            _start = start;
            _from = from;
            _peak = peak;
            _attack = attack;
            _release = release;
            End = start + attack + release;
        }

        public float Evaluate(float clock)
        {
            if (clock >= End)
                return 0f;

            float elapsed = clock - _start;

            return elapsed < _attack
                ? Mathf.Lerp(_from, _peak, elapsed / _attack)
                : _peak * (1f - Mathf.SmoothStep(0f, 1f, (elapsed - _attack) / _release));
        }
    }
}
