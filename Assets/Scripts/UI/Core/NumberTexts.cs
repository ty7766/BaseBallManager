/// <summary>
/// 화면에 자주 다시 그리는 0 ~ 999 정수의 글자를 처음 한 번만 만들어 돌려 쓴다.
/// 그 밖의 값은 부를 때마다 만든다
/// </summary>
public static class NumberTexts
{
    private const int CachedCount = 1000;

    private static readonly string[] Cached = new string[CachedCount];

    /// <summary>
    /// 정수 글자. 0 ~ 999 는 처음 한 번만 만든다
    /// </summary>
    public static string Get(int value)
    {
        if (value < 0 || value >= CachedCount)
            return value.ToString();

        return Cached[value] ??= value.ToString();
    }
}
