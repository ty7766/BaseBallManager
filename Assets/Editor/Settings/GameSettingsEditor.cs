using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 게임 설정 패널 공용 인스펙터. [Header] 마다 묶음 카드, [Setting] 한글 이름 · 단위, [Percent] % 슬라이더,
/// [Share] 비율 막대 · 합계, 같은 구조체가 이어지면 표, [InlineAsset] 은 연결한 표를 펼쳐 그린다
/// </summary>
[CustomEditor(typeof(GameSettingsBehaviour), true)]
public class GameSettingsEditor : Editor
{
    private const float LabelRatio = 0.5f;
    private const float UnitWidth = 54f;
    private const float RowHeight = 22f;
    private const float ShareBarHeight = 20f;
    private const float TableRowLabelRatio = 0.25f;
    private const float NumberFieldWidth = 56f;
    private const float MinSliderWidth = 24f;
    private const float TableHeaderHeight = 20f;
    //표로 그리는 묶음의 최대 칸 수. 넘으면 값마다 한 줄씩 펼친다
    private const int MaxTableColumns = 6;

    //펼쳐 그리는 표마다 만들어 둔 인스펙터 (필드 경로 → 인스펙터)
    private readonly Dictionary<string, Editor> _inlineEditors = new Dictionary<string, Editor>();
    private readonly List<string> _warnings = new List<string>();
    private readonly List<SettingsSection> _sections = new List<SettingsSection>();

    private void OnDisable()
    {
        foreach (Editor inlineEditor in _inlineEditors.Values)
        {
            if (inlineEditor != null)
                DestroyImmediate(inlineEditor);
        }

        _inlineEditors.Clear();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SettingsPanelAttribute panel = target.GetType().GetCustomAttribute<SettingsPanelAttribute>();
        Color accent = SettingsEditorStyle.ParseColor(panel?.AccentHex, SettingsEditorStyle.DefaultAccent);

        SettingsEditorStyle.DrawPanelHeader(panel?.Title ?? target.GetType().Name, panel?.Summary, accent);

        _warnings.Clear();
        SettingsWarnings.Collect((GameSettingsBehaviour)target, _warnings);
        SettingsEditorStyle.DrawWarnings(_warnings);

        BuildSections();

        foreach (SettingsSection section in _sections)
            DrawSection(section, accent);

        serializedObject.ApplyModifiedProperties();
    }

    //직렬화된 칸을 [Header] 기준으로 묶음에 나눠 담는다
    private void BuildSections()
    {
        _sections.Clear();

        SettingsSection current = null;
        SerializedProperty iterator = serializedObject.GetIterator();
        bool enterChildren = true;

        while (iterator.NextVisible(enterChildren))
        {
            enterChildren = false;

            if (iterator.name == "m_Script")
                continue;

            FieldInfo field = SettingsReflection.FindField(target.GetType(), iterator.name);
            HeaderAttribute header = field?.GetCustomAttribute<HeaderAttribute>();

            if (current == null || header != null)
            {
                current = new SettingsSection(header != null ? header.header : "설정");
                _sections.Add(current);
            }

            current.Fields.Add(new SettingsField(iterator.Copy(), field));
        }
    }

    //묶음 카드 하나. 구조체가 이어지면 표로, 확률 묶음은 마지막 칸 뒤에 비율 막대, 연결한 표는 카드 아래에 펼친다
    private void DrawSection(SettingsSection section, Color accent)
    {
        SettingsEditorStyle.BeginSection(section.Title, accent);

        List<SettingsField> fields = section.Fields;
        List<SettingsField> inlineAssets = new List<SettingsField>();
        int index = 0;

        while (index < fields.Count)
        {
            SettingsField field = fields[index];

            if (field.Property.propertyType == SerializedPropertyType.Generic)
            {
                int last = FindLastSameStruct(fields, index);

                if (index == last && GetChildNames(field.Property).Count > MaxTableColumns)
                    DrawStructRows(field);
                else
                    DrawStructTable(fields, index, last);

                index = last + 1;
                continue;
            }

            DrawRow(field);

            if (field.IsInlineAsset)
                inlineAssets.Add(field);

            if (field.Share != null && IsLastOfShareGroup(fields, index))
                DrawShareBar(fields, field.Share.Group);

            index++;
        }

        SettingsEditorStyle.EndSection();

        foreach (SettingsField inlineAsset in inlineAssets)
            DrawInlineAsset(inlineAsset);
    }

