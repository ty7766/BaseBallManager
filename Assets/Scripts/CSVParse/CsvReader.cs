using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// Resources 의 CSV 표를 줄마다 읽는다. 카드 마스터와 업적 표가 같이 쓴다
/// </summary>
public static class CsvReader
{
    //엑셀이 UTF-8 CSV 맨 앞에 붙이는 표시. 남겨 두면 첫 열 이름을 못 찾는다
    private const char ByteOrderMark = '\uFEFF';

    /// <summary>
    /// 헤더를 읽고 줄마다 parseRow 로 바꾼다. 파일을 못 읽으면 빈 목록, 줄을 못 읽으면 예외.
    /// keyColumn 이 빈 줄은 자리만 잡아 둔 줄로 보고 건너뛴다
    /// </summary>
    public static List<T> Load<T>(string resourcePath, string keyColumn, Func<CsvRow, T> parseRow)
    {
        List<T> result = new List<T>();
        TextAsset asset = Resources.Load<TextAsset>(resourcePath);

        if (asset == null)
        {
            Debug.LogError($"[CsvReader]: {resourcePath}가 올바른 경로가 아닙니다");
            return result;
        }

        string[] lines = Encoding.UTF8.GetString(asset.bytes).TrimStart(ByteOrderMark).Split('\n');
        string headerLine = lines[0].Trim();

        if (string.IsNullOrEmpty(headerLine))
        {
            Debug.LogError($"[CsvReader]: {resourcePath}의 헤더 줄이 비어 있습니다");
            return result;
        }

        Dictionary<string, int> headers = ParseHeaders(headerLine);
        int reservedCount = 0;

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();

            if (string.IsNullOrEmpty(line))
                continue;

            string[] columns = line.Split(',');

            if (IsUnfilledRow(columns, headers, keyColumn))
            {
                reservedCount++;
                continue;
            }

            result.Add(parseRow(new CsvRow(columns, headers, resourcePath, i + 1)));
        }

        if (reservedCount > 0)
            Debug.Log($"[CsvReader]: {resourcePath}에서 아직 채우지 않은 {reservedCount}행을 건너뛰었습니다 ('{keyColumn}' 없음)");

        return result;
    }

    //CSV 첫째 줄(속성)을 열 이름 -> 인덱스로
    private static Dictionary<string, int> ParseHeaders(string headerLine)
    {
        string[] columns = headerLine.Split(',');
        Dictionary<string, int> headers = new Dictionary<string, int>(columns.Length);

        for (int i = 0; i < columns.Length; i++)
            headers[columns[i].Trim()] = i;

        return headers;
    }

    //keyColumn 이 빈 줄인지. 채운 줄인데 다른 칸이 비었으면 실수이므로 파서에 넘겨 예외로 드러낸다
    private static bool IsUnfilledRow(string[] columns, Dictionary<string, int> headers, string keyColumn)
    {
        if (!headers.TryGetValue(keyColumn, out int keyIndex))
            return false;

        return keyIndex >= columns.Length || string.IsNullOrWhiteSpace(columns[keyIndex]);
    }
}
