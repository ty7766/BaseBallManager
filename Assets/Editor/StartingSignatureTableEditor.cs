using System.Collections.Generic;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

/// <summary>
/// 시작 시그니쳐 후보 표를 10팀 × 3칸으로 그린다. 칸을 누르면 그 팀 시그니쳐만 OVR 높은 순으로 고르는 검색 드롭다운이 열린다
/// </summary>
[CustomEditor(typeof(StartingSignatureTable))]
public class StartingSignatureTableEditor : Editor
{
    private const string EntriesFieldName = "_entries";
    private const string TeamNameFieldName = "_teamName";
    private const string CardIdsFieldName = "_cardIds";
    private const string ThumbRoot = "Photos/Thumb/";
    private const string PhotoRoot = "Photos/";
    private const int SlotCount = StartingSignatureTable.CandidateSlotCount;

    private const float BlockRadius = 6f;
    private const float StripeWidth = 5f;
    private const float Padding = 8f;
    private const float HeaderHeight = 22f;
    private const float TileHeight = 120f;
    private const float TileGap = 6f;
    private const float TileRadius = 5f;
    private const float PhotoWidth = 56f;
    private const float PhotoHeight = 70f;
    private const float ClearButtonSize = 18f;
    private const float LineHeight = 18f;
    private const float ChipHeight = 16f;
    private const float BlockSpacing = 6f;
    private const float FilledTint = 0.22f;

    private SerializedProperty _entries;
    //팀명 -> 그 팀 시그니쳐 카드 (OVR 높은 순). 인스펙터를 열 때 한 번 만든다
    private readonly Dictionary<string, List<CardEntry>> _signaturesByTeam = new Dictionary<string, List<CardEntry>>();
    //사진 키 -> 썸네일. 없는 사진도 null 로 넣어 다시 찾지 않는다
    private readonly Dictionary<string, Texture2D> _photos = new Dictionary<string, Texture2D>();

    private GUIStyle _titleStyle;
    private GUIStyle _teamStyle;
    private GUIStyle _headerInfoStyle;
    private GUIStyle _nameStyle;
    private GUIStyle _chipStyle;
    private GUIStyle _emptyStyle;
    private GUIStyle _errorStyle;
    private GUIStyle _symbolStyle;

    private void OnEnable()
    {
        _entries = serializedObject.FindProperty(EntriesFieldName);
        BuildSignatureLists();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EnsureStyles();

        DrawSummary();

        foreach (string teamName in LeagueTeams.Names)
            DrawTeamBlock(teamName);

        DrawUnusedEntries();
    }

    //카드 CSV 에서 팀별 시그니쳐 목록을 만든다
    private void BuildSignatureLists()
    {
        _signaturesByTeam.Clear();

        foreach (string teamName in LeagueTeams.Names)
            _signaturesByTeam.Add(teamName, new List<CardEntry>());

        AddSignatures(CardCatalog.Hitters);
        AddSignatures(CardCatalog.Pitchers);

        foreach (List<CardEntry> cards in _signaturesByTeam.Values)
            cards.Sort(CompareByOvrDescending);
    }

    //시그니쳐 카드만 팀 목록에 넣는다
    private void AddSignatures(IReadOnlyList<CardEntry> source)
    {
        foreach (CardEntry card in source)
        {
            if (card.CardType == CardType.Signature && _signaturesByTeam.TryGetValue(card.TeamName, out List<CardEntry> cards))
                cards.Add(card);
        }
    }

    //OVR 높은 순, 같으면 이름 순
    private static int CompareByOvrDescending(CardEntry left, CardEntry right)
    {
        if (left.OVR != right.OVR)
            return right.OVR.CompareTo(left.OVR);

        return string.CompareOrdinal(left.Name, right.Name);
    }

