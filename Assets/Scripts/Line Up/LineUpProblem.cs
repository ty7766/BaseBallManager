using System.Collections.Generic;

/// <summary>
/// 지금 라인업으로 경기를 할 수 없는 까닭을 한 줄로 적는다. 로비의 빨간 점 · 입장 불가 안내 · 라인업 화면이 같은 문구를 쓴다
/// </summary>
public static class LineUpProblem
{
    //자리 이름을 이만큼만 적고 나머지는 수로 줄인다 (한 줄에 들어가야 한다)
    private const int MaxListedLabels = 4;

    /// <summary>
    /// 겹친 타순이나 빈 자리. 문제가 없으면 빈 문자열
    /// </summary>
    public static string Describe()
    {
        LineUpManager lineUp = LineUpManager.Instance;

        if (lineUp == null)
            return "라인업을 읽지 못했습니다";

        List<int> duplicated = lineUp.GetDuplicatedBattingOrders();

        if (duplicated.Count > 0)
            return $"타순 {string.Join(" · ", duplicated)}번이 겹칩니다";

        List<string> emptyLabels = new List<string>();

        foreach (LineUpSlot slot in LineUpManager.Slots)
        {
            if (slot.Kind != LineUpSlotKind.Bench && lineUp.GetInstanceId(slot) == LineUpManager.EmptySlot)
                emptyLabels.Add(slot.Label);
        }

        if (emptyLabels.Count == 0)
            return string.Empty;

        if (emptyLabels.Count <= MaxListedLabels)
            return $"{string.Join(" · ", emptyLabels)} 자리가 비어 있습니다";

        string listed = string.Join(" · ", emptyLabels.GetRange(0, MaxListedLabels));

        return $"{listed} 외 {emptyLabels.Count - MaxListedLabels}자리가 비어 있습니다";
    }
}