    //같은 구조체 타입이 연달아 나오는 마지막 칸
    private static int FindLastSameStruct(List<SettingsField> fields, int first)
    {
        int last = first;

        while (last + 1 < fields.Count
               && fields[last + 1].Property.propertyType == SerializedPropertyType.Generic
               && fields[last + 1].Property.type == fields[first].Property.type)
        {
            last++;
        }

        return last;
    }

    //한글 이름 · 값 · 단위 한 줄
    private void DrawRow(SettingsField field)
    {
        Rect rowRect = EditorGUILayout.GetControlRect(false, RowHeight);
        float labelWidth = rowRect.width * LabelRatio;
        Rect labelRect = new Rect(rowRect.x, rowRect.y, labelWidth, rowRect.height);
        Rect unitRect = new Rect(rowRect.xMax - UnitWidth + 6f, rowRect.y, UnitWidth - 6f, rowRect.height);
        Rect valueRect = new Rect(labelRect.xMax + 4f, rowRect.y + 2f, unitRect.x - labelRect.xMax - 10f, EditorGUIUtility.singleLineHeight);
        GUIContent label = new GUIContent(field.Label, field.Tooltip);

        EditorGUI.BeginProperty(rowRect, label, field.Property);
        GUI.Label(labelRect, label, SettingsEditorStyle.RowLabel);
        DrawValue(valueRect, field);
        GUI.Label(unitRect, field.Unit, SettingsEditorStyle.Unit);
        EditorGUI.EndProperty();
    }

    //칸 종류에 맞는 입력 — 정수 · 슬라이더 · % 슬라이더 · 실수 · 에셋
    private static void DrawValue(Rect rect, SettingsField field)
    {
        SerializedProperty property = field.Property;

        EditorGUI.BeginChangeCheck();

        switch (property.propertyType)
        {
            case SerializedPropertyType.Integer:
            {
                int value = field.Range != null
                    ? Mathf.RoundToInt(DrawSlider(rect, property.intValue, field.Range.min, field.Range.max, true))
                    : EditorGUI.IntField(rect, property.intValue);

                if (EditorGUI.EndChangeCheck())
                    property.intValue = field.Min != null ? Mathf.Max(value, (int)field.Min.min) : value;

                return;
            }
            case SerializedPropertyType.Float:
            {
                float value = field.IsPercent
                    ? DrawSlider(rect, property.floatValue * 100f, 0f, 100f, false) / 100f
                    : EditorGUI.FloatField(rect, property.floatValue);

                if (EditorGUI.EndChangeCheck())
                    property.floatValue = ClampFloat(field, value);

                return;
            }
            case SerializedPropertyType.ObjectReference:
                EditorGUI.ObjectField(rect, property, GUIContent.none);
                EditorGUI.EndChangeCheck();
                return;
            default:
                EditorGUI.PropertyField(rect, property, GUIContent.none, true);
                EditorGUI.EndChangeCheck();
                return;
        }
    }

