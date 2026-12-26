using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 연속 경기 화면. 경기를 치르는 동안 가운데 고리로 진행률을 보이고,
/// 끝나면 고리가 위로 올라가 승률 고리가 되면서 승 · 패 · 무, 순위 · 연승 · 득실 · 구단 경험치, 받은 보상이 아래로 이어진다
/// </summary>
public class ConsecutiveGameScreen : UiScreenBehaviour
{
    private const int InfoRowCount = 4;
    private const int MaxGainItems = 4;
    private const float SideMargin = 24f;
    private const float PanelWidth = 1032f;
    private const float Gap = 16f;
    private const float RowIconSize = 60f;
    private const float ClubLogoSize = 72f;
    private const float RowIconLeft = 36f;
    private const float RowLabelLeft = 122f;
    private const float GainIconSize = 96f;
    private const float GainTextGap = 10f;
    private const float GainAmountOffset = 22f;
    private const float GainNameOffset = -62f;
    private const float GainCellHeight = 190f;
    private const float ReturnHeight = 120f;
    private const float ReturnBottom = 32f;
    private const float MoveSeconds = 0.45f;
    private const float SectionDelay = 0.3f;
    private const float SectionStagger = 0.09f;

    //고리 지름 = 고리 자리 높이 × 이 비율. 세로가 긴 기기에서는 최대 배율까지만 커진다
    private const float RingFillRatio = 0.95f;
    private const float RingMaxScale = 1.3f;

    //화면 높이를 1 로 본 각 묶음의 위 · 아래 자리 (x = 위, y = 아래). 세로가 긴 기기에서는 묶음이 함께 늘어난다
    private static readonly Vector2 RingBand = new Vector2(0.085f, 0.365f);
    private static readonly Vector2 CountBand = new Vector2(0.38f, 0.488f);
    private static readonly Vector2 InfoBand = new Vector2(0.4965f, 0.715f);
    private static readonly Vector2 GainBand = new Vector2(0.7235f, 0.895f);
    //받은 보상이 없으면 그 칸을 빼고 나머지를 아래까지 펼친다
    private static readonly Vector2 WideRingBand = new Vector2(0.095f, 0.435f);
    private static readonly Vector2 WideCountBand = new Vector2(0.465f, 0.595f);
    private static readonly Vector2 WideInfoBand = new Vector2(0.6035f, 0.88f);

    //고리는 묶음 자리의 가운데에 있고, 진행 중에만 화면 가운데로 내려온다
    [SerializeField] private RectTransform _ringSlot;
    [SerializeField] private RectTransform _countSection;
    [SerializeField] private RectTransform _infoSection;
    [SerializeField] private RectTransform _gainSection;
    [SerializeField] private ConsecutiveRingView _ring;
    [SerializeField] private RectTransform _progressRoot;
    [SerializeField] private TextMeshProUGUI _progressTierText;
    [SerializeField] private RectTransform _resultRoot;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _subtitleText;
    [SerializeField] private ResultCountTileView _winTile;
    [SerializeField] private ResultCountTileView _lossTile;
    [SerializeField] private ResultCountTileView _drawTile;
    [SerializeField] private TextMeshProUGUI _rankText;
    [SerializeField] private TextMeshProUGUI _streakText;
    [SerializeField] private TextMeshProUGUI _runsText;
    [SerializeField] private TextMeshProUGUI _clubExpText;
    [SerializeField] private TeamLogoBadgeView _clubLogo;
    [SerializeField] private CurrencyInfoTrigger[] _gainCells = new CurrencyInfoTrigger[MaxGainItems];
    [SerializeField] private Image[] _gainIcons = new Image[MaxGainItems];
    [SerializeField] private TextMeshProUGUI[] _gainAmounts = new TextMeshProUGUI[MaxGainItems];
    [SerializeField] private TextMeshProUGUI[] _gainNames = new TextMeshProUGUI[MaxGainItems];
    //결과가 나올 때 위에서부터 차례로 올라오는 묶음
    [SerializeField] private CanvasGroup[] _sections;

    private Action _onReturn;
    private UiTween _moveTween;
    private string _tierName = string.Empty;
    private bool _isRunning;

    /// <summary>
    /// 프리팹 인스턴스에 콜백을 꽂는다. 생성 직후 한 번 호출한다
    /// </summary>
    public void Initialize(Action onReturn)
    {
        _onReturn = onReturn;
    }

