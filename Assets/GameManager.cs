using System.Collections;   // 必须加这行，才能使用协程（延迟）
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;       // 必须加这行，才能操作Text

public partial class GameManager : MonoBehaviour
{
    [Header("UI 引用")]
    // 【特性】这个可以在Unity面板上显示，方便我们将UI赋值
    public Text logText;
    public Text turnSubtitleText; // 回合切换时打字机显示的“到你的回合”字幕
    public HandUI handUI;        //手牌槽脚本
    public MagazineUI magazineUI; //弹匣格显示
    public MagazineUI enemyMagazineUI; // 对手弹匣格显示
    public Text exChipsText;        //兑换框里的持有筹码
    public Text exHintText;         //兑换框里的提示行
    public GameObject exchangePanel; //筹码兑换框（小面板，默认隐藏）
    public DuelPixelHUD pixelHUD;   //  像素 HUD
    public DuelShotAudio shotAudio; //  实弹 / 空弹枪声
    public DuelHitFeedback hitFeedback; // 实弹红屏 / 空弹与打对面白屏 + 耳鸣
    public GameObject actionBlocker;    // 操作延迟 1.2 秒时的全屏输入锁
    public Text centerWarningText;      // 兑换次数到上限时的屏幕中心红字
    private VictorySequence victorySequence; // 恶魔血量归零后的胜利结算演出
    private DeathSequence deathSequence;     // 玩家血量归零后的死亡/重开演出
    private Coroutine centerWarningRoutine;
    [Header("游戏数据")]
    // private 变量仅内部使用，等同于C语言里的局部/文件静态变量
    private int playerHealth = 9;
    private int enemyHealth = 9;
    private bool isPlayerTurn = true; // 控制回合权!!!重要变量,状态机
    
    //进行结局种类判定
    private enum Ending { None, PlayerDead, EnemyDead, BothEmpty }
    private Ending ending = Ending.None;
    private bool isGameOver = false;   // 看门狗效果
    private enum TurnPhase { Decision, Shooting }
    private TurnPhase turnPhase = TurnPhase.Decision;

    // 行动点：上限为3点
    private int ap = 0;
    private int apMax = 3;

    // 实弹伤害（作为Damage函数的参数）
    private int bulletDamage = 2;

    // 锉刀：每打一张，本回合实弹伤害 +1，可叠加；回合结束效果消失
    private int pressureCount = 0;          // 本回合打了几张锉刀
    private int bulletDamageBase = 2;       // 基础伤害

    // 按照类声明引用，对象本身未被创建，此时是个空！变量！（双方的弹匣，类似定义？）
    private Magazine playerMag;
    private Magazine enemyMag;

    //牌库 和 手牌
    private Deck deck;//声明引用抽技能牌模块类，创建引用变量，此时内部值为null（空变量）
    private List<ItemType> hand = new List<ItemType>();//制作一个列表存放已有手牌
    private int handMax = 4;//规定手牌上限4

    // 已经探明弹匣格：true 即被照亮过
    private bool[] revealed = new bool[13];
    private bool[] enemyRevealed = new bool[13];

    // 筹码：空弹落到谁身上谁 +1；花法在兑换框里
    private int playerChips = 0;
    private int enemyChips = 0;
    private bool exchangeOpen = false;      // 兑换框开着吗
    private bool apBoughtThisTurn = false;  // 本回合是否已经买过 AP（每回合限 1 次）
    private bool cardBoughtThisTurn = false; // 本回合是否已经买过手牌（每回合限 1 次）

    // 技能牌状态
    private int playerShieldCharges = 0;      // 怀表：抵消1点伤害（可叠加，对手下次开枪后失效）
    private bool playerSuppressUsedThisTurn = false; // 契约：本回合已用过
    private bool suppressNext = false;        // 契约：强制对手下次朝向自己开枪
    private bool playerSuppressNext = false;  // AI 打契约后，强制玩家下次朝向自己开枪

    // AI 第一层：会摸牌、用 AP、出牌
    private List<ItemType> enemyHand = new List<ItemType>();
    private int enemyHandMax = 4;
    private int enemyAp = 0;
    private int enemyApMax = 3;
    private bool enemyKnowsNext = false;
    private bool enemyNextLive = false;
    private int enemyShieldCharges = 0;
    private bool enemySuppressUsedThisTurn = false;
    private bool enemyApBoughtThisTurn = false;  // AI：本回合是否已买过 AP（每回合限 1 次）
    private Deck enemyDeck;                     // AI 用自己的一副牌库（不影响玩家的抽牌概率/保底）
    
    
    