    //제목 · 채운 칸 진행도 · 팀별 최고 OVR 차이 (플레이어는 대개 가장 센 후보를 고른다)
    private void DrawSummary()
    {
        EditorGUILayout.LabelField("시작 시그니쳐 후보", _titleStyle);
        EditorGUILayout.LabelField("플레이어가 고른 팀의 후보 중 1장을 받는다 · 다 비면 카드 없이 시작",
            EditorStyles.wordWrappedMiniLabel);
        EditorGUILayout.Space(4f);

        if (CardCatalog.Hitters.Count == 0 && CardCatalog.Pitchers.Count == 0)
            EditorGUILayout.HelpBox("카드 CSV 를 읽지 못했습니다. 콘솔 오류를 확인한 뒤 Tools/BaseBallManager/카드 카탈로그 새로고침", MessageType.Error);

        int filledSlots = 0;
        int fullTeams = 0;
        int lowestBest = int.MaxValue;
        int highestBest = int.MinValue;
        string lowestTeam = null;
        string highestTeam = null;

        foreach (string teamName in LeagueTeams.Names)
        {
            int teamFilled = CountFilledSlots(teamName, out int teamBest);

            filledSlots += teamFilled;

            if (teamFilled == SlotCount)
                fullTeams++;

            if (teamFilled == 0)
                continue;

            if (teamBest < lowestBest)
            {
                lowestBest = teamBest;
                lowestTeam = teamName;
            }

            if (teamBest > highestBest)
            {
                highestBest = teamBest;
                highestTeam = teamName;
            }
        }

        int teamCount = LeagueTeams.Names.Count;
        int totalSlots = teamCount * SlotCount;
        Rect progressRect = GUILayoutUtility.GetRect(0f, 20f, GUILayout.ExpandWidth(true));
        EditorGUI.ProgressBar(progressRect, (float)filledSlots / totalSlots,
            $"후보 {filledSlots} / {totalSlots}칸 · 다 채운 팀 {fullTeams} / {teamCount}");

        string ovrSummary = lowestTeam == null
            ? "아직 고른 카드가 없습니다"
            : $"팀별 최고 OVR {lowestBest} ({lowestTeam}) ~ {highestBest} ({highestTeam}) · 차이 {highestBest - lowestBest}";
        EditorGUILayout.LabelField(ovrSummary, EditorStyles.centeredGreyMiniLabel);
        EditorGUILayout.Space(6f);
    }

    //팀 1개 묶음. 왼쪽 팀 색 띠 · 팀명 줄 · 후보 3칸
    private void DrawTeamBlock(string teamName)
    {
        Color teamColor = EditorGUIUtility.isProSkin ? UiPalette.GetTeamColorOnDark(teamName) : UiPalette.GetTeamColor(teamName);
        Rect blockRect = GUILayoutUtility.GetRect(0f, Padding * 2f + HeaderHeight + TileHeight, GUILayout.ExpandWidth(true));

        DrawRounded(blockRect, GetBlockColor(), new Vector4(BlockRadius, BlockRadius, BlockRadius, BlockRadius));
        DrawRounded(new Rect(blockRect.x, blockRect.y, StripeWidth, blockRect.height), teamColor,
            new Vector4(BlockRadius, 0f, 0f, BlockRadius));

        float innerX = blockRect.x + StripeWidth + Padding;
        float innerWidth = blockRect.width - StripeWidth - Padding * 2f;
        Rect headerRect = new Rect(innerX, blockRect.y + Padding - 2f, innerWidth, HeaderHeight);
        int filled = CountFilledSlots(teamName, out int best);

        GUI.Label(headerRect, teamName, _teamStyle);
        GUI.Label(headerRect, filled == 0 ? $"0 / {SlotCount}" : $"{filled} / {SlotCount} · 최고 OVR {best}", _headerInfoStyle);

        float tileWidth = (innerWidth - TileGap * (SlotCount - 1)) / SlotCount;
        float tileY = headerRect.yMax + 2f;

        for (int slot = 0; slot < SlotCount; slot++)
        {
            Rect tileRect = new Rect(innerX + slot * (tileWidth + TileGap), tileY, tileWidth, TileHeight);
            DrawSlot(tileRect, teamName, slot, teamColor);
        }

        EditorGUILayout.Space(BlockSpacing);
        DrawTeamWarnings(teamName);
    }

