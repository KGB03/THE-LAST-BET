using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 玩家死亡结局：致命红屏保持并加深
// 然后从黑屏“倒回”赌桌，开始新一局
public class DeathSequence : MonoBehaviour
{
    private const string ResourceDir = "Victory/";

    private GameManager _gm;
    private DuelMusicController _duelMusic;
    private DuelHitFeedback _hitFeedback;

    private Canvas _overlay;
    private RawImage _flashback;
    private RawImage _gradient;
    private Image _nightBlue;
    private Image _redFill;
    private Image _blackFill;
    private Image _flashFill;
    private RawImage _revealMask;
    private Texture2D _revealMaskTexture;
    private Image _topCurtain;
    private Image _bottomCurtain;
    private Image[] _tearBars;
    private Text _bodyText;

    private Texture2D _flashbackTexture;
    private Font _font;
    private AudioClip[] _keyClips;
    private AudioClip _boomClip;
    private AudioClip _innerBgmClip;
    private AudioClip _innerRainClip;
    private AudioClip _resumeBgmClip;
    private AudioClip _resumeRainClip;
    private AudioClip _lowRiserClip;
    private AudioSource _keyAudio;
    private AudioSource _innerBgmAudio;
    private AudioSource _innerRainAudio;
    private AudioSource _boomAudio;
    private AudioSource _resumeBgmAudio;
    private AudioSource _resumeRainAudio;
    private AudioSource _lowRiserAudio;
    private AudioLowPassFilter _innerBgmLowPass;
    private AudioLowPassFilter _innerRainLowPass;
    private AudioDistortionFilter _innerBgmDistortion;
    private AudioDistortionFilter _innerRainDistortion;
    private Coroutine _flickerRoutine;

    private bool _running;
    private bool _flickerActive;
    private bool _hitHoldActive;
    private bool _repeatedDeath;
    private Vector2 _textBasePosition;
    private Color _normalColor = new Color(0.91f, 0.945f, 0.973f, 1f);
    private Color _demonColor = new Color(0.82f, 0.68f, 1f, 1f);

    private readonly List<TypeStep> _steps = new List<TypeStep>();
    private string _visibleLine;

    private class TypeStep
    {
        public char c;
        public float extraPause;
    }

    void Awake()
    {
        _gm = GetComponent<GameManager>();
        if (_gm == null) _gm = FindObjectOfType<GameManager>();
    }

    public void BeginDeath()
    {
        if (_running) return;
        _running = true;
        _repeatedDeath = DuelRetryState.DeathCount > 0;
        DuelRetryState.DeathCount++;

        if (_gm == null) _gm = GetComponent<GameManager>();
        _duelMusic = FindObjectOfType<DuelMusicController>();
        if (_gm != null) _hitFeedback = _gm.hitFeedback;
        if (_hitFeedback == null) _hitFeedback = FindObjectOfType<DuelHitFeedback>();

        LoadAssets();

        if (_hitFeedback != null) _hitFeedback.BeginDeathRedHold();
        if (_duelMusic != null) _duelMusic.SilenceAllNow();
        _hitHoldActive = _hitFeedback != null;

        HideGameplayHud();
        BuildOverlay();
        // 不透明黑色死亡底色现在位于命中反馈 HUD 之上
        // 把刚命中的红屏峰值接到自己的全屏红色遮罩上
        // 再用 3 秒加深到完全不透明
        Color initialRed = _redFill.color;
        initialRed.a = _hitFeedback != null ? _hitFeedback.redPeakAlpha : 0.97f;
        _redFill.color = initialRed;
        StartCoroutine(RunDeath());
    }

    private void LoadAssets()
    {
        _flashbackTexture = Resources.Load<Texture2D>(ResourceDir + "brother_death_bw");
        _font = Resources.Load<Font>(ResourceDir + "ark_pixel");
        _boomClip = Resources.Load<AudioClip>(ResourceDir + "boom_impact");
        _innerBgmClip = Resources.Load<AudioClip>(ResourceDir + "death_memory_bgm");
        _innerRainClip = Resources.Load<AudioClip>(ResourceDir + "rain_loop");
        _lowRiserClip = Resources.Load<AudioClip>(ResourceDir + "death_low_riser");

        _keyClips = new AudioClip[6];
        for (int i = 0; i < 6; i++)
            _keyClips[i] = Resources.Load<AudioClip>(ResourceDir + "typewriter_key_0" + (i + 1));

        if (_duelMusic != null)
        {
            if (_duelMusic.bgmClips != null && _duelMusic.bgmClips.Length > 0) _resumeBgmClip = _duelMusic.bgmClips[0];
            if (_duelMusic.rainClips != null && _duelMusic.rainClips.Length > 0) _resumeRainClip = _duelMusic.rainClips[0];
        }

        if (_flashbackTexture == null) Debug.LogError("[Death] brother_death_bw.png missing in Resources/Victory");
        if (_boomClip == null) Debug.LogError("[Death] boom_impact.mp3 missing in Resources/Victory");
        if (_innerBgmClip == null) Debug.LogError("[Death] dedicated death_memory_bgm missing in Resources/Victory");
        else Debug.Log("[Death] dedicated inner BGM loaded: " + _innerBgmClip.name + " (" + _innerBgmClip.length.ToString("0.0") + "s)");
        if (_innerRainClip == null) Debug.LogError("[Death] rain_loop.wav missing in Resources/Victory");
        if (_font == null) Debug.LogWarning("[Death] ArkPixel font missing");
    }

