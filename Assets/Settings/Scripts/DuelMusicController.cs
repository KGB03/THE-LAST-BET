using System.Collections;
using UnityEngine;

// 对赌音乐：三段 BGM 与三层雨声分开管理，按总血量/剩余实弹阶段无缝切换
// 三个 BGM 声源和三个雨声声源各自循环，用 DSP 时钟对齐并在整小节处交叉淡化
// 心跳只在二、三阶段进入；枪声时短暂压低，死亡重开或胜负演出时按流程停声
public class DuelMusicController : MonoBehaviour
{
    public AudioClip[] bgmClips = new AudioClip[3];
    public AudioClip[] rainClips = new AudioClip[3];

    [Header("音量")]
    [Range(0f, 1f)] public float musicVolume = 0.8f;
    [Range(0f, 1f)] public float rainVolume = 0.8f;

    [Header("循环 / 换段")]
    public float barLength = 3f;       // 80 BPM 4/4：一小节 3 秒
    public float fadeDuration = 3f;    // 换段交叉淡化用一小节
    [Header("v5 开场")]
    public float introRainLeadSeconds = 6f; // 场景载入后先只听见雨声，再进入 BGM
    public float introRainFadeSeconds = 6f; // 整段雨声先导都用于慢慢增强（SmoothStep，起始几乎无声）

    [Header("二 / 三阶段心跳")]
    public AudioClip heartbeatClip;
    [Range(0f, 1f)] public float heartbeatPhase2Volume = 0.24f;
    [Range(0f, 1f)] public float heartbeatPhase3Volume = 0.46f;
    public float heartbeatFadeSeconds = 0.9f;

    [Header("枪声闪避")]
    [Range(0f, 1f)] public float shotDuckLevel = 0.22f;
    public float shotDuckHoldSeconds = 0.32f;
    public float shotDuckReleaseSeconds = 0.55f;

    private AudioSource[] bgmSources = new AudioSource[3];
    private AudioSource[] rainSources = new AudioSource[3];
    private AudioSource heartbeatSource;
    private GameManager gameManager;

    private float startDspTime;
    private bool started;
    private bool gameOverFading;
    private int activePhase = 1;
    private int targetPhase = 1;

    private bool pending;
    private float pendingStartDsp;
    private bool fading;
    private float fadeStartDsp;
    private int fadeFromPhase = 1;
    private int fadeToPhase = 1;
    private float introRainGain;
    private float duckFactor = 1f;
    private Coroutine duckRoutine;
    private float heartbeatGain;

    void Awake()
    {
        gameManager = GetComponent<GameManager>();
        if (gameManager == null) gameManager = FindObjectOfType<GameManager>();
        BuildSources();
    }

    void BuildSources()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject bgmGo = new GameObject("BGM_Phase" + (i + 1));
            bgmGo.transform.SetParent(transform, false);
            AudioSource bgm = bgmGo.AddComponent<AudioSource>();
            bgm.clip = (bgmClips != null && i < bgmClips.Length) ? bgmClips[i] : null;
            bgm.loop = true;
            bgm.playOnAwake = false;
            bgm.spatialBlend = 0f;
            bgm.volume = 0f;
            bgmSources[i] = bgm;

