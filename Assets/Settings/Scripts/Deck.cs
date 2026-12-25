using UnityEngine;

// 抽技能牌的随机牌库
public class Deck
{
    // 权重合计 100：
    // 打火机 11 / 怀表 24 / 锉刀 23 / 零钱 20 / 苹果 11 / 契约 11
    // 累计边界：11 | 35 | 58 | 78 | 89 | 100
    private int turnsWithoutPeek = 0;
    private bool waitingFirstTurn = true;
    private bool peekDrawnThisTurn = false;
    private bool forcePeekNextDraw = false;
    private const int PityTurns = 5;
    private bool firstTurnPeekPending = false;

    // 玩家牌库用 new Deck(true)：第一次抽牌固定给一张打火机
    public Deck(bool guaranteeFirstPeek = false)
    {
        firstTurnPeekPending = guaranteeFirstPeek;
    }

    // 每回合开始前调用，更新“连续未出打火机的回合数”
    public void BeginTurn(bool hasPeekInHand = false)
    {
        if (!waitingFirstTurn)
        {
            if (peekDrawnThisTurn || hasPeekInHand) turnsWithoutPeek = 0;
            else turnsWithoutPeek++;
        }

        waitingFirstTurn = false;
        peekDrawnThisTurn = false;

        if (hasPeekInHand)
            forcePeekNextDraw = false;

        if (turnsWithoutPeek >= PityTurns)
            forcePeekNextDraw = true;
    }

    public ItemType Draw()
    {
        if (firstTurnPeekPending)
        {
            firstTurnPeekPending = false;
            peekDrawnThisTurn = true;
            turnsWithoutPeek = 0;
            forcePeekNextDraw = false;
            return ItemType.Peek;
        }

        // 5 回合没有抽到打火机后，下一次抽牌强制给打火机
        if (forcePeekNextDraw)
        {
            forcePeekNextDraw = false;
            peekDrawnThisTurn = true;
            turnsWithoutPeek = 0;
            return ItemType.Peek;
        }

        int NO = Random.Range(1, 101);
        ItemType result;

        if (0 < NO && NO <= 11)
            result = ItemType.Peek;
        else if (11 < NO && NO <= 35)
            result = ItemType.Shield;
        else if (35 < NO && NO <= 58)
            result = ItemType.Pressure;
        else if (58 < NO && NO <= 78)
            result = ItemType.Pawn;
        else if (78 < NO && NO <= 89)
            result = ItemType.Apple;
        else if (89 < NO && NO <= 100)
            result = ItemType.Suppress;
        else
            result = ItemType.Peek;

        if (result == ItemType.Peek)
        {
            peekDrawnThisTurn = true;
            turnsWithoutPeek = 0;
        }

        return result;
    }

}
