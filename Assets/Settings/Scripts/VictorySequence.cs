using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 胜利（玩家击杀恶魔）和平局（双方弹匣都空且都活着）共用的收尾演出
// 对峙只放雨声和对白打字机，无 BGM。对方说“你是谁。”后正好停 2 秒，再快速打出“你到底是谁！”
// 平局有另一套对峙台词：Victor 存活，说“你竟然活了下来”，接着说“真扫兴”……
// 响指：响起的同时画面立刻全黑并切断雨声和配乐，响指音只保留 3.5 秒
// 3.5 秒后让雨声和 BGM 一起用 3 秒回升，之后恢复打字机
public class VictorySequence : MonoBehaviour
{
    private const string VictoryResourceDir = "Victory/";

    private GameManager _gm;
    private DuelMusicController _duelMusic;

    private Canvas _overlay;
    private Image _black;
    private RawImage _familyImage;
    private RawImage _gradient;
    private Text _bodyText;

    private AudioSource _snapAudio;
    private AudioSource _keyAudio;
    private AudioSource _memoryBgm;
    private AudioSource _memoryRain;

    private AudioClip[] _keyClips;
    private AudioClip _snapClip;
    private AudioClip _bgmClip;
    private AudioClip _rainClip;
    private Texture2D _warmTexture;
    private Font _font;

    private bool _running;
    private bool _waitingForAdvance;
    private bool _advanceRequested;
    private float _advanceAllowedAt;
    private float _autoAdvanceAt;
    private bool _imageShown;
    private float _imageShownAt;
    private int _keyCounter;
    private int _nextKeyAt;
    private bool _demonLine;
    private bool _aggressiveLine;
    private bool _drawDialogue;
    private float _currentCharDelay = 0.09f;
    private float _currentCommaDelay = 0.38f;
    private float _currentSentenceDelay = 0.62f;
    private float _currentEllipsisDelay = 0.50f;
    private float _currentDashDelay = 0.35f;
    private float _currentKeyVolume = 0.42f;
    private int _currentKeyEveryMin = 1;
    private int _currentKeyEveryMax = 3;
    private float _currentKeyPitchJitter = 0.04f;

    private readonly List<TypeStep> _steps = new List<TypeStep>();
    private string _visibleLine;
    private Coroutine _typingRoutine;

    private const float MinHold = 2.0f;
    private const float AutoAdvanceDelay = 3.0f; // 与 StoryController 实际自动推进时间一致
    private const float TextFadeSeconds = 0.35f;
    private const float SnapAudioSeconds = 3.5f;
    private const float MemoryFadeSeconds = 3.0f;
    private const float BgmTargetVolume = 0.62f;
    private const float RainTargetVolume = 0.36f;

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

    public void BeginVictory() { BeginEnding(false); }
    public void BeginDraw() { BeginEnding(true); }

    private void BeginEnding(bool drawDialogue)
    {
        if (_running) return;
        _running = true;
        _drawDialogue = drawDialogue;

        if (_gm == null) _gm = GetComponent<GameManager>();
        _duelMusic = FindObjectOfType<DuelMusicController>();

        _snapClip = Resources.Load<AudioClip>(VictoryResourceDir + "snap_finger");
        _bgmClip = Resources.Load<AudioClip>(VictoryResourceDir + "bgm_two_layers_raw");
        _rainClip = Resources.Load<AudioClip>(VictoryResourceDir + "rain_loop");
        _warmTexture = Resources.Load<Texture2D>(VictoryResourceDir + "warm_family_home");
        _font = Resources.Load<Font>(VictoryResourceDir + "ark_pixel");

        _keyClips = new AudioClip[6];
        for (int i = 0; i < 6; i++)
            _keyClips[i] = Resources.Load<AudioClip>(VictoryResourceDir + "typewriter_key_0" + (i + 1));

        HideGameplayHud();
        BuildOverlay();
        StopNonAmbientGameplayAudio();

        if (_snapClip == null) Debug.LogError("[Victory] snap_finger.mp3 missing in Resources/Victory");
        if (_bgmClip == null) Debug.LogError("[Victory] bgm_two_layers_raw.wav missing in Resources/Victory");
        if (_rainClip == null) Debug.LogError("[Victory] rain_loop.wav missing in Resources/Victory");
        if (_warmTexture == null) Debug.LogWarning("[Victory] warm_family_home.png missing");
        if (_font == null) Debug.LogWarning("[Victory] ArkPixel font missing");

        StartCoroutine(RunVictory());
    }