    //카탈로그에 있는 카드가 든 칸 수와 그중 최고 OVR
    private int CountFilledSlots(string teamName, out int bestOvr)
    {
        int filled = 0;
        bestOvr = 0;

        for (int slot = 0; slot < SlotCount; slot++)
        {
            if (!CardCatalog.TryGet(GetSlotCardId(teamName, slot), out CardEntry card))
                continue;

            filled++;
            bestOvr = Mathf.Max(bestOvr, card.OVR);
        }

        return filled;
    }

    //후보 칸 1개. 누르면 카드 선택, 오른쪽 위 × 로 비우기
    private void DrawSlot(Rect tileRect, string teamName, int slot, Color teamColor)
    {
        int cardId = GetSlotCardId(teamName, slot);
        bool hasCard = CardCatalog.TryGet(cardId, out CardEntry card);
        Color tileColor = hasCard ? Color.Lerp(GetTileColor(), teamColor, FilledTint) : GetTileColor();

        DrawRounded(tileRect, tileColor, new Vector4(TileRadius, TileRadius, TileRadius, TileRadius));

        Rect clearRect = new Rect(tileRect.xMax - ClearButtonSize - 3f, tileRect.y + 3f, ClearButtonSize, ClearButtonSize);
        if (cardId != CardMasterData.NoCardId && GUI.Button(clearRect, new GUIContent("×", "이 후보 칸 비우기"), EditorStyles.miniButton))
        {
            WriteCardId(target, teamName, slot, CardMasterData.NoCardId);
            GUIUtility.ExitGUI();
        }

        EditorGUIUtility.AddCursorRect(tileRect, MouseCursor.Link);
        if (GUI.Button(tileRect, GUIContent.none, GUIStyle.none))
            OpenCardDropdown(tileRect, teamName, slot);

        Rect photoRect = new Rect(tileRect.center.x - PhotoWidth * 0.5f, tileRect.y + 6f, PhotoWidth, PhotoHeight);
        Rect nameRect = new Rect(tileRect.x + 4f, photoRect.yMax + 4f, tileRect.width - 8f, LineHeight);

        if (hasCard)
        {
            DrawPhoto(photoRect, card, teamColor);
            GUI.Label(nameRect, $"{card.Name} '{card.Year:00}", _nameStyle);
            DrawChipRow(tileRect, nameRect.yMax + 2f, card);
            return;
        }

        DrawRounded(photoRect, Color.Lerp(tileColor, Color.black, 0.18f), new Vector4(4f, 4f, 4f, 4f));

        if (cardId != CardMasterData.NoCardId)
        {
            GUI.Label(photoRect, "!", _symbolStyle);
            GUI.Label(nameRect, $"없는 번호 {cardId}", _errorStyle);
            return;
        }

        GUI.Label(photoRect, "+", _symbolStyle);
        GUI.Label(nameRect, $"후보 {slot + 1}", _emptyStyle);
    }

    //선수 사진. 사진 파일이 없으면 이름 첫 글자로 대신한다
    private void DrawPhoto(Rect photoRect, CardEntry card, Color teamColor)
    {
        Color backColor = Color.Lerp(Color.Lerp(GetTileColor(), teamColor, 0.4f), Color.black, 0.12f);
        DrawRounded(photoRect, backColor, new Vector4(4f, 4f, 4f, 4f));

        Texture2D photo = GetPhoto(card.PhotoKey);
        if (photo != null)
        {
            GUI.DrawTexture(photoRect, photo, ScaleMode.ScaleAndCrop, true, 0f, Color.white, 0f, 4f);
            return;
        }

        GUI.Label(photoRect, string.IsNullOrEmpty(card.Name) ? "?" : card.Name.Substring(0, 1), _symbolStyle);
    }

