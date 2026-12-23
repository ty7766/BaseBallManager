using System;

/// <summary>
/// 0~1 실수를 인스펙터에서 0~100% 슬라이더로 보여 준다
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class PercentAttribute : Attribute
{
}
