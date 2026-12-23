/// <summary>
/// 앞 글자의 받침에 맞춰 조사를 붙인다 (훈련 카드를 · 일반 뽑기권을)
/// </summary>
public static class KoreanParticles
{
    private const char FirstSyllable = '가';
    private const char LastSyllable = '힣';
    //한글 한 글자는 받침 28가지(없음 포함)씩 묶여 차례로 놓여 있다
    private const int FinalConsonantCount = 28;

    /// <summary>
    /// 을 · 를을 붙인다
    /// </summary>
    public static string WithObject(string word)
    {
        return word + (HasFinalConsonant(word) ? "을" : "를");
    }

    //마지막 글자에 받침이 있는지. 한글이 아니면 없는 것으로 본다
    private static bool HasFinalConsonant(string word)
    {
        if (string.IsNullOrEmpty(word))
            return false;

        char last = word[word.Length - 1];

        return last >= FirstSyllable && last <= LastSyllable && (last - FirstSyllable) % FinalConsonantCount != 0;
    }
}