    //포지션 · OVR 칩을 칸 가운데에 나란히
    private void DrawChipRow(Rect tileRect, float y, CardEntry card)
    {
        GUIContent positionContent = new GUIContent(card.Position);
        GUIContent ovrContent = new GUIContent($"OVR {card.OVR}");
        float positionWidth = _chipStyle.CalcSize(positionContent).x + 10f;
        float ovrWidth = _chipStyle.CalcSize(ovrContent).x + 10f;
        float x = tileRect.center.x - (positionWidth + 3f + ovrWidth) * 0.5f;
        Color positionColor = EditorGUIUtility.isProSkin ? new Color(1f, 1f, 1f, 0.16f) : new Color(0f, 0f, 0f, 0.35f);

        DrawChip(new Rect(x, y, positionWidth, ChipHeight), positionContent, positionColor);
        DrawChip(new Rect(x + positionWidth + 3f, y, ovrWidth, ChipHeight), ovrContent, UiPalette.CardSignature);
    }

    //둥근 칩 하나
    private void DrawChip(Rect chipRect, GUIContent content, Color fillColor)
    {
        float radius = chipRect.height * 0.5f;
        DrawRounded(chipRect, fillColor, new Vector4(radius, radius, radius, radius));
        GUI.Label(chipRect, content, _chipStyle);
    }

    //시그니쳐가 아니거나 · 다른 팀이거나 · 같은 카드가 두 칸에 든 경우 묶음 아래에 경고
    private void DrawTeamWarnings(string teamName)
    {
        for (int slot = 0; slot < SlotCount; slot++)
        {
            int cardId = GetSlotCardId(teamName, slot);

            if (!CardCatalog.TryGet(cardId, out CardEntry card))
                continue;

            if (card.CardType != CardType.Signature)
                EditorGUILayout.HelpBox($"{teamName} 후보 {slot + 1}: 시그니쳐가 아닌 카드입니다", MessageType.Warning);

            if (card.TeamName != teamName)
                EditorGUILayout.HelpBox($"{teamName} 후보 {slot + 1}: 다른 팀({card.TeamName}) 카드입니다", MessageType.Warning);

            if (IndexOfSlotCard(teamName, cardId) != slot)
                EditorGUILayout.HelpBox($"{teamName} 후보 {slot + 1}: 앞 칸과 같은 카드라 한 장으로만 보입니다", MessageType.Warning);
        }
    }

    //10팀에 없는 팀명 · 같은 팀 중복 묶음은 지급에 안 쓰이므로 알리고 지우게 한다
    private void DrawUnusedEntries()
    {
        int unusedCount = 0;
        for (int i = 0; i < _entries.arraySize; i++)
        {
            if (IsUnusedEntry(_entries, i))
                unusedCount++;
        }

        if (unusedCount == 0)
            return;

        EditorGUILayout.Space(6f);
        EditorGUILayout.HelpBox($"10팀에 없는 팀명이거나 같은 팀이 두 번 들어간 묶음이 {unusedCount}개 있습니다. 이 묶음은 쓰이지 않습니다", MessageType.Warning);

        if (!GUILayout.Button("쓰이지 않는 묶음 지우기"))
            return;

        for (int i = _entries.arraySize - 1; i >= 0; i--)
        {
            if (IsUnusedEntry(_entries, i))
                _entries.DeleteArrayElementAtIndex(i);
        }

        serializedObject.ApplyModifiedProperties();
        GUIUtility.ExitGUI();
    }

