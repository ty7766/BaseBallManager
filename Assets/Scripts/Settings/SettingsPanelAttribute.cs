using System;

/// <summary>
/// 설정 패널 머리말 — 제목 · 한 줄 설명 · 강조색(#RRGGBB)
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class SettingsPanelAttribute : Attribute
{
    public string Title { get; }
    public string Summary { get; }
    public string AccentHex { get; }

    public SettingsPanelAttribute(string title, string summary, string accentHex)
    {
        Title = title;
        Summary = summary;
        AccentHex = accentHex;
    }
}
