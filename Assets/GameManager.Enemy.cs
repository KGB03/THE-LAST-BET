using System.Collections.Generic;
using UnityEngine;

// GameManager 的 AI 回合部分（partial 拆分）
// 第一层 AI：会摸牌、用 AP、出牌、用筹码买窥
public partial class GameManager
{
    // 降低难度：从本局最初的6个恶魔回合里随机挑2个不同的回合，不获得自动AP。
    private int enemyTurnCounter = 0;
    private int enemyApSkipTurnA = -1;
    private int enemyApSkipTurnB = -1;
    private const int EnemyApSkipTurnHorizon = 6;
    private int enemyDrawSkipTurnA = -1;
    private int enemyDrawSkipTurnB = -1;
    private const int EnemyDrawSkipHorizon = 6;
    private int enemySuppressCooldown = 0;

    // AI 回合开始：怀表过期、AP+1（随机2回合不加）、摸牌上限2张（随机2回合不给牌）
    private void BeginEnemyTurn()
    {
        if (enemyShieldCharges > 0)
        {
            Debug.Log("[怀表] 对手的怀表未在受击时触发，" + enemyShieldCharges + " 层全部失效");
            enemyShieldCharges = 0;
        }

        enemyTurnCounter++;
        if (enemyApSkipTurnA < 0)
        {
            // Pick 2 distinct turns out of 1..6 uniformly (partial Fisher-Yates).
            int[] pool = new int[EnemyApSkipTurnHorizon];
            for (int i = 0; i < pool.Length; i++) pool[i] = i + 1;
            for (int i = 0; i < 2; i++)
            {
                int j = Random.Range(i, pool.Length);
                int tmp = pool[i];
                pool[i] = pool[j];
                pool[j] = tmp;
            }
            enemyApSkipTurnA = pool[0];
            enemyApSkipTurnB = pool[1];
        }
        bool skipApGain = enemyTurnCounter == enemyApSkipTurnA
                       || enemyTurnCounter == enemyApSkipTurnB;
        if (skipApGain)
            Debug.Log("[AI] 恶魔随机低迷：本局第 " + enemyTurnCounter + " 个恶魔回合不获得自动 AP");
        else
            enemyAp = Mathf.Min(enemyAp + 1, enemyApMax);
        enemyApBoughtThisTurn = false;   // 每回合限买 1 次 AP
        enemySuppressUsedThisTurn = false; // 契约每回合最多一次，新回合重置
        if (enemySuppressCooldown > 0) enemySuppressCooldown--;
        enemyDeck.BeginTurn(enemyHand.Contains(ItemType.Peek)); // 更新打火机 5 回合保底计数

        if (enemyDrawSkipTurnA < 0)
        {
            // 本局前6个恶魔回合里随机挑2个回合，这两回合不自动摸牌
            int[] pool = new int[EnemyDrawSkipHorizon];
            for (int i = 0; i < pool.Length; i++) pool[i] = i + 1;
            for (int i = 0; i < 2; i++)
            {
                int j = Random.Range(i, pool.Length);
                int tmp = pool[i];
                pool[i] = pool[j];
                pool[j] = tmp;
            }
            enemyDrawSkipTurnA = pool[0];
            enemyDrawSkipTurnB = pool[1];
        }
        bool skipDraw = enemyTurnCounter == enemyDrawSkipTurnA
                     || enemyTurnCounter == enemyDrawSkipTurnB;
        int drawsThisTurn = skipDraw ? 0 : 2;
        for (int i = 0; i < drawsThisTurn; i++)
        {
            if (enemyHand.Count >= enemyHandMax) break;
            enemyHand.Add(enemyDeck.Draw());
        }
        if (skipDraw)
            Debug.Log("恶魔随机无牌：本局第 " + enemyTurnCounter + " 个恶魔回合不摸牌");

        string hs = "";
        for (int i = 0; i < enemyHand.Count; i++) hs += ItemInfo.Name(enemyHand[i]) + " ";
        Debug.Log(" 回合开始：AP=" + enemyAp + "，手牌=" + enemyHand.Count + "张 [" + hs.Trim() + "]");
    }