    //그 팀 시그니쳐 중 다른 칸에 이미 든 카드를 뺀 한 줄 목록을 연다
    private void OpenCardDropdown(Rect anchorRect, string teamName, int slot)
    {
        if (!_signaturesByTeam.TryGetValue(teamName, out List<CardEntry> cards))
            return;

        List<CardEntry> options = new List<CardEntry>(cards.Count);
        foreach (CardEntry card in cards)
        {
            int usedSlot = IndexOfSlotCard(teamName, card.CardId);

            if (usedSlot < 0 || usedSlot == slot)
                options.Add(card);
        }

        Object table = target;
        CardSearchDropdown dropdown = new CardSearchDropdown(
            new AdvancedDropdownState(),
            options,
            selectedCardId => WriteCardId(table, teamName, slot, selectedCardId),
            false);

        dropdown.Show(anchorRect);
    }

    //팀 후보 칸에 cardId 를 쓴다. 칸이 다 비면 그 팀 묶음을 지운다 (드롭다운 콜백은 GUI 밖에서 오므로 새로 읽어 쓴다)
    private static void WriteCardId(Object table, string teamName, int slot, int cardId)
    {
        if (table == null)
            return;

        using (SerializedObject tableObject = new SerializedObject(table))
        {
            SerializedProperty entries = tableObject.FindProperty(EntriesFieldName);
            int index = FindEntryIndex(entries, teamName);

            if (index < 0)
            {
                if (cardId == CardMasterData.NoCardId)
                    return;

                index = AppendEntry(entries, teamName);
            }

            SerializedProperty cardIds = entries.GetArrayElementAtIndex(index).FindPropertyRelative(CardIdsFieldName);
            EnsureSlots(cardIds);
            cardIds.GetArrayElementAtIndex(slot).intValue = cardId;

            if (AreAllSlotsEmpty(cardIds))
                entries.DeleteArrayElementAtIndex(index);

            tableObject.ApplyModifiedProperties();
        }
    }

    //빈 묶음을 맨 뒤에 붙인다. 배열을 늘리면 앞 묶음 값이 복사되므로 칸을 비운다
    private static int AppendEntry(SerializedProperty entries, string teamName)
    {
        int index = entries.arraySize;
        entries.arraySize++;

        SerializedProperty entry = entries.GetArrayElementAtIndex(index);
        entry.FindPropertyRelative(TeamNameFieldName).stringValue = teamName;
        entry.FindPropertyRelative(CardIdsFieldName).arraySize = 0;

        return index;
    }

    //후보 칸 수가 모자라면 늘리고 새 칸은 비운다
    private static void EnsureSlots(SerializedProperty cardIds)
    {
        int oldSize = cardIds.arraySize;

        if (oldSize >= SlotCount)
            return;

        cardIds.arraySize = SlotCount;

        for (int i = oldSize; i < SlotCount; i++)
            cardIds.GetArrayElementAtIndex(i).intValue = CardMasterData.NoCardId;
    }

    //후보 칸이 모두 비었는지
    private static bool AreAllSlotsEmpty(SerializedProperty cardIds)
    {
        for (int i = 0; i < cardIds.arraySize; i++)
        {
            if (cardIds.GetArrayElementAtIndex(i).intValue != CardMasterData.NoCardId)
                return false;
        }

        return true;
    }

    //그 팀 slot 번째 후보 cardId. 묶음 · 칸이 없으면 0
    private int GetSlotCardId(string teamName, int slot)
    {
        int index = FindEntryIndex(_entries, teamName);

        if (index < 0)
            return CardMasterData.NoCardId;

        SerializedProperty cardIds = _entries.GetArrayElementAtIndex(index).FindPropertyRelative(CardIdsFieldName);

        return slot < cardIds.arraySize ? cardIds.GetArrayElementAtIndex(slot).intValue : CardMasterData.NoCardId;
    }

    //그 팀 후보 칸 중 cardId 가 처음 나오는 칸. 없으면 -1
    private int IndexOfSlotCard(string teamName, int cardId)
    {
        for (int slot = 0; slot < SlotCount; slot++)
        {
            if (GetSlotCardId(teamName, slot) == cardId)
                return slot;
        }

        return -1;
    }

