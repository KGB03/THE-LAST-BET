using UnityEngine;

// 2D 雨丝场：不用 ParticleSystem 的 3D 朝向，直接在 XY 平面里生成/移动细长 Sprite。
public class RainField : MonoBehaviour
{
    public Sprite rainSprite;
    public int count = 100;
    public float fallSpeed = 5.5f;
    public float tiltAngle = 15f;      // 雨的倾斜角（度）：正值 = 往左下斜
    public float minLength = 0.08f;    // 世界单位
    public float maxLength = 0.15f;
    public float[] lengthVariants;     // 非空时从这几档长度里随机（如中景 2~3 种长度）
    public float widthScale = 1f;      // 雨丝宽度倍率（粗雨丝用 3px 贴图 + 1）
    public float widthJitter = 0f;     // 宽度随机浮动比例
    public float alpha = 0.4f;
    public float alphaMin = 0.55f;     // 同层内透明的随机范围
    public float alphaMax = 1.15f;
    public float brightnessMin = 0.6f; // 同层内亮度的随机范围
    public float brightnessMax = 1.25f;
    public Color tint = new Color(0.72f, 0.82f, 0.94f, 1f);
    public Vector2 areaMin = new Vector2(-2.6f, -1.5f);
    public Vector2 areaMax = new Vector2(2.6f, 1.6f);
    public int sortingOrder = 30;

    private Transform[] drops;
    private float[] speeds;
    private Vector3 fallDir;

    void Start()
    {
        drops = new Transform[count];
        speeds = new float[count];

        float rad = tiltAngle * Mathf.Deg2Rad;
        fallDir = new Vector3(-Mathf.Sin(rad), -Mathf.Cos(rad), 0f);

        float baseHeight = rainSprite != null ? rainSprite.bounds.size.y : 0.14f;

        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("Drop");
            go.transform.SetParent(transform, false);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = rainSprite;
            sr.sortingOrder = sortingOrder;

            // 每条雨丝的亮度/白度都随机，远景更蓝更暗（由 tint 决定）
            float k = Random.Range(brightnessMin, brightnessMax);
            float a = alpha * Random.Range(alphaMin, alphaMax);
            sr.color = new Color(tint.r * k, tint.g * k, tint.b * k, a);

            go.transform.rotation = Quaternion.Euler(0f, 0f, -tiltAngle);

            float len = (lengthVariants != null && lengthVariants.Length > 0)
                ? lengthVariants[Random.Range(0, lengthVariants.Length)]
                : Random.Range(minLength, maxLength);
            float width = widthScale;
            if (widthJitter > 0f)
                width *= Random.Range(1f - widthJitter, 1f + widthJitter);
            go.transform.localScale = new Vector3(width, len / Mathf.Max(0.0001f, baseHeight), 1f);

            go.transform.position = new Vector3(
                Random.Range(areaMin.x, areaMax.x),
                Random.Range(areaMin.y, areaMax.y),
                0f);

            drops[i] = go.transform;
            speeds[i] = fallSpeed * Random.Range(0.8f, 1.25f);
        }
    }

    void Update()
    {
        if (drops == null) return;
        float dt = Time.deltaTime;

        for (int i = 0; i < drops.Length; i++)
        {
            Transform t = drops[i];
            Vector3 p = t.position + fallDir * (speeds[i] * dt);

            // 落到底部以下 → 回到顶部随机位置
            if (p.y < areaMin.y - 0.15f)
            {
                p.x = Random.Range(areaMin.x, areaMax.x);
                p.y = areaMax.y + 0.1f;
            }
            // 被吹出左边 → 从右边进来
            if (p.x < areaMin.x - 0.2f)
            {
                p.x = areaMax.x + 0.1f;
                p.y = Random.Range(areaMin.y, areaMax.y);
            }

            t.position = p;
        }
    }
}
