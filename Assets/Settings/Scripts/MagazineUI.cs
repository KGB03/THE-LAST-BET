using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

// 绘制一局弹匣：左右展开的13行像素列表，并接收打火机选格点击
public class MagazineUI : MonoBehaviour
{
    [Header("展开列表")]
    public Image[] bulletImages;                // 每行横向子弹图
    public Text[] typeTexts;                    // 未知 / 空弹 / 实弹 / 已打出
    public Outline[] typeOutlines;              // 已打出的黑字描边
    public Text[] nextTags;                     // 每行的“待激发”
    public GameObject[] nextHighlights;         // 每行的下一发高亮背景
    public Sprite spriteUnknown;
    public Sprite spriteLive;
    public Sprite spriteBlank;
    public Sprite spritePlayed;

    private Button[] slots;

    private Magazine lastMag;
    private bool[] lastRevealed;

    private bool picking;
    private Action<int> onPick;

    void Awake()
    {
        List<Button> found = new List<Button>(GetComponentsInChildren<Button>(true));
        found.Sort((a, b) =>
        {
            float ay = a.GetComponent<RectTransform>().anchoredPosition.y;
            float by = b.GetComponent<RectTransform>().anchoredPosition.y;
            return by.CompareTo(ay);
        });
        slots = found.ToArray();

        for (int i = 0; i < slots.Length; i++)
        {
            int idx = i;
            slots[i].onClick.AddListener(() => OnSlotClicked(idx));
        }

        if (lastMag != null) Refresh(lastMag, lastRevealed);
    }

    // 弹匣状态一变就调：开枪后、照亮后、换回合时
    public void Refresh(Magazine mag, bool[] revealed)
    {
        lastMag = mag;
        lastRevealed = revealed;

        RefreshPixelRows(mag, revealed);
    }

    // 13 行子弹 + 中文状态文字
    private void RefreshPixelRows(Magazine mag, bool[] revealed)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            Image bullet = (i < bulletImages.Length) ? bulletImages[i] : null;
            Text typeText = (typeTexts != null && i < typeTexts.Length) ? typeTexts[i] : null;
            Outline outline = (typeOutlines != null && i < typeOutlines.Length) ? typeOutlines[i] : null;
            Text nextTag = (nextTags != null && i < nextTags.Length) ? nextTags[i] : null;
            GameObject nextHighlight = (nextHighlights != null && i < nextHighlights.Length) ? nextHighlights[i] : null;

            if (mag == null || i >= mag.Capacity)
            {
                if (bullet != null) bullet.enabled = false;
                if (typeText != null) typeText.text = "";
                if (nextTag != null) nextTag.gameObject.SetActive(false);
                if (nextHighlight != null) nextHighlight.SetActive(false);
                continue;
            }

            bool played = i < mag.Index;
            bool known = revealed != null && i < revealed.Length && revealed[i];
            bool live = known && !played && mag.PeekAt(i);
            bool isNext = i == mag.Index && !mag.IsEmpty;

            Sprite sprite;
            string stateText;
            Color textColor;
            if (played)
            {
                sprite = spritePlayed;
                stateText = "已打出";
                textColor = Color.black;
            }
            else if (known)
            {
                sprite = live ? spriteLive : spriteBlank;
                stateText = live ? "实弹" : "空弹";
                textColor = live ? new Color(0.87f, 0.26f, 0.23f, 1f) : Color.white;
            }
            else
            {
                sprite = spriteUnknown;
                stateText = "未知";
                textColor = new Color(0.56f, 0.57f, 0.60f, 1f);
            }

            if (bullet != null)
            {
                bullet.sprite = sprite;
                bullet.enabled = true;
            }
            if (typeText != null)
            {
                typeText.text = stateText;
                typeText.color = textColor;
            }
            if (outline != null) outline.enabled = played;
            if (nextTag != null) nextTag.gameObject.SetActive(isNext);
            if (nextHighlight != null) nextHighlight.SetActive(isNext);
        }
    }

    // 进入选格模式：回调会在玩家点完格子后收到"第几格"
    public void BeginPick(Action<int> callback)
    {
        onPick = callback;
        picking = true;
        Refresh(lastMag, lastRevealed);
    }

    // 结束选格（选了、或放弃了）
    public void CancelPick()
    {
        if (!picking) return;
        picking = false;
        onPick = null;
        Refresh(lastMag, lastRevealed);
    }

    public bool IsPicking { get { return picking; } }

    private void OnSlotClicked(int i)
    {
        if (!picking) return;

        picking = false;
        Action<int> cb = onPick;
        onPick = null;
        Refresh(lastMag, lastRevealed);

        if (cb != null)
            cb(i);
    }
}
