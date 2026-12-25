using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 剧情后的过场引导
// 先放 6 秒雨声，DuelMusicController 会在前 4 秒推高雨声，2.5 秒音乐后
// 进入 4 秒无 HUD 的中央揭示，再淡入 HUD 2 秒，最后逐条显示规则
public class DuelIntroSequence : MonoBehaviour
{
    [Header("Overlay")]
    public Image fadeCurtain;
    public CanvasGroup ruleLayer;
    public Text headerText;
    public Text indexText;
    public Text ruleText;
    public Text hintText;

    [Header("Timing")]
    public float rainLeadSeconds = 6f;
    public float musicLeadSeconds = 2.5f;
    public float fadeInSeconds = 4f;
    public float hudFadeInSeconds = 2f;
    public float retryHudFadeInSeconds = 3f;
    public float ruleHoldSeconds = 0f; // 0 或负数表示一直等待点击
    public float typeSecondsPerCharacter = 0.107143f; // 0.128571 秒每字按 1.2 倍速换算就是 0.107143 秒

    [Header("Typewriter sound")]
    public AudioClip[] keyClips;
    public float keyVolume = 0.42f;

    [Header("规则（一条一条打字，不写每张手牌的具体效果）")]
    public string[] rules =
    {
        "「雨还没停。既然坐到了这张桌前，就先听清这里的规矩。」",
        "「每回合开始，你会补回一点行动点——最多三点——再摸两张牌。手牌最多握四张。」",
        "「决策阶段里，用行动点出牌、弃牌，或用筹码购入一张手牌。做完这些，再决定要不要开枪。」",
        "「点下『开枪选择』，枪口只能朝向一个人：你自己，或者桌对面的恶魔。扣下扳机，你的回合就到此为止。」",
        "「双方各有九点生命。十三发弹匣里藏着四发实弹；实弹会夺走生命，空弹会变成筹码。谁的命先见底，谁就留在这片雨里。」",
        "「筹码能换行动点，也能购入一张手牌——每回合各限一次，手牌槽满时不能购买。左右两侧的弹匣都替你摊开了；金边亮起的地方，就是下一发要击发的子弹。」",
        "「如果你不记得规则了，点击右上角那个 i 图标查看。」"
    };

    private bool acceptAdvance;
    private bool advanceRequested;
    private GameManager gameManager;
    private AudioSource keyAudio;
    private int keyCounter;
    private int nextKeyAt = 1;
    private RawImage centerRevealMask;
    private Texture2D centerRevealMaskTexture;
    private readonly List<IntroHudEntry> introHudEntries = new List<IntroHudEntry>();

