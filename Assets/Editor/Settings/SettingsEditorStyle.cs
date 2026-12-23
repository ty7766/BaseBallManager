using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 게임 설정 인스펙터들이 함께 쓰는 모양 — 머리말 · 묶음 카드 · 둥근 사각형 · 글자 모양 · 색
/// </summary>
public static class SettingsEditorStyle
{
    /// <summary>
    /// 강조색을 못 읽었을 때 쓰는 색
    /// </summary>
    public static readonly Color DefaultAccent = new Color(0.37f, 0.78f, 0.95f);

    /// <summary>
    /// 경고 · 합계 오류 글자색
    /// </summary>
    public static readonly Color ErrorColor = new Color(1f, 0.36f, 0.4f);

    private const float HeaderStripeWidth = 6f;
    private const float Radius = 6f;

    private static GUIStyle _title;
    private static GUIStyle _summary;
    private static GUIStyle _sectionTitle;
    private static GUIStyle _sectionBox;
    private static GUIStyle _rowLabel;
    private static GUIStyle _unit;
    private static GUIStyle _miniCenter;
    private static GUIStyle _miniBoldCenter;
    private static GUIStyle _barLabel;

    public static GUIStyle RowLabel { get { EnsureStyles(); return _rowLabel; } }
    public static GUIStyle Unit { get { EnsureStyles(); return _unit; } }
    public static GUIStyle MiniCenter { get { EnsureStyles(); return _miniCenter; } }
    public static GUIStyle MiniBoldCenter { get { EnsureStyles(); return _miniBoldCenter; } }
    public static GUIStyle BarLabel { get { EnsureStyles(); return _barLabel; } }
    public static GUIStyle Summary { get { EnsureStyles(); return _summary; } }
    public static GUIStyle Title { get { EnsureStyles(); return _title; } }