    //슬라이더 + 숫자 칸. 폭이 좁아도 슬라이더가 사라지지 않게 직접 나눈다
    private static float DrawSlider(Rect rect, float value, float min, float max, bool wholeNumbers)
    {
        Rect numberRect = new Rect(rect.xMax - NumberFieldWidth, rect.y, NumberFieldWidth, rect.height);
        Rect sliderRect = new Rect(rect.x, rect.y, rect.width - NumberFieldWidth - 6f, rect.height);

        if (sliderRect.width >= MinSliderWidth)
            value = GUI.HorizontalSlider(sliderRect, value, min, max);

        value = wholeNumbers ? EditorGUI.IntField(numberRect, Mathf.RoundToInt(value)) : EditorGUI.FloatField(numberRect, (float)System.Math.Round(value, 2));

        return Mathf.Clamp(wholeNumbers ? Mathf.Round(value) : value, min, max);
    }

    //% 칸은 0.01% 단위로 자르고, 최솟값이 있으면 지킨다
    private static float ClampFloat(SettingsField field, float value)
    {
        if (field.IsPercent)
            return Mathf.Clamp01(Mathf.Round(value * 10000f) / 10000f);

        return field.Min != null ? Mathf.Max(value, field.Min.min) : value;
    }

    //연결한 표의 인스펙터를 그 자리에 펼친다
    private void DrawInlineAsset(SettingsField field)
    {
        Object asset = field.Property.objectReferenceValue;

        if (asset == null)
            return;

        _inlineEditors.TryGetValue(field.Property.propertyPath, out Editor inlineEditor);
        CreateCachedEditor(asset, null, ref inlineEditor);
        _inlineEditors[field.Property.propertyPath] = inlineEditor;

        inlineEditor.OnInspectorGUI();
        GUILayout.Space(6f);
    }

    //이 칸이 묶음 안에서 같은 확률 묶음의 마지막 칸인지
    private static bool IsLastOfShareGroup(List<SettingsField> fields, int index)
    {
        for (int i = index + 1; i < fields.Count; i++)
        {
            if (fields[i].Share != null && fields[i].Share.Group == fields[index].Share.Group)
                return false;
        }

        return true;
    }

    //확률 묶음 비율 막대 + 합계 줄
    private void DrawShareBar(List<SettingsField> fields, string group)
    {
        List<ShareSegment> segments = new List<ShareSegment>();
        double total = 0;
        ShareAttribute remainderOwner = null;

        foreach (SettingsField field in fields)
        {
            if (field.Share == null || field.Share.Group != group)
                continue;

            double percent = field.Property.propertyType == SerializedPropertyType.Float
                ? field.Property.floatValue * 100.0
                : field.Property.intValue;

            total += percent;
            segments.Add(new ShareSegment(field.Label, percent, SettingsEditorStyle.ParseColor(field.Share.ColorHex, Color.gray)));

            if (!string.IsNullOrEmpty(field.Share.RemainderLabel))
                remainderOwner = field.Share;
        }

        if (remainderOwner != null)
        {
            segments.Add(new ShareSegment(remainderOwner.RemainderLabel, System.Math.Max(0, 100.0 - total),
                SettingsEditorStyle.ParseColor(remainderOwner.RemainderColorHex, Color.gray)));
        }

        GUILayout.Space(4f);
        Rect barRect = GUILayoutUtility.GetRect(0f, ShareBarHeight, GUILayout.ExpandWidth(true));
        DrawSegments(barRect, segments, System.Math.Max(100.0, total));

        string problem = SettingsWarnings.DescribeShareProblem(group, total, remainderOwner != null);
        string status = problem ?? BuildShareStatus(total, remainderOwner, segments);
        Rect statusRect = GUILayoutUtility.GetRect(0f, 16f, GUILayout.ExpandWidth(true));
        Color previous = GUI.contentColor;

        if (problem != null)
            GUI.contentColor = SettingsEditorStyle.ErrorColor;

        GUI.Label(statusRect, status, SettingsEditorStyle.MiniCenter);
        GUI.contentColor = previous;
        GUILayout.Space(4f);
    }

