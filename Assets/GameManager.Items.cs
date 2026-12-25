using System.Collections.Generic;
using UnityEngine;

// GameManager 的技能牌效果部分（partial 拆分）
// 六张牌：打火机 / 怀表 / 锉刀 / 零钱 / 契约 / 苹果
public partial class GameManager
{
    //技能牌效果模块
    //*****************************************************************************
    //1. 打火机（peek)：进入选格模式，等玩家点一格
    private void BeginPeek()
    {
        logText.text = "打火机：点任意一个自己或对手的「?」格子。";
        if (HasPeekTarget(playerMag, revealed))
            magazineUI.BeginPick(OnPeekPicked);
        if (enemyMagazineUI != null && HasPeekTarget(enemyMag, enemyRevealed))
            enemyMagazineUI.BeginPick(OnEnemyPeekPicked);
        // The expanded magazine rows are always visible in v5, so refresh the HUD
        // immediately to lock cards/exchange and show the "选格中" phase label.
        if (pixelHUD != null) pixelHUD.Refresh();
    }

    // 玩家点完格子后，这里收到"点的是第几格"
    private void OnPeekPicked(int i)
    {
        if (isGameOver) return;

        // 规则检查
        if (playerMag == null || i < 0 || i >= playerMag.Capacity || i >= revealed.Length || i < playerMag.Index || revealed[i])
        {
            logText.text = "这一格已经知道了，换一格。";
            BeginPeek();                            // 重新进入选格
            return;
        }

        revealed[i] = true;
        CancelPeekPicks();
        UpdateUI();                                  // 调用UI更新模块，在最下面

        bool live = playerMag.PeekAt(i);
        logText.text = "你的弹匣第 " + (i + 1) + " 格：" + (live ? "实弹" : "空弹");
        Debug.Log("[打火机] 点亮你的第 " + (i + 1) + " 格：" + (live ? "实弹" : "空弹"));
    }

    // 玩家点的是对手弹匣格子
    private void OnEnemyPeekPicked(int i)
    {
        if (isGameOver) return;

        if (enemyMag == null || i < 0 || i >= enemyMag.Capacity || i >= enemyRevealed.Length || i < enemyMag.Index || enemyRevealed[i])
        {
            logText.text = "这一格已经知道了，换一格。";
            BeginPeek();
            return;
        }

        enemyRevealed[i] = true;
        CancelPeekPicks();
        UpdateUI();

        bool live = enemyMag.PeekAt(i);
        logText.text = "对手弹匣第 " + (i + 1) + " 格：" + (live ? "实弹" : "空弹");
        Debug.Log("[打火机] 点亮对手第 " + (i + 1) + " 格：" + (live ? "实弹" : "空弹"));
    }
    //...................................................................................
   
    // 锉刀：每张 +1 伤害，可以叠加
    private void UsePressure()
    {
        pressureCount++;
        bulletDamage = bulletDamageBase + pressureCount;

        logText.text = "锉刀：本回合实弹伤害 → " + bulletDamage;
        Debug.Log("[锉刀] 本回合第 " + pressureCount + " 张，伤害 = " + bulletDamage);
    }

    // 回合结束：把所有锉刀效果取消
    private void ResetPressure()
    {
        if (pressureCount == 0) return;

        pressureCount = 0;
        bulletDamage = bulletDamageBase;
        Debug.Log("[锉刀] 回合结束，伤害恢复 " + bulletDamage);
    }

    // ............................................................................................

    // 怀表：抵消1点伤害（可叠加，对手下次开枪后失效）；每层 -1
    private void UseShield()
    {
        playerShieldCharges++;
        logText.text = "怀表：抵消1点伤害（可叠加，对手下次开枪后失效）。当前 " + playerShieldCharges + " 层。";
        Debug.Log("[怀表] 已就绪，叠加层数=" + playerShieldCharges);
    }

    // 零钱：花 1 AP 换 1 筹码
    private void UsePawn()
    {
        playerChips++;
        UpdateUI();
        logText.text = "零钱：+1 筹码。";
        Debug.Log("[零钱] +1 筹码，共 " + playerChips);
    }

    // 契约：强制对手下次朝向自己开枪；整局不限，但每回合最多使用 1 次
    private void UseSuppress()
    {
        playerSuppressUsedThisTurn = true;
        suppressNext = true;
        logText.text = "契约：强制对手下次朝向自己开枪。";
        Debug.Log("[契约] 已生效");
    }

    // 苹果：消耗 1 AP 又返还 1 AP（没有别的作用）
    private void UseApple()
    {
        ap += 1;
        UpdateUI();
        logText.text = "你咬了一口苹果：嘎嘣脆，恢复了一点行动点。";
        Debug.Log("[苹果] 消耗 1 AP 又返还 1 AP（净 0）");
    }
}
