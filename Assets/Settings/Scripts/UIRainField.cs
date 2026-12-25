using UnityEngine;
using UnityEngine.UI;

//用 UI Image 在 Canvas 内生成细长雨丝并循环下落
public class UIRainField : MonoBehaviour
{
    public Sprite rainSprite;
    public int count = 100;
    public float fallSpeed = 1800f;
    public float tiltAngle = 18f;
    public float[] lengthVariants;
    public float widthScale = 1.5f;
    public float widthJitter = 0.05f;
    public float alpha = 0.32f;
    public float alphaMin = 0.65f;
    public float alphaMax = 1.10f;
    public float brightnessMin = 0.72f;
    public float brightnessMax = 1.15f;
    public Color tint = new Color(0.76f, 0.85f, 0.97f, 1f);

    RectTransform[] drops;
    float[] speeds;
    Vector2 fallDir;
    Rect area;

    void Start()
    {
        RectTransform parent = (RectTransform)transform;
        area = parent.rect;
        if (area.width <= 0f || area.height <= 0f)
            area = new Rect(-960f, -540f, 1920f, 1080f);

        drops = new RectTransform[count];
        speeds = new float[count];
        float rad = tiltAngle * Mathf.Deg2Rad;
        fallDir = new Vector2(-Mathf.Sin(rad), -Mathf.Cos(rad));

        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("RainDrop", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);

            Image image = go.GetComponent<Image>();
            image.sprite = rainSprite;
            image.raycastTarget = false;
            image.preserveAspect = false;

            float k = Random.Range(brightnessMin, brightnessMax);
            float a = alpha * Random.Range(alphaMin, alphaMax);
            image.color = new Color(tint.r * k, tint.g * k, tint.b * k, a);

            float len = (lengthVariants != null && lengthVariants.Length > 0)
                ? lengthVariants[Random.Range(0, lengthVariants.Length)]
                : Random.Range(40f, 90f);
            float width = widthScale * (widthJitter > 0f ? Random.Range(1f - widthJitter, 1f + widthJitter) : 1f);
            rt.sizeDelta = new Vector2(width, len);
            rt.localRotation = Quaternion.Euler(0f, 0f, -tiltAngle);

            rt.anchoredPosition = new Vector2(
                Random.Range(area.xMin, area.xMax),
                Random.Range(area.yMin, area.yMax));
            drops[i] = rt;
            speeds[i] = fallSpeed * Random.Range(0.8f, 1.25f);
        }
    }

    void Update()
    {
        if (drops == null) return;
        float dt = Time.unscaledDeltaTime;
        for (int i = 0; i < drops.Length; i++)
        {
            RectTransform rt = drops[i];
            Vector2 p = rt.anchoredPosition + fallDir * (speeds[i] * dt);
            if (p.y < area.yMin - 120f)
            {
                p.x = Random.Range(area.xMin, area.xMax);
                p.y = area.yMax + 100f;
            }
            if (p.x < area.xMin - 120f)
            {
                p.x = area.xMax + 100f;
                p.y = Random.Range(area.yMin, area.yMax);
            }
            rt.anchoredPosition = p;
        }
    }
}