    // Awake 比 Start 更早执行，每帧都还没开始就跑完了
    // 开局先把血量钉死为 9：不管场景或 Inspector 里是什么值，第一帧就是满血
    void Awake()
    {
        playerHealth = 9;
        enemyHealth = 9;
    }

    // 屏幕中心日志的字色：我方增益金黄色、我方受伤红色、恶魔行动淡紫色、其余米白
    private static readonly Color LogNormalColor = new Color32(230, 225, 210, 255);
    private static readonly Color LogGainColor = new Color32(245, 201, 100, 255);
    private static readonly Color LogDamageColor = new Color32(255, 92, 80, 255);
    private static readonly Color LogEnemyColor = new Color32(177, 154, 198, 255);

    void Update()
    {
        if (logText != null) logText.color = LogColorFor(logText.text);
    }

    private static Color LogColorFor(string message)
    {
        if (string.IsNullOrEmpty(message)) return LogNormalColor;

        // 对玩家造成实际伤害的实弹；自己打中自己也用红色
        if (message.Contains("对手朝你开枪：实弹") || message.Contains("你朝自己开枪：实弹")
            || message.Contains("你死了，游戏结束"))
            return LogDamageColor;

        // 赢下这一枪；以及我方获得的筹码、护盾、增益与购牌
        if (message.Contains("对手死了，你赢了")
            || message.Contains("你赌赢了") || message.Contains("恶魔赌输了"))
            return LogGainColor;
        if (message.StartsWith("零钱：") || message.StartsWith("怀表：") || message.StartsWith("锉刀：")
            || message.StartsWith("契约：") || message.StartsWith("你咬了一口苹果")
            || message.StartsWith("购入 ")
            || message.StartsWith("你朝自己开枪：空弹") || message.StartsWith("对手朝你开枪：空弹"))
            return LogGainColor;

        // 打火机看到的对方弹匣是玩家获得的信息，不当作恶魔行动
        if (message.StartsWith("对手弹匣第")) return LogNormalColor;

        // 恶魔的回合、出牌、购买、决定开枪等操作日志
        if (message.StartsWith("对手") || message.StartsWith("恶魔") || message.StartsWith("契约生效：对手"))
            return LogEnemyColor;

        return LogNormalColor;
    }

    // 点击「开枪」后先显示 1.3 秒谁决定向谁开枪字幕，再真正射击
    // 播放枪声和屏幕反馈。其他按钮直接调用原方法，立即生效。
    private bool actionPending;
    public bool IsActionPending { get { return actionPending; } }

    public void RequestShootSelf() { RequestAnnouncedShot(true); }
    public void RequestShootEnemy() { RequestAnnouncedShot(false); }

    private void RequestAnnouncedShot(bool targetSelf)
    {
        if (actionPending) return;
        if (!ValidatePlayerShot(targetSelf)) return;
        actionPending = true;
        if (actionBlocker != null) actionBlocker.SetActive(true);
        StartCoroutine(AnnounceThenShoot(targetSelf));
    }

    IEnumerator AnnounceThenShoot(bool targetSelf)
    {
        logText.text = targetSelf ? "你决定向自己开枪。" : "你决定向恶魔开枪。";
        yield return new WaitForSecondsRealtime(1.3f);
        actionPending = false;
        if (actionBlocker != null) actionBlocker.SetActive(false);
        if (targetSelf) PlayerShootSelf(); else PlayerShootEnemy();
    }

    // 兑换次数到上限，大号红字放屏幕中心
    public void ShowCenterWarning(string message)
    {
        if (centerWarningText == null)
        {
            if (exHintText != null) exHintText.text = message;
            return;
        }
        if (centerWarningRoutine != null) StopCoroutine(centerWarningRoutine);
        centerWarningText.text = message;
        centerWarningText.gameObject.SetActive(true);
        if (logText != null) logText.enabled = false;
        centerWarningRoutine = StartCoroutine(HideCenterWarningAfter(2.2f));
    }

    IEnumerator HideCenterWarningAfter(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        if (centerWarningText != null)
        {
            centerWarningText.text = "";
            centerWarningText.gameObject.SetActive(false);
        }
        if (logText != null) logText.enabled = true;
        centerWarningRoutine = null;
    }



    // Start 是Unity的生命周期函数，游戏第一帧前执行一次
    void Start()
    {
        deck = new Deck(true);    //玩家第一回合第一张必为打火机
        enemyDeck = new Deck();   // AI 自己的一副牌库
        //制作出双方具体的弹匣了（类似赋值？）;
        playerMag = new Magazine(13, 4);
        enemyMag = new Magazine(13, 4);

        // 打印两把弹匣的完整排列，用来和每次开枪的日志对照顺序
        Debug.Log("玩家弹匣: " + playerMag);
        Debug.Log("对手弹匣: " + enemyMag);

        // 胜利演出控制器：只在击败恶魔（不是平局、也不是玩家死亡）时接管画面
        victorySequence = GetComponent<VictorySequence>();
        if (victorySequence == null) victorySequence = gameObject.AddComponent<VictorySequence>();
        deathSequence = GetComponent<DeathSequence>();
        if (deathSequence == null) deathSequence = gameObject.AddComponent<DeathSequence>();

        BeginTurn();     // 每回合开始的流程模块
    }


