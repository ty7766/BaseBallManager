using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>
/// "게임 설정" 부모 인스펙터. 자식 설정을 카드 목록으로 보여 주고, 누르면 그 설정 오브젝트로 옮겨 간다
/// </summary>
[CustomEditor(typeof(GameSettingsHub))]
public class GameSettingsHubEditor : Editor
{
    private const float CardHeight = 50f;
    private const float StripeWidth = 5f;
    private const float BadgeWidth = 64f;
    private static readonly Color HubAccent = new Color(0.95f, 0.76f, 0.31f);

    private readonly List<string> _warnings = new List<string>();
    private GUIStyle _cardTitle;
    private GUIStyle _cardSummary;
    private GUIStyle _badge;

    public override void OnInspectorGUI()
    {
        EnsureStyles();

        SettingsEditorStyle.DrawPanelHeader("게임 설정",
            "직접 정하는 게임 수치를 한곳에 모았다. 줄을 누르면 그 설정으로 간다. 매니저는 이 값을 읽기만 한다", HubAccent);

        GameSettingsBehaviour[] settingsList = ((Component)target).GetComponentsInChildren<GameSettingsBehaviour>(true);

        if (settingsList.Length == 0)
        {
            EditorGUILayout.HelpBox("자식에 설정 오브젝트가 없습니다", MessageType.Info);
            return;
        }

        foreach (GameSettingsBehaviour settings in settingsList)
            DrawSettingsCard(settings);
    }

    //설정 하나를 카드 한 줄로. 경고 수를 오른쪽 배지에 띄운다
    private void DrawSettingsCard(GameSettingsBehaviour settings)
    {
        SettingsPanelAttribute panel = settings.GetType().GetCustomAttribute<SettingsPanelAttribute>();
        Color accent = SettingsEditorStyle.ParseColor(panel?.AccentHex, SettingsEditorStyle.DefaultAccent);
        Color cardColor = EditorGUIUtility.isProSkin ? new Color(0.26f, 0.26f, 0.26f) : new Color(0.83f, 0.83f, 0.83f);

        _warnings.Clear();
        SettingsWarnings.Collect(settings, _warnings);

        Rect cardRect = GUILayoutUtility.GetRect(0f, CardHeight, GUILayout.ExpandWidth(true));
        SettingsEditorStyle.DrawRounded(cardRect, cardColor);
        SettingsEditorStyle.DrawRounded(new Rect(cardRect.x, cardRect.y, StripeWidth, cardRect.height), accent, new Vector4(6f, 0f, 0f, 6f));

        Rect badgeRect = new Rect(cardRect.xMax - BadgeWidth - 8f, cardRect.center.y - 9f, BadgeWidth, 18f);
        bool hasWarning = _warnings.Count > 0;
        SettingsEditorStyle.DrawRounded(badgeRect, hasWarning ? SettingsEditorStyle.ErrorColor : new Color(0.3f, 0.7f, 0.45f), 9f);
        GUI.Label(badgeRect, hasWarning ? $"경고 {_warnings.Count}" : "정상", _badge);

        float textX = cardRect.x + StripeWidth + 10f;
        float textWidth = badgeRect.x - textX - 8f;
        GUI.Label(new Rect(textX, cardRect.y + 6f, textWidth, 20f), panel?.Title ?? settings.name, _cardTitle);
        GUI.Label(new Rect(textX, cardRect.y + 26f, textWidth, 18f), panel?.Summary ?? string.Empty, _cardSummary);

        EditorGUIUtility.AddCursorRect(cardRect, MouseCursor.Link);
        if (GUI.Button(cardRect, new GUIContent(string.Empty, panel?.Summary), GUIStyle.none))
        {
            Selection.activeGameObject = settings.gameObject;
            EditorGUIUtility.PingObject(settings.gameObject);
        }

        GUILayout.Space(4f);
    }

    //에디터 스킨이 준비된 뒤에 글자 모양을 만든다
    private void EnsureStyles()
    {
        if (_cardTitle != null)
            return;

        _cardTitle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 13, alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
        _cardSummary = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
        _cardSummary.normal.textColor = EditorGUIUtility.isProSkin ? new Color(0.66f, 0.66f, 0.66f) : new Color(0.35f, 0.35f, 0.35f);
        _badge = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter };
        _badge.normal.textColor = Color.white;
    }
}
