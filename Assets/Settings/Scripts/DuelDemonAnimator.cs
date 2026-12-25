using UnityEngine;
using UnityEngine.UI;

// 循环播放牌桌远侧恶魔的 16 帧待机动画
public class DuelDemonAnimator : MonoBehaviour
{
    public Image target;
    public Sprite[] frames;
    public float frameSeconds = 0.12f;

    private float elapsed;
    private int index = -1;

    void Start()
    {
        if (target == null) target = GetComponent<Image>();
        if (target != null && frames != null && frames.Length > 0)
        {
            index = 0;
            target.sprite = frames[0];
        }
    }

    void Update()
    {
        if (target == null || frames == null || frames.Length < 2) return;
        // 用真实时间推进帧序号，不受时间缩放影响
        elapsed += Time.unscaledDeltaTime;
        int next = Mathf.FloorToInt(elapsed / Mathf.Max(0.01f, frameSeconds)) % frames.Length;
        if (next != index)
        {
            index = next;
            target.sprite = frames[index];
        }
    }
}