    //합계가 맞을 때의 안내 줄
    private static string BuildShareStatus(double total, ShareAttribute remainderOwner, List<ShareSegment> segments)
    {
        if (remainderOwner == null)
            return $"합계 {SettingsEditorStyle.FormatPercent(total)}";

        return $"합계 {SettingsEditorStyle.FormatPercent(total)} · 나머지 {remainderOwner.RemainderLabel} {SettingsEditorStyle.FormatPercent(segments[segments.Count - 1].Percent)}";
    }

    //비율대로 칸을 나눠 칠하고 넓은 칸에는 이름 · % 를 쓴다
    private static void DrawSegments(Rect barRect, List<ShareSegment> segments, double scale)
    {
        Color backColor = EditorGUIUtility.isProSkin ? new Color(0.15f, 0.15f, 0.15f) : new Color(0.7f, 0.7f, 0.7f);
        SettingsEditorStyle.DrawRounded(barRect, backColor, 5f);

        float x = barRect.x;

        for (int i = 0; i < segments.Count; i++)
        {
            float width = (float)(barRect.width * segments[i].Percent / scale);

            if (width <= 0f)
                continue;

            bool isFirst = Mathf.Approximately(x, barRect.x);
            bool isLast = x + width >= barRect.xMax - 0.5f;
            Vector4 radiuses = new Vector4(isFirst ? 5f : 0f, isLast ? 5f : 0f, isLast ? 5f : 0f, isFirst ? 5f : 0f);
            Rect segmentRect = new Rect(x, barRect.y, width, barRect.height);

            SettingsEditorStyle.DrawRounded(segmentRect, segments[i].Color, radiuses);

            string text = $"{segments[i].Label} {SettingsEditorStyle.FormatPercent(segments[i].Percent)}";
            if (SettingsEditorStyle.BarLabel.CalcSize(new GUIContent(text)).x + 6f <= width)
                GUI.Label(segmentRect, text, SettingsEditorStyle.BarLabel);

            x += width;
        }
    }

    //값이 많은 묶음 하나는 표로 그리면 칸이 너무 좁아 값마다 한 줄씩 펼친다
    private void DrawStructRows(SettingsField field)
    {
        foreach (string childName in GetChildNames(field.Property))
        {
            FieldInfo childField = SettingsReflection.FindField(field.Field.FieldType, childName);

            DrawRow(new SettingsField(field.Property.FindPropertyRelative(childName), childField));
        }
    }

    //같은 구조체 칸들을 표로 — 줄은 칸 이름, 열은 구조체 안 값
    private static void DrawStructTable(List<SettingsField> fields, int first, int last)
    {
        List<string> columnNames = GetChildNames(fields[first].Property);
        System.Type structType = fields[first].Field?.FieldType;

        Rect headerRect = GUILayoutUtility.GetRect(0f, TableHeaderHeight, GUILayout.ExpandWidth(true));
        float rowLabelWidth = headerRect.width * TableRowLabelRatio;
        float columnWidth = (headerRect.width - rowLabelWidth) / Mathf.Max(1, columnNames.Count);

        for (int column = 0; column < columnNames.Count; column++)
        {
            FieldInfo childField = structType != null ? SettingsReflection.FindField(structType, columnNames[column]) : null;
            SettingAttribute childSetting = childField?.GetCustomAttribute<SettingAttribute>();
            string title = childSetting?.Label ?? ObjectNames.NicifyVariableName(columnNames[column]);
            Rect cellRect = new Rect(headerRect.x + rowLabelWidth + column * columnWidth, headerRect.y, columnWidth, headerRect.height);

            GUI.Label(cellRect, new GUIContent(title, childField?.GetCustomAttribute<TooltipAttribute>()?.tooltip), SettingsEditorStyle.MiniBoldCenter);
        }

        for (int row = first; row <= last; row++)
        {
            SettingsField field = fields[row];
            Rect rowRect = EditorGUILayout.GetControlRect(false, RowHeight);
            SettingsEditorStyle.DrawZebra(rowRect, row - first);
            GUI.Label(new Rect(rowRect.x, rowRect.y, rowLabelWidth, rowRect.height), new GUIContent(field.Label, field.Tooltip), SettingsEditorStyle.RowLabel);

            for (int column = 0; column < columnNames.Count; column++)
            {
                SerializedProperty child = field.Property.FindPropertyRelative(columnNames[column]);
                Rect cellRect = new Rect(rowRect.x + rowLabelWidth + column * columnWidth + 2f, rowRect.y + 2f,
                    columnWidth - 4f, EditorGUIUtility.singleLineHeight);

                DrawTableCell(cellRect, child, structType, columnNames[column]);
            }
        }

        GUILayout.Space(4f);
    }