    //팀명이 같은 첫 묶음 (런타임 GetCandidateCardIds 와 같은 규칙)
    private static int FindEntryIndex(SerializedProperty entries, string teamName)
    {
        for (int i = 0; i < entries.arraySize; i++)
        {
            if (entries.GetArrayElementAtIndex(i).FindPropertyRelative(TeamNameFieldName).stringValue == teamName)
                return i;
        }

        return -1;
    }

    //10팀에 없는 팀명이거나, 같은 팀의 첫 묶음이 아닌 묶음
    private static bool IsUnusedEntry(SerializedProperty entries, int index)
    {
        string teamName = entries.GetArrayElementAtIndex(index).FindPropertyRelative(TeamNameFieldName).stringValue;

        return !IsLeagueTeam(teamName) || FindEntryIndex(entries, teamName) != index;
    }

    //선택 가능한 10팀 중 하나인지
    private static bool IsLeagueTeam(string teamName)
    {
        foreach (string leagueTeamName in LeagueTeams.Names)
        {
            if (leagueTeamName == teamName)
                return true;
        }

        return false;
    }

    //썸네일 → 원본 순으로 찾는다. 사진은 로컬에만 있으므로 없어도 칸은 그린다
    private Texture2D GetPhoto(string photoKey)
    {
        if (string.IsNullOrEmpty(photoKey))
            return null;

        if (_photos.TryGetValue(photoKey, out Texture2D photo))
            return photo;

        photo = Resources.Load<Texture2D>(ThumbRoot + photoKey);
        if (photo == null)
            photo = Resources.Load<Texture2D>(PhotoRoot + photoKey);

        _photos[photoKey] = photo;
        return photo;
    }

    //팀 묶음 바탕색 (에디터 밝은 · 어두운 테마)
    private static Color GetBlockColor()
    {
        return EditorGUIUtility.isProSkin ? new Color(0.25f, 0.25f, 0.25f) : new Color(0.84f, 0.84f, 0.84f);
    }

    //후보 칸 바탕색. 묶음보다 한 단계 어둡게
    private static Color GetTileColor()
    {
        return EditorGUIUtility.isProSkin ? new Color(0.19f, 0.19f, 0.19f) : new Color(0.76f, 0.76f, 0.76f);
    }

    //모서리가 둥근 사각형 채우기
    private static void DrawRounded(Rect rect, Color color, Vector4 radiuses)
    {
        GUI.DrawTexture(rect, EditorGUIUtility.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, Vector4.zero, radiuses);
    }

    //에디터 스킨이 준비된 뒤에 글자 모양을 만든다
    private void EnsureStyles()
    {
        if (_titleStyle != null)
            return;

        Color softText = EditorGUIUtility.isProSkin ? new Color(0.6f, 0.6f, 0.6f) : new Color(0.4f, 0.4f, 0.4f);

        _titleStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 15 };
        _teamStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 13, alignment = TextAnchor.MiddleLeft };
        _headerInfoStyle = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleRight };
        _headerInfoStyle.normal.textColor = softText;
        _nameStyle = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
        _chipStyle = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter, padding = new RectOffset(0, 0, 0, 0) };
        _chipStyle.normal.textColor = Color.white;
        _emptyStyle = new GUIStyle(EditorStyles.label) { fontStyle = FontStyle.Italic, alignment = TextAnchor.MiddleCenter };
        _emptyStyle.normal.textColor = softText;
        _errorStyle = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
        _errorStyle.normal.textColor = UiPalette.StateOut;
        _symbolStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 22, alignment = TextAnchor.MiddleCenter };
        _symbolStyle.normal.textColor = EditorGUIUtility.isProSkin ? new Color(1f, 1f, 1f, 0.45f) : new Color(0f, 0f, 0f, 0.4f);
    }
}
