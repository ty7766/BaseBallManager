using UnityEngine;

/// <summary>
/// 중계 한 줄의 내용과 자리. 줄 칸을 돌려 쓰므로 다시 그릴 때 필요한 값을 모두 들고 있다
/// </summary>
public readonly struct PlayLogEntry
{
    public PlayLogEntryKind Kind { get; }
    public string ChipText { get; }         //이닝 칩 ("6▼"). 같은 반 이닝의 줄은 문자열 하나를 같이 쓴다
    public string Sentence { get; }
    public Color SentenceColor { get; }
    public int RunsScored { get; }
    public bool IsHighlight { get; }        //홈런 · 도루 성공. 터지는 연출이 붙는다
    public float Top { get; }               //중계 내용 맨 위에서 이 줄 위쪽까지의 거리
    public float Height { get; }

    public PlayLogEntry(PlayLogEntryKind kind, string chipText, string sentence, Color sentenceColor,
        int runsScored, bool isHighlight, float top, float height)
    {
        Kind = kind;
        ChipText = chipText;
        Sentence = sentence;
        SentenceColor = sentenceColor;
        RunsScored = runsScored;
        IsHighlight = isHighlight;
        Top = top;
        Height = height;
    }
}
