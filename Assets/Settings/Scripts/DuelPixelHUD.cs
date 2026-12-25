using UnityEngine;
using UnityEngine.UI;

// 对赌像素 HUD 的刷新入口，GameManager.UpdateUI 每次状态变化都会调用 Refresh
// 只读 GameManager 的公开状态，负责血点、AP、筹码、阶段文字和可操作按钮的显示与隐藏
public class DuelPixelHUD : MonoBehaviour
{
    public GameManager gameManager;

    [Header("血点 / AP")]
    public Image[] playerHealthPips;
    public Image[] enemyHealthPips;
    public Image[] apDiamonds;
    public Sprite pipFull;
    public Sprite pipEmpty;
    public Sprite apFull;
    public Sprite apEmpty;
    public Color playerHealthColor = new Color(0.95f, 0.82f, 0.62f, 1f);
    public Color enemyHealthColor = new Color(0.60f, 0.48f, 0.72f, 1f);
    public Color emptyPipColor = new Color(0.33f, 0.42f, 0.51f, 0.9f);
    public Color apColor = new Color(0.95f, 0.80f, 0.55f, 1f);
    public Color apEmptyColor = new Color(0.31f, 0.39f, 0.47f, 0.9f);

    [Header("文本")]
    public Text phaseText;
    public Text apValueText;
    public Text chipsValueText;
    public Text exchangeApValueText;
    public Text apUsedText;
    public Text effectUsedText;

    [Header("阶段与输入锁")]
    public GameObject shootingGroup;
    public CanvasGroup cardsArea;
    public Button exchangeButton;
    public Button shootSelectButton;
    public Text shootSelectLabel;

    void Start()
    {
        // ArkPixel 是像素字体，在非 16:9 或缩放的 Game 视图里
        // 动态字体图集会被双线性采样而发灰
        // 所以强制所有 Text 使用 Point 采样，包括隐藏的弹窗页
        Font.textureRebuilt += OnFontTextureRebuilt;
        foreach (Text t in FindObjectsOfType<Text>(true))
            MakeFontCrisp(t.font);
    }

    void OnDestroy()
    {
        Font.textureRebuilt -= OnFontTextureRebuilt;
    }

    void OnFontTextureRebuilt(Font font)
    {
        MakeFontCrisp(font);
    }

    static void MakeFontCrisp(Font font)
    {
        if (font == null || font.material == null) return;
        Texture tex = font.material.mainTexture;
        if (tex != null) tex.filterMode = FilterMode.Point;
    }

    void Update()
    {
        // 普通兑换框可用 ESC 关闭；打火机强制选格时 IsExchangeOpen 为 false，不会误关
        if (gameManager != null && gameManager.IsExchangeOpen && Input.GetKeyDown(KeyCode.Escape))
            gameManager.OnCloseExchange();
    }

    public void Refresh()
    {
        if (gameManager == null) return;

        // 先画数值和图标，再根据阶段切换控件
        int playerHp = Mathf.Max(0, gameManager.PlayerHealthValue);
        int enemyHp = Mathf.Max(0, gameManager.EnemyHealthValue);
        RefreshPips(playerHealthPips, playerHp, playerHealthColor);
        RefreshPips(enemyHealthPips, enemyHp, enemyHealthColor);

        int ap = gameManager.PlayerApValue;
        int apMax = gameManager.PlayerApMaxValue;
        if (apDiamonds != null)
        {
            for (int i = 0; i < apDiamonds.Length; i++)
            {
                if (apDiamonds[i] == null) continue;
                bool full = i < ap;
                apDiamonds[i].sprite = full ? apFull : apEmpty;
                apDiamonds[i].color = full ? apColor : apEmptyColor;
            }
        }
        if (apValueText != null) apValueText.text = ap + " / " + apMax;
        if (exchangeApValueText != null) exchangeApValueText.text = ap + " / " + apMax;
        if (chipsValueText != null) chipsValueText.text = gameManager.PlayerChipsValue.ToString();
        if (apUsedText != null) apUsedText.text = "本回合剩余兑换次数：" + (gameManager.ApBoughtThisTurnValue ? "0" : "1");
        if (effectUsedText != null) effectUsedText.text = "本回合剩余购买次数：" + (gameManager.CardBoughtThisTurnValue ? "0" : "1");

        bool isTurn = gameManager.IsPlayerTurnValue && !gameManager.IsGameOver;
        bool peeking = gameManager.IsPeeking;
        bool decision = isTurn && gameManager.IsDecisionPhase && !peeking;
        bool shooting = isTurn && gameManager.IsShootingPhase;

        // 开枪组只在开枪阶段出现
        if (shootingGroup != null) shootingGroup.SetActive(shooting);

        if (cardsArea != null)
        {
            cardsArea.interactable = decision;
            cardsArea.blocksRaycasts = decision;
            cardsArea.alpha = isTurn ? 1f : 0.58f;
        }
        if (exchangeButton != null) exchangeButton.interactable = decision;
        if (shootSelectButton != null)
        {
            shootSelectButton.gameObject.SetActive(isTurn);
            shootSelectButton.interactable = (decision || shooting) && !peeking;
            // 同一个按钮在决策阶段是「开枪选择」，在开枪阶段是「取消」
            if (shootSelectLabel != null) shootSelectLabel.text = shooting ? "取消" : "开枪选择";
        }

        if (phaseText != null)
        {
            if (gameManager.IsGameOver) phaseText.text = "本局结束";
            else if (peeking) phaseText.text = "选格中  ·  点击任意未知子弹";
            else if (!gameManager.IsPlayerTurnValue) phaseText.text = "恶魔行动中";
            else if (gameManager.IsShootingPhase) phaseText.text = "开枪阶段  ·  你的回合";
            else phaseText.text = "决策阶段  ·  你的回合";
        }
    }

    private void RefreshPips(Image[] pips, int value, Color fullColor)
    {
        if (pips == null) return;
        for (int i = 0; i < pips.Length; i++)
        {
            if (pips[i] == null) continue;
            bool full = i < value;
            pips[i].sprite = full ? pipFull : pipEmpty;
            pips[i].color = full ? fullColor : emptyPipColor;
        }
    }
}