    //..............................................................................................................
    // 绑定“打自己”按钮
    public void PlayerShootSelf()
    {
        if (!ValidatePlayerShot(true)) return;
        isPlayerTurn = false;          // 交还回合前先锁住按键
        ProcessShot(true, "玩家");
    }
    // 绑定“打对方”按钮
    public void PlayerShootEnemy()
    {
        if (!ValidatePlayerShot(false)) return;
        isPlayerTurn = false;
        ProcessShot(false, "玩家");
    }

    private bool ValidatePlayerShot(bool targetSelf)
    {
        if (isGameOver) return false;
        if (!isPlayerTurn) return false;
        if (turnPhase != TurnPhase.Shooting) { logText.text = "先结束决策阶段。"; return false; }
        if (IsPeeking) { logText.text = "先选一格。"; return false; }
        if (exchangeOpen) { logText.text = "先关闭兑换框。"; return false; }
        if (!targetSelf && playerSuppressNext)
        {
            logText.text = "契约生效：强制你下次朝向自己开枪。";
            return false;
        }
        if (!PlayerCanFire()) return false;
        return true;
    }
    //...............................................................................................................
    
    

    // 开枪前的检查：玩家是否已经打完了子弹
    private bool PlayerCanFire()
    {
        if (!playerMag.IsEmpty) return true;

        if (enemyMag.IsEmpty) logText.text = "双方弹匣都已空，本局结束。";
        else logText.text = "你的弹匣空了，打不出子弹。";
        return false;
    }

    // 控制伤害
    // hitPlayer = true扣玩家的血/false扣对手的血
    // amount用于控制伤害数值
    private int Damage(bool hitPlayer, int amount)
    {
        // 怀表：抵消1点伤害（可叠加，对手下次开枪后失效）；结算后全部消耗
        if (hitPlayer && playerShieldCharges > 0)
        {
            int blocked = Mathf.Min(playerShieldCharges, amount);
            amount -= blocked;
            Debug.Log("[怀表] " + playerShieldCharges + " 层挡下 " + blocked + " 点伤害，本次实际 " + amount + "。");
            playerShieldCharges = 0;
        }
        else if (!hitPlayer && enemyShieldCharges > 0)
        {
            // AI 的怀表
            int blocked = Mathf.Min(enemyShieldCharges, amount);
            amount -= blocked;
            Debug.Log("[怀表] 对手 " + enemyShieldCharges + " 层怀表挡下 " + blocked + " 点伤害，本次实际 " + amount + "。");
            enemyShieldCharges = 0;
        }

        if (hitPlayer)
        {
            playerHealth -= amount;
            Debug.Log("玩家 受到 " + amount + " 点伤害，剩 " + playerHealth + " 血");
        }
        else
        {
            enemyHealth -= amount;
            Debug.Log("对手 受到 " + amount + " 点伤害，剩 " + enemyHealth + " 血");
        }
        return amount;
    }


    // 死亡判定：返回 true 表示这一局结束了
    // 它读的是"扣完之后的血"，所以必须写在 Damage 之后，换手之前
    private bool CheckDeath(bool enemySelfShot = false)
    {
        if (playerHealth > 0 && enemyHealth > 0) return false;
        isGameOver = true;
        ending = (playerHealth <= 0) ? Ending.PlayerDead : Ending.EnemyDead;
        if (playerHealth <= 0) logText.text += " 你死了，游戏结束。";
        if (enemyHealth <= 0) logText.text += enemySelfShot ? " 恶魔赌输了。" : " 你赌赢了。";

        if (ending == Ending.PlayerDead)
        {
            if (deathSequence == null)
            {
                deathSequence = GetComponent<DeathSequence>();
                if (deathSequence == null) deathSequence = gameObject.AddComponent<DeathSequence>();
            }
            if (deathSequence != null) deathSequence.BeginDeath();
        }

        Debug.Log("游戏结束：玩家 " + playerHealth + " 血，对手 " + enemyHealth + " 血。");
        if (playerHealth > 0 && enemyHealth <= 0)
        {
            if (victorySequence == null)
            {
                victorySequence = GetComponent<VictorySequence>();
                if (victorySequence == null) victorySequence = gameObject.AddComponent<VictorySequence>();
            }
            if (victorySequence != null) StartCoroutine(BeginVictoryAfterResultHold());
        }
        return true;
    }