    /// <summary>
    /// "#RRGGBB" 를 색으로. 못 읽으면 fallback
    /// </summary>
    public static Color ParseColor(string hex, Color fallback)
    {
        return !string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out Color color) ? color : fallback;
    }

    /// <summary>
    /// 모서리가 둥근 사각형 채우기
    /// </summary>
    public static void DrawRounded(Rect rect, Color color, float radius = Radius)
    {
        DrawRounded(rect, color, new Vector4(radius, radius, radius, radius));
    }

    /// <summary>
    /// 모서리마다 반지름이 다른 둥근 사각형 채우기 (왼쪽 위 · 오른쪽 위 · 오른쪽 아래 · 왼쪽 아래)
    /// </summary>
    public static void DrawRounded(Rect rect, Color color, Vector4 radiuses)
    {
        if (Event.current.type != EventType.Repaint)
            return;

        GUI.DrawTexture(rect, EditorGUIUtility.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, Vector4.zero, radiuses);
    }

    /// <summary>
    /// 패널 머리말 — 강조색 띠 · 제목 · 설명
    /// </summary>
    public static void DrawPanelHeader(string title, string summary, Color accent)
    {
        EnsureStyles();

        float textWidth = Mathf.Max(120f, EditorGUIUtility.currentViewWidth - 64f);
        float summaryHeight = string.IsNullOrEmpty(summary) ? 0f : _summary.CalcHeight(new GUIContent(summary), textWidth);
        Rect rect = GUILayoutUtility.GetRect(0f, 34f + summaryHeight + 10f, GUILayout.ExpandWidth(true));

        DrawRounded(rect, Color.Lerp(PanelBackColor, accent, 0.16f));
        DrawRounded(new Rect(rect.x, rect.y, HeaderStripeWidth, rect.height), accent, new Vector4(Radius, 0f, 0f, Radius));

        float x = rect.x + HeaderStripeWidth + 10f;
        GUI.Label(new Rect(x, rect.y + 6f, rect.width - x + rect.x - 8f, 26f), title, _title);

        if (summaryHeight > 0f)
            GUI.Label(new Rect(x, rect.y + 32f, rect.width - x + rect.x - 10f, summaryHeight), summary, _summary);

        GUILayout.Space(6f);
    }

    /// <summary>
    /// 경고 문장들을 노란 상자로
    /// </summary>
    public static void DrawWarnings(List<string> warnings)
    {
        foreach (string warning in warnings)
            EditorGUILayout.HelpBox(warning, MessageType.Warning);

        if (warnings.Count > 0)
            GUILayout.Space(4f);
    }

    /// <summary>
    /// 묶음 카드를 연다. 바탕 · 강조 점 · 제목을 그리고 안쪽 줄은 호출한 쪽이 그린다. EndSection 으로 닫는다
    /// </summary>
    public static void BeginSection(string title, Color accent)
    {
        EnsureStyles();

        Rect boxRect = EditorGUILayout.BeginVertical(_sectionBox);
        DrawRounded(boxRect, SectionBackColor);

        Rect titleRect = GUILayoutUtility.GetRect(0f, 22f, GUILayout.ExpandWidth(true));
        DrawRounded(new Rect(titleRect.x, titleRect.y + 5f, 4f, 12f), accent, 2f);
        GUI.Label(new Rect(titleRect.x + 10f, titleRect.y, titleRect.width - 10f, titleRect.height), title, _sectionTitle);
        GUILayout.Space(2f);
    }

    /// <summary>
    /// 묶음 카드를 닫는다
    /// </summary>
    public static void EndSection()
    {
        EditorGUILayout.EndVertical();
        GUILayout.Space(6f);
    }

    /// <summary>
    /// 표의 짝수 줄 옅은 바탕
    /// </summary>
    public static void DrawZebra(Rect rowRect, int rowIndex)
    {
        if (rowIndex % 2 == 0)
            DrawRounded(new Rect(rowRect.x - 4f, rowRect.y, rowRect.width + 8f, rowRect.height), ZebraColor, 3f);
    }

    /// <summary>
    /// 퍼센트 표기 (정수면 소수점 없이)
    /// </summary>
    public static string FormatPercent(double percent)
    {
        double rounded = System.Math.Round(percent, 2);

        return (rounded % 1 == 0 ? rounded.ToString("0") : rounded.ToString("0.##")) + "%";
    }

    private static Color PanelBackColor => EditorGUIUtility.isProSkin ? new Color(0.17f, 0.17f, 0.17f) : new Color(0.88f, 0.88f, 0.88f);
    private static Color SectionBackColor => EditorGUIUtility.isProSkin ? new Color(0.26f, 0.26f, 0.26f) : new Color(0.83f, 0.83f, 0.83f);
    private static Color ZebraColor => EditorGUIUtility.isProSkin ? new Color(1f, 1f, 1f, 0.035f) : new Color(0f, 0f, 0f, 0.04f);

    //에디터 스킨이 준비된 뒤에 글자 모양을 만든다
    private static void EnsureStyles()
    {
        if (_title != null)
            return;

        Color softText = EditorGUIUtility.isProSkin ? new Color(0.66f, 0.66f, 0.66f) : new Color(0.35f, 0.35f, 0.35f);

        _title = new GUIStyle(EditorStyles.boldLabel) { fontSize = 16, alignment = TextAnchor.MiddleLeft };
        _summary = new GUIStyle(EditorStyles.wordWrappedMiniLabel);
        _summary.normal.textColor = softText;
        _sectionTitle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 12, alignment = TextAnchor.MiddleLeft };
        _sectionBox = new GUIStyle { padding = new RectOffset(10, 10, 6, 8), margin = new RectOffset(0, 0, 0, 0) };
        _rowLabel = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
        _unit = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
        _unit.normal.textColor = softText;
        _miniCenter = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter };
        _miniCenter.normal.textColor = softText;
        _miniBoldCenter = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
        _barLabel = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
        _barLabel.normal.textColor = Color.white;
    }
}