    private class IntroHudEntry
    {
        public GameObject go;
        public CanvasGroup group;
        public float originalAlpha;
        public bool originalInteractable;
        public bool originalBlocksRaycasts;
    }

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        if (fadeCurtain != null)
        {
            fadeCurtain.color = Color.black;
            fadeCurtain.raycastTarget = true;
        }
        if (ruleLayer != null) ruleLayer.alpha = 0f;
        keyAudio = gameObject.AddComponent<AudioSource>();
        keyAudio.playOnAwake = false;
        keyAudio.spatialBlend = 0f;
        keyAudio.volume = 1f;
    }

    void Start()
    {
        if (ruleText != null) ruleText.text = "";
        if (DuelRetryState.ResumeIntroOnce)
        {
            DuelRetryState.ResumeIntroOnce = false;
            DuelRetryState.SeenFullRules = true;
            if (fadeCurtain != null)
            {
                Color curtain = fadeCurtain.color;
                curtain.a = 0f;
                fadeCurtain.color = curtain;
                fadeCurtain.raycastTarget = false;
            }
            // 死亡重载：醒来对白结束后赌桌已经在画面中
            // 但界面必须慢慢浮回，不能突然弹出
            HideHudForReveal();
            StartCoroutine(RunRetryRulesOnly());
        }
        else
        {
            HideHudForReveal();
            StartCoroutine(Run());
        }
    }

    void Update()
    {
        if (!acceptAdvance) return;
        if (Input.GetMouseButtonDown(0)
            || Input.GetKeyDown(KeyCode.Space)
            || Input.GetKeyDown(KeyCode.Return)
            || Input.GetKeyDown(KeyCode.KeypadEnter))
            advanceRequested = true;
    }

    IEnumerator Run()
    {
        // GameManager.Start 已经写入“你的回合”的提示，过场引导期间先清空
        // 避免它透过规则打字机显示出来
        yield return null;
        if (gameManager != null && gameManager.logText != null) gameManager.logText.text = "";

        // 雨声已经开始，先让雨声独自响 6 秒，再让音乐进入 2.5 秒
        yield return new WaitForSecondsRealtime(Mathf.Max(0f, rainLeadSeconds) + Mathf.Max(0f, musicLeadSeconds));

        // 先让对赌场景从中央显示，完全没有 HUD，持续 4 秒
        yield return RevealSceneWithCenterMask(Mathf.Max(0f, fadeInSeconds));

        // 再用 2 秒把 HUD 淡回，之后才显示规则并进入正常回合
        yield return FadeIntroHudIn(Mathf.Max(0f, hudFadeInSeconds));
        Debug.Log("[DuelIntro] Rules begin after rain/music lead-in, 4s no-UI reveal and 2s HUD fade.");

        // 现在压暗牌桌，开始规则页
        if (headerText != null) headerText.text = "对赌规则";
        if (hintText != null) hintText.text = "";
        if (rules == null || rules.Length == 0)
        {
            FinishAndDestroy();
            yield break;
        }

        bool fullRules = !DuelRetryState.SeenFullRules;
        string[] shownRules = fullRules ? rules : new[] { rules[rules.Length - 1] };
        StartCoroutine(FadeRuleLayer(0f, 1f, 0.5f));
        for (int i = 0; i < shownRules.Length; i++)
        {
            acceptAdvance = false; // 这一行还在打字时忽略点击
            if (hintText != null) hintText.text = "";
            if (indexText != null) indexText.text = (i + 1) + " / " + shownRules.Length;
            yield return TypeRule(shownRules[i]);
            acceptAdvance = true;  // only now does a click count as "继续"
            if (hintText != null) hintText.text = "点击继续";
            advanceRequested = false;
            float held = 0f;
            while (!advanceRequested)
            {
                if (ruleHoldSeconds > 0f)
                {
                    held += Time.unscaledDeltaTime;
                    if (held >= ruleHoldSeconds) break;
                }
                yield return null;
            }
            acceptAdvance = false;
            advanceRequested = false;
            yield return null;
        }

        DuelRetryState.SeenFullRules = true;
        acceptAdvance = false;
        yield return FadeRuleLayer(1f, 0f, 0.55f);
        if (gameManager != null && gameManager.logText != null && gameManager.IsPlayerTurnValue)
            gameManager.logText.text = "你的回合，请选择。";
        FinishAndDestroy();
    }

    // 剧情后的开场沿用死亡回溯的节奏
    // 先出场景画面，揭示完成后再用 2 秒把 HUD 淡入
    private void HideHudForReveal()
    {
        introHudEntries.Clear();
        Transform canvas = transform.parent;
        if (canvas == null) return;
        HashSet<string> keep = new HashSet<string>
        {
            "BG_RooftopV5", "DuelCloudsFX", "DuelRainFX", "DuelDemonV5",
            "BGM_Phase1", "Rain_Phase1", "BGM_Phase2", "Rain_Phase2",
            "BGM_Phase3", "Rain_Phase3", "Heartbeat"
        };
        for (int i = 0; i < canvas.childCount; i++)
        {
            GameObject go = canvas.GetChild(i).gameObject;
            if (go == gameObject || !go.activeSelf || keep.Contains(go.name)) continue;
            CanvasGroup group = go.GetComponent<CanvasGroup>();
            if (group == null) group = go.AddComponent<CanvasGroup>();
            introHudEntries.Add(new IntroHudEntry
            {
                go = go,
                group = group,
                originalAlpha = group.alpha,
                originalInteractable = group.interactable,
                originalBlocksRaycasts = group.blocksRaycasts
            });
            go.SetActive(false);
        }
    }

    private void EnsureCenterRevealMask()
    {
        if (centerRevealMask != null) return;
        GameObject go = new GameObject("IntroCenterRevealMask", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(transform, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        centerRevealMaskTexture = new Texture2D(1, 256, TextureFormat.RGBA32, false);
        centerRevealMaskTexture.wrapMode = TextureWrapMode.Clamp;
        centerRevealMaskTexture.filterMode = FilterMode.Bilinear;
        centerRevealMask = go.GetComponent<RawImage>();
        centerRevealMask.texture = centerRevealMaskTexture;
        centerRevealMask.color = Color.white;
        centerRevealMask.raycastTarget = true;
        go.SetActive(false);
    }

    IEnumerator RevealSceneWithCenterMask(float duration)
    {
        EnsureCenterRevealMask();
        if (centerRevealMask != null)
        {
            centerRevealMask.gameObject.SetActive(true);
            centerRevealMask.transform.SetAsLastSibling();
            centerRevealMask.raycastTarget = true;
            SetCenterRevealMask(0f);
        }
        if (fadeCurtain != null)
        {
            Color c = fadeCurtain.color; c.a = 0f; fadeCurtain.color = c;
            fadeCurtain.raycastTarget = false;
            fadeCurtain.gameObject.SetActive(false);
        }
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / Mathf.Max(0.01f, duration)));
            SetCenterRevealMask(p);
            yield return null;
        }
        SetCenterRevealMask(1f);
        if (centerRevealMask != null) centerRevealMask.gameObject.SetActive(false);
    }

    private void SetCenterRevealMask(float progress)
    {
        if (centerRevealMaskTexture == null) return;
        Color32[] pixels = new Color32[256];
        float inner = Mathf.Lerp(-0.12f, 1.15f, Mathf.Clamp01(progress));
        const float soft = 0.16f;
        for (int y = 0; y < 256; y++)
        {
            float d = Mathf.Abs((y + 0.5f) / 256f - 0.5f) * 2f;
            float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(inner, inner + soft, d));
            pixels[y] = new Color32(0, 0, 0, (byte)Mathf.RoundToInt(a * 255f));
        }
        centerRevealMaskTexture.SetPixels32(pixels);
        centerRevealMaskTexture.Apply(false);
    }

    IEnumerator FadeIntroHudIn(float duration)
    {
        foreach (IntroHudEntry e in introHudEntries)
        {
            if (e.go == null) continue;
            e.go.SetActive(true);
            e.group.alpha = 0f;
            e.group.interactable = false;
            e.group.blocksRaycasts = false;
        }
        if (duration > 0.001f)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration));
                foreach (IntroHudEntry e in introHudEntries)
                    if (e.go != null) e.group.alpha = e.originalAlpha * k;
                yield return null;
            }
        }
        foreach (IntroHudEntry e in introHudEntries)
        {
            if (e.group == null) continue;
            e.group.alpha = e.originalAlpha;
            e.group.interactable = e.originalInteractable;
            e.group.blocksRaycasts = e.originalBlocksRaycasts;
        }
    }

    // 死亡重开：不走雨声/音乐先导，也不重新从中间揭示场景；
    // 醒来对话结束后，先让 HUD 用 3 秒慢慢浮现，再显示「i 图标」提示
    IEnumerator RunRetryRulesOnly()
    {
        yield return null;
        if (gameManager != null && gameManager.logText != null) gameManager.logText.text = "";
        if (headerText != null) headerText.text = "对赌规则";
        if (indexText != null) indexText.text = "1 / 1";
        if (hintText != null) hintText.text = "";
        if (ruleText != null) ruleText.text = "";
        if (rules == null || rules.Length == 0) { FinishAndDestroy(); yield break; }

        yield return FadeIntroHudIn(Mathf.Max(0f, retryHudFadeInSeconds));

        yield return FadeRuleLayer(0f, 1f, 0.45f);
        acceptAdvance = false;
        yield return TypeRule(rules[rules.Length - 1]);
        acceptAdvance = true;
        if (hintText != null) hintText.text = "点击继续";
        advanceRequested = false;
        while (!advanceRequested) yield return null;
        acceptAdvance = false;
        advanceRequested = false;
        yield return null;
        yield return FadeRuleLayer(1f, 0f, 0.55f);
        if (gameManager != null && gameManager.logText != null && gameManager.IsPlayerTurnValue)
            gameManager.logText.text = "你的回合，请选择。";
        FinishAndDestroy();
    }

    IEnumerator TypeRule(string s)
    {
        if (ruleText == null) yield break;
        ruleText.text = "";
        keyCounter = 0;
        nextKeyAt = Random.Range(1, 3);
        for (int i = 0; i < s.Length; i++)
        {
            ruleText.text = s.Substring(0, i + 1);
            if (IsKeyChar(s[i]))
            {
                keyCounter++;
                if (keyCounter >= nextKeyAt)
                {
                    PlayKey();
                    keyCounter = 0;
                    nextKeyAt = Random.Range(1, 3);
                }
            }
            yield return new WaitForSecondsRealtime(typeSecondsPerCharacter);
        }
        ruleText.text = s;
    }

    static bool IsKeyChar(char c)
    {
        return !char.IsWhiteSpace(c) && c != '，' && c != '、' && c != '。'
            && c != '？' && c != '！' && c != '…' && c != '—' && c != '「' && c != '」';
    }

    void PlayKey()
    {
        if (keyAudio == null || keyClips == null || keyClips.Length == 0) return;
        AudioClip clip = keyClips[Random.Range(0, keyClips.Length)];
        if (clip == null) return;
        keyAudio.pitch = Random.Range(0.96f, 1.04f);
        keyAudio.PlayOneShot(clip, keyVolume);
    }

    IEnumerator FadeRuleLayer(float from, float to, float duration)
    {
        if (ruleLayer == null) yield break;
        float t = 0f;
        ruleLayer.alpha = from;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            ruleLayer.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(t / Mathf.Max(0.01f, duration)));
            yield return null;
        }
        ruleLayer.alpha = to;
    }

    void FinishAndDestroy()
    {
        if (ruleText != null) ruleText.text = "";
        Destroy(gameObject);
    }
}