    // 击杀结果字幕先显示并保留2.5秒；之后才隐藏UI、开始打字机演出
    IEnumerator BeginVictoryAfterResultHold()
    {
        yield return new WaitForSecondsRealtime(2.5f);
        if (victorySequence != null) victorySequence.BeginVictory();
    }

    // 平局：同样是最后一枪/弹匣已空的日志留满2.5秒，再进入对峙演出
    IEnumerator BeginDrawAfterResultHold(float screenDelay)
    {
        if (screenDelay > 0f) yield return new WaitForSecondsRealtime(screenDelay);
        yield return new WaitForSecondsRealtime(2.5f);
        if (victorySequence != null) victorySequence.BeginDraw();
    }

  
 
    
//.................................................................................................................................
//..................................................................................................................................
    // ！！！开枪核心功能！！！
    private void ProcessShot(bool targetSelf, string shooter,
        bool? enemyTargetSelfOverride = null, bool forcedByContractOverride = false)
    {        // 开枪就等于放弃还没选完的打火机（不然回调会挂到下一回合）
        float screenRecoveryDelay = 0f;
        bool enemySelfShot = false;
        CancelPeekPicks();
        OnCloseExchange();   // 开枪时把兑换框也关掉（兜底）

        //从“开枪者自己的弹匣”里按顺序扣一发
        Magazine mag = (shooter == "玩家") ? playerMag : enemyMag;
        int enemyRemainingBefore = enemyMag.Remaining;
        int enemyLiveBefore = enemyMag.RemainingLive;
        bool isLive = mag.Fire();
        if (shotAudio != null) shotAudio.PlayShot(isLive);

        // 玩家这一枪打出去后，契约的"只能打自己"效果消失
        if (shooter == "玩家" && playerSuppressNext) playerSuppressNext = false;

        // 每开一枪都记一条日志：第几发、实弹还是空弹、还剩几发
        Debug.Log(shooter + "第 " + mag.Index + " 发: " + (isLive ? "实弹" : "空弹") + "，弹匣剩 " + mag.Remaining + " 发");

        if (shooter == "玩家") // 玩家开枪
        {
            if (hitFeedback != null && targetSelf)
            {
                hitFeedback.PlayShotImpact(isLive, true);
                screenRecoveryDelay = ShotScreenRecoveryDelay(isLive);
            }
            if (targetSelf) // 打自己
            {
                if (isLive)
                {
                    int d = Damage(true, bulletDamage);
                    logText.text = "你朝自己开枪：实弹！扣" + d + "血。" + (d < bulletDamage ? "（怀表挡下 " + (bulletDamage - d) + "）" : "");
                }
                else { logText.text = "你朝自己开枪：空弹。"; GainChip(true); }   // 空弹落自己身上 —— 玩家 +1
            }
            else // 打对方
            {
                if (isLive)
                {
                    int d = Damage(false, bulletDamage);
                    logText.text = "你朝对方开枪：实弹！扣" + d + "血。" + (d < bulletDamage ? "（对手的怀表挡下 " + (bulletDamage - d) + "）" : "");
                }
                else { logText.text = "你朝对方开枪：空弹。"; GainChip(false); }   // 空弹落对手身上 —— 对手筹码 +1
            }
        }
        else // AI开枪
        {
            bool aiTargetSelf;
            bool forcedByContract = forcedByContractOverride;
            if (enemyTargetSelfOverride.HasValue)
            {
                aiTargetSelf = enemyTargetSelfOverride.Value;
            }
            else
            {
                aiTargetSelf = EnemyAI.DecideSelf(enemyKnowsNext, enemyNextLive, enemyHealth, playerHealth,
                                                    enemyRemainingBefore, enemyLiveBefore);   // AI 目标决策
                // 契约：对手这一枪只能打自己
                if (suppressNext)
                {
                    aiTargetSelf = true;
                    forcedByContract = true;
                    suppressNext = false;
                    Debug.Log("[契约] 对手被迫打自己");
                }
            }
            enemySelfShot = aiTargetSelf;

            if (hitFeedback != null && !aiTargetSelf)
            {
                hitFeedback.PlayShotImpact(isLive, true);
                screenRecoveryDelay = ShotScreenRecoveryDelay(isLive);
            }

            if (aiTargetSelf)
            {
                if (isLive)
                {
                    int d = Damage(false, bulletDamage);
                    logText.text = (forcedByContract ? "契约生效：" : "") + "对手朝自己开枪：实弹！扣" + d + "血。" + (d < bulletDamage ? "（它自己的怀表挡下 " + (bulletDamage - d) + "）" : "");
                }
                else { logText.text = (forcedByContract ? "契约生效：" : "") + "对手朝自己开枪：空弹。"; GainChip(false); }   // 空弹落对手身上 —— 对手 +1
            }
            else
            {
                if (isLive)
                {
                    int d = Damage(true, bulletDamage);
                    logText.text = "对手朝你开枪：实弹！扣" + d + "血。" + (d < bulletDamage ? "（怀表挡下 " + (bulletDamage - d) + "）" : "");
                }
                else { logText.text = "对手朝你开枪：空弹。"; GainChip(true); }   // 空弹落玩家身上 —— 玩家筹码 +1
            }

            enemyKnowsNext = false;   // 这一发打出去了
        }

        UpdateUI(); // 刷新UI显示最新血量

        // 检查游戏是否结束：死在谁身上，Console 都会留一条
        if (CheckDeath(enemySelfShot)) return; // 退出函数，不再执行下方的切换回合

        // 两把弹匣都空了，这一局就打完了，不再换手
        if (playerMag.IsEmpty && enemyMag.IsEmpty)
        {
            isGameOver = true;
            ending = Ending.BothEmpty;
            logText.text += " 双方弹匣都已空，本局结束。";
            Debug.Log("双方弹匣都已空，本局结束。");
            if (victorySequence == null)
            {
                victorySequence = GetComponent<VictorySequence>();
                if (victorySequence == null) victorySequence = gameObject.AddComponent<VictorySequence>();
            }
            StartCoroutine(BeginDrawAfterResultHold(screenRecoveryDelay));
            return;
        }

        // 抢声后的结果先留在屏幕中心：有闪屏时等屏幕快恢复，再让结果字幕保持
        // 2.5 秒（SwitchTo... 开头的等待）才真正进入下一回合。
        StartCoroutine(SwitchTurnAfterScreen(shooter, screenRecoveryDelay));
    }

