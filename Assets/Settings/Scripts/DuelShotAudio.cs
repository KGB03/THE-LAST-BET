using UnityEngine;

// 最终选用的枪声：实弹是 GunShot_Live_B_Tight_Final，空弹是 GunShot_Blank_B_Action_Final
// 开枪时 DuelMusicController 会短暂压低 BGM、雨声和心跳，让枪声能听清
public class DuelShotAudio : MonoBehaviour
{
    public AudioClip liveClip; // 实弹枪声
    public AudioClip blankClip; // 空弹的闷响
    [Range(0f, 1f)] public float liveVolume = 1f;
    [Range(0f, 1f)] public float blankVolume = 1f;

    private AudioSource source;
    private DuelMusicController duelMusic;

    void Awake()
    {
        // 用 2D 单次播放音源，关掉多普勒和混响，保证两种枪声都干净
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.volume = 1f;
        source.dopplerLevel = 0f;
        source.reverbZoneMix = 0f;
        source.priority = 0;
        duelMusic = GetComponent<DuelMusicController>();
        if (duelMusic == null) duelMusic = FindObjectOfType<DuelMusicController>();
    }

    public void PlayShot(bool isLive)
    {
        if (source == null) Awake();
        AudioClip clip = isLive ? liveClip : blankClip;
        if (source == null || clip == null) return;
        // 先播枪声，再压低配乐，避免起音被背景音乐盖住
        source.PlayOneShot(clip, isLive ? liveVolume : blankVolume);
        if (duelMusic == null) duelMusic = GetComponent<DuelMusicController>();
        if (duelMusic == null) duelMusic = FindObjectOfType<DuelMusicController>();
        if (duelMusic != null) duelMusic.DuckForShot();
        Debug.Log("[ShotAudio] " + (isLive ? "实弹" : "空弹") + " → " + clip.name);
    }
}