    // 保留对赌背景和红屏命中反馈层，整层 HUD 隐藏
    private void HideGameplayHud()
    {
        HashSet<string> keep = new HashSet<string>
        {
            "BG_RooftopV5", "DuelCloudsFX", "DuelRainFX", "DuelDemonV5",
            "DuelHitFeedbackV5"
        };
        Canvas[] canvases = FindObjectsOfType<Canvas>();
        foreach (Canvas c in canvases)
        {
            if (c == null) continue;
            Transform t = c.transform;
            for (int i = 0; i < t.childCount; i++)
            {
                GameObject go = t.GetChild(i).gameObject;
                if (keep.Contains(go.name)) continue;
                go.SetActive(false);
            }
        }
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static RectTransform MakeRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    private static Image MakeImage(string name, Transform parent, Color color, bool stretch = true)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        if (stretch) Stretch(go.GetComponent<RectTransform>());
        Image img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private static RawImage MakeRaw(string name, Transform parent, Color color, bool stretch = true)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        go.transform.SetParent(parent, false);
        if (stretch) Stretch(go.GetComponent<RectTransform>());
        RawImage img = go.GetComponent<RawImage>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private void BuildOverlay()
    {
        GameObject root = new GameObject("DeathOverlayCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        _overlay = root.GetComponent<Canvas>();
        _overlay.renderMode = RenderMode.ScreenSpaceOverlay;
        _overlay.sortingOrder = 30000;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // 致命命中、红屏加深、红屏转闪回、坍塌等效果
        // 全部画在不透明黑底上，红屏淡出或闪回闪烁撕裂时
        // 不能让对赌背景透出来
        _nightBlue = MakeImage("DeathNightBlueBacking", root.transform,
            new Color(0f, 0f, 0f, 1f));
        _nightBlue.raycastTarget = true;

        _flashback = MakeRaw("DeathFlashback", root.transform, new Color(1f, 1f, 1f, 0f));
        _flashback.texture = _flashbackTexture;
        _flashback.rectTransform.localScale = new Vector3(1.06f, 1.06f, 1f);

        _gradient = MakeRaw("DeathTextGradient", root.transform, new Color(1f, 1f, 1f, 0f));
        _gradient.texture = BuildGradientTexture();
        RectTransform grt = _gradient.rectTransform;
        grt.anchorMin = new Vector2(0f, 0f);
        grt.anchorMax = new Vector2(1f, 0f);
        grt.pivot = new Vector2(0.5f, 0f);
        grt.anchoredPosition = Vector2.zero;
        grt.sizeDelta = new Vector2(0f, 430f);

        _topCurtain = MakeImage("DeathTopCurtain", root.transform, Color.black);
        RectTransform trt = _topCurtain.rectTransform;
        trt.anchorMin = new Vector2(0f, 0.5f);
        trt.anchorMax = new Vector2(1f, 1f);
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;
        _topCurtain.gameObject.SetActive(false);

        _bottomCurtain = MakeImage("DeathBottomCurtain", root.transform, Color.black);
        RectTransform brt = _bottomCurtain.rectTransform;
        brt.anchorMin = new Vector2(0f, 0f);
        brt.anchorMax = new Vector2(1f, 0.5f);
        brt.offsetMin = Vector2.zero;
        brt.offsetMax = Vector2.zero;
        _bottomCurtain.gameObject.SetActive(false);

        _redFill = MakeImage("DeathRedFill", root.transform, new Color(0.56f, 0.012f, 0.012f, 0f));
        _redFill.raycastTarget = true;

        GameObject textGo = new GameObject("DeathBodyText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textGo.transform.SetParent(root.transform, false);
        _bodyText = textGo.GetComponent<Text>();
        _bodyText.font = _font != null ? _font : Resources.GetBuiltinResource<Font>("Arial.ttf");
        _bodyText.raycastTarget = false;
        _bodyText.supportRichText = false;
        _bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
        _bodyText.verticalOverflow = VerticalWrapMode.Overflow;
        _bodyText.alignment = TextAnchor.MiddleCenter;
        _bodyText.fontSize = 48;
        _bodyText.lineSpacing = 1.15f;
        _bodyText.color = _normalColor;
        Outline outline = textGo.AddComponent<Outline>();
        outline.effectColor = new Color(0.02f, 0.015f, 0.015f, 0.9f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);
        outline.useGraphicAlpha = true;

        _blackFill = MakeImage("DeathBlackFill", root.transform, new Color(0f, 0f, 0f, 0f));
        _blackFill.raycastTarget = true;

        _tearBars = new Image[6];
        for (int i = 0; i < _tearBars.Length; i++)
        {
            _tearBars[i] = MakeImage("DeathTearBar" + i, root.transform,
                new Color(0.75f, 0.03f, 0.03f, 0.9f), false);
            _tearBars[i].gameObject.SetActive(false);
        }

        _flashFill = MakeImage("DeathFlashFrame", root.transform, new Color(0f, 0f, 0f, 0f));
        _flashFill.raycastTarget = false;

        _revealMaskTexture = new Texture2D(1, 256, TextureFormat.RGBA32, false);
        _revealMaskTexture.wrapMode = TextureWrapMode.Clamp;
        _revealMaskTexture.filterMode = FilterMode.Bilinear;
        _revealMask = MakeRaw("DeathCenterRevealMask", root.transform, Color.white);
        _revealMask.texture = _revealMaskTexture;
        _revealMask.raycastTarget = true;
        _revealMask.gameObject.SetActive(false);

        _keyAudio = gameObject.AddComponent<AudioSource>();
        _keyAudio.playOnAwake = false;
        _keyAudio.spatialBlend = 0f;
        _keyAudio.volume = 1f;

        _innerBgmAudio = MakeLoopSource("DeathInnerBgmAudio", _innerBgmClip);
        _innerRainAudio = MakeLoopSource("DeathInnerRainAudio", _innerRainClip);
        _innerBgmLowPass = _innerBgmAudio.gameObject.AddComponent<AudioLowPassFilter>();
        _innerBgmLowPass.cutoffFrequency = 22000f;
        _innerBgmLowPass.enabled = false;
        _innerRainLowPass = _innerRainAudio.gameObject.AddComponent<AudioLowPassFilter>();
        _innerRainLowPass.cutoffFrequency = 22000f;
        _innerRainLowPass.enabled = false;
        _innerBgmDistortion = _innerBgmAudio.gameObject.AddComponent<AudioDistortionFilter>();
        _innerBgmDistortion.distortionLevel = 0.65f;
        _innerBgmDistortion.enabled = false;
        _innerRainDistortion = _innerRainAudio.gameObject.AddComponent<AudioDistortionFilter>();
        _innerRainDistortion.distortionLevel = 0.68f;
        _innerRainDistortion.enabled = false;
        _resumeBgmAudio = MakeLoopSource("DeathResumeBgmAudio", _resumeBgmClip);
        _resumeRainAudio = MakeLoopSource("DeathResumeRainAudio", _resumeRainClip);
        _lowRiserAudio = gameObject.AddComponent<AudioSource>();
        _lowRiserAudio.playOnAwake = false;
        _lowRiserAudio.spatialBlend = 0f;
        _lowRiserAudio.loop = false;
        _lowRiserAudio.clip = _lowRiserClip;
        _lowRiserAudio.volume = 1f;

        _boomAudio = gameObject.AddComponent<AudioSource>();
        _boomAudio.playOnAwake = false;
        _boomAudio.spatialBlend = 0f;
        _boomAudio.loop = false;
        _boomAudio.clip = _boomClip;
        _boomAudio.volume = 1f;

        SetCenteredLayout(0f);
        _bodyText.text = "";
    }

    private AudioSource MakeLoopSource(string name, AudioClip clip)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform, false);
        AudioSource s = go.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.loop = true;
        s.spatialBlend = 0f;
        s.clip = clip;
        s.volume = 0f;
        return s;
    }

    private Texture2D BuildGradientTexture()
    {
        Texture2D tex = new Texture2D(2, 256, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        Color[] px = new Color[2 * 256];
        for (int y = 0; y < 256; y++)
        {
            float k = 1f - y / 255f;
            float a = Mathf.SmoothStep(0f, 0.76f, k);
            px[y * 2] = new Color(0f, 0f, 0f, a);
            px[y * 2 + 1] = new Color(0f, 0f, 0f, a);
        }
        tex.SetPixels(px);
        tex.Apply();
        return tex;
    }

    private void SetCenteredLayout(float yOffset)
    {
        if (_bodyText == null) return;
        RectTransform rt = _bodyText.rectTransform;
        _bodyText.alignment = TextAnchor.MiddleCenter;
        _bodyText.fontSize = 48;
        _bodyText.lineSpacing = 1.15f;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, yOffset);
        rt.sizeDelta = new Vector2(1760f, 560f);
        _textBasePosition = rt.anchoredPosition;
    }

    private void SetImageTextLayout()
    {
        if (_bodyText == null) return;
        RectTransform rt = _bodyText.rectTransform;
        _bodyText.alignment = TextAnchor.LowerLeft;
        _bodyText.fontSize = 34;
        _bodyText.lineSpacing = 1.35f;
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
        rt.pivot = new Vector2(0f, 0f);
        rt.anchoredPosition = new Vector2(120f, 85f);
        rt.sizeDelta = new Vector2(1500f, 430f);
        _textBasePosition = rt.anchoredPosition;
    }

    private IEnumerator RunDeath()
    {
        // 1）正常红屏在 2.5 秒保持时透明度为 0.97，随后淡出
        // 这里继续保持并加深，3 秒内变为完全不透明，耳鸣保持到这段结束
        float t = 0f;
        const float deepen = 3.0f;
        float initialRedAlpha = _redFill.color.a;
        while (t < deepen)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / deepen);
            Color rc = _redFill.color;
            rc.a = Mathf.Lerp(initialRedAlpha, 1f, k);
            _redFill.color = rc;
            yield return null;
        }
        Color fullRed = _redFill.color; fullRed.a = 1f; _redFill.color = fullRed;
        if (_hitHoldActive && _hitFeedback != null)
        {
            _hitFeedback.EndDeathRedHold();
            _hitHoldActive = false;
        }
        Debug.Log("[Death] red full; tinnitus ends");

