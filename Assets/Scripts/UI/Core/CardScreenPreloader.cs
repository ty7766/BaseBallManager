using System.Collections.Generic;

/// <summary>
/// 카드 화면(인벤토리 · 강화 · 훈련 …)에 처음 들어갈 때 그 자리에서 읽던 그림을 로비에서 백그라운드로 미리 읽는다.
/// 보유 카드 등급의 카드 그림 · 팀 로고 · 첫 페이지 카드의 썸네일이 대상이다
/// </summary>
public static class CardScreenPreloader
{
    //카드 목록 첫 화면에 깔리는 장수 (4열 × 보이는 줄 + 위아래 여유 한 줄)
    private const int FirstPageCount = 28;

    private static readonly CardFilter NoFilter = new CardFilter();

    /// <summary>
    /// 지금 보유한 카드 기준으로 미리 읽기를 건다. 이미 올라와 있거나 읽는 중인 그림은 건너뛴다.
    /// 로비를 띄운 뒤에 부른다 — 로비가 그 자리에서 읽는 그림과 읽기 잠금을 다투지 않게
    /// </summary>
    public static void Preload()
    {
        if (InventoryManager.Instance == null || CardDataManager.Instance == null)
            return;

        bool[] styleRequested = new bool[CardStyle.Count];
        HashSet<string> teams = new HashSet<string>();

        foreach (CardInstance card in InventoryManager.Instance.GetAllCards())
        {
            CardMasterData master = CardDataManager.Instance.GetCardMasterData(card.CardId);

            if (master == null)
                continue;

            PreloadStyle(CardStyle.Get(master.CardType, master.CardGrade), styleRequested);

            if (teams.Add(master.TeamName))
                UiSprites.PreloadAsync(UiSprites.GetTeamLogoPath(master.TeamName));
        }

        PreloadFirstPageThumbs();
    }

    //카드 목록을 기본 정렬로 열었을 때 맨 위에 깔리는 카드의 썸네일
    private static void PreloadFirstPageThumbs()
    {
        List<int> instanceIds = new List<int>(InventoryManager.Instance.Count);

        CardSorter.AppendOwned(InventoryManager.Instance.GetFiltered(NoFilter),
            CardSortOrder.CreateDefault(CardSortKeys.Owned[0]), instanceIds);

        for (int i = 0; i < instanceIds.Count && i < FirstPageCount; i++)
        {
            CardInstance card = InventoryManager.Instance.GetCard(instanceIds[i]);

            PlayerPhotoProvider.PreloadThumb(CardDataManager.Instance.GetCardMasterData(card.CardId).PhotoKey);
        }
    }

    //등급별 배경 · 전경 · 장식 그림. 같은 등급은 한 번만 건다
    private static void PreloadStyle(CardStyle style, bool[] styleRequested)
    {
        if (styleRequested[style.Index])
            return;

        styleRequested[style.Index] = true;
        UiSprites.PreloadAsync(style.BaseSprite);
        UiSprites.PreloadAsync(style.ForegroundSprite);
        UiSprites.PreloadAsync(style.OverlaySprite);
    }
}
