using UnityEngine;

// 对赌 BGM 阶段规则：血量阶段和剩余实弹阶段取较高者，阶段只升不降
public static class DuelPhaseRule
{
    public const int Phase2Hp = 6;
    public const int Phase3Hp = 3;
    public const int Phase2Live = 5;
    public const int Phase3Live = 3;

    public static int Resolve(int playerHealth, int enemyHealth, int remainingLive)
    {
        int phase = 1;
        int lowestHp = Mathf.Min(playerHealth, enemyHealth);

        if (lowestHp <= Phase2Hp) phase = 2;
        if (lowestHp <= Phase3Hp) phase = 3;

        if (remainingLive <= Phase2Live) phase = Mathf.Max(phase, 2);
        if (remainingLive <= Phase3Live) phase = Mathf.Max(phase, 3);

        return phase;
    }
}
