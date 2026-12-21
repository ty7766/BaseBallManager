using System;

/// <summary>
/// 연결한 에셋(표)의 인스펙터를 설정 패널 안에 펼쳐 그린다. 따로 에셋을 찾아가지 않고 여기서 바로 고친다
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class InlineAssetAttribute : Attribute
{
}
