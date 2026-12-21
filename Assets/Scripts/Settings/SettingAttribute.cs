using System;

/// <summary>
/// 설정 값 한 줄의 한글 이름과 단위. 설명은 Tooltip 에 적는다
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class SettingAttribute : Attribute
{
    public string Label { get; }
    public string Unit { get; }

    public SettingAttribute(string label, string unit = "")
    {
        Label = label;
        Unit = unit;
    }
}