    /// <summary>
    /// 진행 화면으로 바꾼다. 화면을 띄우기 전에 부른다
    /// </summary>
    public void BeginProgress(string tierName, int gameCount)
    {
        _isRunning = true;
        _tierName = tierName;
        _progressTierText.text = $"{tierName} 리그";

        _progressRoot.gameObject.SetActive(true);
        _resultRoot.gameObject.SetActive(false);

        LayoutSections(true);
        _ring.BeginProgress(gameCount);
        _ring.Root.anchoredPosition = GetProgressPosition();
    }

    /// <summary>
    /// 끝낸 경기 수와 진행률 (0 ~ 1)
    /// </summary>
    public void SetProgress(int playedCount, float ratio)
    {
        _ring.SetProgress(playedCount, ratio);
    }

    /// <summary>
    /// 고리를 올려 승률 고리로 바꾸고 결과 묶음을 차례로 띄운다
    /// </summary>
    public void ShowResult(ConsecutiveGameResult result)
    {
        if (result == null)
        {
            Debug.LogError("[ConsecutiveGameScreen]: 표시할 연속 경기 결과가 없습니다");
            return;
        }

        TeamRecord record = result.Record;
        Vector3 ringPosition = _ring.Root.position;
        Vector3 ringScale = _ring.Root.localScale;

        _isRunning = false;
        _progressRoot.gameObject.SetActive(false);
        _resultRoot.gameObject.SetActive(true);
        LayoutSections(result.Gains.Count > 0);

        _titleText.text = "연속 경기 결과";
        _subtitleText.text = $"{_tierName} 리그 · {record.GamePlayedCount}경기";
        _rankText.text = GetRankText(result.RankBefore, result.RankAfter);
        _streakText.text = $"{result.BestWinStreak}연승";
        _runsText.text = $"{record.RunsScored} : {record.RunsAllowed}";
        _clubExpText.text = GetClubExpText(result.ClubExp);
        _clubLogo.ShowPlayerTeam();
        FillGains(result.Gains);

        _winTile.PlayCount(record.Wins, SectionDelay);
        _lossTile.PlayCount(record.Losses, SectionDelay);
        _drawTile.PlayCount(record.Draws, SectionDelay);

        PlayRingMove(ringPosition, ringScale);
        PlayResultEffect(record);
    }

    /// <summary>
    /// 경기를 치르는 중에는 뒤로 갈 수 없다
    /// </summary>
    public override bool HandleBack()
    {
        return _isRunning;
    }

    protected override void OnHidden()
    {
        UiAnimator.Cancel(_moveTween);
        _moveTween = null;
        _ring.Stop();
    }

    protected override void BindEvents()
    {
        BindButton("ReturnButton", OnReturnClicked);
    }

