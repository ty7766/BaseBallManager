using System;
using System.Collections.Generic;

/// <summary>
/// CSV 한 줄. 어느 파일 몇 행에서 왔는지를 함께 들고 다녀 오류 메시지에 담는다
/// </summary>
public readonly struct CsvRow
{
    private readonly string[] _columns;
    private readonly Dictionary<string, int> _headers;
    private readonly string _resourcePath;
    private readonly int _lineNumber;

    public CsvRow(string[] columns, Dictionary<string, int> headers, string resourcePath, int lineNumber)
    {
        _columns = columns;
        _headers = headers;
        _resourcePath = resourcePath;
        _lineNumber = lineNumber;
    }

    /// <summary>
    /// 열 값(앞뒤 공백 제거). 열이 없거나 칸이 모자라면 예외
    /// </summary>
    public string GetString(string column)
    {
        if (!_headers.TryGetValue(column, out int index))
            throw new ArgumentException(Describe($"'{column}' 열이 헤더에 없습니다"));

        if (index >= _columns.Length)
            throw new ArgumentException(Describe($"'{column}' 열이 비어 있습니다 (칸 {_columns.Length}개)"));

        return _columns[index].Trim();
    }

    /// <summary>
    /// 열이 없거나 비어 있어도 예외를 내지 않는다. 나중에 추가되는 선택 열에 쓴다
    /// </summary>
    public string GetOptionalString(string column)
    {
        if (!_headers.TryGetValue(column, out int index) || index >= _columns.Length)
            return string.Empty;

        return _columns[index].Trim();
    }

    /// <summary>
    /// 열 값을 정수로. 숫자가 아니면 예외
    /// </summary>
    public int GetInt(string column)
    {
        string value = GetString(column);

        if (!int.TryParse(value, out int number))
            throw new ArgumentException(Describe($"'{column}' 열이 숫자가 아닙니다: '{value}'"));

        return number;
    }

    /// <summary>
    /// 열 값을 enum 멤버로 (이름 그대로 적는다). 없는 이름이면 예외
    /// </summary>
    public T GetEnum<T>(string column) where T : struct, Enum
    {
        string value = GetString(column);

        if (!Enum.TryParse(value, out T member) || !Enum.IsDefined(typeof(T), member))
            throw new ArgumentException(Describe($"'{column}' 열의 '{value}'은(는) {typeof(T).Name}에 없습니다"));

        return member;
    }

    /// <summary>
    /// 오류 메시지에 파일·행 정보를 붙인다
    /// </summary>
    public string Describe(string message)
    {
        return $"[CsvReader] {_resourcePath} {_lineNumber}행: {message}";
    }
}
