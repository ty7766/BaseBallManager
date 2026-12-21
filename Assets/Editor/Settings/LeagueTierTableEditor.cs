using UnityEditor;
using UnityEngine;

/// <summary>
/// 리그 티어 표 인스펙터. 난이도 곡선 막대 · 묶음(베이직 ~ 레전드)마다 1 · 2 · 3 단계를 나란히 놓은 표 · 순위별 보상 배수
/// </summary>
[CustomEditor(typeof(LeagueTierTable))]
public class LeagueTierTableEditor : Editor
{
    private const string EntriesFieldName = "_entries";
    private const string MultipliersFieldName = "_rankGoldMultipliers";
    private const string FoldoutKeyPrefix = "BBM.LeagueTierGroup.";
    private const int TiersPerGroup = 3;
    private const float RowHeight = 20f;
    private const float RowLabelRatio = 0.36f;
    private const float GroupHeaderHeight = 26f;
    private const float ChartHeight = 70f;
    private const int MultipliersPerRow = 5;

    private static readonly Color Accent = new Color(1f, 0.64f, 0.3f);

    private static readonly string[] GroupNames = { "베이직", "루키", "아마추어", "프로", "마이너", "메이저", "레전드" };

    private static readonly Color[] GroupColors =
    {
        new Color(0.47f, 0.78f, 0.55f), new Color(0.36f, 0.75f, 0.85f), new Color(0.4f, 0.6f, 0.95f),
        new Color(0.62f, 0.48f, 0.95f), new Color(0.93f, 0.55f, 0.8f), new Color(1f, 0.6f, 0.3f), new Color(0.98f, 0.36f, 0.36f)
    };

    private static readonly TierRow[] Rows =
    {
        new TierRow("_statBonus", "AI 능력치 보정", "AI 선수 스탯에 더하는 값. 클수록 어렵다", int.MinValue, int.MaxValue),
        new TierRow("_gameCount", "정규시즌 경기 수", null, 1, int.MaxValue),
        new TierRow("_seriesLength", "연전", "같은 팀과 연속으로 치르는 경기 수", 1, int.MaxValue),
        new TierRow("_goldReward", "골드 (1위)", "실제 지급 = 이 값 × 순위 배수", 0, int.MaxValue),
        new TierRow("_goldenGlovePointReward", "골글 포인트 (1위)", "실제 지급 = 이 값 × 순위 배수", 0, int.MaxValue),
        new TierRow("_signatureTicketReward", "시그 뽑기권 (1위)", "실제 지급 = 이 값 × 순위 배수", 0, int.MaxValue),
        new TierRow("_perGameBreakthroughCardChance", "경기당 돌파 카드 (%)", "경기 1건마다 훈련돌파 카드가 나올 확률 (%)", 0, 100),
        new TierRow("_perGameEnhanceCardChance", "경기당 강화 카드 (%)", "경기 1건마다 강화 전용 카드가 나올 확률 (%). 등급은 리그 보상 · 운영", 0, 100),
        new TierRow("_rosterSet", "AI 로스터 세트", "이 티어 상대 팀 로스터", 0, 0)
    };

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty entries = serializedObject.FindProperty(EntriesFieldName);

        if (entries == null || entries.arraySize < LeagueTierTable.TierCount)
        {
            EditorGUILayout.HelpBox($"티어 칸이 {LeagueTierTable.TierCount}개가 아닙니다. 표 에셋을 한 번 저장하면 맞춰진다", MessageType.Warning);
            serializedObject.ApplyModifiedProperties();
            return;
        }

        DrawDifficultyChart(entries);

        for (int group = 0; group < GroupNames.Length; group++)
            DrawGroup(entries, group);

        DrawRankMultipliers();