    // AI 做一件事：买窥 / 出牌 / 买 AP。返回 true 表示还有动作要做
    private bool EnemyTryOneAction()
    {
        // 1. 信息优先：不知道下一发、手里没有打火机牌、筹码够 2 枚时先买窥
        int peekCost = ItemInfo.PurchaseCost(ItemType.Peek);
        if (!enemyKnowsNext && !suppressNext && !enemyHand.Contains(ItemType.Peek) && enemyChips >= peekCost)
        {
            enemyChips -= peekCost;
            enemyKnowsNext = true;
            enemyNextLive = enemyMag.PeekNext();
            logText.text = "对手花 " + peekCost + " 筹码看了一眼自己的弹匣。";
            Debug.Log("[AI] 花 " + peekCost + " 筹码买窥：下一发是 " + (enemyNextLive ? "实弹" : "空弹") + "，剩 " + enemyChips);
            return true;
        }

        // 2 .正常出牌
        ItemType card;
        bool suppressBlocked = enemySuppressUsedThisTurn || enemySuppressCooldown > 0;
        if (EnemyAI.ChooseCard(enemyHand, enemyAp, enemyApMax, enemyKnowsNext, enemyNextLive, suppressNext,
                               suppressBlocked, enemyChips, out card))
        {
            EnemyPlayCard(card);
            return true;
        }

        // 3. AP 不够时，花 1 筹码买 1 AP（每回合限 1 次）
        //    只在"有值得打的牌"（苹果不算，它净 0 AP）时才买
        if (enemyAp == 0 && !enemyApBoughtThisTurn && enemyChips >= 1)
        {
            ItemType would;
            if (EnemyAI.ChooseCard(enemyHand, 1, enemyApMax, enemyKnowsNext, enemyNextLive, suppressNext,
                                   suppressBlocked, enemyChips, out would)
                && would != ItemType.Apple)
            {
                enemyChips -= 1;
                enemyAp += 1;
                enemyApBoughtThisTurn = true;
                logText.text = "对手花 1 筹码买了 1 AP。";
                Debug.Log("[AI] 买AP，剩 " + enemyChips + "，AP=" + enemyAp);
                return true;
            }
        }

        return false;
    }

    // 执行 AI 打出的牌
    private void EnemyPlayCard(ItemType used)
    {
        enemyAp -= 1;
        enemyHand.Remove(used);

        switch (used)
        {
            case ItemType.Peek:
                enemyKnowsNext = true;
                enemyNextLive = enemyMag.PeekNext();
                logText.text = "对手打出了打火机。";
                Debug.Log("[AI] 打火机：下一发是 " + (enemyNextLive ? "实弹" : "空弹"));
                break;

            case ItemType.Pressure:
                UsePressure();
                logText.text = "对手打出了锉刀：本回合实弹伤害 → " + bulletDamage;
                break;

            case ItemType.Shield:
                enemyShieldCharges++;
                logText.text = "对手打出了怀表（" + enemyShieldCharges + " 层防护）。";
                Debug.Log("[AI] 怀表已就绪，叠加层数=" + enemyShieldCharges);
                break;

            case ItemType.Pawn:
                enemyChips += 1;
                logText.text = "对手打出了零钱：+1 筹码。";
                Debug.Log("[AI] 零钱 +1 筹码，共 " + enemyChips);
                break;

            case ItemType.Suppress:
                enemySuppressUsedThisTurn = true;
                // 降低难度：用过后接下来的2个恶魔回合不能再用契约（第3个回合才可再用）
                enemySuppressCooldown = 3;
                playerSuppressNext = true;
        logText.text = "对手打出了契约：强制你下次朝向自己开枪。";
        Debug.Log("[AI] 契约：强制玩家下次朝向自己开枪");
                break;

            case ItemType.Apple:
                enemyAp += 1;
                logText.text = "对手啃了一口苹果。";
                Debug.Log("[AI] 苹果：消耗 1 AP 又返还 1 AP");
                break;
        }
    }
}
