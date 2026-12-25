using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 故事演出：黑幕/插图、逐页打字机、2秒起跳/6.5秒自动、幕间淡黑、按幕音乐
public class StoryController : MonoBehaviour
{
    public RawImage backgroundImage;
    public RawImage textGradient;
    public Image fadeOverlay;
    public GameObject rainOverlay;
    public CanvasGroup endingTitleGroup;
    public Text bodyText;
    public Text speedHintText;
    public AudioSource rainAudio;
    public AudioSource sfxAudio;
    public AudioSource musicAudio;
    public AudioSource musicAudioB;
    public AudioSource ambienceAudio;
    public AudioClip[] keyClips;
    public AudioClip thunderClip;

    public StoryAct[] acts;

    public float charDelay = 0.09f;
    public float commaDelay = 0.38f;
    public float sentenceDelay = 0.62f;
    public float ellipsisDelay = 0.50f;
    public float dashDelay = 0.35f;
    public float keyVolume = 0.42f;
    public float brotherKeyVolume = 0.82f;
    public float brotherSpeedScale = 0.72f;
    public float emotionalKeyVolume = 0.66f;
    public float emotionalSpeedScale = 0.78f;
    public Color defaultTextColor = new Color(0.91f, 0.945f, 0.973f, 1f);
    public Color brotherTextColor = new Color(1f, 0.20f, 0.18f, 1f);
    public Color demonTextColor = new Color(0.70f, 0.53f, 0.86f, 1f);
    public float thunderVolume = 0.22f;
    public float rainVolume = 0.42f;
    public float silentDelay = 2.5f;
    public float rainFadeDuration = 3.2f;
    public float postRainDelay = 0.35f;
    public float autoAdvanceDelay = 3.0f;
    public float fadeOutDuration = 0.8f;
    public float blackHold = 0.4f;
    public float pageFadeDuration = 0.35f;
    public float actFadeInDuration = 0.55f;

    Coroutine _typingRoutine;
    Coroutine _rainRoutine;
    Coroutine _transitionRoutine;
    Coroutine _musicRoutine;
    Coroutine _ambienceRoutine;
    bool _typing;
    bool _finished;
    bool _transitioning;
    bool _speedUpTyping;
    int _actIndex;
    int _pageIndex;
    float _finishedAt;
    float _actStartTime;
    int _keyCounter;
    int _nextKeyAt;
    bool _brotherSpeaker;
    bool _emotionalSpeaker;
    bool _endingSequence;
    bool _activeMusicIsA = true;
    string _visibleLine;
    string _pageText;
    List<TypeStep> _steps = new List<TypeStep>();

    class TypeStep
    {
        public char c;
        public float extraPause;
    }

    StoryAct CurrentAct
    {
        get { return acts[Mathf.Clamp(_actIndex, 0, acts.Length - 1)]; }
    }

    string CurrentPage
    {
        get
        {
            StoryAct act = CurrentAct;
            return act.pages[Mathf.Clamp(_pageIndex, 0, act.pages.Length - 1)];
        }
    }

    void Start()
    {
        _actIndex = 0;
        _pageIndex = 0;
        if (speedHintText != null) speedHintText.enabled = false;
        if (fadeOverlay != null) fadeOverlay.color = new Color(0f, 0f, 0f, 0f);
        ApplyActVisuals();

        if (rainAudio != null)
        {
            rainAudio.loop = true;
            rainAudio.Stop();
            rainAudio.volume = 0f;
        }
        StartCoroutine(BeginStory());
    }