        // 2）全红屏：雨声和 BGM 从零一起在 3 秒内回升
        if (_innerRainAudio != null) { _innerRainAudio.volume = 0f; if (_innerRainClip != null) _innerRainAudio.Play(); }
        if (_innerBgmAudio != null) { _innerBgmAudio.volume = 0f; if (_innerBgmClip != null) _innerBgmAudio.Play(); }
        t = 0f;
        while (t < 3.0f)
        {
            t += Time.unscaledDeltaTime;
            float e = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 3.0f));
            if (_innerRainAudio != null) _innerRainAudio.volume = e * 0.36f;
            if (_innerBgmAudio != null) _innerBgmAudio.volume = e * 0.62f;
            yield return null;
        }
        if (_innerRainAudio != null) _innerRainAudio.volume = 0.36f;
        if (_innerBgmAudio != null) _innerBgmAudio.volume = 0.62f;

        // 3）恶魔对白显示在全红屏上，紫色打字机
        SetCenteredLayout(0f);
        _bodyText.text = "";
        _bodyText.color = _demonColor;

        if (_repeatedDeath)
        {
            // 第二次及之后的死亡：没有闪回，直接进入尖锐的 boom
            yield return TypeLine("恶魔：又回来了？", true, 0.09f, 0.09f, false);
            yield return new WaitForSecondsRealtime(0.65f);
            yield return FadeTextTo(0f, 0.2f);
            yield return TypeLine("恶魔：还要死几次，能治好你的记性......", true, 0.09f, 0.09f, false);
            yield return new WaitForSecondsRealtime(0.8f);
        }
        else
        {
            yield return TypeLine("恶魔：这局...是你输了......", true, 0.09f, 0.09f, false);
            yield return new WaitForSecondsRealtime(0.65f);
            yield return FadeTextTo(0f, 0.2f);
            yield return TypeLine("死？你以为死，就能把账赖掉？", true, 0.09f, 0.09f, false);
            yield return new WaitForSecondsRealtime(0.8f);

            // 4）红屏用 3 秒淡出，同时兄弟的闪回画面出现
            yield return FadeRedToPhoto(3.0f);
            yield return new WaitForSecondsRealtime(1.5f);

            // 5）第一句回忆字幕，位于左下方，像插图故事页
            SetImageTextLayout();
            _bodyText.color = _normalColor;
            yield return TypeLine("……我当时，别无选择。", false, 0.09f, 0.09f, false);
            yield return new WaitForSecondsRealtime(1.2f);
            yield return FadeTextTo(0f, 0.25f);
            _bodyText.text = "";
            _bodyText.color = _normalColor;

            // 6）开始闪烁和故障效果，内心独白沿用故事正常的情感打字速度
            // 不加速，每句打完都完全消失
            // 然后才开始下一句
            _flickerRoutine = StartCoroutine(FlickerPhoto());
            if (_lowRiserClip != null && _lowRiserAudio != null) _lowRiserAudio.Play();
            yield return TypeLine("他疯了。他会毁了一切。", false, 0.09f, 0.09f, false);
            yield return new WaitForSecondsRealtime(1.2f);
            yield return FadeTextTo(0f, 0.3f);
            yield return new WaitForSecondsRealtime(0.12f);
            yield return TypeLine("我只是先动手。", false, 0.09f, 0.09f, false);
            yield return new WaitForSecondsRealtime(1.2f);
            yield return FadeTextTo(0f, 0.3f);
            yield return new WaitForSecondsRealtime(0.12f);
            yield return TypeLine("我解散了帮派，我给了家人安稳——", false, 0.09f, 0.09f, false);
            yield return null;

            // 7）最后一句全部打完后，切断独白
            // 用 1 帧黑红闪切，接着横向撕裂和剧烈震动
            // 保持整整 3 秒，同时文字乱码或倒序
            // 原来的回忆 BGM 和雨声失真，并断续消失
            _flickerActive = false;
            if (_flickerRoutine != null) StopCoroutine(_flickerRoutine);
            _flickerRoutine = null;
            _flashback.color = Color.white;
            _flashback.rectTransform.anchoredPosition = Vector2.zero;
            Debug.Log("[Death] collapse hold start (3s)");
            Coroutine glitchTextRoutine = StartCoroutine(CorruptLastLine(3.0f));
            Coroutine glitchAudioRoutine = StartCoroutine(DistortMemoryAudioForEffect(3.0f));
            _flashFill.color = new Color(0.75f, 0.02f, 0.02f, 1f);
            yield return null;
            _flashFill.color = Color.black;
            yield return null;
            _flashFill.color = new Color(0.75f, 0.02f, 0.02f, 1f);
            yield return null;
            _flashFill.color = new Color(1f, 1f, 1f, 0f);
            yield return TearAndShake(3.0f);
            yield return glitchTextRoutine;
            yield return glitchAudioRoutine;
            Debug.Log("[Death] 3s collapse hold done");
        }

        // 8）Boom：全黑，除 boom 音效外全部停止
        _blackFill.color = new Color(0f, 0f, 0f, 1f);
        _flashFill.color = new Color(0f, 0f, 0f, 0f);
        _bodyText.text = "";
        SetTearBarsActive(false);
        StopAllAudioExcept(_boomAudio);
        Debug.Log("[Death] boom blackout");
        if (_boomClip != null && _boomAudio != null)
        {
            _boomAudio.clip = _boomClip;
            _boomAudio.volume = 1f;
            _boomAudio.Play();
            yield return new WaitForSecondsRealtime(_boomClip.length);
        }
        yield return new WaitForSecondsRealtime(3.0f);

        // 9）黑屏中，对赌 BGM 和雨声从零起在 3 秒内淡入
        if (_resumeRainAudio != null) { _resumeRainAudio.volume = 0f; if (_resumeRainClip != null) _resumeRainAudio.Play(); }
        if (_resumeBgmAudio != null) { _resumeBgmAudio.volume = 0f; if (_resumeBgmClip != null) _resumeBgmAudio.Play(); }
        t = 0f;
        while (t < 3.0f)
        {
            t += Time.unscaledDeltaTime;
            float e = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 3.0f));
            if (_resumeRainAudio != null) _resumeRainAudio.volume = e * 0.80f;
            if (_resumeBgmAudio != null) _resumeBgmAudio.volume = e * 0.80f;
            yield return null;
        }
        if (_resumeRainAudio != null) _resumeRainAudio.volume = 0.80f;
        if (_resumeBgmAudio != null) _resumeBgmAudio.volume = 0.80f;

        // 10）赌桌从画面水平中央柔和淡入，用时 4 秒
        Debug.Log("[Death] rewind audio fade done; reveal table");
        yield return RevealTableOver(4.0f);

        // 11）死亡后的对白，居中偏上，恶魔仍在画面中，风格同胜利对峙
        SetCenteredLayout(190f);
        _gradient.color = new Color(1f, 1f, 1f, 0f);
        _bodyText.text = "";
        if (_repeatedDeath)
        {
            yield return TypeLine("恶魔：你还在发呆吗，给我！开始吧！", true, 0.09f, 0.09f, false);
            yield return new WaitForSecondsRealtime(2.0f);
        }
        else
        {
            yield return TypeLine("恶魔：醒得倒挺快。", true, 0.09f, 0.09f, false);
            yield return new WaitForSecondsRealtime(0.8f);
            yield return FadeTextTo(0f, 0.2f);
            yield return TypeLine("……刚才那是什么？", false, 0.09f, 0.09f, false);
            yield return new WaitForSecondsRealtime(1.0f);
            yield return FadeTextTo(0f, 0.2f);
            yield return TypeLine("恶魔：你比任何人都要清楚……，赌局是不会等人的。", true, 0.09f, 0.09f, false);
            yield return new WaitForSecondsRealtime(2.0f);
        }

        Debug.Log("[Death] rewind dialogue done; reload SampleScene");
        DuelRetryState.SeenFullRules = true;
        DuelRetryState.ResumeIntroOnce = true;
        DuelRetryState.ResumeMusicOnce = true;
        SceneManager.LoadScene("SampleScene");
    }

    private IEnumerator FadeRedToPhoto(float duration)
    {
        float t = 0f;
        float fromTxtAlpha = _bodyText.color.a;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float e = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / Mathf.Max(0.01f, duration)));
            Color rc = _redFill.color; rc.a = 1f - e; _redFill.color = rc;
            Color pc = _flashback.color; pc.a = e; _flashback.color = pc;
            Color gc = _gradient.color; gc.a = e; _gradient.color = gc;
            Color tc = _bodyText.color; tc.a = fromTxtAlpha * (1f - e); _bodyText.color = tc;
            yield return null;
        }
        Color r0 = _redFill.color; r0.a = 0f; _redFill.color = r0;
        _flashback.color = new Color(1f, 1f, 1f, 1f);
        _gradient.color = new Color(1f, 1f, 1f, 1f);
        _bodyText.text = "";
        _bodyText.color = new Color(_normalColor.r, _normalColor.g, _normalColor.b, 0f);
    }

    private IEnumerator FlickerPhoto()
    {
        _flickerActive = true;
        while (_flickerActive)
        {
            float a = Random.value < 0.12f ? Random.Range(0.30f, 0.55f) : Random.Range(0.88f, 1f);
            _flashback.color = new Color(1f, 1f, 1f, a);
            _flashback.rectTransform.anchoredPosition = new Vector2(Random.Range(-2.5f, 2.5f), Random.Range(-1.2f, 1.2f));
            yield return new WaitForSecondsRealtime(Random.Range(0.035f, 0.09f));
        }
        _flashback.color = Color.white;
        _flashback.rectTransform.anchoredPosition = Vector2.zero;
    }

    // 3 秒坍塌期间，正在播放的回忆 BGM 和雨声
    // 变成低通、过载、变调的声音
    // 并以不规则断续消失，像坏磁带或失联的声音
    private IEnumerator DistortMemoryAudioForEffect(float duration)
    {
        if (_lowRiserAudio != null) _lowRiserAudio.Stop();
        float baseBgm = _innerBgmAudio != null ? _innerBgmAudio.volume : 0f;
        float baseRain = _innerRainAudio != null ? _innerRainAudio.volume : 0f;

        if (_innerBgmLowPass != null) { _innerBgmLowPass.enabled = true; _innerBgmLowPass.cutoffFrequency = 900f; }
        if (_innerRainLowPass != null) { _innerRainLowPass.enabled = true; _innerRainLowPass.cutoffFrequency = 1600f; }
        if (_innerBgmDistortion != null) _innerBgmDistortion.enabled = true;
        if (_innerRainDistortion != null) _innerRainDistortion.enabled = true;

        float t = 0f;
        float nextGate = 0f;
        float bgmCutUntil = 0.09f;
        float rainCutUntil = 0.04f;
        float nextPitch = 0f;
        float bgmPitch = 1f;
        float rainPitch = 1f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            if (t >= nextGate)
            {
                nextGate = t + Random.Range(0.035f, 0.085f);
                float pick = Random.value;
                if (pick < 0.34f) bgmCutUntil = t + Random.Range(0.035f, 0.13f);
                else if (pick < 0.68f) rainCutUntil = t + Random.Range(0.035f, 0.13f);
                else if (pick < 0.84f)
                {
                    bgmCutUntil = t + Random.Range(0.03f, 0.09f);
                    rainCutUntil = t + Random.Range(0.03f, 0.09f);
                }
            }
            if (t >= nextPitch)
            {
                nextPitch = t + Random.Range(0.045f, 0.14f);
                bgmPitch = Random.Range(0.66f, 1.22f);
                rainPitch = Random.Range(0.73f, 1.18f);
            }

            if (_innerBgmAudio != null)
            {
                _innerBgmAudio.pitch = bgmPitch;
                float wobble = 0.62f + 0.38f * (0.5f + 0.5f * Mathf.Sin(t * 137f));
                _innerBgmAudio.volume = t < bgmCutUntil ? 0f : baseBgm * wobble;
            }
            if (_innerRainAudio != null)
            {
                _innerRainAudio.pitch = rainPitch;
                float wobble = 0.58f + 0.42f * (0.5f + 0.5f * Mathf.Sin(t * 173f + 1.1f));
                _innerRainAudio.volume = t < rainCutUntil ? 0f : baseRain * wobble;
            }

            if (_innerBgmLowPass != null)
                _innerBgmLowPass.cutoffFrequency = 340f + 780f * (0.5f + 0.5f * Mathf.Sin(t * 71f));
            if (_innerRainLowPass != null)
                _innerRainLowPass.cutoffFrequency = 520f + 1350f * (0.5f + 0.5f * Mathf.Sin(t * 93f + 0.6f));
            yield return null;
        }

        if (_innerBgmAudio != null) { _innerBgmAudio.pitch = 1f; _innerBgmAudio.volume = baseBgm; }
        if (_innerRainAudio != null) { _innerRainAudio.pitch = 1f; _innerRainAudio.volume = baseRain; }
        if (_innerBgmLowPass != null) _innerBgmLowPass.enabled = false;
        if (_innerRainLowPass != null) _innerRainLowPass.enabled = false;
        if (_innerBgmDistortion != null) _innerBgmDistortion.enabled = false;
        if (_innerRainDistortion != null) _innerRainDistortion.enabled = false;
    }

    private IEnumerator CorruptLastLine(float duration)
    {
        string original = _bodyText.text;
        string[] pieces = original.Split('\n');
        string last = pieces.Length > 0 ? pieces[pieces.Length - 1] : original;
        string prefix = "";
        for (int i = 0; i < pieces.Length - 1; i++) prefix += pieces[i] + "\n";
        char[] rev = last.ToCharArray();
        System.Array.Reverse(rev);
        string reversed = new string(rev);
        const string noise = "#%&*@?!=/\\<>_";
        int frame = 0;
        float endTime = Time.unscaledTime + duration;
        while (Time.unscaledTime < endTime)
        {
            char[] c = reversed.ToCharArray();
            for (int j = 0; j < c.Length; j++)
            {
                if ((j + frame) % 3 == 0 && c[j] != '\n')
                    c[j] = noise[Random.Range(0, noise.Length)];
            }
            _bodyText.text = prefix + new string(c);
            _bodyText.rectTransform.anchoredPosition = _textBasePosition + new Vector2(Random.Range(-2.8f, 2.8f), Random.Range(-1.5f, 1.5f));
            frame++;
            yield return new WaitForSecondsRealtime(0.035f);
        }
        _bodyText.rectTransform.anchoredPosition = _textBasePosition;
    }

    private void SetTearBarsActive(bool active)
    {
        if (_tearBars == null) return;
        for (int i = 0; i < _tearBars.Length; i++)
            if (_tearBars[i] != null) _tearBars[i].gameObject.SetActive(active);
    }

    private IEnumerator TearAndShake(float duration)
    {
        SetTearBarsActive(true);
        float t = 0f;
        float nextBar = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            _flashback.rectTransform.anchoredPosition = new Vector2(Random.Range(-28f, 28f), Random.Range(-12f, 12f));
            _bodyText.rectTransform.anchoredPosition = _textBasePosition + new Vector2(Random.Range(-38f, 38f), Random.Range(-8f, 8f));
            if (t >= nextBar)
            {
                nextBar = t + 0.035f;
                for (int i = 0; i < _tearBars.Length; i++)
                {
                    Image bar = _tearBars[i];
                    if (bar == null) continue;
                    bool show = Random.value < 0.78f;
                    bar.gameObject.SetActive(show);
                    if (!show) continue;
                    RectTransform rt = bar.rectTransform;
                    rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
                    rt.pivot = new Vector2(0f, 0f);
                    rt.sizeDelta = new Vector2(Random.Range(280f, 1920f), Random.Range(5f, 70f));
                    rt.anchoredPosition = new Vector2(Random.Range(-40f, 1920f - rt.sizeDelta.x + 40f), Random.Range(0f, 1080f - rt.sizeDelta.y));
                    bar.color = Random.value < 0.55f ? new Color(0.78f, 0.02f, 0.02f, 0.92f) : new Color(0f, 0f, 0f, 0.95f);
                }
            }
            yield return null;
        }
        SetTearBarsActive(false);
        _flashback.rectTransform.anchoredPosition = Vector2.zero;
        _bodyText.rectTransform.anchoredPosition = _textBasePosition;
        _flashFill.color = new Color(0f, 0f, 0f, 0f);
    }

    private void StopAllAudioExcept(AudioSource keep)
    {
        if (_duelMusic != null) _duelMusic.SilenceAllNow();
        AudioSource[] all = FindObjectsOfType<AudioSource>(true);
        foreach (AudioSource s in all)
        {
            if (s == null || s == keep) continue;
            s.Stop();
        }
    }

    private IEnumerator RevealTableOver(float duration)
    {
        // 在这之前黑底是纯黑，直到赌桌开始 4 秒中央揭示
        // 才恢复深蓝调色
        _nightBlue.color = new Color(0.025f, 0.075f, 0.13f, 0.70f);
        _blackFill.color = new Color(0f, 0f, 0f, 0f);
        _redFill.color = new Color(0.56f, 0.012f, 0.012f, 0f);
        _flashback.color = new Color(1f, 1f, 1f, 0f);
        _gradient.color = new Color(1f, 1f, 1f, 0f);
        _bodyText.text = "";
        _revealMask.gameObject.SetActive(true);
        SetCenterRevealMask(0f);
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            SetCenterRevealMask(Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / Mathf.Max(0.01f, duration))));
            yield return null;
        }
        _revealMask.gameObject.SetActive(false);
    }

    // 柔和水平虹膜淡入：黑色行从中心向外变透明
    // 这是透明度渐变，不是两块实心幕布向两侧滑开
    private void SetCenterRevealMask(float progress)
    {
        if (_revealMaskTexture == null) return;
        Color32[] pixels = new Color32[256];
        float inner = Mathf.Lerp(-0.12f, 1.15f, Mathf.Clamp01(progress));
        const float soft = 0.16f;
        for (int y = 0; y < 256; y++)
        {
            float d = Mathf.Abs((y + 0.5f) / 256f - 0.5f) * 2f;
            float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(inner, inner + soft, d));
            pixels[y] = new Color32(0, 0, 0, (byte)Mathf.RoundToInt(a * 255f));
        }
        _revealMaskTexture.SetPixels32(pixels);
        _revealMaskTexture.Apply(false);
    }

    private void ParseLine(string line)
    {
        _steps.Clear();
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == '{')
            {
                int close = line.IndexOf('}', i + 1);
                if (close > i && float.TryParse(line.Substring(i + 1, close - i - 1), NumberStyles.Float, CultureInfo.InvariantCulture, out float pause))
                {
                    if (_steps.Count > 0) _steps[_steps.Count - 1].extraPause += pause;
                    i = close;
                    continue;
                }
            }
            _steps.Add(new TypeStep { c = line[i], extraPause = 0f });
        }
        StringBuilder sb = new StringBuilder(_steps.Count);
        foreach (TypeStep step in _steps) sb.Append(step.c);
        _visibleLine = sb.ToString();
    }

    private IEnumerator TypeLine(string line, bool demon, float startDelay, float endDelay, bool jitter)
    {
        _bodyText.text = "";
        Color c = demon ? _demonColor : _normalColor; c.a = 1f; _bodyText.color = c;
        ParseLine(line);
        for (int i = 0; i < _steps.Count; i++)
        {
            char ch = _steps[i].c;
            _bodyText.text += ch;
            float d = Mathf.Lerp(startDelay, endDelay, _steps.Count > 1 ? i / (float)(_steps.Count - 1) : 0f);
            if (IsKeyChar(ch) && _keyAudio != null && _keyClips != null && _keyClips.Length > 0)
            {
                AudioClip k = _keyClips[Random.Range(0, _keyClips.Length)];
                if (k != null) { _keyAudio.pitch = Random.Range(0.96f, 1.04f); _keyAudio.PlayOneShot(k, demon ? 0.66f : 0.42f); }
            }
            float wait = DelayFor(ch, d) + _steps[i].extraPause;
            if (jitter)
                _bodyText.rectTransform.anchoredPosition = _textBasePosition + new Vector2(Random.Range(-1.2f, 1.2f), 0f);
            if (wait > 0f) yield return new WaitForSecondsRealtime(wait);
            else yield return null;
        }
        _bodyText.text = _visibleLine;
        _bodyText.rectTransform.anchoredPosition = _textBasePosition;
    }

    private static bool IsKeyChar(char c)
    {
        return !char.IsWhiteSpace(c) && c != '，' && c != '、' && c != '。' && c != '？' && c != '！' && c != '…'
            && c != '—' && c != '：' && c != '；' && c != '\n';
    }

    private static float DelayFor(char c, float baseDelay)
    {
        if (c == '，' || c == '、') return baseDelay * 4.2f;
        if (c == '。' || c == '？' || c == '！') return baseDelay * 6.8f;
        if (c == '…') return baseDelay * 5.5f;
        if (c == '—') return baseDelay * 3.9f;
        return baseDelay;
    }

    private IEnumerator FadeTextTo(float target, float duration)
    {
        Color c = _bodyText.color;
        float from = c.a;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            Color n = _bodyText.color;
            n.a = Mathf.Lerp(from, target, Mathf.Clamp01(t / Mathf.Max(0.001f, duration)));
            _bodyText.color = n;
            yield return null;
        }
        Color f = _bodyText.color; f.a = target; _bodyText.color = f;
    }
}