            GameObject rainGo = new GameObject("Rain_Phase" + (i + 1));
            rainGo.transform.SetParent(transform, false);
            AudioSource rain = rainGo.AddComponent<AudioSource>();
            rain.clip = (rainClips != null && i < rainClips.Length) ? rainClips[i] : null;
            rain.loop = true;
            rain.playOnAwake = false;
            rain.spatialBlend = 0f;
            rain.volume = 0f;
            rainSources[i] = rain;
        }

        GameObject heartGo = new GameObject("Heartbeat");
        heartGo.transform.SetParent(transform, false);
        heartbeatSource = heartGo.AddComponent<AudioSource>();
        heartbeatSource.clip = heartbeatClip;
        heartbeatSource.loop = true;
        heartbeatSource.playOnAwake = false;
        heartbeatSource.spatialBlend = 0f;
        heartbeatSource.volume = 0f;
    }

    void Start()
    {
        if (gameManager == null)
        {
            Debug.LogWarning("[DuelMusic] 未找到 GameManager，音乐不启动。");
            return;
        }

        // 先等待 GameManager.Start 完成弹匣初始化
        StartCoroutine(StartAfterGameInit());
    }

    IEnumerator StartAfterGameInit()
    {
        yield return null;

        if (gameManager == null) yield break;
        if (bgmClips == null || bgmClips.Length < 3 || rainClips == null || rainClips.Length < 3)
        {
            Debug.LogError("[DuelMusic] BGM 或雨声 clip 未配置完整。");
            yield break;
        }
        for (int i = 0; i < 3; i++)
        {
            if (bgmClips[i] == null || rainClips[i] == null)
            {
                Debug.LogError("[DuelMusic] 第 " + (i + 1) + " 段 BGM 或雨声 clip 为空。");
                yield break;
            }
        }

        // 死亡重载场景：旧场景已经完成 3 秒的 BGM 和雨声淡入
        // 以及对白，重载后直接把声音接回
        if (DuelRetryState.ResumeMusicOnce)
        {
            DuelRetryState.ResumeMusicOnce = false;
            activePhase = 1;
            targetPhase = 1;
            introRainGain = 1f;
            duckFactor = 1f;
            heartbeatGain = 0f;
            float immediateDsp = (float)AudioSettings.dspTime + 0.05f;
            startDspTime = immediateDsp;
            for (int i = 0; i < 3; i++)
            {
                rainSources[i].PlayScheduled(immediateDsp);
                bgmSources[i].PlayScheduled(immediateDsp);
            }
            if (heartbeatSource != null && heartbeatSource.clip != null)
                heartbeatSource.PlayScheduled(immediateDsp);
            started = true;
            ApplyInstantVolumes(activePhase);
            Debug.Log("[DuelMusic] 死亡重开：跳过先导，立即接回赌局BGM与雨声");
            yield break;
        }

        activePhase = Mathf.Clamp(gameManager.CurrentDuelPhase, 1, 3);
        targetPhase = activePhase;
        introRainGain = 0f;
        duckFactor = 1f;
        heartbeatGain = 0f;
        ApplyInstantVolumes(activePhase);

        // 雨声先响 6 秒；BGM 在 6 秒后进入，之后与雨声继续按同一拍点走
        float rainDsp = (float)AudioSettings.dspTime + 0.15f;
        startDspTime = rainDsp + Mathf.Max(0f, introRainLeadSeconds);
        for (int i = 0; i < 3; i++)
        {
            rainSources[i].PlayScheduled(rainDsp);
            bgmSources[i].PlayScheduled(startDspTime);
        }
        if (heartbeatSource != null && heartbeatSource.clip != null)
            heartbeatSource.PlayScheduled(rainDsp);
        Debug.Log("[DuelMusic] 先播放 " + introRainLeadSeconds + " 秒雨声，再进入三段 BGM 与三层雨声，初始阶段=" + activePhase);
        started = true;
        if (introRainFadeSeconds > 0.01f)
            StartCoroutine(RampIntroRain(rainDsp));
        else
        {
            introRainGain = 1f;
            ApplyInstantVolumes(activePhase);
        }
    }

    IEnumerator RampIntroRain(float rainDsp)
    {
        while ((float)AudioSettings.dspTime < rainDsp) yield return null;
        float duration = Mathf.Max(0.01f, Mathf.Min(introRainFadeSeconds, Mathf.Max(0.01f, introRainLeadSeconds)));
        float t = 0f;
        introRainGain = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            introRainGain = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration));
            RefreshVolumesKeepingPhase();
            yield return null;
        }
        introRainGain = 1f;
        RefreshVolumesKeepingPhase();
    }

    void Update()
    {
        if (!started || gameManager == null) return;

        // 游戏结束后按结局分流；真正的停声节奏交给胜利/死亡演出控制
        if (!gameOverFading && gameManager.IsGameOver)
        {
            gameOverFading = true;
            if (gameManager.IsVictory || gameManager.IsDraw)
                StartCoroutine(FadeOutMusicKeepRain(0.8f));
            else
                StartCoroutine(FadeOutAll());
            return;
        }
        if (gameOverFading) return;

        UpdateHeartbeat(Time.unscaledDeltaTime);

        if (fading)
        {
            UpdateFade();
            return;
        }

        int desired = Mathf.Clamp(gameManager.CurrentDuelPhase, 1, 3);
        if (desired > activePhase)
        {
            targetPhase = desired;
            if (!pending)
            {
                // 等到下一个小节边界再换段，保证节奏不断
                pending = true;
                pendingStartDsp = NextBarTime();
            }
            if ((float)AudioSettings.dspTime >= pendingStartDsp)
                BeginFade();
        }
    }

    float NextBarTime()
    {
        float now = (float)AudioSettings.dspTime;
        if (now < startDspTime) return startDspTime + barLength;
        float elapsed = now - startDspTime;
        float bars = Mathf.Ceil((elapsed - 0.03f) / barLength);
        if (bars < 1f) bars = 1f;
        float t = startDspTime + bars * barLength;
        if (t <= now + 0.03f) t += barLength;
        return t;
    }

    void BeginFade()
    {
        pending = false;
        fading = true;
        fadeFromPhase = activePhase;
        fadeToPhase = targetPhase;
        fadeStartDsp = (float)AudioSettings.dspTime;
        Debug.Log("[DuelMusic] 换段 " + fadeFromPhase + " → " + fadeToPhase);
    }

    void UpdateFade()
    {
        float k = Mathf.Clamp01(((float)AudioSettings.dspTime - fadeStartDsp) / Mathf.Max(0.01f, fadeDuration));
        ApplyFadeVolumes(k);
        if (k >= 1f)
        {
            activePhase = fadeToPhase;
            targetPhase = activePhase;
            fading = false;
            ApplyInstantVolumes(activePhase);
        }
    }

    void ApplyFadeVolumes(float k)
    {
        float oldGain = Mathf.Cos(k * Mathf.PI * 0.5f);
        float newGain = Mathf.Sin(k * Mathf.PI * 0.5f);

        for (int i = 0; i < 3; i++)
        {
            float bgmGain = 0f;
            float rainGain = 0f;
            if (i == fadeFromPhase - 1) { bgmGain += oldGain; rainGain += oldGain; }
            if (i == fadeToPhase - 1) { bgmGain += newGain; rainGain += newGain; }
            bgmSources[i].volume = bgmGain * musicVolume * duckFactor;
            rainSources[i].volume = rainGain * rainVolume * duckFactor * introRainGain;
        }
    }

    void ApplyInstantVolumes(int phase)
    {
        for (int i = 0; i < 3; i++)
        {
            bool active = (i == phase - 1);
            bgmSources[i].volume = active ? musicVolume * duckFactor : 0f;
            rainSources[i].volume = active ? rainVolume * duckFactor * introRainGain : 0f;
        }
    }

    void UpdateHeartbeat(float dt)
    {
        if (heartbeatSource == null) return;
        int phase = Mathf.Clamp(gameManager.CurrentDuelPhase, 1, 3);
        float target = phase >= 3 ? heartbeatPhase3Volume : phase >= 2 ? heartbeatPhase2Volume : 0f;
        heartbeatGain = Mathf.MoveTowards(heartbeatGain, target, dt / Mathf.Max(0.01f, heartbeatFadeSeconds));
        heartbeatSource.volume = heartbeatGain * duckFactor;
    }

    // 枪声响起时短暂压低 BGM/雨声/心跳，让枪声明确盖过配乐；随后自动恢复
    public void DuckForShot()
    {
        if (!started || gameOverFading) return;
        if (duckRoutine != null) StopCoroutine(duckRoutine);
        duckRoutine = StartCoroutine(DuckShotRoutine());
    }

    IEnumerator DuckShotRoutine()
    {
        float target = Mathf.Clamp01(shotDuckLevel);
        float from = duckFactor;
        float t = 0f;
        while (t < 0.03f)
        {
            t += Time.unscaledDeltaTime;
            duckFactor = Mathf.Lerp(from, target, Mathf.Clamp01(t / 0.03f));
            RefreshVolumesKeepingPhase();
            yield return null;
        }
        duckFactor = target;
        RefreshVolumesKeepingPhase();
        yield return new WaitForSecondsRealtime(shotDuckHoldSeconds);
        t = 0f;
        while (t < shotDuckReleaseSeconds)
        {
            t += Time.unscaledDeltaTime;
            duckFactor = Mathf.Lerp(target, 1f, Mathf.Clamp01(t / Mathf.Max(0.01f, shotDuckReleaseSeconds)));
            RefreshVolumesKeepingPhase();
            yield return null;
        }
        duckFactor = 1f;
        RefreshVolumesKeepingPhase();
        duckRoutine = null;
    }

    void RefreshVolumesKeepingPhase()
    {
        if (!started) return;
        if (fading)
        {
            float k = Mathf.Clamp01(((float)AudioSettings.dspTime - fadeStartDsp) / Mathf.Max(0.01f, fadeDuration));
            ApplyFadeVolumes(k);
        }
        else
        {
            ApplyInstantVolumes(activePhase);
        }
    }

    // 设置面板调整音量时立即同步到当前已播放的音源
    public void RefreshVolumeNow()
    {
        if (!started) return;
        RefreshVolumesKeepingPhase();
    }

    IEnumerator FadeOutAll()
    {
        if (duckRoutine != null) { StopCoroutine(duckRoutine); duckRoutine = null; }
        float duration = 2.5f;
        float[] bgmFrom = new float[3];
        float[] rainFrom = new float[3];
        float heartbeatFrom = heartbeatSource != null ? heartbeatSource.volume : 0f;
        for (int i = 0; i < 3; i++)
        {
            bgmFrom[i] = bgmSources[i].volume;
            rainFrom[i] = rainSources[i].volume;
        }
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            for (int i = 0; i < 3; i++)
            {
                bgmSources[i].volume = bgmFrom[i] * (1f - k);
                rainSources[i].volume = rainFrom[i] * (1f - k);
            }
            if (heartbeatSource != null) heartbeatSource.volume = heartbeatFrom * (1f - k);
            yield return null;
        }
        for (int i = 0; i < 3; i++)
        {
            bgmSources[i].Stop();
            rainSources[i].Stop();
        }
        if (heartbeatSource != null) heartbeatSource.Stop();
    }

    // 胜利和平局：三段 BGM 与心跳全部停止，但当前雨声继续播放
    // 雨声在响指峰值由胜利演出切掉
    IEnumerator FadeOutMusicKeepRain(float duration)
    {
        if (duckRoutine != null) { StopCoroutine(duckRoutine); duckRoutine = null; }
        duckFactor = 1f;
        pending = false;
        fading = false;

        float[] bgmFrom = new float[3];
        float[] rainFrom = new float[3];
        float[] rainTargets = new float[3];
        float heartbeatFrom = heartbeatSource != null ? heartbeatSource.volume : 0f;
        for (int i = 0; i < 3; i++)
        {
            bgmFrom[i] = bgmSources[i].volume;
            rainFrom[i] = rainSources[i].volume;
            rainTargets[i] = i == activePhase - 1 ? rainVolume * Mathf.Max(0.75f, introRainGain) : 0f;
        }

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / Mathf.Max(0.01f, duration));
            for (int i = 0; i < 3; i++)
            {
                bgmSources[i].volume = bgmFrom[i] * (1f - k);
                rainSources[i].volume = Mathf.Lerp(rainFrom[i], rainTargets[i], k);
            }
            if (heartbeatSource != null) heartbeatSource.volume = heartbeatFrom * (1f - k);
            yield return null;
        }

        for (int i = 0; i < 3; i++)
        {
            bgmSources[i].volume = 0f;
            bgmSources[i].Stop();
            rainSources[i].volume = rainTargets[i];
        }
        if (heartbeatSource != null) { heartbeatSource.volume = 0f; heartbeatSource.Stop(); }
    }

    // 响指响起时调用：立刻切掉本控制器持有的所有声音
    // 胜利演出的响指音源独立，所以不受这里影响
    public void SilenceAllNow()
    {
        StopAllCoroutines();
        if (duckRoutine != null) duckRoutine = null;
        for (int i = 0; i < 3; i++)
        {
            if (bgmSources[i] != null) { bgmSources[i].volume = 0f; bgmSources[i].Stop(); }
            if (rainSources[i] != null) { rainSources[i].volume = 0f; rainSources[i].Stop(); }
        }
        if (heartbeatSource != null) { heartbeatSource.volume = 0f; heartbeatSource.Stop(); }
        duckFactor = 1f;
        pending = false;
        fading = false;
        gameOverFading = true;
        started = false;
    }
}