    private float ShotScreenRecoveryDelay(bool isLive)
    {
        if (hitFeedback == null) return 0f;
        float hold = isLive ? hitFeedback.redHoldSeconds : hitFeedback.whiteHoldSeconds;
        return Mathf.Max(0f, hold + hitFeedback.fadeSeconds - 0.25f);
    }

    IEnumerator SwitchTurnAfterScreen(string shooter, float screenDelay)
    {
        if (screenDelay > 0f) yield return new WaitForSecondsRealtime(screenDelay);
        if (shooter == "玩家") StartCoroutine(SwitchToEnemyTurn());
        else StartCoroutine(SwitchToPlayerTurn());
    }
//......................................................................................................................................

 // 【协程】
    IEnumerator SwitchToEnemyTurn()
    {
        ResetPressure();      // 玩家回合结束，锉刀失效（对手那一枪还是 2）
        yield return new WaitForSecondsRealtime(2.5f); // 上一发结果在屏幕中心保持2.5秒

        logText.color = new Color32(177, 154, 198, 255); // 恶魔回合的全部日志统一淡紫
        logText.text = "对手的回合...";

        // AI 开始行动：AP+1、摸牌、出牌、买窥
        BeginEnemyTurn();

        // 恶魔每做一个动作前，先留出 1~2.2 秒的安静拍子
        while (true)
        {
            yield return EnemyActionBeat();
            if (!EnemyTryOneAction()) break;
            // 这一句行动字幕必须完整保留2.5秒，之后才开始下一步思考
            yield return new WaitForSecondsRealtime(2.5f);
        }

        // 先把目标定下来，字幕提示 1.3 秒后才真正开枪/出特效与音效
        bool enemyDestinationSelf = EnemyAI.DecideSelf(enemyKnowsNext, enemyNextLive, enemyHealth, playerHealth,
            enemyMag.Remaining, enemyMag.RemainingLive);
        bool forcedByContract = false;
        if (suppressNext)
        {
            enemyDestinationSelf = true;
            forcedByContract = true;
            suppressNext = false;
            Debug.Log("[契约] 对手被迫打自己");
        }
        logText.text = enemyDestinationSelf ? "恶魔决定向自己开枪。" : "恶魔决定向你开枪。";
        yield return new WaitForSecondsRealtime(1.3f);
        ProcessShot(false, "对手", enemyDestinationSelf, forcedByContract);
    }

    IEnumerator EnemyActionBeat()
    {
        yield return new WaitForSecondsRealtime(Random.Range(1f, 2.2f));
    }

