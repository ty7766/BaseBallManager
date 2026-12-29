using System;
using System.Collections.Generic;
using TMPro;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 카드 1장 (명세 1-2 레이어 구조 · 6-6 좌표). 누르면 앞면/뒷면이 바뀌고, 꾹 누르면 원형 게이지가 차서 상세 보기로 넘긴다.
/// 왼쪽 아래 자물쇠는 잠금 토글(상세 보기) 또는 잠금 표시다. 좌표는 1398×1957 기준으로 적고 생성 시 폭에 맞춰 일괄 축소한다
/// </summary>
public class CardView : UiWidgetBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    /// <summary>
    /// 카드 원본 규격 (명세 1-2)
    /// </summary>
    public const float BaseWidth = 1398f;
    public const float BaseHeight = 1957f;

    /// <summary>
    /// 사진 칸 (카드 좌표, 위에서부터). 카드보다 조금 크게 잡고 카드 모양 밖은 셰이더가 지운다(사진 레이어는 카드 전체 칸에 깔린다).
    /// 머리 높이는 별 아래에 두고 나머지를 키워 몸이 아래 · 좌우 테두리에서 잘린다
    /// </summary>
    public const float PhotoLeft = -57f;
    public const float PhotoTop = 185f;
    public const float PhotoWidth = 1512f;
    public const float PhotoHeight = 1891f;

    /// <summary>
    /// 길게 누르기로 치는 시간. 카드가 아닌 칸도 같은 시간을 쓴다
    /// </summary>
    public const float LongPressSeconds = 0.95f;

    private const int MaxStars = 5;
    private const int StatCount = 4;
    //별 그림 한 칸(그림자 자리 포함) · 보이는 별 · 별 사이 간격 · 칸 윗변
    private const float StarCell = 148f;
    private const float StarSize = 119f;
    private const float StarGap = 12f;
    private const float StarTop = 37f;
    private const float StatBarMaxStat = 200f;
    //뒷면 스탯 줄 (카드 좌표). 줄마다 이름 · 값을 쓰고 그 아래에 막대를 깐다
    private const float StatRowTop = 690f;
    private const float StatRowStep = 182f;
    private const float StatBarOffset = 114f;
    //뒷면 강화 · 훈련 줄. 스탯 아래에 한 줄씩 따로 쓴다 (왼쪽 아래 자물쇠 위에서 끝난다)
    private const float EnhanceRowTop = 1450f;
    private const float TrainRowTop = 1570f;
    private const float BackRowHeight = 110f;
    //뒷면 왼쪽 여백 (스탯 이름 · 막대 · 성장 줄)
    private const float BackContentLeft = 90f;
    private const float StatBarHeight = 40f;
    //스탯이 StatBarMaxStat 일 때 막대가 꽉 차는 폭
    private const float StatBarFullWidth = 1218f;
    //강화 숫자 크기. 두 자리(+10)는 메달 안에 들도록 줄인다
    private const float EnhanceFontSize = 142f;
    private const float EnhanceWideFontSize = 116f;
    //강화 메달 (카드 좌표). 팀 로고와 가운데를 맞춰 바로 아래에 둔다
    private const float EnhanceBadgeWidth = 322f;
    private const float EnhanceBadgeHeight = EnhanceBadgeWidth * 208f / 240f;
    private const float EnhanceBadgeLeft = 1196f - EnhanceBadgeWidth * 0.5f;
    private const float EnhanceBadgeTop = 392f;
    //이름 뒤 연도는 한 칸 띄우고 조금 작게 쓴다 (곽빈 '26)
    private const string YearOpenTag = "<size=85%> '";
    private const string YearCloseTag = "</size>";
    //OVR 칸 (카드 좌표). 세 자리는 두 자리가 차지하는 가장 넓은 폭에 맞춰 가로로만 누른다
    private const float OvrLeft = 46f;
    //OVR · 포지션은 위 테두리에서 조금 띄운다
    private const float OvrTop = 70f;
    private const float PositionTop = 322f;
    private const float OvrWidth = 320f;
    //조합 결과 자리에 띄우는 물음표 크기 (카드 좌표계)
    private const float UnknownMarkSize = 520f;
    //이만큼 누르고 있으면 상세 보기로 넘긴다. 보통 터치(0.3초 안쪽)에는 게이지가 뜨지 않도록 그 뒤부터 채운다
    private const float PressGaugeDelay = 0.4f;
    //게이지 지름 (카드 폭 비율)
    private const float PressGaugeRatio = 0.42f;
    private const string PressRingSprite = "Common/press_ring";
    private const string PressDiscSprite = "Common/press_disc";
    //왼쪽 아래 자물쇠 (카드 좌표)
    private const float LockLeft = 36f;
    private const float LockTop = 1747f;
    private const float LockSize = 176f;
    private const string LockClosedSprite = "Card/lock_closed";
    private const string LockOpenSprite = "Card/lock_open";
    //팀이 정해지지 않은 카드의 로고 자리
    private const string UnknownTeamSprite = "Card/icon_team_unknown";
    //오른쪽 위 로고 칸 (카드 그림 좌표)
    private const float LogoLeft = 1046f;
    private const float LogoTop = 60f;
    private const float LogoSize = 300f;
    //아직 만들지 않은 카드는 로고가 유일한 정보라 보통 카드보다 크게 보인다
    private const float SilhouetteLogoScale = 1.3f;
    //로고가 바뀌는 연출 — 작게 시작해 튀어나오는 구간(연출 길이 대비)과, 같은 모양이 한 겹 퍼지며 옅어지는 정도
    private const float LogoAppearSeconds = 0.45f;
    private const float LogoAppearFrom = 0.5f;
    private const float LogoPopPortion = 0.6f;
    private const float LogoEchoGrowth = 1.45f;
    private const float LogoEchoAlpha = 0.55f;
    private const string GlowSignatureSprite = "Card/card_fx_glow_signature";
    private const string GlowGoldenGloveSprite = "Card/card_fx_glow_goldenglove";
    //화면 폭이 이 이하인 카드는 썸네일 사진(320×400)으로 충분하다
    private const float ThumbMaxDisplayWidth = 360f;

    private static readonly ProfilerMarker SetCardMarker = new ProfilerMarker("BBM.Card.SetCard");
    //그리드는 스크롤할 때마다 칸을 다시 그린다. 카드 이름은 카드마다 한 번 만든 것을 돌려 쓴다
    private static readonly Dictionary<int, string> NameTexts = new Dictionary<int, string>(128);
    //두 자리 OVR 중 가장 넓은 글자 (예: "00"). 카드 글꼴은 하나라 처음 그리는 카드가 한 번 재고 모두 같이 쓴다
    private static string _ovrWidestTwoDigits;

    [SerializeField] private RectTransform _front;
    [SerializeField] private RectTransform _back;
    [SerializeField] private float _scale;
    [SerializeField] private bool _hasBack;

    [SerializeField] private Image _frontBase;
    [SerializeField] private Image _overlay;
    [SerializeField] private Image _photo;
    [SerializeField] private Image _foreground;
    [SerializeField] private Image _teamLogo;
    [SerializeField] private Image _shine;
    [SerializeField] private Image _glow;
    [SerializeField] private TextMeshProUGUI _ovrText;
    [SerializeField] private TextMeshProUGUI _positionText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private Image[] _starBacks = new Image[MaxStars];
    [SerializeField] private Image[] _stars = new Image[MaxStars];

    [SerializeField] private Image _enhanceBadge;
    [SerializeField] private TextMeshProUGUI _enhanceText;

    [SerializeField] private Image _backBase;
    [SerializeField] private TextMeshProUGUI _backNameText;
    [SerializeField] private TextMeshProUGUI _backDetailText;
    [SerializeField] private TextMeshProUGUI _backOvrText;
    [SerializeField] private TextMeshProUGUI[] _statLabels = new TextMeshProUGUI[StatCount];
    [SerializeField] private TextMeshProUGUI[] _statValues = new TextMeshProUGUI[StatCount];
    [SerializeField] private Image[] _statBaseBars = new Image[StatCount];
    [SerializeField] private Image[] _statEnhanceBars = new Image[StatCount];
    [SerializeField] private Image[] _statTrainBars = new Image[StatCount];
    [SerializeField] private Image[] _backStarBacks = new Image[MaxStars];
    [SerializeField] private Image[] _backStars = new Image[MaxStars];
    [SerializeField] private TextMeshProUGUI _backEnhanceText;
    [SerializeField] private TextMeshProUGUI _backTrainText;
    [SerializeField] private Image _breakthroughIcon;

    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _emptyText;

    private Action _onClick;
    private Action _onLongPress;
    private UiTween _pressTween;
    private bool _longPressFired;
    private bool _showBack;
    private float _displayWidth;
    private string _photoKey;
    //백그라운드로 읽힌 썸네일을 받는 곳. 요청마다 대리자를 새로 만들지 않도록 처음 한 번만 만든다
    private Action<string, Sprite> _onThumbLoaded;
    //지금 썸네일을 기다리는지. 그 사이 원본으로 바뀌면 늦게 온 썸네일을 버린다
    private bool _wantsThumb;
    private bool _cardFontApplied;
    //굵은 광택 · 게이지 · 자물쇠는 처음 쓸 때 만든다. 이미 구운 화면 프리팹을 다시 굽지 않아도 된다
    private Image _gloss;
    private UiTween _glossTween;
    private Image _logoEcho;
    private UiTween _logoTween;
    private Vector3 _logoRestScale = Vector3.one;
    private RectTransform _pressGauge;
    private Image _pressFill;
    private Button _lockButton;
    private Image _lockIcon;
    private Action _onLockToggle;
    private bool _locked;
    private bool _showsCard;
    //색 없이 그린다 (도감의 얻지 못한 카드)
    private bool _grayscale;

    //누르던 중 화면이 꺼지면 숨은 카드에서 상세 보기가 열리지 않게 끊는다
    private void OnDisable()
    {
        StopPress();
        StopGloss();
        StopLogoAppear();
    }

    /// <summary>
    /// 위젯을 조립한다 (프리팹 베이크 시점)
    /// </summary>
    public static CardView Bake(Transform parent, float width, bool withBack = true)
    {
        CardView view = CreateNode<CardView>(parent, "Card");

        view.BuildWidget(width, withBack);

        return view;
    }

    /// <summary>
    /// 보유 카드를 그린다
    /// </summary>
    public void SetCard(in CardDisplayInfo info)
    {
        using (SetCardMarker.Auto())
            DrawCard(info);
    }

    /// <summary>
    /// 색 · 빛을 빼고 흑백으로 그릴지. 다음에 그리는 카드(SetCard)부터 적용된다
    /// </summary>
    public void SetGrayscale(bool grayscale)
    {
        _grayscale = grayscale;
    }

    /// <summary>
    /// 빈 슬롯 (라인업 칸 · 조합 재료 칸)
    /// </summary>
    public void SetEmpty(string label)
    {
        _showBack = false;
        _front.gameObject.SetActive(true);

        if (_hasBack)
            _back.gameObject.SetActive(false);

        _frontBase.sprite = UiSprites.Get(UiSprites.CardSlotEmpty);
        _frontBase.type = Image.Type.Simple;
        _frontBase.material = null;
        _frontBase.color = _frontBase.sprite == null ? UiPalette.BgPanel : Color.white;

        _photoKey = null;
        _photo.gameObject.SetActive(false);
        _overlay.gameObject.SetActive(false);
        _foreground.gameObject.SetActive(false);
        _teamLogo.gameObject.SetActive(false);

        _ovrText.text = string.Empty;
        _positionText.text = string.Empty;
        _nameText.text = string.Empty;
        _shine.gameObject.SetActive(false);
        _glow.gameObject.SetActive(false);

        ApplyStars(_starBacks, _stars, CardGrade.None);
        ApplyEnhanceBadge(0);

        _emptyText.gameObject.SetActive(true);
        _emptyText.text = label;

        _showsCard = false;
        RefreshLock();
    }

    /// <summary>
    /// 아직 모르는 카드 (조합 결과 자리). 빈 슬롯 그림의 + 대신 큰 물음표를 보인다
    /// </summary>
    public void SetUnknown()
    {
        SetEmpty("?");

        _frontBase.sprite = UiSprites.Get(UiSprites.PanelLarge);
        _frontBase.type = Image.Type.Sliced;
        _frontBase.color = UiPalette.BgPanel;

        _emptyText.fontSize = UnknownMarkSize * _scale;
        _emptyText.color = UiPalette.Text2;
        Place(_emptyText.rectTransform, 60f, 700f, 1278f, 560f);
    }

    /// <summary>
    /// 아직 만들지 않은 카드 (골든글러브 제작 자리). 종류에 맞는 카드 그림에 사진 대신 선수 실루엣을 세우고,
    /// 로고 자리에는 정해진 팀의 로고를, 팀이 없으면(null) 물음표를 둔다
    /// </summary>
    public void SetSilhouette(CardType cardType, string teamName)
    {
        SetEmpty(string.Empty);
        _emptyText.gameObject.SetActive(false);

        DrawArt(CardStyle.Get(cardType, CardGrade.Star5));
        ShowPhoto(PlayerPhotoProvider.Silhouette);
        ShowTeamLogo(string.IsNullOrEmpty(teamName) ? UiSprites.Get(UnknownTeamSprite) : UiSprites.GetTeamLogo(teamName),
            teamName, SilhouetteLogoScale);
        ApplyGlow(cardType, CardVisualLookup.GetTypeColor(cardType));
    }

    /// <summary>
    /// 로고(물음표)가 제자리에서 튀어나오고, 같은 모양이 한 겹 퍼지며 사라진다 (팀을 고를 때)
    /// </summary>
    public void PlayTeamLogoAppear()
    {
        StopLogoAppear();

        if (!_teamLogo.gameObject.activeSelf)
            return;

        if (_logoEcho == null)
            CreateLogoEcho();

        _logoEcho.sprite = _teamLogo.sprite;
        _logoEcho.rectTransform.anchoredPosition = _teamLogo.rectTransform.anchoredPosition;
        _logoEcho.gameObject.SetActive(true);
        _logoTween = UiAnimator.Play(LogoAppearSeconds, ShowLogoAppear, StopLogoAppear, UiEase.Linear);
    }

    /// <summary>
    /// 굵은 광택이 카드를 한 번 훑고 지나간다 (제작 연출). strength 는 빛 세기 0 ~ 1
    /// </summary>
    public void PlayGloss(float duration, float strength, float delay = 0f)
    {
        StopGloss();

        if (_gloss == null)
            _gloss = CreateHiddenLayer(_front, "Gloss", 0f, 0f, BaseWidth, BaseHeight);

        _gloss.material = CardMaterials.Gloss;
        _gloss.color = UiPalette.WithAlpha(Color.white, strength);
        _gloss.transform.SetAsLastSibling();

        _glossTween = UiAnimator.Play(duration, t =>
        {
            CardMaterials.SetGlossSweep(t);
            _gloss.gameObject.SetActive(true);
        }, StopGloss, UiEase.Linear, delay);
    }

    /// <summary>
    /// 길게 누르면 부를 콜백 (카드 상세 보기)
    /// </summary>
    public void SetLongPressHandler(Action onLongPress)
    {
        _onLongPress = onLongPress;
    }

    /// <summary>
    /// 왼쪽 아래 자물쇠를 누를 때의 동작. 있으면 잠김 · 풀림을 오가는 버튼이 되고,
    /// null 이면 잠긴 카드에만 닫힌 자물쇠가 표시로 보인다
    /// </summary>
    public void SetLockToggleHandler(Action onToggle)
    {
        _onLockToggle = onToggle;
        RefreshLock();
    }

    /// <summary>
    /// 자물쇠 모양만 다시 그린다 (토글 직후)
    /// </summary>
    public void SetLocked(bool locked)
    {
        _locked = locked;
        RefreshLock();
    }

    /// <summary>
    /// 앞면/뒷면 전환
    /// </summary>
    public void SetFlipped(bool showBack)
    {
        if (!_hasBack)
            return;

        _showBack = showBack;
        _front.gameObject.SetActive(!showBack);
        _back.gameObject.SetActive(showBack);
    }

    /// <summary>
    /// 눌렸을 때 뒤집히는 연출. 가운데에서 앞뒤가 바뀐다
    /// </summary>
    public void PlayFlip(bool showBack)
    {
        if (!_hasBack)
            return;

        UiEffects.Flip(Root, () => SetFlipped(showBack));
    }

    /// <summary>
    /// 등장 연출 (상세 보기 · 뽑기 결과)
    /// </summary>
    public void PlayAppear(float delay = 0f)
    {
        UiEffects.Pop(Root, 0.82f, 0.3f, delay);
    }

    /// <summary>
    /// 카드를 눌렀을 때의 동작. null이면 누를 수 없다
    /// </summary>
    public void SetClickHandler(Action onClick)
    {
        _onClick = onClick;
        _button.interactable = onClick != null;
    }

    /// <summary>
    /// 조립 폭과 다르게 스케일로 키우거나 줄여 띄울 때 실제 화면 폭을 알린다. 사진 해상도를 고르는 데 쓴다
    /// </summary>
    public void SetDisplayWidth(float width)
    {
        if (Mathf.Approximately(_displayWidth, width))
            return;

        _displayWidth = width;

        if (_photoKey != null)
            ApplyPhoto();
    }

    void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
    {
        _longPressFired = false;
        UiAnimator.Cancel(_pressTween);
        _pressTween = _onLongPress == null ? null : UiAnimator.Play(LongPressSeconds, OnPressProgress, OnLongPressReached);
    }

    void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
    {
        StopPress();
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        StopPress();
    }

    protected override void BindEvents()
    {
        Bind(_button, OnClicked);
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget(float width, bool withBack)
    {
        _hasBack = withBack;
        _scale = width / BaseWidth;

        UiBuilder.Place(Root, 0f, 0f, width, BaseHeight * _scale);

        Image hitArea = UiBuilder.CreateImage(Root, "HitArea", UiPalette.WithAlpha(UiPalette.BgApp, 0f));
        UiBuilder.Stretch(hitArea.rectTransform, 0f, 0f, 0f, 0f);
        hitArea.raycastTarget = true;

        _button = Root.gameObject.AddComponent<Button>();
        _button.targetGraphic = hitArea;
        _button.transition = Selectable.Transition.None;
        _button.interactable = false;
        _button.onClick.AddListener(OnClicked);

        _glow = CreateLayer(Root, "Glow", GlowSignatureSprite, -180f, -180f, BaseWidth + 360f, BaseHeight + 360f);
        _glow.type = Image.Type.Sliced;
        _glow.pixelsPerUnitMultiplier = 1f / _scale;

        _front = UiBuilder.CreateRect(Root, "Front");
        UiBuilder.Stretch(_front, 0f, 0f, 0f, 0f);

        if (_hasBack)
        {
            _back = UiBuilder.CreateRect(Root, "Back");
            UiBuilder.Stretch(_back, 0f, 0f, 0f, 0f);
            _back.gameObject.SetActive(false);
        }

        _frontBase = CreateLayer(_front, "Base", null, 0f, 0f, BaseWidth, BaseHeight);
        _overlay = CreateHiddenLayer(_front, "Overlay", 0f, 0f, BaseWidth, BaseHeight);

        _photo = CreateHiddenLayer(_front, "Photo", 0f, 0f, BaseWidth, BaseHeight);
        _foreground = CreateHiddenLayer(_front, "Foreground", 0f, 0f, BaseWidth, BaseHeight);
        _foreground.useSpriteMesh = true;

        _ovrText = CreateCardText(_front, "Ovr", 218f, OvrLeft, OvrTop, OvrWidth, 230f, TextAlignmentOptions.Center);
        CenterPivotX(_ovrText.rectTransform);
        _positionText = CreateCardText(_front, "Position", 120f, OvrLeft, PositionTop, OvrWidth, 120f, TextAlignmentOptions.Center);
        _teamLogo = CreateLayer(_front, "TeamLogo", null, LogoLeft, LogoTop, LogoSize, LogoSize);
        _teamLogo.preserveAspect = true;
        UiBuilder.CenterPivot(_teamLogo.rectTransform);

        CreateStarRow(_front, _starBacks, _stars);

        _enhanceBadge = CreateHiddenLayer(_front, "EnhanceBadge", EnhanceBadgeLeft, EnhanceBadgeTop,
            EnhanceBadgeWidth, EnhanceBadgeHeight);
        _enhanceText = CreateCardText(_front, "EnhanceText", EnhanceFontSize, EnhanceBadgeLeft, EnhanceBadgeTop,
            EnhanceBadgeWidth, EnhanceBadgeHeight, TextAlignmentOptions.Center);

        _nameText = CreateCardText(_front, "Name", 138f, 40f, 1728f, 1318f, 170f, TextAlignmentOptions.Center);

        _shine = CreateHiddenLayer(_front, "Shine", 0f, 0f, BaseWidth, BaseHeight);

        _emptyText = CreateCardText(_front, "Empty", 120f, 60f, 880f, 1278f, 200f, TextAlignmentOptions.Center);
        _emptyText.gameObject.SetActive(false);

        if (!_hasBack)
            return;

        _backBase = CreateLayer(_back, "Base", null, 0f, 0f, BaseWidth, BaseHeight);

        Image cover = CreateLayer(_back, "Cover", null, 0f, 0f, BaseWidth, BaseHeight);
        cover.color = UiPalette.WithAlpha(UiPalette.BgApp, 0.87f);

        CreateStarRow(_back, _backStarBacks, _backStars);
        _backNameText = CreateCardText(_back, "Name", 120f, 60f, 190f, 1278f, 150f, TextAlignmentOptions.Center);
        _backDetailText = CreateCardText(_back, "Detail", 88f, 60f, 340f, 1278f, 110f, TextAlignmentOptions.Center);
        _backOvrText = CreateCardText(_back, "Ovr", 180f, 60f, 450f, 1278f, 210f, TextAlignmentOptions.Center);

        for (int i = 0; i < StatCount; i++)
        {
            float rowY = StatRowTop + i * StatRowStep;

            _statLabels[i] = CreateBackLabel("StatLabel", string.Empty, rowY);
            _statValues[i] = CreateBackValue("StatValue", rowY);

            float barY = rowY + StatBarOffset;

            _statBaseBars[i] = CreateLayer(_back, "StatBase", null, BackContentLeft, barY, 100f, StatBarHeight);
            _statBaseBars[i].color = UiPalette.Text3;

            _statEnhanceBars[i] = CreateLayer(_back, "StatEnhance", null, BackContentLeft, barY, 0f, StatBarHeight);
            _statEnhanceBars[i].color = UiPalette.StateReserved;

            _statTrainBars[i] = CreateLayer(_back, "StatTrain", null, BackContentLeft, barY, 0f, StatBarHeight);
            _statTrainBars[i].color = UiPalette.StaminaHigh;
        }

        CreateBackLabel("EnhanceLabel", "강화", EnhanceRowTop);
        _backEnhanceText = CreateBackValue("Enhance", EnhanceRowTop);
        CreateBackLabel("TrainLabel", "훈련", TrainRowTop);
        _backTrainText = CreateBackValue("Train", TrainRowTop);
        _breakthroughIcon = CreateLayer(_back, "Breakthrough", "Card/icon_breakthrough", 270f, TrainRowTop + 2f, 106f, 106f);
    }

    //앞 · 뒷면 맨 위의 별 자리. 등급을 알 때까지 꺼 둔다
    private void CreateStarRow(Transform side, Image[] starBacks, Image[] stars)
    {
        RectTransform starRow = UiBuilder.CreateRect(side, "Stars");
        Place(starRow, 0f, StarTop, BaseWidth, StarCell);

        for (int i = 0; i < MaxStars; i++)
        {
            starBacks[i] = CreateLayer(starRow, "StarBack", UiSprites.CardStarBack, 0f, 0f, StarCell, StarCell);
            starBacks[i].gameObject.SetActive(false);

            stars[i] = CreateLayer(starRow, "Star", UiSprites.CardStarFill, 0f, 0f, StarCell, StarCell);
            stars[i].gameObject.SetActive(false);
        }
    }

    //뒷면 줄 왼쪽의 이름
    private TextMeshProUGUI CreateBackLabel(string name, string label, float top)
    {
        TextMeshProUGUI text = CreateCardText(_back, name, 80f, BackContentLeft, top, 300f, BackRowHeight);

        text.text = label;

        return text;
    }

    //뒷면 줄 오른쪽의 숫자. 앞면 OVR 과 같은 카드 폰트
    private TextMeshProUGUI CreateBackValue(string name, float top)
    {
        TextMeshProUGUI text = CreateCardText(_back, name, 84f, 380f, top, 928f, BackRowHeight, TextAlignmentOptions.MidlineRight);

        text.font = UiFontProvider.Card;

        return text;
    }

    //화면 폭이 작으면 썸네일을 쓴다(그리드 수백 장에 원본을 올리면 메모리가 터진다). 썸네일은 백그라운드로 읽어 다 읽히면 끼운다
    private void ApplyPhoto()
    {
        float shownWidth = _displayWidth > 0f ? _displayWidth : BaseWidth * _scale;

        _wantsThumb = shownWidth <= ThumbMaxDisplayWidth;

        if (_onThumbLoaded == null)
            _onThumbLoaded = OnThumbLoaded;

        ShowPhoto(_wantsThumb
            ? PlayerPhotoProvider.RequestThumb(_photoKey, _onThumbLoaded)
            : PlayerPhotoProvider.Get(_photoKey, false));
    }

    //백그라운드로 읽힌 썸네일. 그 사이 다른 카드 · 원본으로 바뀌었거나 카드가 사라졌으면 버린다
    private void OnThumbLoaded(string photoKey, Sprite photo)
    {
        if (this == null || !_wantsThumb || photoKey != _photoKey)
            return;

        ShowPhoto(photo);
    }

    //사진과 사진 뒤 그림자 · 빛 번짐을 함께 켜고 끈다
    private void ShowPhoto(Sprite photo)
    {
        _photo.sprite = photo;
        _photo.gameObject.SetActive(photo != null);
    }

    //카드 앞면 글자를 카드 폰트로 바꾼다. 밑그림자 머티리얼은 런타임에 만들어 프리팹에 저장되지 않으므로 처음 그릴 때 함께 입힌다
    private void ApplyCardFont()
    {
        if (_cardFontApplied)
            return;

        _cardFontApplied = true;

        TMP_FontAsset cardFont = UiFontProvider.Card;

        _ovrText.font = cardFont;
        _positionText.font = cardFont;
        _nameText.font = cardFont;
        _nameText.fontSharedMaterial = CardTextMaterials.Shadow;
        _enhanceText.font = cardFont;
        _enhanceText.fontSharedMaterial = CardTextMaterials.Emboss;

        if (_ovrWidestTwoDigits == null)
            _ovrWidestTwoDigits = FindWidestTwoDigits();
    }

    //세 자리 OVR 은 두 자리 최대 폭에 맞춰 가로로만 누른다. Awake 전 TMP 는 폭을 1/10 로 재므로 기준도 매번 같은 순간에 잰다
    private void FitOvrWidth()
    {
        float maxWidth = _ovrText.GetPreferredValues(_ovrWidestTwoDigits).x;
        float width = _ovrText.GetPreferredValues(_ovrText.text).x;
        float squeeze = maxWidth > 0f && width > maxWidth ? maxWidth / width : 1f;

        _ovrText.rectTransform.localScale = new Vector3(squeeze, 1f, 1f);
    }

    //숫자마다 폭이 다른 글꼴이라 00 ~ 99 중 가장 넓은 것을 기준으로 삼는다. 어느 쪽이 넓은지는 글자 크기와 상관없다
    private string FindWidestTwoDigits()
    {
        string widest = "00";
        float widestWidth = 0f;

        for (int digit = 0; digit <= 9; digit++)
        {
            string twoDigits = digit.ToString() + digit;
            float width = _ovrText.GetPreferredValues(twoDigits).x;

            if (width <= widestWidth)
                continue;

            widestWidth = width;
            widest = twoDigits;
        }

        return widest;
    }

    //가로로 누를 때 가운데를 축으로 줄어들도록 중심을 칸 가운데로 옮긴다 (위치는 그대로)
    private static void CenterPivotX(RectTransform rect)
    {
        rect.pivot = new Vector2(0.5f, rect.pivot.y);
        rect.anchoredPosition += new Vector2(rect.sizeDelta.x * 0.5f, 0f);
    }

    //카드 좌표(1398 기준)를 실제 크기로 환산해 배치한다
    private void Place(RectTransform rect, float x, float y, float width, float height)
    {
        UiBuilder.Place(rect, x * _scale, y * _scale, width * _scale, height * _scale);
    }

    //카드 좌표로 그림 레이어를 깐다. 그림을 못 찾으면 흰 사각형 대신 투명하게 둔다
    private Image CreateLayer(Transform parent, string name, string spritePath, float x, float y, float width, float height)
    {
        Image image = UiBuilder.CreateImage(parent, name, Color.white, spritePath);

        Place(image.rectTransform, x, y, width, height);

        if (image.sprite == null && spritePath != null)
            image.color = UiPalette.WithAlpha(Color.white, 0f);

        return image;
    }

    //카드 좌표로 글자 칸을 깐다. 글자 크기도 카드 축척을 따른다
    private TextMeshProUGUI CreateCardText(Transform parent, string name, float fontSize,
        float x, float y, float width, float height,
        TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft)
    {
        TextMeshProUGUI text = UiBuilder.CreateText(parent, name, fontSize * _scale, UiPalette.Text1, alignment);

        Place(text.rectTransform, x, y, width, height);

        return text;
    }

    //효과 레이어는 스프라이트·머티리얼이 정해지기 전까지 흰 사각형이 보이지 않게 꺼 둔다
    private Image CreateHiddenLayer(Transform parent, string name, float x, float y, float width, float height)
    {
        Image image = CreateLayer(parent, name, null, x, y, width, height);

        image.gameObject.SetActive(false);

        return image;
    }

    //카드 한 장의 앞 · 뒷면을 채운다
    private void DrawCard(in CardDisplayInfo info)
    {
        ApplyCardFont();

        _emptyText.gameObject.SetActive(false);
        _front.gameObject.SetActive(!_showBack);

        if (_hasBack)
            _back.gameObject.SetActive(_showBack);

        CardStyle style = CardStyle.Get(info.CardType, info.CardGrade);
        Color typeColor = CardVisualLookup.GetTypeColor(info.CardType);

        DrawArt(style);

        if (_hasBack)
        {
            ApplyBase(_backBase, style);
            _backBase.material = GetArtMaterial();
        }

        _photoKey = info.PhotoKey;
        ApplyPhoto();

        Color ovrColor = GetOvrColor(style);
        bool isLightBase = _grayscale ? style.IsLightGrayBase : style.IsLightBase;
        Material ovrMaterial = isLightBase ? CardTextMaterials.LightShadow : CardTextMaterials.Shadow;

        _ovrText.text = NumberTexts.Get(info.FinalOvr);
        _ovrText.color = ovrColor;
        _ovrText.fontSharedMaterial = ovrMaterial;
        FitOvrWidth();

        _positionText.text = info.Position;
        _positionText.color = ovrColor;
        _positionText.fontSharedMaterial = ovrMaterial;

        ShowTeamLogo(UiSprites.GetTeamLogo(info.TeamName), info.TeamName, 1f);

        ApplyStars(_starBacks, _stars, info.CardGrade);
        ApplyEnhanceBadge(info.EnhanceLevel);

        _nameText.text = GetNameText(info);

        ApplyGlow(info.CardType, typeColor);

        if (_hasBack)
            FillBack(info, typeColor);

        _showsCard = true;
        SetLocked(info.IsLocked);
    }

    //오른쪽 위 로고. 팀마다 눈에 같은 크기로 보이게 맞추고, 그림이 없으면 끈다. 크게 보일 때는 모서리 여백을 지켜 안쪽으로 커진다
    private void ShowTeamLogo(Sprite logo, string teamName, float emphasis)
    {
        StopLogoAppear();
        _teamLogo.sprite = logo;
        _teamLogo.material = GetArtMaterial();
        _teamLogo.gameObject.SetActive(logo != null);
        TeamLogoSizing.Apply(_teamLogo, teamName, emphasis);

        float inset = LogoSize * emphasis * 0.5f;

        _teamLogo.rectTransform.anchoredPosition = new Vector2(LogoLeft + LogoSize - inset, -(LogoTop + inset)) * _scale;
        _logoRestScale = _teamLogo.rectTransform.localScale;
    }

    //로고가 나타나는 정도(0 ~ 1)의 모습. 살짝 넘치게 커졌다 제자리로 오고, 뒤의 같은 모양은 퍼지며 옅어진다
    private void ShowLogoAppear(float progress)
    {
        float pop = Mathf.LerpUnclamped(LogoAppearFrom, 1f, UiEase.OutBack(Mathf.Clamp01(progress / LogoPopPortion)));
        float spread = Mathf.Lerp(1f, LogoEchoGrowth, UiEase.OutCubic(progress));

        _teamLogo.rectTransform.localScale = _logoRestScale * pop;
        _logoEcho.rectTransform.localScale = _logoRestScale * spread;
        _logoEcho.color = UiPalette.WithAlpha(Color.white, LogoEchoAlpha * (1f - progress));
    }

    //로고 연출을 멈추고 제 크기로 돌린다
    private void StopLogoAppear()
    {
        if (_logoTween == null)
            return;

        UiAnimator.Cancel(_logoTween);
        _logoTween = null;
        _teamLogo.rectTransform.localScale = _logoRestScale;
        _logoEcho.gameObject.SetActive(false);
    }

    //로고 바로 뒤에 같은 크기로 깐다. 처음 연출할 때 만든다
    private void CreateLogoEcho()
    {
        RectTransform logo = _teamLogo.rectTransform;

        _logoEcho = UiBuilder.CreateImage(_front, "TeamLogoEcho", Color.white);
        _logoEcho.preserveAspect = true;

        RectTransform echo = _logoEcho.rectTransform;

        echo.anchorMin = logo.anchorMin;
        echo.anchorMax = logo.anchorMax;
        echo.pivot = logo.pivot;
        echo.sizeDelta = logo.sizeDelta;
        echo.SetSiblingIndex(logo.GetSiblingIndex());
    }

    //글자 · 사진을 뺀 앞면 그림. 배경(홀로) · 장식 · 물감 띠 · 사진 빛 · 광택
    private void DrawArt(CardStyle style)
    {
        ApplyBase(_frontBase, style);
        _frontBase.material = _grayscale ? CardMaterials.Gray : CardMaterials.GetHolo(style);

        ShowSprite(_overlay, style.OverlaySprite);
        ShowSprite(_foreground, style.ForegroundSprite);
        _overlay.material = GetArtMaterial();
        _foreground.material = GetArtMaterial();

        _photo.material = CardMaterials.GetPhoto(style, _grayscale);

        _shine.material = CardMaterials.Shine;
        _shine.color = UiPalette.WithAlpha(Color.white, style.ShineStrength);
        _shine.gameObject.SetActive(!_grayscale);
    }

    //그림 레이어 머티리얼. 흑백이 아니면 null (기본 UI 머티리얼)
    private Material GetArtMaterial()
    {
        return _grayscale ? CardMaterials.Gray : null;
    }

    //OVR · 포지션 글자색. 흑백에서 배경이 어두워지는 카드는 흰색
    private Color GetOvrColor(CardStyle style)
    {
        return _grayscale && !style.IsLightGrayBase ? Color.white : GetInkColor(style.OvrColor);
    }

    //글자색. 흑백이면 같은 밝기의 회색
    private Color GetInkColor(Color color)
    {
        return _grayscale ? UiPalette.ToGray(color) : color;
    }

    //훑던 굵은 광택을 멈추고 숨긴다
    private void StopGloss()
    {
        UiAnimator.Cancel(_glossTween);
        _glossTween = null;

        if (_gloss != null)
            _gloss.gameObject.SetActive(false);
    }

    //베이스 스프라이트가 없으면 어두운 패널로 떨어진다. 물음표 카드가 바꿔 둔 9-슬라이스도 되돌린다
    private void ApplyBase(Image target, CardStyle style)
    {
        Sprite baseSprite = UiSprites.Get(style.BaseSprite);

        target.sprite = baseSprite;
        target.type = Image.Type.Simple;
        target.color = baseSprite != null ? style.BaseTint : UiPalette.BgPanel;
    }

    //경로가 없거나 그림이 없으면 레이어를 끈다
    private static void ShowSprite(Image target, string spritePath)
    {
        Sprite sprite = UiSprites.Get(spritePath);

        target.sprite = sprite;
        target.gameObject.SetActive(sprite != null);
    }

    //별은 등급 수만큼 가운데로 모아 그린다. 흰 테두리 별 위에 등급색 별을 얹는다 (명세 6-4 · 6-6)
    private void ApplyStars(Image[] starBacks, Image[] stars, CardGrade cardGrade)
    {
        int starCount = (int)cardGrade;
        Color starColor = CardStyle.GetStarColor(cardGrade);
        float totalWidth = starCount * StarSize + Mathf.Max(0, starCount - 1) * StarGap;
        float startX = (BaseWidth - totalWidth) * 0.5f - (StarCell - StarSize) * 0.5f;

        for (int i = 0; i < MaxStars; i++)
        {
            bool shown = i < starCount;

            starBacks[i].gameObject.SetActive(shown);
            stars[i].gameObject.SetActive(shown);

            if (!shown)
                continue;

            float x = startX + i * (StarSize + StarGap);

            Place(starBacks[i].rectTransform, x, 0f, StarCell, StarCell);
            Place(stars[i].rectTransform, x, 0f, StarCell, StarCell);
            stars[i].color = starColor;
            stars[i].material = GetArtMaterial();
        }
    }

    //0이면 메달을 끈다. 금속(동·은·금·홀로)마다 숫자 새김색이 다르다
    private void ApplyEnhanceBadge(int enhanceLevel)
    {
        bool shown = enhanceLevel > 0;

        _enhanceBadge.gameObject.SetActive(shown);
        _enhanceText.gameObject.SetActive(shown);

        if (!shown)
            return;

        _enhanceBadge.sprite = UiSprites.Get(EnhanceBadgeStyle.GetSpritePath(enhanceLevel));
        _enhanceText.text = EnhanceBadgeStyle.GetLevelText(enhanceLevel);
        _enhanceText.color = EnhanceBadgeStyle.GetInkColor(enhanceLevel);
        _enhanceText.fontSize = (enhanceLevel >= EnhanceBadgeStyle.HoloLevel ? EnhanceWideFontSize : EnhanceFontSize) * _scale;
    }

    //시그니처 · 골든글러브만 카드 둘레가 카드 종류 색으로 빛난다. 흑백 카드는 빛나지 않는다
    private void ApplyGlow(CardType cardType, Color typeColor)
    {
        string spritePath = cardType switch
        {
            CardType.Signature => GlowSignatureSprite,
            CardType.GoldenGlove => GlowGoldenGloveSprite,
            _ => null
        };

        if (spritePath == null || _grayscale)
        {
            _glow.gameObject.SetActive(false);
            return;
        }

        _glow.sprite = UiSprites.Get(spritePath);
        _glow.color = UiPalette.WithAlpha(typeColor, 0.8f);
        _glow.gameObject.SetActive(_glow.sprite != null);
    }

    //뒷면. 별 · 이름 · 팀 · 포지션 · OVR 과 스탯마다 기본 · 강화 · 훈련 몫을 이은 막대
    private void FillBack(in CardDisplayInfo info, Color typeColor)
    {
        ApplyStars(_backStarBacks, _backStars, info.CardGrade);
        _backNameText.text = PlayerLabelFormat.NameWithYear(info.Name, info.Year);
        _backDetailText.text = $"{info.TeamName} · {info.Position}";
        _backOvrText.text = $"<size=80%>OVR</size> {UiFontProvider.WrapCardFont(NumberTexts.Get(info.FinalOvr))}";
        _backOvrText.color = GetInkColor(typeColor);

        string[] labels = info.StatLabels;

        for (int i = 0; i < StatCount; i++)
        {
            int baseStat = info.GetBaseStat(i);
            int trainDelta = info.GetTrainDelta(i);
            int enhanceDelta = info.GetFinalStat(i) - baseStat - trainDelta;

            _statLabels[i].text = labels[i];
            _statValues[i].text = enhanceDelta > 0 || trainDelta > 0
                ? $"{baseStat} +{enhanceDelta + trainDelta} = {info.GetFinalStat(i)}"
                : NumberTexts.Get(baseStat);

            float barY = StatRowTop + i * StatRowStep + StatBarOffset;
            float baseEnd = BarWidth(baseStat);
            float enhanceEnd = BarWidth(baseStat + enhanceDelta);
            float trainEnd = BarWidth(baseStat + enhanceDelta + trainDelta);

            Place(_statBaseBars[i].rectTransform, BackContentLeft, barY, baseEnd, StatBarHeight);
            Place(_statEnhanceBars[i].rectTransform, BackContentLeft + baseEnd, barY, enhanceEnd - baseEnd, StatBarHeight);
            Place(_statTrainBars[i].rectTransform, BackContentLeft + enhanceEnd, barY, trainEnd - enhanceEnd, StatBarHeight);
        }

        _backEnhanceText.text = $"+{info.EnhanceLevel}";
        _backTrainText.text = $"Lv.{info.TrainLevel} / {info.GetMaxTrainLevel()}";
        _breakthroughIcon.gameObject.SetActive(info.BreakthroughUsed && _breakthroughIcon.sprite != null);
    }

    //스탯 막대 폭. StatBarMaxStat 에서 꽉 찬다
    private static float BarWidth(int statValue)
    {
        return Mathf.Clamp(statValue, 0, (int)StatBarMaxStat) / StatBarMaxStat * StatBarFullWidth;
    }

    //이름 + 작은 '연도. 마스터 값이라 카드 번호마다 한 번만 만든다
    private static string GetNameText(in CardDisplayInfo info)
    {
        if (NameTexts.TryGetValue(info.CardId, out string text))
            return text;

        text = info.Name + YearOpenTag + PlayerLabelFormat.Year(info.Year) + YearCloseTag;
        NameTexts[info.CardId] = text;

        return text;
    }

    //길게 눌러 상세 보기로 넘긴 손을 뗄 때 딸려 오는 클릭은 버린다
    private void OnClicked()
    {
        if (_longPressFired)
            return;

        _onClick?.Invoke();
    }

    //길게 누르는 동안 게이지를 채운다. 카드마다 Update 를 돌리지 않고 공용 트윈 시계에 맡긴다
    private void OnPressProgress(float progress)
    {
        ShowPressGauge(Mathf.InverseLerp(PressGaugeDelay, LongPressSeconds, progress * LongPressSeconds));
    }

    //다 채우면 한 번만 터진다. 손을 뗄 때 딸려 오는 클릭은 OnClicked 가 버린다
    private void OnLongPressReached()
    {
        _pressTween = null;
        _longPressFired = true;
        HidePressGauge();
        _onLongPress?.Invoke();
    }

    //누르기를 멈추고 게이지를 숨긴다
    private void StopPress()
    {
        UiAnimator.Cancel(_pressTween);
        _pressTween = null;
        HidePressGauge();
    }

    //카드 가운데 원형 게이지. 어두운 원판 위 흐린 고리를 흰색으로 시계 방향 채운다
    private void ShowPressGauge(float fill)
    {
        if (fill <= 0f)
            return;

        if (_pressGauge == null)
            CreatePressGauge();

        float pop = Mathf.Lerp(0.7f, 1f, Mathf.Clamp01(fill * 5f));

        _pressGauge.gameObject.SetActive(true);
        _pressGauge.localScale = new Vector3(pop, pop, 1f);
        _pressFill.fillAmount = fill;
    }

    //게이지가 있으면 숨긴다
    private void HidePressGauge()
    {
        if (_pressGauge != null)
            _pressGauge.gameObject.SetActive(false);
    }

    //처음 길게 누를 때 원판 · 고리 · 채움 고리를 만든다
    private void CreatePressGauge()
    {
        float size = Root.rect.width * PressGaugeRatio;

        _pressGauge = UiBuilder.CreateRect(Root, "PressGauge");
        _pressGauge.anchorMin = new Vector2(0.5f, 0.5f);
        _pressGauge.anchorMax = new Vector2(0.5f, 0.5f);
        _pressGauge.sizeDelta = new Vector2(size, size);

        Image disc = UiBuilder.CreateImage(_pressGauge, "Disc", UiPalette.WithAlpha(Color.black, 0.55f), PressDiscSprite);
        UiBuilder.Stretch(disc.rectTransform, 0f, 0f, 0f, 0f);

        Image track = UiBuilder.CreateImage(_pressGauge, "Track", UiPalette.WithAlpha(Color.white, 0.16f), PressRingSprite);
        UiBuilder.Stretch(track.rectTransform, 0f, 0f, 0f, 0f);

        _pressFill = UiBuilder.CreateImage(_pressGauge, "Fill", Color.white, PressRingSprite, Image.Type.Filled);
        UiBuilder.Stretch(_pressFill.rectTransform, 0f, 0f, 0f, 0f);
        _pressFill.fillMethod = Image.FillMethod.Radial360;
        _pressFill.fillOrigin = (int)Image.Origin360.Top;
        _pressFill.fillClockwise = true;
        _pressFill.fillAmount = 0f;
    }

    //토글이 있으면 늘 보이며 눌린다. 없으면 잠긴 카드에만 표시로 보이고 누름은 카드로 지나간다
    private void RefreshLock()
    {
        bool toggle = _onLockToggle != null;
        bool shown = _showsCard && (_locked || toggle);

        if (!shown)
        {
            if (_lockButton != null)
                _lockButton.gameObject.SetActive(false);

            return;
        }

        if (_lockButton == null)
            CreateLockButton();

        _lockButton.gameObject.SetActive(true);
        _lockButton.interactable = toggle;
        _lockIcon.raycastTarget = toggle;
        _lockIcon.sprite = UiSprites.Get(_locked ? LockClosedSprite : LockOpenSprite);
    }

    //처음 자물쇠가 필요할 때 왼쪽 아래에 버튼을 만든다
    private void CreateLockButton()
    {
        _lockIcon = UiBuilder.CreateImage(Root, "Lock", Color.white, LockClosedSprite);
        Place(_lockIcon.rectTransform, LockLeft, LockTop, LockSize, LockSize);

        _lockButton = _lockIcon.gameObject.AddComponent<Button>();
        _lockButton.targetGraphic = _lockIcon;
        _lockButton.transition = Selectable.Transition.None;
        _lockButton.onClick.AddListener(OnLockClicked);
        _lockIcon.gameObject.AddComponent<UiPressFeedback>();
    }

    //자물쇠 버튼
    private void OnLockClicked()
    {
        _onLockToggle?.Invoke();
    }
}
