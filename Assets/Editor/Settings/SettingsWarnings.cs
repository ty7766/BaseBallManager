using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

/// <summary>
/// 설정 패널의 경고를 모은다 — 패널이 직접 내는 경고 · 확률 묶음 합계 · 연결 안 된 표
/// </summary>
public static class SettingsWarnings
{
    private const double Tolerance = 0.01;

    /// <summary>
    /// settings 의 모든 경고를 warnings 에 더한다
    /// </summary>
    public static void Collect(GameSettingsBehaviour settings, List<string> warnings)
    {
        if (settings == null)
            return;

        settings.CollectWarnings(warnings);
        CollectShareWarnings(settings, warnings);
        CollectMissingAssets(settings, warnings);
    }

    /// <summary>
    /// 확률 묶음 하나의 합(%)과 남은 몫 칸이 있는지
    /// </summary>
    public static void GetShareTotal(GameSettingsBehaviour settings, string group, out double totalPercent, out bool hasRemainder)
    {
        totalPercent = 0;
        hasRemainder = false;

        foreach (FieldInfo field in SettingsReflection.GetFields(settings.GetType()))
        {
            ShareAttribute share = field.GetCustomAttribute<ShareAttribute>();

            if (share == null || share.Group != group)
                continue;

            totalPercent += ToPercent(field.GetValue(settings));
            hasRemainder |= !string.IsNullOrEmpty(share.RemainderLabel);
        }
    }

    /// <summary>
    /// 확률 칸 값을 % 로 (실수는 0~1, 정수는 0~100 으로 저장된다)
    /// </summary>
    public static double ToPercent(object value)
    {
        return value is float ratio ? ratio * 100.0 : Convert.ToDouble(value);
    }

    /// <summary>
    /// 합계가 맞지 않으면 그 문장, 맞으면 null
    /// </summary>
    public static string DescribeShareProblem(string group, double totalPercent, bool hasRemainder)
    {
        if (hasRemainder)
            return totalPercent > 100.0 + Tolerance ? $"{group}: 합이 {SettingsEditorStyle.FormatPercent(totalPercent)}로 100%를 넘습니다" : null;

        return Math.Abs(totalPercent - 100.0) > Tolerance
            ? $"{group}: 합이 {SettingsEditorStyle.FormatPercent(totalPercent)}입니다. 100%가 되어야 합니다"
            : null;
    }

    //같은 묶음끼리 합을 내 100% 가 아니면 알린다
    private static void CollectShareWarnings(GameSettingsBehaviour settings, List<string> warnings)
    {
        List<string> groups = new List<string>();

        foreach (FieldInfo field in SettingsReflection.GetFields(settings.GetType()))
        {
            ShareAttribute share = field.GetCustomAttribute<ShareAttribute>();

            if (share != null && !groups.Contains(share.Group))
                groups.Add(share.Group);
        }

        foreach (string group in groups)
        {
            GetShareTotal(settings, group, out double total, out bool hasRemainder);
            string problem = DescribeShareProblem(group, total, hasRemainder);

            if (problem != null)
                warnings.Add(problem);
        }
    }

    //펼쳐 그리는 표가 비어 있으면 알린다
    private static void CollectMissingAssets(GameSettingsBehaviour settings, List<string> warnings)
    {
        foreach (FieldInfo field in SettingsReflection.GetFields(settings.GetType()))
        {
            if (field.GetCustomAttribute<InlineAssetAttribute>() == null)
                continue;

            if (field.GetValue(settings) as UnityEngine.Object == null)
            {
                SettingAttribute setting = field.GetCustomAttribute<SettingAttribute>();
                warnings.Add($"{setting?.Label ?? field.Name} 이(가) 연결되어 있지 않습니다");
            }
        }
    }
}