    void ApplyActVisuals()
    {
        StoryAct act = CurrentAct;
        bool image = act.useImage && act.background != null;

        if (backgroundImage != null)
        {
            backgroundImage.enabled = image;
            backgroundImage.texture = image ? act.background : null;
            if (image)
                backgroundImage.rectTransform.localScale = new Vector3(1.04f, 1.04f, 1f);
        }
        if (textGradient != null)
            textGradient.enabled = image;
        if (rainOverlay != null)
            rainOverlay.SetActive(act.useRain);

        if (bodyText != null)
        {
            Color c = bodyText.color;
            bodyText.color = new Color(c.r, c.g, c.b, 1f);
            RectTransform trt = bodyText.rectTransform;
            if (image)
            {
                bodyText.alignment = TextAnchor.LowerLeft;
                bodyText.fontSize = 34;
                bodyText.lineSpacing = 1.35f;
                trt.anchorMin = trt.anchorMax = new Vector2(0f, 0f);
                trt.pivot = new Vector2(0f, 0f);
                trt.anchoredPosition = new Vector2(120f, 85f);
                trt.sizeDelta = new Vector2(1500f, 430f);
            }
            else
            {
                bodyText.alignment = TextAnchor.MiddleCenter;
                bodyText.fontSize = (int)(act.fontSizeOverride > 0f ? act.fontSizeOverride : 44f);
                bodyText.lineSpacing = 1.15f;
                trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0.5f);
                trt.pivot = new Vector2(0.5f, 0.5f);
                trt.anchoredPosition = Vector2.zero;
                trt.sizeDelta = new Vector2(1760f, 560f);
            }
        }
        if (rainAudio != null && rainAudio.isPlaying && _actIndex > 0)
        {
            rainAudio.volume = act.rainVolumeOverride >= 0f ? act.rainVolumeOverride : rainVolume;
        }
        _actStartTime = Time.unscaledTime;
    }

    IEnumerator BeginStory()
    {
        // 前 1.5 秒纯黑、完全无声
        yield return new WaitForSecondsRealtime(silentDelay);

        PlayMusicForAct(CurrentAct, 2.0f);
        PlayAmbienceForAct(CurrentAct, 0.4f);
        if (rainAudio != null)
        {
            rainAudio.volume = 0f;
            if (rainAudio.clip != null) rainAudio.Play();
            _rainRoutine = StartCoroutine(FadeRain(rainVolume, rainFadeDuration));
        }
        yield return new WaitForSecondsRealtime(rainFadeDuration);

        if (sfxAudio != null && thunderClip != null)
            sfxAudio.PlayOneShot(thunderClip, thunderVolume);

        yield return new WaitForSecondsRealtime(postRainDelay);
        StartTyping();
    }

    IEnumerator FadeRain(float target, float duration)
    {
        if (rainAudio == null) yield break;
        float from = rainAudio.volume;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            rainAudio.volume = Mathf.Lerp(from, target, t / duration);
            yield return null;
        }
        rainAudio.volume = target;
    }

    void StartTyping()
    {
        if (_typingRoutine != null) StopCoroutine(_typingRoutine);
        string rawPage = CurrentPage;
        bool fastTag = rawPage.StartsWith("@快");
        bool purpleTag = rawPage.StartsWith("@紫");
        if (fastTag || purpleTag) rawPage = rawPage.Substring(2);
        _brotherSpeaker = rawPage.StartsWith("Lucien：") || rawPage.StartsWith("Luc：")
            || rawPage.StartsWith("弟弟：");
        _emotionalSpeaker = fastTag;
        bool demonSpeaker = rawPage.StartsWith("恶魔：") || purpleTag;
        _pageText = rawPage;
        ParseLine();
        PlayCuesForPage(_pageIndex);
        ApplyMusicCuesForPage(_pageIndex);
        bodyText.text = "";
        Color c = _brotherSpeaker ? brotherTextColor
                : demonSpeaker ? demonTextColor
                : defaultTextColor;
        bodyText.color = new Color(c.r, c.g, c.b, 1f);
        _typing = true;
        _finished = false;
        _speedUpTyping = false;
        if (speedHintText != null) speedHintText.enabled = true;
        _keyCounter = 0;
        _nextKeyAt = Random.Range(1, 3);
        _typingRoutine = StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        var sb = new StringBuilder();
        for (int i = 0; i < _steps.Count; i++)
        {
            char c = _steps[i].c;
            sb.Append(c);
            bodyText.text = sb.ToString();

            if (IsKeyChar(c))
            {
                _keyCounter++;
                if (_keyCounter >= _nextKeyAt)
                {
                    PlayKey();
                    _keyCounter = 0;
                    _nextKeyAt = Random.Range(1, 3);
                }
            }

            float stepDelay = DelayFor(c) + _steps[i].extraPause;
            if (_speedUpTyping) stepDelay *= 0.5f; // 打字途中点击：剩余文字两倍速
            yield return new WaitForSeconds(stepDelay);
        }

        bodyText.text = _visibleLine;
        _typing = false;
        if (speedHintText != null) speedHintText.enabled = false;
        _finished = true;
        _finishedAt = Time.unscaledTime;
        _typingRoutine = null;
    }

    bool IsKeyChar(char c)
    {
        return !char.IsWhiteSpace(c) && c != '，' && c != '、' && c != '。' && c != '？' && c != '！' && c != '…';
    }

    float DelayFor(char c)
    {
        float delay;
        if (c == '，' || c == '、') delay = commaDelay;
        else if (c == '。' || c == '？' || c == '！') delay = sentenceDelay;
        else if (c == '…') delay = ellipsisDelay;
        else if (c == '—') delay = dashDelay;
        else delay = charDelay;
        if (_brotherSpeaker) return delay * brotherSpeedScale;
        if (_emotionalSpeaker) return delay * emotionalSpeedScale;
        return delay;
    }

    // 台词里可写 {0.5}：额外停 0.5 秒，不显示在字幕中
    void ParseLine()
    {
        _steps.Clear();
        string line = _pageText;
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == '{')
            {
                int close = line.IndexOf('}', i + 1);
                if (close > i &&
                    float.TryParse(line.Substring(i + 1, close - i - 1),
                        NumberStyles.Float, CultureInfo.InvariantCulture, out float pause))
                {
                    if (_steps.Count > 0) _steps[_steps.Count - 1].extraPause += pause;
                    i = close;
                    continue;
                }
            }
            _steps.Add(new TypeStep { c = line[i], extraPause = 0f });
        }

        var sb = new StringBuilder(_steps.Count);
        foreach (var step in _steps) sb.Append(step.c);
        _visibleLine = sb.ToString();
    }

    void PlayKey()
    {
        if (sfxAudio == null || keyClips == null || keyClips.Length == 0) return;
        var clip = keyClips[Random.Range(0, keyClips.Length)];
        if (clip == null) return;
        sfxAudio.pitch = Random.Range(0.96f, 1.04f);
        float vol = _brotherSpeaker ? brotherKeyVolume
                  : _emotionalSpeaker ? emotionalKeyVolume
                  : keyVolume;
        sfxAudio.PlayOneShot(clip, vol);
    }

    void Update()
    {
        if (!_endingSequence && Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("MenuScene");
            return;
        }

        // 插图幕：极慢推近
        if (backgroundImage != null && backgroundImage.enabled && CurrentAct.useImage)
        {
            float s = 1.04f + 0.10f * Mathf.Clamp01((Time.unscaledTime - _actStartTime) / 18f);
            backgroundImage.rectTransform.localScale = new Vector3(s, s, 1f);
        }

        if (!_transitioning && _finished && !_typing)
        {
            float held = Time.unscaledTime - _finishedAt;
            if (held >= autoAdvanceDelay)
            {
                StartTransition();
                return;
            }
        }

        bool advance = Input.GetMouseButtonDown(0)
                       || Input.GetKeyDown(KeyCode.Space)
                       || Input.GetKeyDown(KeyCode.Return)
                       || Input.GetKeyDown(KeyCode.KeypadEnter);
        if (advance) Advance();
    }

    // 供测试和点击共用：打字中点击只把本页剩余打字加速到2倍；
    // 字一打完就允许立即点击翻页，不再等 minHold
    public void Advance()
    {
        if (_transitioning) return;
        if (_typing)
        {
            _speedUpTyping = true;
            return;
        }
        if (!_finished) return;
        StartTransition();
    }

    void StartTransition()
    {
        if (_transitioning || _typing || !_finished) return;
        StartCoroutine(NextPageOrAct());
    }

    IEnumerator NextPageOrAct()
    {
        if (_transitioning || _typing) yield break;
        _transitioning = true;
        _finished = false;
        StoryAct act = CurrentAct;

        // 同一幕还有下一段：只淡出文字，图像保持
        if (_pageIndex < act.pages.Length - 1)
        {
            yield return FadeTextTo(0f, pageFadeDuration);
            _pageIndex++;
            bodyText.text = "";
            Color c = bodyText.color;
            bodyText.color = new Color(c.r, c.g, c.b, 1f);
            _transitioning = false;
            StartTyping();
            yield break;
        }

        // 本幕结束：整屏慢慢淡到黑
        float outDuration = act.fadeOutDuration > 0f ? act.fadeOutDuration : fadeOutDuration;
        // W_tension 是 96 BPM 的 4/4 悬疑曲，回忆曲是 3/4 华尔兹
        // 不要把两种节拍网格叠在一起：让华尔兹跟着画面淡黑退场
        // 再让紧张曲从静默中开始
        if (_actIndex < acts.Length - 1)
        {
            StoryAct nextActForMusic = acts[_actIndex + 1];
            if (NeedsCleanTempoBreak(act, nextActForMusic))
            {
                FadeMusicOut(outDuration + Mathf.Max(0f, blackHold)
                    + Mathf.Max(0f, nextActForMusic.blackLeadIn));
            }
        }
        if (fadeOverlay != null)
        {
            fadeOverlay.gameObject.SetActive(true);
            yield return FadeOverlayTo(1f, outDuration);
        }
        bodyText.text = "";
        yield return new WaitForSecondsRealtime(blackHold);

        if (_actIndex < acts.Length - 1)
        {
            StoryAct nextAct = acts[_actIndex + 1];
            if (nextAct.enterCues != null)
            {
                foreach (StoryCue cue in nextAct.enterCues)
                {
                    if (cue == null || cue.clip == null) continue;
                    StartCoroutine(PlayCueDelayed(cue.clip, cue.volume, cue.delay));
                }
            }
            if (nextAct.blackLeadIn > 0f)
                yield return new WaitForSecondsRealtime(nextAct.blackLeadIn);

            _actIndex++;
            _pageIndex = 0;
            ApplyActVisuals();
            PlayMusicForAct(CurrentAct, 3.0f);
            PlayAmbienceForAct(CurrentAct, 1.0f);
            if (fadeOverlay != null)
                yield return FadeOverlayTo(0f, actFadeInDuration);
            _transitioning = false;
            StartTyping();
            yield break;
        }

        // 最后一幕：黑幕标题片尾，结束后进入游戏
        _endingSequence = true;
        _typing = false;
        _finished = false;
        StartCoroutine(PlayEndingSequence());
        yield break;
    }

    void PlayCuesForPage(int page)
    {
        StoryAct act = CurrentAct;
        if (act.cues == null) return;
        foreach (StoryCue cue in act.cues)
        {
            if (cue == null || cue.clip == null || cue.page != page) continue;
            StartCoroutine(PlayCueDelayed(cue.clip, cue.volume, cue.delay));
        }
    }

    IEnumerator PlayCueDelayed(AudioClip clip, float volume, float delay)
    {
        if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
        if (sfxAudio != null && clip != null)
        {
            sfxAudio.pitch = 1f;
            sfxAudio.PlayOneShot(clip, volume);
        }
    }

    void ApplyMusicCuesForPage(int page)
    {
        StoryAct act = CurrentAct;
        if (act.musicCues == null) return;
        foreach (StoryMusicCue cue in act.musicCues)
        {
            if (cue == null || cue.clip == null || cue.page != page) continue;
            if (cue.delay > 0f)
                StartCoroutine(DelayedMusicCue(cue));
            else
                StartMusicCue(cue);
        }
    }

    IEnumerator DelayedMusicCue(StoryMusicCue cue)
    {
        yield return new WaitForSecondsRealtime(cue.delay);
        StartMusicCue(cue);
    }

    void StartMusicCue(StoryMusicCue cue)
    {
        if (_musicRoutine != null) StopCoroutine(_musicRoutine);
        _musicRoutine = StartCoroutine(CrossfadeMusic(cue.clip, cue.volume, cue.fadeDuration));
    }

    IEnumerator FadeTextTo(float target, float duration)
    {
        Color c = bodyText.color;
        float from = c.a;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            bodyText.color = new Color(c.r, c.g, c.b, Mathf.Lerp(from, target, k));
            yield return null;
        }
        bodyText.color = new Color(c.r, c.g, c.b, target);
    }

    IEnumerator FadeOverlayTo(float target, float duration)
    {
        if (fadeOverlay == null) yield break;
        Color c = fadeOverlay.color;
        float from = c.a;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            fadeOverlay.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, target, k));
            yield return null;
        }
        fadeOverlay.color = new Color(0f, 0f, 0f, target);
    }

    void PlayMusicForAct(StoryAct act, float fadeDuration)
    {
        if (_musicRoutine != null) StopCoroutine(_musicRoutine);
        _musicRoutine = StartCoroutine(CrossfadeMusic(act.music, act.musicVolume, fadeDuration,
            act.musicVolumeEnd, act.musicRampDuration));
    }

    // 故事配乐里唯一硬切的节拍变化是华尔兹与 W_tension 之间
    // 这两个接缝先留出干净气口，避免 3/4 和 4/4 叠在一起
    bool NeedsCleanTempoBreak(StoryAct from, StoryAct to)
    {
        if (from == null || to == null || from.music == null || to.music == null) return false;
        if (from.music == to.music) return false;
        return from.music.name == "W_tension" || to.music.name == "W_tension";
    }

    void PlayAmbienceForAct(StoryAct act, float fadeDuration)
    {
        if (_ambienceRoutine != null) StopCoroutine(_ambienceRoutine);
        _ambienceRoutine = StartCoroutine(CrossfadeAmbience(act.ambience, act.ambienceVolume, fadeDuration));
    }

    IEnumerator CrossfadeAmbience(AudioClip clip, float targetVolume, float duration)
    {
        if (ambienceAudio == null) yield break;

        if (clip == null)
        {
            if (ambienceAudio.isPlaying)
            {
                float from = ambienceAudio.volume;
                float t = 0f;
                while (t < duration)
                {
                    t += Time.unscaledDeltaTime;
                    ambienceAudio.volume = Mathf.Lerp(from, 0f, Mathf.Clamp01(t / duration));
                    yield return null;
                }
                ambienceAudio.Stop();
            }
            yield break;
        }

        if (ambienceAudio.clip == clip)
        {
            if (!ambienceAudio.isPlaying)
            {
                ambienceAudio.volume = 0f;
                ambienceAudio.Play();
            }
            float fromSame = ambienceAudio.volume;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                ambienceAudio.volume = Mathf.Lerp(fromSame, targetVolume, Mathf.Clamp01(t / duration));
                yield return null;
            }
            ambienceAudio.volume = targetVolume;
            yield break;
        }

        if (ambienceAudio.isPlaying)
        {
            float fromOther = ambienceAudio.volume;
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.unscaledDeltaTime;
                ambienceAudio.volume = Mathf.Lerp(fromOther, 0f, Mathf.Clamp01(t / 0.5f));
                yield return null;
            }
            ambienceAudio.Stop();
        }

        ambienceAudio.clip = clip;
        ambienceAudio.loop = true;
        ambienceAudio.volume = 0f;
        ambienceAudio.Play();

        float t2 = 0f;
        while (t2 < duration)
        {
            t2 += Time.unscaledDeltaTime;
            ambienceAudio.volume = Mathf.Lerp(0f, targetVolume, Mathf.Clamp01(t2 / duration));
            yield return null;
        }
        ambienceAudio.volume = targetVolume;
    }

    IEnumerator CrossfadeMusic(AudioClip clip, float targetVolume, float duration, float endVolume = 0f, float rampDuration = 0f)
    {
        if (musicAudio == null) yield break;
        AudioSource a = musicAudio;
        AudioSource b = musicAudioB;
        AudioSource current = _activeMusicIsA ? a : b;
        AudioSource other = _activeMusicIsA ? b : a;

        if (clip == null)
        {
            float fromA = a.isPlaying ? a.volume : 0f;
            float fromB = b != null && b.isPlaying ? b.volume : 0f;
            if (fromA > 0f || fromB > 0f)
            {
                float t = 0f;
                while (t < duration)
                {
                    t += Time.unscaledDeltaTime;
                    float k = Mathf.Clamp01(t / duration);
                    a.volume = fromA * (1f - k);
                    if (b != null) b.volume = fromB * (1f - k);
                    yield return null;
                }
            }
            a.Stop();
            if (b != null) b.Stop();
            _activeMusicIsA = true;
            yield break;
        }

        if (current == null) current = a;
        if (current.clip == clip)
        {
            if (!current.isPlaying)
            {
                current.volume = 0f;
                current.Play();
            }
            float fromSame = current.volume;
            float fromOther = other != null && other.isPlaying ? other.volume : 0f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / duration);
                current.volume = Mathf.Lerp(fromSame, targetVolume, k);
                if (other != null) other.volume = Mathf.Lerp(fromOther, 0f, k);
                yield return null;
            }
            current.volume = targetVolume;
            if (other != null) { other.volume = 0f; other.Stop(); }
            if (endVolume > targetVolume && rampDuration > 0f)
                yield return RampMusic(current, targetVolume, endVolume, rampDuration);
            yield break;
        }

        // 真正重叠的交叉淡化：旧曲继续放，新曲同时淡入，再停旧曲
        if (b == null) yield break;
        if (other.isPlaying) other.Stop();
        other.clip = clip;
        other.loop = true;
        other.volume = 0f;
        other.Play();

        float fromOld = current.isPlaying ? current.volume : 0f;
        float t2 = 0f;
        while (t2 < duration)
        {
            t2 += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t2 / duration);
            float oldGain = Mathf.Cos(k * Mathf.PI * 0.5f);
            float newGain = Mathf.Sin(k * Mathf.PI * 0.5f);
            current.volume = fromOld * oldGain;
            other.volume = targetVolume * newGain;
            yield return null;
        }
        current.volume = 0f;
        current.Stop();
        other.volume = targetVolume;
        _activeMusicIsA = !_activeMusicIsA;
        if (endVolume > targetVolume && rampDuration > 0f)
            yield return RampMusic(other, targetVolume, endVolume, rampDuration);
    }

    IEnumerator RampMusic(AudioSource source, float fromVolume, float toVolume, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(fromVolume, toVolume, Mathf.Clamp01(t / duration));
            yield return null;
        }
        source.volume = toVolume;
    }

    void FadeMusicOut(float duration)
    {
        if (_musicRoutine != null) StopCoroutine(_musicRoutine);
        _musicRoutine = StartCoroutine(CrossfadeMusic(null, 0f, duration));
    }

    IEnumerator PlayEndingSequence()
    {
        if (endingTitleGroup != null)
        {
            endingTitleGroup.gameObject.SetActive(true);
            endingTitleGroup.alpha = 0f;
        }

        // 标题总计 7 秒：淡入 1.5s，停留 2.5s，最后 3s 淡出
        yield return FadeTitleTo(1f, 1.5f);
        yield return new WaitForSecondsRealtime(2.5f);

        // 标题最后 3 秒开始淡出音乐，标题消失后再继续 4 秒（总 7 秒，匀速）
        FadeMusicOut(7.0f);
        if (rainAudio != null)
        {
            if (_rainRoutine != null) StopCoroutine(_rainRoutine);
            _rainRoutine = StartCoroutine(FadeRain(0f, 7.0f));
        }
        if (ambienceAudio != null)
        {
            if (_ambienceRoutine != null) StopCoroutine(_ambienceRoutine);
            _ambienceRoutine = StartCoroutine(CrossfadeAmbience(null, 0f, 7.0f));
        }
        yield return FadeTitleTo(0f, 3.0f);
        if (endingTitleGroup != null) endingTitleGroup.gameObject.SetActive(false);

        // 标题消失后，音乐继续淡 4 秒
        yield return new WaitForSecondsRealtime(4.0f);

        // 故事音乐收干净后交棒给正式场景：黑幕先不揭开，
        // SampleScene 的 DuelIntroSequence 负责雨声先响 2 秒、音乐再响 2.5 秒、淡入 3 秒后显示规则
        if (musicAudio != null) musicAudio.Stop();
        if (musicAudioB != null) musicAudioB.Stop();
        if (rainAudio != null) { rainAudio.volume = 0f; rainAudio.Stop(); }
        if (ambienceAudio != null) ambienceAudio.Stop();
        if (sfxAudio != null) sfxAudio.Stop();
        SceneManager.LoadScene("SampleScene");
    }

    IEnumerator FadeTitleTo(float target, float duration)
    {
        if (endingTitleGroup == null) yield break;
        float from = endingTitleGroup.alpha;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            endingTitleGroup.alpha = Mathf.Lerp(from, target, Mathf.Clamp01(t / duration));
            yield return null;
        }
        endingTitleGroup.alpha = target;
    }

}
