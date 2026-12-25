using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 技能牌库
public enum ItemType
{
    Peek,       // 打火机：照亮一个位置
    Shield,     // 怀表：本轮第一次受伤 -1
    Pressure,   // 锉刀：本回合实弹伤害+1
    Pawn,       // 零钱：+1 筹码
    Apple,      // 苹果：消耗 1 AP 又返还 1 AP（无效果）
    Suppress    // 契约：对手下回合只能打自己
}
