// 死亡演出和下一轮新 SampleScene 之间的一次性交接状态
// 静态字段跨场景保留，由新场景的引导、音乐和规则展示读取
public static class DuelRetryState
{
    public static bool ResumeIntroOnce; // 死亡重开后走短版开场，HUD 用 3 秒淡入
    public static bool ResumeMusicOnce; // 死亡重开后直接把对赌音乐接回
    public static bool SeenFullRules; // 已看过完整规则，重开只显示最后一条提示
    public static int DeathCount; // 已死亡次数，第二次死亡起跳过闪回
}
