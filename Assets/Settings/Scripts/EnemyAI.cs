using System.Collections.Generic;
using UnityEngine;

// 恶魔（AI）的大脑：只做决定，不改任何状态
// 状态由 GameManager 维护，这里只负责"选什么、打谁"
public static class EnemyAI
{
    // 目标决策：true = 打自己，false = 打玩家
    // aiRemaining / aiRemainingLive 是"开枪前" AI 弹匣的剩余发数与剩余实弹数
    // 如果剩下的全是实弹或全是空弹，AI 不需要打火机也能确定下一发是什么
    public static bool DecideSelf(bool knowsNext, bool nextIsLive, int aiHp, int playerHp,
                                  int aiRemaining = -1, int aiRemainingLive = -1)
    {
        if (!knowsNext && aiRemaining > 0 && aiRemainingLive >= 0)
        {
            if (aiRemainingLive == 0)
            {
                knowsNext = true;
                nextIsLive = false;
            }
            else if (aiRemainingLive == aiRemaining)
            {
                knowsNext = true;
                nextIsLive = true;
            }
        }

        // 不知道下一发时按概率赌：通常 50% 打玩家；自己 1~2 血时提高为 90% 打玩家
        if (!knowsNext)
        {
            float playerHitChance = aiHp < 3 ? 0.90f : 0.50f;
            return Random.value >= playerHitChance; // true = 打自己
        }

        // 已知下一发时保持原逻辑：只剩一滴血不主动打自己（即使看到空弹）；
        // 空弹打自己攒筹码，实弹打玩家
        if (aiHp <= 1) return false;
        return !nextIsLive;
    }

    // 出牌决策：从手牌中挑一张现在该出的牌
    // 返回 true 表示有牌要出（card 给出），false 表示本回合不出牌了
    // forcedSelf = 玩家用契约把 AI 锁成了"只能打自己"
    public static bool ChooseCard(List<ItemType> hand, int ap, int apMax, bool knowsNext, bool nextIsLive,
                                  bool forcedSelf, bool suppressBlocked, int chips,
                                  out ItemType card)
    {
        card = ItemType.Apple;
        if (ap < 1) return false;

        // 1. 契约：每回合 1 次，抽到就出
        if (!suppressBlocked && hand.Contains(ItemType.Suppress)) { card = ItemType.Suppress; return true; }

        // 2. 打火机：还不知道下一发时先看；被契约锁定只能打自己时不需要看
        if (!forcedSelf && !knowsNext && hand.Contains(ItemType.Peek)) { card = ItemType.Peek; return true; }

        // 3. 锉刀：知道下一发是实弹、且这枪能打玩家时加伤害
        //    或者 AP 已经满了，打出去
        if (!forcedSelf && hand.Contains(ItemType.Pressure)
            && ((knowsNext && nextIsLive) || (!knowsNext && ap >= apMax)))
        { card = ItemType.Pressure; return true; }

        // 4. 怀表：可以叠加防护
        if (hand.Contains(ItemType.Shield)) { card = ItemType.Shield; return true; }

        // 5. 零钱：筹码不到 2 时攒一攒
        if (chips < 2 && hand.Contains(ItemType.Pawn)) { card = ItemType.Pawn; return true; }

        // 6. 苹果：净 0 AP 的整活牌，白吃腾出位置
        if (hand.Contains(ItemType.Apple)) { card = ItemType.Apple; return true; }

        return false;
    }
}