    //표 한 칸. 정수 칸에 최솟값이 있으면 지킨다
    private static void DrawTableCell(Rect cellRect, SerializedProperty child, System.Type structType, string childName)
    {
        if (child == null)
            return;

        EditorGUI.BeginProperty(cellRect, GUIContent.none, child);

        if (child.propertyType == SerializedPropertyType.Integer)
        {
            EditorGUI.BeginChangeCheck();
            int value = EditorGUI.IntField(cellRect, child.intValue);
            MinAttribute min = structType != null ? SettingsReflection.FindField(structType, childName)?.GetCustomAttribute<MinAttribute>() : null;

            if (EditorGUI.EndChangeCheck())
                child.intValue = min != null ? Mathf.Max(value, (int)min.min) : value;
        }
        else
        {
            EditorGUI.PropertyField(cellRect, child, GUIContent.none);
        }

        EditorGUI.EndProperty();
    }

    //구조체 안 칸 이름들 (선언 순서)
    private static List<string> GetChildNames(SerializedProperty property)
    {
        List<string> names = new List<string>();
        SerializedProperty child = property.Copy();
        SerializedProperty end = property.GetEndProperty();

        if (!child.NextVisible(true))
            return names;

        while (!SerializedProperty.EqualContents(child, end))
        {
            names.Add(child.name);

            if (!child.NextVisible(false))
                break;
        }

        return names;
    }

    //[Header] 하나 아래 칸들
    private sealed class SettingsSection
    {
        public string Title { get; }
        public List<SettingsField> Fields { get; } = new List<SettingsField>();

        public SettingsSection(string title)
        {
            Title = title;
        }
    }

    //직렬화된 칸 하나와 그 칸의 표시 특성
    private sealed class SettingsField
    {
        public SerializedProperty Property { get; }
        public FieldInfo Field { get; }
        public string Label { get; }
        public string Unit { get; }
        public string Tooltip { get; }
        public bool IsPercent { get; }
        public bool IsInlineAsset { get; }
        public RangeAttribute Range { get; }
        public MinAttribute Min { get; }
        public ShareAttribute Share { get; }

        public SettingsField(SerializedProperty property, FieldInfo field)
        {
            SettingAttribute setting = field?.GetCustomAttribute<SettingAttribute>();

            Property = property;
            Field = field;
            Label = setting?.Label ?? property.displayName;
            IsPercent = field?.GetCustomAttribute<PercentAttribute>() != null;
            Unit = string.IsNullOrEmpty(setting?.Unit) && IsPercent ? "%" : setting?.Unit ?? string.Empty;
            Tooltip = field?.GetCustomAttribute<TooltipAttribute>()?.tooltip;
            IsInlineAsset = field?.GetCustomAttribute<InlineAssetAttribute>() != null;
            Range = field?.GetCustomAttribute<RangeAttribute>();
            Min = field?.GetCustomAttribute<MinAttribute>();
            Share = field?.GetCustomAttribute<ShareAttribute>();
        }
    }

    //비율 막대 칸 하나
    private readonly struct ShareSegment
    {
        public string Label { get; }
        public double Percent { get; }
        public Color Color { get; }

        public ShareSegment(string label, double percent, Color color)
        {
            Label = label;
            Percent = percent;
            Color = color;
        }
    }
}
