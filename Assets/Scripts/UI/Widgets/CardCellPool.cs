using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 카드 목록 칸 공용 풀. 카드 목록(인벤토리 · 강화 · 훈련 · 조합 · 분해 · 카드 선택 · 골든글러브 목록)은 한 번에 하나만 보이므로
/// 목록마다 칸을 따로 만들어 꺼 두지 않고, 보이는 목록이 빌려 썼다가 화면을 떠날 때 돌려준다
/// </summary>
public static class CardCellPool
{
    private const int InitialCapacity = 48;

    //돌려받은 칸. 돌려준 목록 밑에 꺼진 채로 있다가 다음 목록이 빌릴 때 옮겨 간다
    private static readonly Stack<CardCellView> Free = new Stack<CardCellView>(InitialCapacity);

    /// <summary>
    /// 칸 하나를 parent 밑으로 빌려 온다. 남은 칸이 없으면 새로 만든다. 빌린 쪽이 클릭 · 체크 방식을 다시 정한다
    /// </summary>
    public static CardCellView Rent(Transform parent)
    {
        while (Free.Count > 0)
        {
            CardCellView cell = Free.Pop();

            if (cell.Root == null)
                continue;

            cell.Root.SetParent(parent, false);

            return cell;
        }

        return new CardCellView(parent);
    }

    /// <summary>
    /// 칸을 끄고 돌려준다. 씬이 바뀌어 이미 사라진 칸은 받지 않는다
    /// </summary>
    public static void Return(CardCellView cell)
    {
        if (cell == null || cell.Root == null)
            return;

        cell.SetVisible(false);
        Free.Push(cell);
    }
}