    IEnumerator SwitchToPlayerTurn()
    {
        ResetPressure();   // AI 的锉刀也只在它的回合有效
        yield return new WaitForSecondsRealtime(2.5f); // 上一发结果在屏幕中心保持2.5秒
        logText.color = new Color32(230, 225, 210, 255);
        logText.text = "";
        yield return PlayTurnSubtitle();
        isPlayerTurn = true; // 激活按键，此时按下按键会有反应了（此时无其他核心游戏进程代码运行）
        BeginTurn();         // 回合开始的核心功能，摸牌，AP+1（提示文字也由它写）
        //等待按按键触发代码执行
    }

    IEnumerator PlayTurnSubtitle()
    {
        if (turnSubtitleText == null)
        {
            yield return new WaitForSecondsRealtime(1.5f);
            yield break;
        }

        const string message = "到你的回合";
        turnSubtitleText.text = "";
        turnSubtitleText.gameObject.SetActive(true);
        for (int i = 0; i < message.Length; i++)
        {
            turnSubtitleText.text = message.Substring(0, i + 1);
            yield return new WaitForSecondsRealtime(0.09f);
        }
        yield return new WaitForSecondsRealtime(1.5f);
        turnSubtitleText.text = "";
        turnSubtitleText.gameObject.SetActive(false);
    }
    //...............................................................................................................................
    //................................................................................................................................


    //回合开始的核心功能：摸牌(Deck)和AP+1
    private void BeginTurn()
    {
        turnPhase = TurnPhase.Decision;
        // 怀表：对手上次开枪后仍未触发，到你下回合开始全部失效
        if (playerShieldCharges > 0)
        {
            Debug.Log("[怀表] 未在对手上次开枪时触发，" + playerShieldCharges + " 层全部失效");
            playerShieldCharges = 0;
        }

        ap = Mathf.Min(ap + 1, apMax);   //封顶 3
        apBoughtThisTurn = false;        // 新回合，买 AP 的次数重新算
        cardBoughtThisTurn = false;      // 回合重置：还能买 1 张手牌
        playerSuppressUsedThisTurn = false; // 契约每回合最多一次，新回合重置
        deck.BeginTurn(hand.Contains(ItemType.Peek)); // 更新打火机 5 回合保底计数
      
        
        // 每回合摸 2 张，但手上到 4 张就停
        for (int i = 0; i < 2; i++)
        {
            if (hand.Count >= handMax) break;   // 先检查，再摸
            hand.Add(deck.Draw());
        }
        handUI.ClearSelection();   // 新回合先清掉上次的选中
        handUI.Refresh(hand);      // 更新卡槽UI,有牌显示、没牌隐藏
        UpdateUI();
        // 被 AI 的契约锁住时，提示玩家下次开枪只能朝向自己（方案 A：点"打对方"会被挡）
        logText.text = playerSuppressNext ? "契约生效：强制你下次朝向自己开枪。" : "你的回合，请选择。";
    }

//.................................................................................................
    // 出牌：有选中 + AP≥1 --  花 1 AP，牌离开手牌
    public void OnPlayCard()
    {
        if (isGameOver) return;
        if (!isPlayerTurn) return;
        if (turnPhase != TurnPhase.Decision) { logText.text = "开枪阶段不能使用手牌。"; return; }
        if (IsPeeking) { logText.text = "先选一格。"; return; }   // 打火机没选完，锁住其他入口
        if (exchangeOpen) { logText.text = "先关闭兑换框。"; return; }       // 兑换框开着时锁住

        int slot = handUI.SelectedSlot;              // 读取选中了第几张
        if (slot < 0 || slot >= hand.Count) { logText.text = "先选一张牌。"; handUI.ClearSelection(); return; }
        if (ap < 1) { logText.text = "AP 不够，打不出去。"; return; }

        ItemType used = hand[slot];

        // 没有可照亮的格子就禁止打出打火机（不扣 AP、不扣牌）
        if (used == ItemType.Peek && !HasPeekTarget())
        {
            logText.text = "没有可以照亮的格子了。";
            return;
        }

        // 契约整局不限次数，但每回合最多 1 次
        if (used == ItemType.Suppress && playerSuppressUsedThisTurn)
        {
            logText.text = "契约每回合只能用一次。";
            return;
        }

        ap -= 1;
        hand.RemoveAt(slot);                         // 这张牌离开手牌（在列表中删除它）
        handUI.ClearSelection();//恢复未选中状态
        handUI.Refresh(hand);                        // 手牌变了，界面跟着刷
        UpdateUI();
        
        // 按技能牌的种类选择效果
        switch (used)
        {
            case ItemType.Peek:
                BeginPeek();
                break;

            case ItemType.Pressure:
                UsePressure();
                break;

            case ItemType.Shield:
                UseShield();
                break;

            case ItemType.Pawn:
                UsePawn();
                break;

            case ItemType.Suppress:
                UseSuppress();
                break;

            case ItemType.Apple:
                UseApple();
                break;

            default:
                logText.text = "打出 " + ItemInfo.Name(used);
                break;
        }
        Debug.Log("[出牌] " + ItemInfo.Name(used) + "，剩 AP=" + ap + "，手牌剩 " + hand.Count);
    }
    //...................................................................................
    
