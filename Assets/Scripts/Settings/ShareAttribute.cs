using System;

/// <summary>
/// 합이 100% 가 되어야 하는 확률 묶음의 한 칸. 같은 Group 끼리 인스펙터가 비율 막대와 합계를 그린다.
/// 마지막 칸에 RemainderLabel 을 주면 남은 몫을 그 이름의 칸으로 보여 준다 (합이 100% 보다 작아도 된다)
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class ShareAttribute : Attribute
{
    public string Group { get; }
    public string ColorHex { get; }
    public string RemainderLabel { get; set; }
    public string RemainderColorHex { get; set; }

    public ShareAttribute(string group, string colorHex)
    {
        Group = group;
        ColorHex = colorHex;
    }
}
