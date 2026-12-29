using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 리그 선택 화면의 리그 한 줄 (베이직 ~ 레전드). 리그 색 판 위에 엠블럼 · 이름 · 난이도 칸 3개. 열린 난이도가 없으면 통째로 어둡다
/// </summary>
public class LeagueGroupRowView : UiWidgetBehaviour
{
    private const float RowInset = 7f;
    private const float FieldRatio = 0.62f;
    private const float FieldAlpha = 0.62f;
    private const float LockedFieldAlpha = 0.16f;
    private const float EmblemSize = 244f;
    private const float EmblemLeft = 4f;
    private const float NameLeft = 256f;
    private const float NameFontSize = 48f;
    private const float ChipWidth = 156f;
    private const float ChipGap = 14f;
    private const float ChipInset = 24f;

    //열리지 않은 리그의 엠블럼. 모양만 알아볼 만큼 누른다
    private static readonly Color LockedEmblemTint = new Color(0.32f, 0.34f, 0.4f, 0.85f);

    [SerializeField] private int _group;
    [SerializeField] private Image _field;
    [SerializeField] private Image _emblem;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private LeagueTierChipView[] _chips = new LeagueTierChipView[LeagueTierNames.TiersPerGroup];

    private Action<LeagueTier> _onSelected;

    /// <summary>
    /// 위젯을 조립한다. 부모 높이를 리그 수로 나눈 칸에 선다 (프리팹 베이크 시점)
    /// </summary>
    public static LeagueGroupRowView Bake(Transform parent, int group)
    {
        LeagueGroupRowView view = CreateNode<LeagueGroupRowView>(parent, "LeagueRow");

        UiBuilder.PlaceRowSlot(view.Root, group, LeagueTierNames.GroupCount);
        view._group = group;
        view.BuildWidget();

        return view;
    }

    /// <summary>
    /// 난이도 칸을 눌렀을 때의 동작
    /// </summary>
    public void SetSelectHandler(Action<LeagueTier> onSelected)
    {
        _onSelected = onSelected;
    }

    /// <summary>
    /// 난이도마다 경기 수와 잠김을 채운다
    /// </summary>
    public void Fill(LeagueTier highestUnlocked, Func<LeagueTier, int> getGameCount)
    {
        for (int i = 0; i < _chips.Length; i++)
        {
            LeagueTier tier = GetTier(i);

            _chips[i].Set(getGameCount(tier), tier <= highestUnlocked);
        }

        bool unlocked = GetTier(0) <= highestUnlocked;

        _field.color = UiPalette.WithAlpha(UiPalette.GetLeagueColor(_group), unlocked ? FieldAlpha : LockedFieldAlpha);
        _emblem.color = unlocked ? Color.white : LockedEmblemTint;
        _nameText.color = unlocked ? UiPalette.Text1 : UiPalette.TextOff;
    }

    /// <summary>
    /// 고른 난이도의 칸만 켠다. 다른 리그의 난이도면 모두 끈다
    /// </summary>
    public void SetSelected(LeagueTier selected)
    {
        for (int i = 0; i < _chips.Length; i++)
            _chips[i].SetSelected(GetTier(i) == selected);
    }

    /// <summary>
    /// 엠블럼이 튀어나온다 (이 리그를 골랐을 때)
    /// </summary>
    public void PlaySelectEffect()
    {
        UiEffects.Pop(_emblem.transform, 0.86f, 0.28f);
    }

    protected override void BindEvents()
    {
        for (int i = 0; i < _chips.Length; i++)
        {
            int step = i;

            Bind(_chips[i].Button, () => OnChipClicked(step));
        }
    }

    //생성자 본문. 베이크에서 한 번만 돈다
    private void BuildWidget()
    {
        RectTransform panel = BroadcastPanel.Create(Root, "Panel", true).rectTransform;
        UiBuilder.Stretch(panel, 0f, RowInset, 0f, RowInset);

        _field = BroadcastPanel.CreateTeamField(panel, "LeagueField", true, FieldRatio);

        _emblem = UiBuilder.CreateImage(panel, "Emblem", Color.white, LeagueTierNames.GetEmblemPath(_group));
        _emblem.preserveAspect = true;
        UiBuilder.PlaceMiddle(_emblem.rectTransform, EmblemLeft, 0f, EmblemSize, EmblemSize);
        UiBuilder.CenterPivot(_emblem.rectTransform);

        _nameText = UiBuilder.CreateText(panel, "Name", NameFontSize, UiPalette.Text1);
        UiBuilder.PlaceMiddle(_nameText.rectTransform, NameLeft, 0f, 260f, 64f);
        _nameText.fontStyle = FontStyles.Bold;
        _nameText.text = LeagueTierNames.GetGroupName(_group);

        for (int i = 0; i < _chips.Length; i++)
        {
            int step = i;

            _chips[i] = LeagueTierChipView.Bake(panel, i + 1, () => OnChipClicked(step));
            PlaceChip(_chips[i].Root, _chips.Length - 1 - i);
        }
    }

    //오른쪽 끝에서 fromRight 번째 칸. 위아래 여백만 두고 줄 높이를 따라간다
    private static void PlaceChip(RectTransform rect, int fromRight)
    {
        float right = ChipInset + fromRight * (ChipWidth + ChipGap);

        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 0.5f);
        rect.offsetMin = new Vector2(-right - ChipWidth, ChipInset);
        rect.offsetMax = new Vector2(-right, -ChipInset);
    }

    //이 리그의 step 번째 난이도
    private LeagueTier GetTier(int step)
    {
        return (LeagueTier)(_group * LeagueTierNames.TiersPerGroup + step);
    }

    //난이도 칸
    private void OnChipClicked(int step)
    {
        _onSelected?.Invoke(GetTier(step));
    }
}
