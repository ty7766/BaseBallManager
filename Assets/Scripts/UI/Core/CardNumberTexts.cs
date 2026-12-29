using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// 카드 글꼴(이사만루)로 쓰는 0 ~ 999 정수. 세 자리는 카드 OVR 처럼 두 자리 폭에 맞춰 가로로만 누른다.
/// 눌린 정도까지 담은 리치 텍스트를 숫자마다 처음 한 번만 만들어 돌려 쓴다
/// </summary>
public static class CardNumberTexts
{
    private const int CachedCount = 1000;
    private const int FirstThreeDigits = 100;
    private const string Digits = "0123456789";

    private static readonly string[] Cached = new string[CachedCount];

    /// <summary>
    /// 정수 글자. 두 자리까지는 그대로, 세 자리는 홀쭉하게 누른 글자다
    /// </summary>
    public static string Get(int value)
    {
        if (value < FirstThreeDigits || value >= CachedCount)
            return NumberTexts.Get(value);

        return Cached[value] ??= Squeeze(NumberTexts.Get(value));
    }

    //두 자리 중 가장 넓은 폭보다 넓으면 그 폭이 되도록 가로 배율을 건다
    private static string Squeeze(string text)
    {
        TMP_FontAsset font = UiFontProvider.Card;
        float widestDigit = 0f;
        float width = 0f;

        foreach (char digit in Digits)
            widestDigit = Mathf.Max(widestDigit, GetAdvance(font, digit));

        foreach (char digit in text)
            width += GetAdvance(font, digit);

        float maxWidth = widestDigit * 2f;

        if (width <= maxWidth)
            return text;

        return $"<scale={(maxWidth / width).ToString("0.###", CultureInfo.InvariantCulture)}>{text}</scale>";
    }

    //글자 하나가 차지하는 폭. 아직 굽지 않은 글자면 자산에 더한 뒤 잰다
    private static float GetAdvance(TMP_FontAsset font, char character)
    {
        return font.HasCharacter(character, false, true)
            ? font.characterLookupTable[character].glyph.metrics.horizontalAdvance
            : 0f;
    }
}