    protected override void Build()
    {
        _resultRoot = UiBuilder.CreateRect(Root, "Result");
        UiBuilder.Stretch(_resultRoot, 0f, 0f, 0f, 0f);

        _titleText = UiBuilder.CreateText(_resultRoot, "Title", 48f, UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.Place(_titleText.rectTransform, SideMargin, 44f, PanelWidth, 60f);
        _titleText.fontStyle = FontStyles.Bold;

        _subtitleText = UiBuilder.CreateText(_resultRoot, "Subtitle", 30f, UiPalette.Text2, TextAlignmentOptions.Center);
        UiBuilder.Place(_subtitleText.rectTransform, SideMargin, 106f, PanelWidth, 42f);

        _sections = new[]
        {
            BuildCountSection(),
            BuildInfoSection(),
            BuildGainSection(),
            BuildReturnSection()
        };

        _ringSlot = UiBuilder.CreateRect(Root, "RingSlot");
        _ring = ConsecutiveRingView.Bake(_ringSlot);

        BuildProgressTexts();
        LayoutSections(true);
    }

    //고리 아래 "연속 경기 진행 중". 고리에 붙어 있어 고리 자리를 그대로 따라간다
    private void BuildProgressTexts()
    {
        _progressRoot = UiBuilder.CreateRect(_ring.Root, "ProgressTexts");
        _progressRoot.anchorMin = _progressRoot.anchorMax = new Vector2(0.5f, 0f);
        _progressRoot.pivot = new Vector2(0.5f, 1f);
        _progressRoot.anchoredPosition = new Vector2(0f, -56f);
        _progressRoot.sizeDelta = new Vector2(PanelWidth, 120f);

        TextMeshProUGUI title = UiBuilder.CreateText(_progressRoot, "ProgressTitle", 46f, UiPalette.Text1, TextAlignmentOptions.Center);
        UiBuilder.PlaceRow(title.rectTransform, 0f, 60f);
        title.text = "연속 경기 진행 중";
        title.fontStyle = FontStyles.Bold;

        _progressTierText = UiBuilder.CreateText(_progressRoot, "ProgressTier", 30f, UiPalette.Text2, TextAlignmentOptions.Center);
        UiBuilder.PlaceRow(_progressTierText.rectTransform, 66f, 42f);
    }

    //승 · 패 · 무 세 칸
    private CanvasGroup BuildCountSection()
    {
        RectTransform section = CreateSection("CountSection", out CanvasGroup group);

        _countSection = section;

        _winTile = ResultCountTileView.Bake(section, "WinTile", "승", "Lobby/Icons/icon_goldenglove", ConsecutiveRingView.WinColor);
        _lossTile = ResultCountTileView.Bake(section, "LossTile", "패", "Lobby/Icons/icon_loss", ConsecutiveRingView.LossColor);
        _drawTile = ResultCountTileView.Bake(section, "DrawTile", "무", "Lobby/Icons/icon_draw", ConsecutiveRingView.DrawColor);

        PlaceColumn(_winTile.Root, 0);
        PlaceColumn(_lossTile.Root, 1);
        PlaceColumn(_drawTile.Root, 2);

        return group;
    }

    //순위 · 최다 연승 · 득실 · 구단 경험치 네 줄
    private CanvasGroup BuildInfoSection()
    {
        RectTransform section = CreateSection("InfoSection", out CanvasGroup group);

        _infoSection = section;

        Image panel = BroadcastPanel.Create(section, "Panel");
        UiBuilder.Stretch(panel.rectTransform, 0f, 0f, 0f, 0f);

        _rankText = BuildInfoRow(section, 0, "리그 순위", "Lobby/Icons/icon_rank", UiPalette.StateReserved);
        _streakText = BuildInfoRow(section, 1, "최다 연승", "Lobby/Icons/icon_streak", UiPalette.LogOffense);
        _runsText = BuildInfoRow(section, 2, "득점 : 실점", "Lobby/Icons/icon_league", UiPalette.StaminaHigh);
        _clubExpText = BuildInfoRow(section, 3, "구단 경험치", null, UiPalette.AccentGold);
        _clubLogo = TeamLogoBadgeView.Bake(_clubExpText.transform.parent, ClubLogoSize);
        UiBuilder.PlaceMiddle(_clubLogo.Root, RowIconLeft - (ClubLogoSize - RowIconSize) * 0.5f, 0f, ClubLogoSize, ClubLogoSize);

        return group;
    }

    //아이콘 · 이름 · 오른쪽 값 한 줄. 줄 사이는 가는 선으로 나눈다. iconPath 가 null 이면 아이콘 자리를 비운다
    private static TextMeshProUGUI BuildInfoRow(RectTransform section, int index, string label, string iconPath, Color iconColor)
    {
        RectTransform row = UiBuilder.CreateRect(section, $"Row{index}");
        UiBuilder.PlaceRowSlot(row, index, InfoRowCount);

        if (iconPath != null)
        {
            Image icon = UiBuilder.CreateImage(row, "Icon", iconColor, iconPath);
            icon.preserveAspect = true;
            UiBuilder.PlaceMiddle(icon.rectTransform, RowIconLeft, 0f, RowIconSize, RowIconSize);
        }

        TextMeshProUGUI labelText = UiBuilder.CreateText(row, "Label", 36f, UiPalette.Text2);
        UiBuilder.PlaceMiddle(labelText.rectTransform, RowLabelLeft, 0f, 300f, 50f);
        labelText.text = label;

        TextMeshProUGUI valueText = UiBuilder.CreateText(row, "Value", 44f, UiPalette.Text1, TextAlignmentOptions.MidlineRight);
        UiBuilder.PlaceMiddleRight(valueText.rectTransform, 40f, 0f, 560f, 60f);
        valueText.fontStyle = FontStyles.Bold;

        if (index > 0)
        {
            Image line = UiBuilder.CreateImage(row, "Line", UiPalette.LineHair);
            UiBuilder.PlaceRow(line.rectTransform, 0f, 2f, 32f);
        }

        return valueText;
    }

    //받은 보상 — 재화마다 아이콘 + 수량, 그 아래 이름
    private CanvasGroup BuildGainSection()
    {
        RectTransform section = CreateSection("GainSection", out CanvasGroup group);

        _gainSection = section;

        Image panel = BroadcastPanel.Create(section, "Panel");
        UiBuilder.Stretch(panel.rectTransform, 0f, 0f, 0f, 0f);

        TextMeshProUGUI title = UiBuilder.CreateText(section, "Title", 32f, UiPalette.Text2);
        UiBuilder.Place(title.rectTransform, 36f, 26f, 400f, 44f);
        title.text = "받은 보상";

        RectTransform items = UiBuilder.CreateRect(section, "Items");
        UiBuilder.Stretch(items, 0f, 70f, 0f, 16f);

        for (int i = 0; i < MaxGainItems; i++)
        {
            RectTransform cell = UiBuilder.CreateRect(items, "GainCell");
            _gainCells[i] = CurrencyInfoTrigger.Attach(cell);

            _gainIcons[i] = UiBuilder.CreateImage(cell, "GainIcon", Color.white);
            _gainIcons[i].preserveAspect = true;

            _gainAmounts[i] = BroadcastPanel.CreateNumber(cell, "GainAmount", 44f, UiPalette.Text1, TextAlignmentOptions.MidlineLeft);
            _gainNames[i] = UiBuilder.CreateText(cell, "GainName", 26f, UiPalette.Text2, TextAlignmentOptions.Center);
        }

        return group;
    }

    //리그로 돌아가기 버튼
    private CanvasGroup BuildReturnSection()
    {
        LobbyMenuTileView returnTile = LobbyMenuTileView.Create(_resultRoot, "ReturnButton", "리그로 돌아가기", "postseason",
            new Vector2(PanelWidth, ReturnHeight), 42f, true, OnReturnClicked, true);
        RectTransform rect = returnTile.Root;

        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = new Vector2(0f, ReturnBottom);

        return returnTile.GetComponent<CanvasGroup>();
    }

    //차례로 나타나는 결과 묶음 하나. 자리는 LayoutSections 가 잡는다
    private RectTransform CreateSection(string name, out CanvasGroup group)
    {
        RectTransform section = UiBuilder.CreateRect(_resultRoot, name);
        group = section.gameObject.AddComponent<CanvasGroup>();

        return section;
    }

    //묶음마다 화면 높이 비율로 자리를 잡고, 고리를 그 자리에 맞춰 키운다
    private void LayoutSections(bool hasGains)
    {
        Vector2 ringBand = hasGains ? RingBand : WideRingBand;

        PlaceBand(_ringSlot, ringBand);
        PlaceBand(_countSection, hasGains ? CountBand : WideCountBand);
        PlaceBand(_infoSection, hasGains ? InfoBand : WideInfoBand);
        PlaceBand(_gainSection, GainBand);
        _gainSection.gameObject.SetActive(hasGains);

        float ringHeight = (ringBand.y - ringBand.x) * Root.rect.height * RingFillRatio;
        float scale = Mathf.Clamp(ringHeight / ConsecutiveRingView.Diameter, 1f, RingMaxScale);

        _ring.Root.localScale = new Vector3(scale, scale, 1f);
    }

    //화면 위에서 band.x ~ band.y (0 ~ 1) 사이를 좌우 여백만 두고 채운다
    private static void PlaceBand(RectTransform rect, Vector2 band)
    {
        rect.anchorMin = new Vector2(0f, 1f - band.y);
        rect.anchorMax = new Vector2(1f, 1f - band.x);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = new Vector2(SideMargin, 0f);
        rect.offsetMax = new Vector2(-SideMargin, 0f);
    }

    //가로 세 칸 중 하나
    private static void PlaceColumn(RectTransform rect, int column)
    {
        const int ColumnCount = 3;
        float width = (PanelWidth - Gap * (ColumnCount - 1)) / ColumnCount;

        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = new Vector2(column * (width + Gap), 0f);
        rect.sizeDelta = new Vector2(width, 0f);
    }

    //진행 중 고리 자리. 글자까지 묶어 화면 가운데쯤에 오게 한다
    private Vector2 GetProgressPosition()
    {
        const float TextShift = 60f;
        float slotCenter = (RingBand.x + RingBand.y) * 0.5f;

        return new Vector2(0f, TextShift - (0.5f - slotCenter) * Root.rect.height);
    }

    //5위 → 3위 (오르면 초록, 내리면 빨강). 비교할 순위가 없거나 그대로면 지금 순위만
    private static string GetRankText(int before, int after)
    {
        if (before == ConsecutiveGameResult.NoRank || before == after)
            return $"{after}위";

        Color color = after < before ? UiPalette.StaminaHigh : UiPalette.StateOut;

        return $"<color=#{ColorUtility.ToHtmlStringRGB(UiPalette.Text3)}>{before}위  →</color>  "
            + $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{after}위</color>";
    }

    //얻은 경험치. 레벨이 올랐으면 앞에 새 레벨을 금색으로 붙인다
    private static string GetClubExpText(ClubExpGain gain)
    {
        return gain.IsLevelUp
            ? $"<color=#{ColorUtility.ToHtmlStringRGB(UiPalette.AccentGold)}>{gain.After.Level}레벨 달성</color>   +{gain.Exp:N0}"
            : $"+{gain.Exp:N0}";
    }

    //받은 재화를 수에 맞춰 같은 폭으로 나눠 놓는다
    private void FillGains(IReadOnlyList<CurrencyCost> gains)
    {
        int shown = Mathf.Min(gains.Count, MaxGainItems);

        for (int i = 0; i < MaxGainItems; i++)
        {
            bool used = i < shown;

            _gainCells[i].gameObject.SetActive(used);

            if (!used)
                continue;

            _gainCells[i].SetType(gains[i].Type);
            _gainIcons[i].sprite = UiSprites.Get(CurrencyIcons.GetPath(gains[i].Type));
            _gainAmounts[i].text = $"x{gains[i].Amount}";
            _gainNames[i].text = CurrencyNames.Get(gains[i].Type);

            float columnWidth = PanelWidth / shown;
            float amountWidth = _gainAmounts[i].GetPreferredValues(_gainAmounts[i].text).x;
            float itemLeft = columnWidth * 0.5f - (GainIconSize + GainTextGap + amountWidth) * 0.5f;

            UiBuilder.PlaceMiddle((RectTransform)_gainCells[i].transform, columnWidth * i, 0f, columnWidth, GainCellHeight);
            UiBuilder.PlaceMiddle(_gainIcons[i].rectTransform, itemLeft, GainAmountOffset, GainIconSize, GainIconSize);
            UiBuilder.PlaceMiddle(_gainAmounts[i].rectTransform, itemLeft + GainIconSize + GainTextGap, GainAmountOffset, amountWidth, 60f);
            UiBuilder.PlaceMiddle(_gainNames[i].rectTransform, 0f, GainNameOffset, columnWidth, 36f);
        }
    }

    //진행 중이던 자리 · 크기에서 결과 자리로 고리를 옮긴다
    private void PlayRingMove(Vector3 fromPosition, Vector3 fromScale)
    {
        RectTransform ring = _ring.Root;
        Vector3 toScale = ring.localScale;

        ring.position = fromPosition;
        ring.localScale = fromScale;

        Vector2 fromAnchored = ring.anchoredPosition;

        UiAnimator.Cancel(_moveTween);
        _moveTween = UiAnimator.Play(MoveSeconds, t =>
        {
            ring.anchoredPosition = fromAnchored * (1f - t);
            ring.localScale = Vector3.Lerp(fromScale, toScale, t);
        }, null, UiEase.OutCubic);
    }

    //고리가 승률로 바뀌고, 묶음이 위에서부터 차례로 올라온다. 이긴 경기가 더 많으면 빛이 터진다
    private void PlayResultEffect(TeamRecord record)
    {
        _ring.PlayResult(record);

        for (int i = 0; i < _sections.Length; i++)
        {
            UiEffects.SlideUp((RectTransform)_sections[i].transform, _sections[i], 36f, 0.3f, SectionDelay + SectionStagger * i);
        }

        if (record.Wins > record.Losses)
            UiEffects.Burst(_ringSlot, UiEffectKind.HomeRun);
    }

    //리그로 돌아가기
    private void OnReturnClicked()
    {
        _onReturn?.Invoke();
    }
}
