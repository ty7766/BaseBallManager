using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 뽑기 확률 창. 고른 뽑기에서 나올 수 있는 등급 · 시그니쳐마다 한 줄씩, 귀한 순서로 확률을 보인다.
/// 창 밖이나 확인을 누르면 닫힌다
/// </summary>
public class GachaOddsPopupView : BlurPopupView
{
    //뽑기 한 종류에서 나올 수 있는 결과 수
    private const int RowCount = 3;
    private const float WindowWidth = 820f;
    private const float Padding = 40f;
    private const float ContentWidth = WindowWidth - Padding * 2f;
    private const float TitleTop = 44f;
    private const float SubtitleTop = 108f;
    private const float RowTop = 184f;
    private const float RowHeight = 112f;
    private const float RowGap = 14f;
    private const float NoteTop = RowTop + RowCount * (RowHeight + RowGap) + 10f;
    private const float NoteHeight = 40f;
    private const float ButtonTop = NoteTop + NoteHeight + 30f;
    private const float ButtonHeight = 108f;

    private readonly List<GachaOdds> _odds = new List<GachaOdds>(RowCount);

    private TextMeshProUGUI _title;
    private Row[] _rows;

    /// <summary>
    /// 화면 위에 덮을 창을 만든다. 처음엔 닫혀 있다
    /// </summary>
    public static GachaOddsPopupView Create(Transform parent)
    {
        return CreateClosed<GachaOddsPopupView>(parent, "GachaOddsPopup");
    }

    /// <summary>
    /// 뽑기 한 종류의 확률을 채워 연다
    /// </summary>
    public void Show(GachaType gachaType)
    {
        if (GachaManager.Instance == null)
        {
            Debug.LogError("[GachaOddsPopupView]: GachaManager 가 씬에 없습니다");
            return;
        }

        _title.text = gachaType == GachaType.Signature ? "시그니쳐 뽑기 확률" : "일반 뽑기 확률";
        GachaManager.Instance.CollectOdds(gachaType, _odds);

        for (int i = 0; i < _rows.Length; i++)
            _rows[i].Fill(_odds[i]);

        Open();
    }

    //제목 · 설명 · 결과별 줄 · 안내 · 확인
    protected override RectTransform BuildWindow()
    {
        RectTransform window = CreateCutWindow(WindowWidth, ButtonTop + ButtonHeight + Padding);

        _title = CreateCenterLine(window, "Title", 44f, UiPalette.Text1, TitleTop, 60f);
        _title.fontStyle = FontStyles.Bold;
        CreateCenterLine(window, "Subtitle", 30f, UiPalette.Text2, SubtitleTop, 46f).text = "카드 1장을 뽑을 때 나올 확률";

        _rows = new Row[RowCount];

        for (int i = 0; i < RowCount; i++)
            _rows[i] = new Row(window, RowTop + i * (RowHeight + RowGap));

        CreateCenterLine(window, "Note", 26f, UiPalette.Text3, NoteTop, NoteHeight).text = "10회 확정 · 자팀 확정은 이 확률과 따로 적용됩니다";

        Button closeButton = UiBuilder.CreateButton(window, "CloseButton", "확인", 38f, true, Close);
        BroadcastPanel.ApplyButtonStyle(closeButton, true);
        UiBuilder.Place((RectTransform)closeButton.transform, Padding, ButtonTop, ContentWidth, ButtonHeight);

        return window;
    }

    //결과 한 줄. 왼쪽 위 색 세모 · 이름 · 확률
    private sealed class Row
    {
        private const float CornerSize = 64f;
        private const float SideInset = 60f;

        private readonly Image _corner;
        private readonly TextMeshProUGUI _nameText;
        private readonly TextMeshProUGUI _chanceText;

        public Row(RectTransform window, float top)
        {
            Image background = UiBuilder.CreateImage(window, "Odds", UiPalette.BgRow);
            UiBuilder.Place(background.rectTransform, Padding, top, ContentWidth, RowHeight);

            _corner = UiBuilder.CreateImage(background.transform, "Corner", Color.white, UiSprites.CornerTriangle);
            UiBuilder.Place(_corner.rectTransform, 0f, 0f, CornerSize, CornerSize);

            _nameText = UiBuilder.CreateText(background.transform, "Name", 40f, UiPalette.Text1);
            _nameText.fontStyle = FontStyles.Bold;
            UiBuilder.PlaceMiddle(_nameText.rectTransform, SideInset, 0f, 360f, 60f);

            _chanceText = BroadcastPanel.CreateNumber(background.transform, "Chance", 52f, UiPalette.Text1, TextAlignmentOptions.MidlineRight);
            UiBuilder.PlaceMiddleRight(_chanceText.rectTransform, 36f, 0f, 280f, 70f);
        }

        /// <summary>
        /// 이름 · 색 · 확률을 채운다. 소수점은 둘째 자리까지, 0 이면 쓰지 않는다
        /// </summary>
        public void Fill(in GachaOdds odds)
        {
            _corner.color = CardStyle.GetRarityColor(odds.CardType, odds.CardGrade);
            _nameText.text = CardStyle.GetRarityLabel(odds.CardType, odds.CardGrade);
            _chanceText.text = (odds.Chance * 100f).ToString("0.##", CultureInfo.InvariantCulture) + "%";
        }
    }
}