    // 隐藏整个游戏 HUD，但对白期间保留天台、雨和恶魔背景
    // 背景让响指突然切黑更有冲击力
    private void HideGameplayHud()
    {
        HashSet<string> keep = new HashSet<string>
        {
            "BG_RooftopV5", "DuelCloudsFX", "DuelRainFX", "DuelDemonV5"
        };
        Canvas[] canvases = FindObjectsOfType<Canvas>();
        foreach (Canvas c in canvases)
        {
            if (c == null || c.gameObject.name == "VictoryOverlayCanvas") continue;
            Transform t = c.transform;
            for (int i = 0; i < t.childCount; i++)
            {
                GameObject go = t.GetChild(i).gameObject;
                if (keep.Contains(go.name)) continue;
                go.SetActive(false);
            }
        }
    }

    private void StopNonAmbientGameplayAudio()
    {
        // 停止枪声尾音、耳鸣和 UI 点击音，让 DuelMusicController 淡出 BGM
        // 并保留雨声层，雨声会在响指峰值被切掉
        AudioSource[] all = FindObjectsOfType<AudioSource>(true);
        foreach (AudioSource s in all)
        {
            if (s == null) continue;
            if (_duelMusic != null && s.transform.IsChildOf(_duelMusic.transform)) continue;
            s.Stop();
        }
        DuelHitFeedback hf = FindObjectOfType<DuelHitFeedback>();
        if (hf != null && hf.ringAudio != null) hf.ringAudio.Stop();
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private GameObject MakeImage(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>());
        Image img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return go;
    }

