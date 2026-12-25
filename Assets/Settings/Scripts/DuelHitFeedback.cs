using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 命中瞬间的非均匀全屏闪光和耳鸣
// 只有打在玩家身上的枪才触发
// 红屏：玩家被实弹命中后保持 2.5 秒，再淡出 2 秒
// 白屏：玩家被空弹命中后保持 1.5 秒，再淡出 2 秒
// 打在恶魔身上的枪不闪屏，也不响耳鸣
// 耳鸣音频使用提供的录音并裁短，从屏幕开始恢复时线性衰减
// 衰减时长比 2 秒屏幕淡出多 3 秒
// 红屏 2.5 秒保持加 5 秒淡出共 7.5 秒，白屏 1.5 秒保持加 5 秒淡出共 6.5 秒
public class DuelHitFeedback : MonoBehaviour
{
    public RawImage redOverlay;
    public RawImage whiteOverlay;
    public AudioSource ringAudio;
    public AudioClip redRingClip;
    public AudioClip whiteRingClip;
    [Range(0f, 1f)] public float redPeakAlpha = 0.97f;
    [Range(0f, 1f)] public float whitePeakAlpha = 0.95f;
    public float redHoldSeconds = 2.5f;
    public float whiteHoldSeconds = 1.5f;
    public float fadeSeconds = 2f;
    // 刻意低于枪声母带音量，枪声必须比耳鸣更响
    [Range(0f, 1f)] public float ringVolume = 0.30f;

    private Coroutine flashRoutine;

    void Awake()
    {
        if (ringAudio == null) ringAudio = gameObject.AddComponent<AudioSource>();
        ringAudio.playOnAwake = false;
        ringAudio.loop = false;
        ringAudio.spatialBlend = 0f;
        ringAudio.volume = 1f;
        if (redOverlay != null) redOverlay.raycastTarget = false;
        if (whiteOverlay != null) whiteOverlay.raycastTarget = false;
        SetAlpha(redOverlay, 0f);
        SetAlpha(whiteOverlay, 0f);
    }

    public void PlayShotImpact(bool isLive, bool targetIsPlayer)
    {
        if (!targetIsPlayer) return;
        bool red = targetIsPlayer && isLive;
        PlayFlash(red);
    }

    // 致命命中时不能走正常的 2.5 秒保持和淡出
    // 红屏保持在峰值，红色耳鸣一直响到 DeathSequence 切断
    public void BeginDeathRedHold()
    {
        if (flashRoutine != null) { StopCoroutine(flashRoutine); flashRoutine = null; }
        SetAlpha(whiteOverlay, 0f);
        SetAlpha(redOverlay, redPeakAlpha);
        if (ringAudio != null && redRingClip != null)
        {
            ringAudio.Stop();
            ringAudio.clip = redRingClip;
            ringAudio.loop = true;
            ringAudio.volume = ringVolume;
            ringAudio.time = 0f;
            ringAudio.Play();
        }
    }

    public void EndDeathRedHold()
    {
        if (flashRoutine != null) { StopCoroutine(flashRoutine); flashRoutine = null; }
        SetAlpha(redOverlay, 0f);
        SetAlpha(whiteOverlay, 0f);
        if (ringAudio != null)
        {
            ringAudio.Stop();
            ringAudio.loop = false;
            ringAudio.volume = 1f;
        }
    }

    void PlayFlash(bool red)
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        SetAlpha(redOverlay, 0f);
        SetAlpha(whiteOverlay, 0f);

        if (ringAudio != null)
        {
            ringAudio.Stop();
            AudioClip clip = red ? redRingClip : whiteRingClip;
            if (clip != null) ringAudio.PlayOneShot(clip, ringVolume);
        }
        flashRoutine = StartCoroutine(RunFlash(red));
    }

    IEnumerator RunFlash(bool red)
    {
        RawImage overlay = red ? redOverlay : whiteOverlay;
        if (overlay == null)
        {
            flashRoutine = null;
            yield break;
        }
        float peak = red ? redPeakAlpha : whitePeakAlpha;
        float hold = red ? redHoldSeconds : whiteHoldSeconds;
        SetAlpha(overlay, peak); // 立即切换，不淡入

        float t = 0f;
        while (t < hold)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        while (t < hold + fadeSeconds)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01((t - hold) / Mathf.Max(0.01f, fadeSeconds));
            float eased = 1f - Mathf.SmoothStep(0f, 1f, k);
            SetAlpha(overlay, peak * eased);
            yield return null;
        }
        SetAlpha(overlay, 0f);
        flashRoutine = null;
    }

    static void SetAlpha(RawImage image, float alpha)
    {
        if (image == null) return;
        Color c = image.color;
        c.a = alpha;
        image.color = c;
    }
}
