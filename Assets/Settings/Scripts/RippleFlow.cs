using UnityEngine;

// 水面亮纹横向循环流动：父物体左移，多个等宽副本首尾相接，
// 到一整屏宽度时归位，保证画面上亮纹密度始终一致、不滚丢。
public class RippleFlow : MonoBehaviour
{
    public float speed = 0.1056f;   // 世界单位/秒，向左
    public float loopWidth = 4.8f;  // 一张水纹贴图铺满的宽度

    private Vector3 startPos;
    private bool initialized;

    void Start()
    {
        startPos = transform.localPosition;
        initialized = true;
    }

    void Update()
    {
        if (!initialized)
        {
            startPos = transform.localPosition;
            initialized = true;
        }
        float offset = (Time.time * speed) % loopWidth;
        transform.localPosition = new Vector3(startPos.x - offset, startPos.y, startPos.z);
    }
}
