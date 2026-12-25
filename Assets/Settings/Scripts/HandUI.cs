using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 4个卡牌槽的对应显示功能模块（手牌上限 = cardButtons.Length = 4）
public class HandUI : MonoBehaviour
{
    [Header("手牌槽")]
    public Button[] cardButtons = new Button[4];

    [Header("像素手牌美术")]
    public Image[] cardArts;
    public Text[] cardTitleTexts;
    public Text[] cardEffectTexts;
    public GameObject[] selectedFrames;
    public Sprite[] cardSprites; // 顺序与 ItemType 枚举一致: Peek, Shield, Pressure, Pawn, Apple, Suppress
    public Text handCountText;

    [Header("选中后出现的使用/丢弃按钮")]
    public GameObject cardActionRoot;
    public GameManager gameManager;

    // Refresh 传进来的那份手牌
    private List<ItemType> handRef;
    private int selectedSlot = -1;
    private Vector2[] baseCardPositions;

    public int SelectedSlot { get { return selectedSlot; } }

    void Awake()
    {
        if (cardButtons != null)
        {
            baseCardPositions = new Vector2[cardButtons.Length];
            for (int i = 0; i < cardButtons.Length; i++)
            {
                if (cardButtons[i] != null)
                    baseCardPositions[i] = cardButtons[i].GetComponent<RectTransform>().anchoredPosition;
            }
        }
        if (cardActionRoot != null) cardActionRoot.SetActive(false);
    }

    // 手牌一变就调用：有牌就显示，选中的上浮并加暖铜框
    public void Refresh(List<ItemType> hand)
    {
        handRef = hand;
        if (cardButtons == null) return;

        for (int i = 0; i < cardButtons.Length; i++)
        {
            bool hasCard = hand != null && i < hand.Count;
            if (cardButtons[i] != null) cardButtons[i].gameObject.SetActive(hasCard);
            if (!hasCard) continue;

            ItemType type = hand[i];

            if (cardArts != null && i < cardArts.Length && cardArts[i] != null)
            {
                if (cardSprites != null && (int)type < cardSprites.Length && cardSprites[(int)type] != null)
                    cardArts[i].sprite = cardSprites[(int)type];
                cardArts[i].enabled = true;
            }

            if (cardTitleTexts != null && i < cardTitleTexts.Length && cardTitleTexts[i] != null)
                cardTitleTexts[i].text = ItemInfo.Name(type);

            if (cardEffectTexts != null && i < cardEffectTexts.Length && cardEffectTexts[i] != null)
            {
                // 当前卡面只在卡图下方印 AP 消耗
                cardEffectTexts[i].text = "1 AP";
                cardEffectTexts[i].fontSize = 18;
                cardEffectTexts[i].lineSpacing = 1f;
            }

            bool picked = (i == selectedSlot);
            if (baseCardPositions != null && i < baseCardPositions.Length && cardButtons[i] != null)
            {
                Vector2 pos = baseCardPositions[i];
                pos.y += picked ? 48f : 0f;
                cardButtons[i].GetComponent<RectTransform>().anchoredPosition = pos;
            }

            if (selectedFrames != null && i < selectedFrames.Length && selectedFrames[i] != null)
                selectedFrames[i].SetActive(picked);
        }

        if (handCountText != null)
        {
            int count = hand != null ? hand.Count : 0;
            handCountText.text = "手牌" + count + "/" + cardButtons.Length;
            handCountText.color = new Color(0.92f, 0.91f, 0.87f, 0.96f);
        }

        UpdateActionButtons();
    }

    // 出牌 / 弃牌 / 换回合之后，在 GameManager 调用，恢复未选中状态
    public void ClearSelection()
    {
        if (selectedSlot == -1)
        {
            UpdateActionButtons();
            return;
        }
        selectedSlot = -1;
        UpdateActionButtons();
        if (handRef != null) Refresh(handRef);
    }

    private void UpdateActionButtons()
    {
        bool picked = selectedSlot >= 0 && handRef != null && selectedSlot < handRef.Count && selectedSlot < cardButtons.Length;
        if (cardActionRoot != null)
        {
            cardActionRoot.SetActive(picked);
            if (picked && cardButtons[selectedSlot] != null)
            {
                RectTransform actionRt = cardActionRoot.GetComponent<RectTransform>();
                if (actionRt != null)
                {
                    actionRt.SetAsLastSibling();
                    // 固定槽位位于屏幕中下方，与开枪目标在同一位置
                    actionRt.anchoredPosition = new Vector2(760f, -654f);
                }
            }
        }
    }

    // 点同一张第二次取消选中
    private void Select(int slot)
    {
        if (handRef == null || slot < 0 || slot >= handRef.Count) return;
        selectedSlot = (selectedSlot == slot) ? -1 : slot;
        Refresh(handRef);
        if (gameManager != null && gameManager.logText != null)
        {
            if (selectedSlot >= 0)
            {
                ItemType type = handRef[selectedSlot];
                gameManager.logText.text = ItemInfo.Name(type) + "：" + ItemInfo.Effect(type);
            }
            else
            {
                gameManager.logText.text = "你的回合，请选择。";
            }
        }
    }

    public void SelectCard0() { Select(0); }
    public void SelectCard1() { Select(1); }
    public void SelectCard2() { Select(2); }
    public void SelectCard3() { Select(3); }
}
