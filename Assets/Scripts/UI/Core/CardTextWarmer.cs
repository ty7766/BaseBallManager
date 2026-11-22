using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// 보유 카드의 선수 이름 · 숫자 · 포지션 글자를 본문 · 카드 폰트 아틀라스에 미리 그려 둔다.
/// 카드 화면에 처음 나올 때 새 글자를 그리느라 멈추지 않게, 로비에서 한 프레임에 몇 글자씩만 넣는다
/// </summary>
public static class CardTextWarmer
{
    //한 프레임에 넣는 글자 수. 한 글자에 0.3~0.4ms 라 한 프레임 5ms 안팎
    private const int CharactersPerFrame = 16;
    //OVR · 강화 숫자, 연도('26), 포지션(SP RP CP C 1B 2B 3B SS LF CF RF DH)에 쓰이는 글자
    private const string FixedCharacters = "0123456789'+ SPRCFLDHB";

    //한 번 그린 글자는 아틀라스에 남으므로 세션에 한 번만 돈다
    private static bool _started;

    /// <summary>
    /// 아직 돌지 않았으면 host 의 코루틴으로 글자 넣기를 시작한다. 로비를 띄운 뒤에 부른다
    /// </summary>
    public static void WarmOnce(MonoBehaviour host)
    {
        if (_started || host == null || InventoryManager.Instance == null || CardDataManager.Instance == null)
            return;

        _started = true;
        host.StartCoroutine(Warm(CollectCharacters()));
    }

    //보유 카드 이름의 글자와 고정 글자를 겹치지 않게 모은다
    private static string CollectCharacters()
    {
        HashSet<char> unique = new HashSet<char>(FixedCharacters);

        foreach (CardInstance card in InventoryManager.Instance.GetAllCards())
        {
            CardMasterData master = CardDataManager.Instance.GetCardMasterData(card.CardId);

            if (master == null)
                continue;

            foreach (char character in master.Name)
                unique.Add(character);
        }

        char[] characters = new char[unique.Count];

        unique.CopyTo(characters);

        return new string(characters);
    }

    //로비를 띄운 프레임은 건너뛰고, 카드 폰트(카드 앞면) → 본문 폰트(라인업 · 경기 목록) 순으로 프레임마다 조금씩 넣는다
    private static IEnumerator Warm(string characters)
    {
        TMP_FontAsset[] fonts = { UiFontProvider.Card, UiFontProvider.Korean };

        yield return null;

        foreach (TMP_FontAsset font in fonts)
        {
            if (font == null)
                continue;

            for (int start = 0; start < characters.Length; start += CharactersPerFrame)
            {
                int count = Mathf.Min(CharactersPerFrame, characters.Length - start);

                font.TryAddCharacters(characters.Substring(start, count));

                yield return null;
            }
        }
    }
}
