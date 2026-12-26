/// <summary>
/// 닉네임 규칙. 한글 · 영문 · 숫자로 MinLength ~ MaxLength 자
/// </summary>
public static class PlayerNickname
{
    public const int MinLength = 2;
    public const int MaxLength = 8;

    /// <summary>
    /// 닉네임에 쓸 수 있는 글자인지. 한글은 치는 중에 거치는 낱자(ㄱ · ㅏ)도 받는다
    /// </summary>
    public static bool IsAllowed(char character)
    {
        return (character >= '가' && character <= '힣')
            || (character >= 'ㄱ' && character <= 'ㅣ')
            || (character >= 'a' && character <= 'z')
            || (character >= 'A' && character <= 'Z')
            || (character >= '0' && character <= '9');
    }

    /// <summary>
    /// 그대로 쓸 수 있는 닉네임인지
    /// </summary>
    public static bool IsValid(string nickname)
    {
        if (nickname == null || nickname.Length < MinLength || nickname.Length > MaxLength)
            return false;

        foreach (char character in nickname)
        {
            if (!IsAllowed(character))
                return false;
        }

        return true;
    }
}