        serializedObject.ApplyModifiedProperties();
    }

    //티어별 AI 능력치 보정을 막대로 — 묶음마다 색이 다르다
    private static void DrawDifficultyChart(SerializedProperty entries)
    {
        SettingsEditorStyle.BeginSection("난이도 곡선 — AI 능력치 보정", Accent);

        int max = 1;
        for (int tier = 0; tier < LeagueTierTable.TierCount; tier++)
            max = Mathf.Max(max, GetInt(entries, tier, "_statBonus"));

        Rect chartRect = GUILayoutUtility.GetRect(0f, ChartHeight, GUILayout.ExpandWidth(true));
        float slotWidth = chartRect.width / LeagueTierTable.TierCount;

        for (int tier = 0; tier < LeagueTierTable.TierCount; tier++)
        {
            int bonus = GetInt(entries, tier, "_statBonus");
            float height = Mathf.Max(2f, (chartRect.height - 14f) * Mathf.Clamp01((float)bonus / max));
            Rect barRect = new Rect(chartRect.x + tier * slotWidth + 2f, chartRect.yMax - height, slotWidth - 4f, height);

            SettingsEditorStyle.DrawRounded(barRect, GroupColors[tier / TiersPerGroup], 2f);

            if (slotWidth >= 16f)
                GUI.Label(new Rect(barRect.x - 4f, barRect.y - 14f, barRect.width + 8f, 14f), bonus.ToString(), SettingsEditorStyle.MiniCenter);
        }

        Rect labelRect = GUILayoutUtility.GetRect(0f, 16f, GUILayout.ExpandWidth(true));
        for (int group = 0; group < GroupNames.Length; group++)
        {
            Rect groupRect = new Rect(labelRect.x + group * TiersPerGroup * slotWidth, labelRect.y, TiersPerGroup * slotWidth, labelRect.height);
            GUI.Label(groupRect, GroupNames[group], SettingsEditorStyle.MiniCenter);
        }

        SettingsEditorStyle.EndSection();
    }

    //묶음 머리 줄(접기 · 요약) + 펼치면 1 · 2 · 3 단계 표
    private static void DrawGroup(SerializedProperty entries, int group)
    {
        string key = FoldoutKeyPrefix + group;
        bool expanded = SessionState.GetBool(key, group == 0);
        int firstTier = group * TiersPerGroup;

        Rect headerRect = GUILayoutUtility.GetRect(0f, GroupHeaderHeight, GUILayout.ExpandWidth(true));
        Color headerColor = EditorGUIUtility.isProSkin ? new Color(0.26f, 0.26f, 0.26f) : new Color(0.83f, 0.83f, 0.83f);
        SettingsEditorStyle.DrawRounded(headerRect, headerColor);
        SettingsEditorStyle.DrawRounded(new Rect(headerRect.x, headerRect.y, 5f, headerRect.height), GroupColors[group], new Vector4(6f, 0f, 0f, 6f));

        Rect foldoutRect = new Rect(headerRect.x + 14f, headerRect.y + 4f, 14f, headerRect.height - 8f);
        bool nextExpanded = EditorGUI.Foldout(foldoutRect, expanded, GUIContent.none, true);
        GUI.Label(new Rect(headerRect.x + 28f, headerRect.y, 90f, headerRect.height), GroupNames[group], EditorStyles.boldLabel);
        GUI.Label(new Rect(headerRect.x + 110f, headerRect.y, headerRect.width - 118f, headerRect.height),
            BuildGroupSummary(entries, firstTier), SettingsEditorStyle.Unit);

        if (Event.current.type == EventType.MouseDown && headerRect.Contains(Event.current.mousePosition) && !foldoutRect.Contains(Event.current.mousePosition))
        {
            nextExpanded = !expanded;
            Event.current.Use();
        }

        if (nextExpanded != expanded)
            SessionState.SetBool(key, nextExpanded);

        GUILayout.Space(2f);

        if (nextExpanded)
            DrawGroupTable(entries, firstTier);

        GUILayout.Space(4f);
    }

    //접힌 상태에서도 보이는 요약 — 보정 · 경기 수
    private static string BuildGroupSummary(SerializedProperty entries, int firstTier)
    {
        return $"보정 {JoinTier(entries, firstTier, "_statBonus")}   경기 {JoinTier(entries, firstTier, "_gameCount")}";
    }

    //세 단계 값을 "a · b · c" 로
    private static string JoinTier(SerializedProperty entries, int firstTier, string fieldName)
    {
        return $"{GetInt(entries, firstTier, fieldName)} · {GetInt(entries, firstTier + 1, fieldName)} · {GetInt(entries, firstTier + 2, fieldName)}";
    }

    //줄 = 항목, 열 = 1 · 2 · 3 단계
    private static void DrawGroupTable(SerializedProperty entries, int firstTier)
    {
        SettingsEditorStyle.BeginSection("항목별 1 · 2 · 3 단계", Accent);

        Rect headerRect = GUILayoutUtility.GetRect(0f, 18f, GUILayout.ExpandWidth(true));
        float labelWidth = headerRect.width * RowLabelRatio;
        float columnWidth = (headerRect.width - labelWidth) / TiersPerGroup;

        for (int step = 0; step < TiersPerGroup; step++)
        {
            Rect cellRect = new Rect(headerRect.x + labelWidth + step * columnWidth, headerRect.y, columnWidth, headerRect.height);
            GUI.Label(cellRect, LeagueTierNames.Get((LeagueTier)(firstTier + step)), SettingsEditorStyle.MiniBoldCenter);
        }

        for (int row = 0; row < Rows.Length; row++)
        {
            Rect rowRect = EditorGUILayout.GetControlRect(false, RowHeight);
            SettingsEditorStyle.DrawZebra(rowRect, row);
            GUI.Label(new Rect(rowRect.x, rowRect.y, labelWidth, rowRect.height),
                new GUIContent(Rows[row].Label, Rows[row].Tooltip), SettingsEditorStyle.RowLabel);

            for (int step = 0; step < TiersPerGroup; step++)
            {
                SerializedProperty cell = entries.GetArrayElementAtIndex(firstTier + step).FindPropertyRelative(Rows[row].FieldName);
                Rect cellRect = new Rect(rowRect.x + labelWidth + step * columnWidth + 2f, rowRect.y + 1f,
                    columnWidth - 4f, EditorGUIUtility.singleLineHeight);

                DrawCell(cellRect, cell, Rows[row]);
            }
        }

        SettingsEditorStyle.EndSection();
    }

    //표 한 칸. 정수는 범위를 지키고, 로스터 세트는 에셋 칸
    private static void DrawCell(Rect cellRect, SerializedProperty cell, TierRow row)
    {
        if (cell == null)
            return;

        EditorGUI.BeginProperty(cellRect, GUIContent.none, cell);

        if (cell.propertyType == SerializedPropertyType.Integer)
        {
            EditorGUI.BeginChangeCheck();
            int value = EditorGUI.IntField(cellRect, cell.intValue);

            if (EditorGUI.EndChangeCheck())
                cell.intValue = Mathf.Clamp(value, row.Min, row.Max);
        }
        else
        {
            EditorGUI.PropertyField(cellRect, cell, GUIContent.none);
        }

        EditorGUI.EndProperty();
    }

    //순위별 보상 배수 1 ~ 10위 (골드 · 골글 포인트 · 시그 뽑기권에 곱한다)
    private void DrawRankMultipliers()
    {
        SerializedProperty multipliers = serializedObject.FindProperty(MultipliersFieldName);

        if (multipliers == null)
            return;

        SettingsEditorStyle.BeginSection("순위별 보상 배수 — 골드 · 골글 포인트 · 시그 뽑기권에 곱한다", Accent);

        for (int start = 0; start < multipliers.arraySize; start += MultipliersPerRow)
        {
            Rect labelRow = GUILayoutUtility.GetRect(0f, 16f, GUILayout.ExpandWidth(true));
            Rect fieldRow = EditorGUILayout.GetControlRect(false, RowHeight);
            float columnWidth = labelRow.width / MultipliersPerRow;

            for (int column = 0; column < MultipliersPerRow && start + column < multipliers.arraySize; column++)
            {
                SerializedProperty multiplier = multipliers.GetArrayElementAtIndex(start + column);
                Rect labelRect = new Rect(labelRow.x + column * columnWidth, labelRow.y, columnWidth, labelRow.height);
                Rect fieldRect = new Rect(fieldRow.x + column * columnWidth + 3f, fieldRow.y + 1f, columnWidth - 6f, EditorGUIUtility.singleLineHeight);

                GUI.Label(labelRect, $"{start + column + 1}위", SettingsEditorStyle.MiniCenter);
                EditorGUI.BeginProperty(fieldRect, GUIContent.none, multiplier);
                EditorGUI.BeginChangeCheck();
                float value = EditorGUI.FloatField(fieldRect, multiplier.floatValue);

                if (EditorGUI.EndChangeCheck())
                    multiplier.floatValue = Mathf.Max(0f, value);

                EditorGUI.EndProperty();
            }

            GUILayout.Space(2f);
        }

        SettingsEditorStyle.EndSection();
    }

    //티어 칸의 정수 값
    private static int GetInt(SerializedProperty entries, int tier, string fieldName)
    {
        SerializedProperty value = entries.GetArrayElementAtIndex(tier).FindPropertyRelative(fieldName);

        return value != null && value.propertyType == SerializedPropertyType.Integer ? value.intValue : 0;
    }

    //표의 한 줄 정의 — 필드 이름 · 표시 이름 · 설명 · 허용 범위
    private readonly struct TierRow
    {
        public string FieldName { get; }
        public string Label { get; }
        public string Tooltip { get; }
        public int Min { get; }
        public int Max { get; }

        public TierRow(string fieldName, string label, string tooltip, int min, int max)
        {
            FieldName = fieldName;
            Label = label;
            Tooltip = tooltip;
            Min = min;
            Max = max;
        }
    }
}