    // 技能牌效果模块放在 GameManager.Items.cs（partial class）
    //*********************************************************************************************
    // 筹码 

    // 空弹落到谁身上，谁 +1 筹码
    private void GainChip(bool forPlayer)
    {
        if (forPlayer) playerChips++;
        else enemyChips++;

        Debug.Log("[筹码] " + (forPlayer ? "玩家" : "对手") + " +1 → 玩家 " + playerChips + " / 对手 " + enemyChips);
        UpdateUI();
    }

    // 还有没有"可以照亮"的格子：没打出过、也没被照亮过
    private bool HasPeekTarget(Magazine mag, bool[] flags)
    {
        if (mag == null || flags == null) return false;
        for (int i = mag.Index; i < mag.Capacity; i++)
        {
            if (i < flags.Length && !flags[i]) return true;
        }
        return false;
    }

    private bool HasPeekTarget()
    {
        return HasPeekTarget(playerMag, revealed) || HasPeekTarget(enemyMag, enemyRevealed);
    }

    public bool IsPeeking
    {
        get
        {
            return (magazineUI != null && magazineUI.IsPicking)
                || (enemyMagazineUI != null && enemyMagazineUI.IsPicking);
        }
    }

    private void CancelPeekPicks()
    {
        if (magazineUI != null) magazineUI.CancelPick();
        if (enemyMagazineUI != null) enemyMagazineUI.CancelPick();
    }

    // 「开枪选择 / 取消」切换：进入开枪阶段前锁定手牌和兑换
    public void OnShootSelectToggle()
    {
        if (isGameOver || !isPlayerTurn) return;
        if (IsPeeking) { logText.text = "先选一格。"; return; }
        if (exchangeOpen) { logText.text = "先关闭兑换框。"; return; }

        if (turnPhase == TurnPhase.Decision)
        {
            turnPhase = TurnPhase.Shooting;
            handUI.ClearSelection();
            UpdateUI();
            logText.text = "开枪后你的回合结束";
            return;
        }

        turnPhase = TurnPhase.Decision;
        UpdateUI();
        logText.text = "已取消开枪，回到决策阶段。";
    }

    // 点「筹码兑换」：开 / 关兑换框
    public void OnToggleExchange()
    {
        if (isGameOver) return;
        if (!isPlayerTurn) { logText.text = "不是你的回合。"; return; }
        if (turnPhase != TurnPhase.Decision) { logText.text = "当前阶段不能兑换。"; return; }
        if (IsPeeking) { logText.text = "先选一格。"; return; }

        exchangeOpen = !exchangeOpen;
        if (exchangeOpen)
        {
            exchangePanel.SetActive(true);
            exHintText.text = "";      // 打开时清掉上次留下的提示
            UpdateUI();
        }
        else
        {
            exchangePanel.SetActive(false);
        }
    }

    // 关闭兑换框
    public void OnCloseExchange()
    {
        exchangeOpen = false;
        if (exchangePanel != null) exchangePanel.SetActive(false);
    }

    // 1 筹码 -- +1 AP（每回合只能买 1 次）
    public void OnBuyAP()
    {
        if (isGameOver || !isPlayerTurn) return;
        if (turnPhase != TurnPhase.Decision) return;

        if (apBoughtThisTurn)
        {
            exHintText.text = "";
            ShowCenterWarning("本回合已经兑换过 AP 了。");
            return;
        }
        if (playerChips < 1) { exHintText.text = "筹码不够。"; return; }
        if (ap >= apMax) { exHintText.text = "AP 已经满了。"; return; }

        playerChips -= 1;
        ap += 1;
        apBoughtThisTurn = true;
        UpdateUI();
        exHintText.text = "已兑换 1 AP。";
        Debug.Log("[筹码] 买AP，剩 " + playerChips + "，AP=" + ap);
    }

    // 打火机购入后进入手牌；打出时才发起选格。
    public void OnBuyPeek() { BuyCard(ItemType.Peek); }

    // ==================== 筹码购入一张手牌（不占 AP；每回合限购 1 张） ====================

    // 六种手牌的购入按钮
    public void OnBuyShield()   { BuyCard(ItemType.Shield); }
    public void OnBuyPressure() { BuyCard(ItemType.Pressure); }
    public void OnBuyPawn()     { BuyCard(ItemType.Pawn); }
    public void OnBuySuppress() { BuyCard(ItemType.Suppress); }
    public void OnBuyApple()    { BuyCard(ItemType.Apple); }

