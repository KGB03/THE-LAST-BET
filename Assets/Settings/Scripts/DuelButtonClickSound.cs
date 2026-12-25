using UnityEngine;
using UnityEngine.UI;

// 对赌场景所有按钮共用这一声点击音
// 点击音资源是 Resources/Audio/ui_click_startgame
public class DuelButtonClickSound : MonoBehaviour
{
    public AudioClip clickClip; // 留空时从 Resources 读取默认点击音
    public float clickVolume = 0.75f; // 相对音源总音量的点击音量
    private AudioSource clickAudio; // 所有按钮共用这个 2D 音源

    void Awake()
    {
        // 创建一个不吃 3D 衰减的音源，避免按钮位置影响听感
        if (clickClip == null) clickClip = Resources.Load<AudioClip>("Audio/ui_click_startgame");
        clickAudio = gameObject.AddComponent<AudioSource>();
        clickAudio.playOnAwake = false;
        clickAudio.spatialBlend = 0f;
        clickAudio.volume = 1f;
    }

    void Start()
    {
        // 连隐藏弹窗里的按钮也一起绑定，打开面板后点击同样有声音
        Button[] buttons = FindObjectsOfType<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null) buttons[i].onClick.AddListener(PlayClick);
        }
    }

    public void PlayClick()
    {
        // PlayOneShot 允许快速连点叠加，不打断上一次播放
        if (clickAudio != null && clickClip != null)
            clickAudio.PlayOneShot(clickClip, clickVolume);
    }
}
