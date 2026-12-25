using UnityEngine;

// 界面显示用的道具名：枚举名保持英文，改中文名只动这一个函数
public static class ItemInfo
{
    public static string Name(ItemType t)
    {
        switch (t)
        {
            case ItemType.Peek: return "打火机";
            case ItemType.Shield: return "怀表";
            case ItemType.Pressure: return "锉刀";
            case ItemType.Pawn: return "零钱";
            case ItemType.Suppress: return "契约";
            case ItemType.Apple: return "苹果";
            default: return t.ToString();
        }
    }

    // 手牌短说明：怀表和契约显式断成两行，适配卡面
    public static string Effect(ItemType t)
    {
        switch (t)
        {
            case ItemType.Peek: return "看一格";
            case ItemType.Shield: return "抵消1点伤害（可叠加，\n对手下次开枪后失效）";
            case ItemType.Pressure: return "本回合伤害 +1";
            case ItemType.Pawn: return "+1 筹码";
            case ItemType.Suppress: return "强制对手下次\n朝向自己开枪";
            case ItemType.Apple: return "效果未知";
            default: return "";
        }
    }

    // 手牌购买价格（筹码）。结算与兑换抽屉显示都从这里取
    public static int PurchaseCost(ItemType t)
    {
        switch (t)
        {
            case ItemType.Peek: return 2;
            case ItemType.Shield: return 1;
            case ItemType.Pressure: return 1;
            case ItemType.Pawn: return 1;
            case ItemType.Suppress: return 2;
            case ItemType.Apple: return 1;
            default: return 1;
        }
    }
}