    // 筹码购入一张牌：只是加入手牌，不立刻打出；手牌槽满时显示“手牌槽已满”。
    private void BuyCard(ItemType type)
    {
        if (isGameOver || !isPlayerTurn) return;
        if (!exchangeOpen) return;
        if (turnPhase != TurnPhase.Decision) return;

        if (hand.Count >= handMax)
        {
            exHintText.text = "";
            ShowCenterWarning("手牌槽已满");
            return;
        }
        if (cardBoughtThisTurn)
        {
            exHintText.text = "";
            ShowCenterWarning("本回合已经购买过手牌了。");
            return;
        }
        int cost = ItemInfo.PurchaseCost(type);
        if (playerChips < cost) { exHintText.text = "筹码不够（要 " + cost + " 枚）。"; return; }

        playerChips -= cost;
        cardBoughtThisTurn = true;
        hand.Add(type);
        if (handUI != null)
        {
            handUI.ClearSelection();
            handUI.Refresh(hand);
        }
        UpdateUI();
        logText.text = "购入 " + ItemInfo.Name(type) + "，已加入手牌。";
        Debug.Log("[筹码] 购入手牌：" + ItemInfo.Name(type) + "，剩 " + playerChips
            + "，手牌 " + hand.Count + "/" + handMax);
        OnCloseExchange();
    }

//******************************************************************************************

    // 弃牌：花费0 AP
    //Remove(）删掉列表对应元素并向前补齐
    public void OnDiscardCard()
    {
        if (isGameOver) return;
        if (!isPlayerTurn) return;
        if (turnPhase != TurnPhase.Decision) { logText.text = "开枪阶段不能弃牌。"; return; }
        if (IsPeeking) { logText.text = "先选一格。"; return; }   // 打火机没选完，锁住其他入口
        if (exchangeOpen) { logText.text = "先关闭兑换框。"; return; }       // 兑换框开着时锁住

        int slot = handUI.SelectedSlot;
        if (slot < 0 || slot >= hand.Count) { logText.text = "先选一张牌。"; handUI.ClearSelection(); return; }

        ItemType gone = hand[slot];
        hand.RemoveAt(slot);//删牌
        handUI.ClearSelection();//恢复未选中
        handUI.Refresh(hand);//更新卡槽UI
        logText.text = "弃掉 " + ItemInfo.Name(gone);
        Debug.Log("[弃牌] " + ItemInfo.Name(gone) + "，手牌剩 " + hand.Count);
    }


    //用于更新玩家可见的文本
    void UpdateUI()
    {
        magazineUI.Refresh(playerMag, revealed);   // 自己的弹匣 13 格
        if (enemyMagazineUI != null) enemyMagazineUI.Refresh(enemyMag, enemyRevealed); // 对手弹匣
        exChipsText.text = playerChips.ToString(); //  兑换框右上角的「持有筹码」数值
        if (pixelHUD != null) pixelHUD.Refresh();
    }

    // BGM 阶段：按较低一方血量和双方剩余实弹数量综合判定。
    public int CurrentDuelPhase
    {
        get
        {
            if (playerMag == null || enemyMag == null) return 1;
            int remainingLive =
                playerMag.RemainingLive + enemyMag.RemainingLive;
            return DuelPhaseRule.Resolve(playerHealth, enemyHealth, remainingLive);
        }
    }

    public bool IsGameOver { get { return isGameOver; } }
    public bool IsVictory { get { return isGameOver && ending == Ending.EnemyDead; } }
    public bool IsDraw { get { return isGameOver && ending == Ending.BothEmpty; } }

    //  HUD 读取用的只读状态
    public int PlayerHealthValue { get { return playerHealth; } }
    public int EnemyHealthValue { get { return enemyHealth; } }
    public int PlayerApValue { get { return ap; } }
    public int PlayerApMaxValue { get { return apMax; } }
    public int PlayerChipsValue { get { return playerChips; } }
    public int EnemyChipsValue { get { return enemyChips; } }
    public bool IsPlayerTurnValue { get { return isPlayerTurn; } }
    public bool IsDecisionPhase { get { return turnPhase == TurnPhase.Decision; } }
    public bool IsShootingPhase { get { return turnPhase == TurnPhase.Shooting; } }
    public bool IsExchangeOpen { get { return exchangeOpen; } }
    public bool ApBoughtThisTurnValue { get { return apBoughtThisTurn; } }
    public bool CardBoughtThisTurnValue { get { return cardBoughtThisTurn; } }
}