    private GameObject MakeRawImage(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>());
        RawImage img = go.GetComponent<RawImage>();
        img.color = color;
        img.raycastTarget = false;
        return go;
    }

    private void BuildOverlay()
    {
        GameObject root = new GameObject("VictoryOverlayCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        _overlay = root.GetComponent<Canvas>();
        _overlay.renderMode = RenderMode.ScreenSpaceOverlay;
        _overlay.sortingOrder = 30000;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // 从后到前：黑色遮罩、暖色家中画面、底部文字渐变层、文字
        GameObject blackGo = MakeImage("BlackCover", root.transform, new Color(0f, 0f, 0f, 0f));
        _black = blackGo.GetComponent<Image>();
        _black.raycastTarget = true;

        GameObject imgGo = MakeRawImage("WarmHomeImage", root.transform, new Color(1f, 1f, 1f, 0f));
        _familyImage = imgGo.GetComponent<RawImage>();
        _familyImage.texture = _warmTexture;

        GameObject gradGo = MakeRawImage("TextGradient", root.transform, new Color(1f, 1f, 1f, 1f));
        _gradient = gradGo.GetComponent<RawImage>();
        _gradient.texture = BuildGradientTexture();

        GameObject textGo = new GameObject("VictoryBodyText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textGo.transform.SetParent(root.transform, false);
        _bodyText = textGo.GetComponent<Text>();
        _bodyText.font = _font != null ? _font : Resources.GetBuiltinResource<Font>("Arial.ttf");
        _bodyText.raycastTarget = false;
        _bodyText.supportRichText = false;
        _bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
        _bodyText.verticalOverflow = VerticalWrapMode.Overflow;
        _bodyText.alignment = TextAnchor.LowerLeft;
        _bodyText.fontSize = 34;
        _bodyText.lineSpacing = 1.35f;
        _bodyText.color = new Color(0.91f, 0.945f, 0.973f, 1f);
        _bodyText.text = "";

        if (_font != null && _font.material != null && _font.material.mainTexture != null)
            _font.material.mainTexture.filterMode = FilterMode.Point;

        // 专门用于 2D 音效的音源
        _snapAudio = gameObject.AddComponent<AudioSource>();
        _snapAudio.playOnAwake = false;
        _snapAudio.loop = false;
        _snapAudio.spatialBlend = 0f;

        _keyAudio = gameObject.AddComponent<AudioSource>();
        _keyAudio.playOnAwake = false;
        _keyAudio.loop = false;
        _keyAudio.spatialBlend = 0f;

        _memoryBgm = gameObject.AddComponent<AudioSource>();
        _memoryBgm.playOnAwake = false;
        _memoryBgm.loop = true;
        _memoryBgm.spatialBlend = 0f;
        _memoryBgm.volume = 0f;
        _memoryBgm.clip = _bgmClip;

        _memoryRain = gameObject.AddComponent<AudioSource>();
        _memoryRain.playOnAwake = false;
        _memoryRain.loop = true;
        _memoryRain.spatialBlend = 0f;
        _memoryRain.volume = 0f;
        _memoryRain.clip = _rainClip;

        SetImageTextLayout();
        _gradient.color = new Color(1f, 1f, 1f, 1f);
    }

    private Texture2D BuildGradientTexture()
    {
        Texture2D tex = new Texture2D(2, 256, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        Color[] px = new Color[2 * 256];
        for (int y = 0; y < 256; y++)
        {
            // 贴图 y=0 是屏幕底部，这里的压暗最强
            float k = 1f - y / 255f;
            float a = Mathf.SmoothStep(0f, 0.70f, k);
            px[y * 2] = new Color(0f, 0f, 0f, a);
            px[y * 2 + 1] = new Color(0f, 0f, 0f, a);
        }
        tex.SetPixels(px);
        tex.Apply();
        return tex;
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
    }

    private void SetBlackTextLayout()
    {
        if (_bodyText == null) return;
        RectTransform rt = _bodyText.rectTransform;
        _bodyText.alignment = TextAnchor.MiddleCenter;
        _bodyText.fontSize = 48;
        _bodyText.lineSpacing = 1.15f;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(1760f, 560f);
    }

    // 赌桌对峙时仍用居中排版，但整体上抬到恶魔头顶上方留出一段空隙；
    // 响指后的黑屏独白继续使用 SetBlackTextLayout() 的屏幕正中
    private void SetConfrontationTextLayout()
    {
        SetBlackTextLayout();
        if (_bodyText != null)
            _bodyText.rectTransform.anchoredPosition = new Vector2(0f, 190f);
    }

    IEnumerator PlayVictoryConfrontation()
    {
        yield return TypeLine("你是谁。", false, false);
        yield return new WaitForSecondsRealtime(2.0f);
        yield return FadeTextTo(0f, 0.20f);

        yield return TypeLine("你到底是谁！", false, true);
        yield return new WaitForSecondsRealtime(1.1f);
        yield return FadeTextTo(0f, 0.22f);

        yield return TypeLine("恶魔：Victor，你知道我是谁。", true, false);
        yield return new WaitForSecondsRealtime(0.8f);
    }

    IEnumerator PlayDrawConfrontation()
    {
        yield return TypeLine("恶魔：你竟然活了下来。", true, false);
        yield return new WaitForSecondsRealtime(0.5f); // 半拍
        yield return FadeTextTo(0f, 0.16f);

        yield return TypeLine("恶魔：……真扫兴。", true, false);
        yield return new WaitForSecondsRealtime(0.8f);
        yield return FadeTextTo(0f, 0.18f);

        yield return TypeLine("你到底是谁？", false, true); // 急促文字
        yield return new WaitForSecondsRealtime(1.2f);    // 恶魔停顿了一会儿
        yield return FadeTextTo(0f, 0.18f);

        yield return TypeLine("恶魔：........", true, false);
        yield return new WaitForSecondsRealtime(0.8f);
        yield return FadeTextTo(0f, 0.18f);

        yield return TypeLine("你他妈到底是谁！回答我！", false, true);
        yield return new WaitForSecondsRealtime(1.0f);
        yield return FadeTextTo(0f, 0.20f);

        yield return TypeLine("恶魔：Victor，这局就算你赢了…", true, false);
        yield return new WaitForSecondsRealtime(0.8f);
    }

    private IEnumerator RunVictory()
    {
        // BeginVictory 之前已经走完 2.5 秒的结果保持
        // 此时第三阶段 BGM 和心跳已淡完，UI 也隐藏了
        // 对白显示在画面中央，后面仍看得到牌桌和恶魔
        SetConfrontationTextLayout();
        _gradient.color = new Color(1f, 1f, 1f, 0f);
        yield return null;

        if (_drawDialogue) yield return PlayDrawConfrontation();
        else yield return PlayVictoryConfrontation();

        // 响指响起就立刻全黑，并切断雨声和配乐
        _snapAudio.clip = _snapClip;
        _snapAudio.volume = 1f;
        _snapAudio.Play();

        _bodyText.text = "";
        _black.color = new Color(0f, 0f, 0f, 1f);
        _gradient.color = new Color(1f, 1f, 1f, 0f);
        StopAllAudioExceptSnap();

        // 响指音只播 3.5 秒，到点立刻切掉
        yield return new WaitForSecondsRealtime(SnapAudioSeconds);
        _snapAudio.Stop();

        // 雨声和 BGM 一起从 0 开始，在正好 3 秒内回升
        _memoryRain.clip = _rainClip;
        _memoryRain.volume = 0f;
        _memoryRain.Play();
        _memoryBgm.clip = _bgmClip;
        _memoryBgm.volume = 0f;
        _memoryBgm.Play();
        float t = 0f;
        while (t < MemoryFadeSeconds)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / MemoryFadeSeconds);
            float e = Mathf.SmoothStep(0f, 1f, k);
            _memoryRain.volume = e * RainTargetVolume;
            _memoryBgm.volume = e * BgmTargetVolume;
            yield return null;
        }
        _memoryRain.volume = RainTargetVolume;
        _memoryBgm.volume = BgmTargetVolume;

        // 这时才恢复打字机，黑屏，居中文字
        SetBlackTextLayout();
        _gradient.color = new Color(1f, 1f, 1f, 0f);
        yield return TypeLine("……梦？", false, false);
        yield return WaitForAdvanceAndFade();

        yield return TypeLine("我怎么会在这种地方。", false, false);
        yield return WaitForAdvanceAndFade();

        // 最后一句只打一半，故意不完成
        yield return TypeLine("那场雨……那把枪……", false, false, 5);
        yield return new WaitForSecondsRealtime(2.0f);
        yield return FadeTextTo(0f, TextFadeSeconds);

        // 暖色的家中画面从打字文字后方慢慢显现
        SetImageTextLayout();
        _imageShown = true;
        _imageShownAt = Time.unscaledTime;
        _familyImage.rectTransform.localScale = Vector3.one;
        _familyImage.color = new Color(1f, 1f, 1f, 0f);
        _gradient.color = new Color(1f, 1f, 1f, 0f);
        float imgT = 0f;
        while (imgT < 2.4f)
        {
            imgT += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(imgT / 2.4f);
            float e = Mathf.SmoothStep(0f, 1f, k);
            _familyImage.color = new Color(1f, 1f, 1f, e);
            _gradient.color = new Color(1f, 1f, 1f, e);
            yield return null;
        }
        _familyImage.color = Color.white;
        _gradient.color = Color.white;

        yield return TypeLine("我不记得后来发生了什么。", false, false);
        yield return WaitForAdvanceAndFade();

        yield return TypeLine("只记得做了一场很长、很冷的梦。", false, false);
        yield return WaitForAdvanceAndFade();

        yield return TypeLine("醒来时，一切都在。", false, false);
        yield return WaitForAdvanceAndFade();

        // 把家中画面和文字慢慢淡到黑
        yield return FadeImageTo(0f, 3.2f);
        _imageShown = false;
        SetBlackTextLayout();
        _bodyText.text = "";
        _bodyText.color = new Color(0.91f, 0.945f, 0.973f, 1f);
        yield return new WaitForSecondsRealtime(0.7f);

        yield return TypeLine("未完待续.......", false, false);
        yield return WaitForAdvanceAndFade(true);

        // 演出结束，回主菜单
        SceneManager.LoadScene("MenuScene");
    }

    private void StopAllAudioExceptSnap()
    {
        if (_duelMusic != null) _duelMusic.SilenceAllNow();
        AudioSource[] all = FindObjectsOfType<AudioSource>(true);
        foreach (AudioSource s in all)
        {
            if (s == null || s == _snapAudio) continue;
            s.Stop();
        }
    }

    private IEnumerator FadeImageTo(float targetAlpha, float duration)
    {
        float fromImg = _familyImage.color.a;
        float fromGrad = _gradient.color.a;
        float fromTxt = _bodyText.color.a;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            _familyImage.color = new Color(1f, 1f, 1f, Mathf.Lerp(fromImg, targetAlpha, k));
            _gradient.color = new Color(1f, 1f, 1f, Mathf.Lerp(fromGrad, targetAlpha, k));
            Color c = _bodyText.color; c.a = Mathf.Lerp(fromTxt, 0f, k); _bodyText.color = c;
            yield return null;
        }
        _familyImage.color = new Color(1f, 1f, 1f, targetAlpha);
        _gradient.color = new Color(1f, 1f, 1f, targetAlpha);
        Color c2 = _bodyText.color; c2.a = 0f; _bodyText.color = c2;
    }

    private IEnumerator TypeLine(string line, bool demon, bool aggressive, int stopAfterChars = 0)
    {
        _bodyText.text = "";
        _bodyText.color = new Color(0.91f, 0.945f, 0.973f, 1f);
        if (demon) _bodyText.color = new Color(0.70f, 0.53f, 0.86f, 1f);

        _demonLine = demon;
        _aggressiveLine = aggressive;
        if (aggressive)
        {
            _currentCharDelay = 0.042f;
            _currentCommaDelay = 0.20f;
            _currentSentenceDelay = 0.24f;
            _currentEllipsisDelay = 0.18f;
            _currentDashDelay = 0.16f;
            _currentKeyVolume = 0.92f;
            _currentKeyEveryMin = 1;
            _currentKeyEveryMax = 2;
            _currentKeyPitchJitter = 0.04f;
        }
        else
        {
            _currentCharDelay = 0.09f;
            _currentCommaDelay = 0.38f;
            _currentSentenceDelay = 0.62f;
            _currentEllipsisDelay = 0.50f;
            _currentDashDelay = 0.35f;
            _currentKeyVolume = 0.42f;
            _currentKeyEveryMin = 1;
            _currentKeyEveryMax = 3;
            _currentKeyPitchJitter = 0.04f;
        }

        ParseLine(line);
        _keyCounter = 0;
        _nextKeyAt = Random.Range(_currentKeyEveryMin, _currentKeyEveryMax + 1);
        _typingRoutine = StartCoroutine(TypeSteps(stopAfterChars));
        yield return _typingRoutine;
        _typingRoutine = null;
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

    private IEnumerator TypeSteps(int stopAfterChars)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < _steps.Count; i++)
        {
            if (stopAfterChars > 0 && i >= stopAfterChars)
            {
                _bodyText.text = sb.ToString();
                _typingRoutine = null;
                yield break;
            }
            char c = _steps[i].c;
            sb.Append(c);
            _bodyText.text = sb.ToString();
            if (IsKeyChar(c))
            {
                _keyCounter++;
                if (_keyCounter >= _nextKeyAt)
                {
                    PlayKey();
                    _keyCounter = 0;
                    _nextKeyAt = Random.Range(_currentKeyEveryMin, _currentKeyEveryMax + 1);
                }
            }
            float delay = DelayFor(c) + _steps[i].extraPause;
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            else yield return null;
        }
        _bodyText.text = _visibleLine;
    }

    private static bool IsKeyChar(char c)
    {
        return !char.IsWhiteSpace(c) && c != '，' && c != '、' && c != '。' && c != '？' && c != '！' && c != '…'
            && c != '—' && c != '：' && c != '；';
    }

    private float DelayFor(char c)
    {
        float d;
        if (c == '，' || c == '、') d = _currentCommaDelay;
        else if (c == '。' || c == '？' || c == '！') d = _currentSentenceDelay;
        else if (c == '…') d = _currentEllipsisDelay;
        else if (c == '—') d = _currentDashDelay;
        else d = _currentCharDelay;
        return d;
    }

    private void PlayKey()
    {
        if (_keyAudio == null || _keyClips == null || _keyClips.Length == 0) return;
        AudioClip clip = _keyClips[Random.Range(0, _keyClips.Length)];
        if (clip == null) return;
        _keyAudio.pitch = Random.Range(1f - _currentKeyPitchJitter, 1f + _currentKeyPitchJitter);
        _keyAudio.PlayOneShot(clip, _currentKeyVolume);
    }

    private IEnumerator WaitForAdvanceAndFade(bool finalLine = false)
    {
        _advanceRequested = false;
        _advanceAllowedAt = Time.unscaledTime + MinHold;
        _autoAdvanceAt = Time.unscaledTime + AutoAdvanceDelay;
        _waitingForAdvance = true;
        while (!_advanceRequested && Time.unscaledTime < _autoAdvanceAt)
            yield return null;
        _waitingForAdvance = false;
        _advanceRequested = false;
        yield return FadeTextTo(0f, TextFadeSeconds);
        _bodyText.text = "";
        _bodyText.color = new Color(0.91f, 0.945f, 0.973f, 1f);
    }

    // PlayMode 验收和未来输入转发的公共入口
    // 沿用故事规则：这一行全部打完并等满 2 秒停顿后才允许推进
    public void Advance()
    {
        if (!_waitingForAdvance) return;
        if (Time.unscaledTime < _advanceAllowedAt) return;
        _advanceRequested = true;
    }

    private IEnumerator FadeTextTo(float target, float duration)
    {
        Color c = _bodyText.color;
        float from = c.a;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / Mathf.Max(0.001f, duration));
            Color n = _bodyText.color; n.a = Mathf.Lerp(from, target, k); _bodyText.color = n;
            yield return null;
        }
        Color f = _bodyText.color; f.a = target; _bodyText.color = f;
    }

    void Update()
    {
        if (_imageShown && _familyImage != null)
        {
            float k = Mathf.Clamp01((Time.unscaledTime - _imageShownAt) / 24f);
            float s = 1.04f + 0.06f * k;
            _familyImage.rectTransform.localScale = new Vector3(s, s, 1f);
        }

        if (!_waitingForAdvance) return;
        if (Time.unscaledTime < _advanceAllowedAt) return;
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)
            || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            _advanceRequested = true;
    }
}
