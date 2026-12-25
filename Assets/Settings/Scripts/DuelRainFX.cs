using UnityEngine;
using UnityEngine.UI;

// 对赌雨丝和水花：三层雨丝随 GameManager.CurrentDuelPhase 加密
// 小水花可落在木桌或地面，大水花只落地面
// 坐标按 1920x1080、左上角为原点
public class DuelRainFX : MonoBehaviour
{
    public GameManager gameManager;
    public CanvasGroup[] rainPhases = new CanvasGroup[3];
    public RectTransform splashLayer;
    public Sprite[] smallFrames;
    public Sprite[] largeFrames;

    [Header("Splash size by phase (1 → 2 → 3)")]
    public float[] smallScale = { 0.34f, 0.45f, 0.57f };
    public float[] largeScale = { 0.66f, 0.83f, 1.00f };
    public float[] smallPerSecond = { 7f, 12f, 20f };
    public float[] largePerSecond = { 1.3f, 2.5f, 4.2f };
    public float[] smallFrameStep = { 0.066f, 0.060f, 0.054f };
    public float[] largeFrameStep = { 0.060f, 0.054f, 0.048f };

    [Header("Surface polygons (screen top-left pixels)")]
    public Vector2[] tableSurface =
    {
        new Vector2(390, 700), new Vector2(1530, 700), new Vector2(1780, 818),
        new Vector2(1770, 845), new Vector2(170, 845), new Vector2(160, 820)
    };
    public Vector2[] groundLeft =
    {
        new Vector2(0, 760), new Vector2(155, 840), new Vector2(155, 1080), new Vector2(0, 1080)
    };
    public Vector2[] groundRight =
    {
        new Vector2(1795, 800), new Vector2(1920, 720), new Vector2(1920, 1080), new Vector2(1795, 1080)
    };

    [Header("Pools")]
    public int smallPoolSize = 32;
    public int largePoolSize = 14;

    private class Splash
    {
        public Image image;
        public RectTransform rt;
        public bool active;
        public bool large;
        public float age;
        public float frameStep;
    }

    private Splash[] smallPool;
    private Splash[] largePool;
    private float accSmall;
    private float accLarge;
    private int phaseIndex;
    private float[] phaseAlpha = { 1f, 0f, 0f };

    void Start()
    {
        BuildPools();
        phaseIndex = CurrentPhaseIndex();
        for (int i = 0; i < rainPhases.Length; i++)
        {
            if (rainPhases[i] == null) continue;
            rainPhases[i].alpha = i == phaseIndex ? 1f : 0f;
        }
        // 开局先生成一小批水花，让第一帧可见时就有水花
        Prewarm(smallPool, 6);
        Prewarm(largePool, 2);
    }

    void Update()
    {
        if (gameManager == null) return;
        float dt = Time.unscaledDeltaTime;
        int desired = CurrentPhaseIndex();
        phaseIndex = desired;

        // 阶段变化时让对应雨层淡入，其余雨层淡出
        for (int i = 0; i < rainPhases.Length; i++)
        {
            if (rainPhases[i] == null) continue;
            float target = i == desired ? 1f : 0f;
            phaseAlpha[i] = Mathf.MoveTowards(phaseAlpha[i], target, dt / 0.9f);
            rainPhases[i].alpha = phaseAlpha[i];
        }

        // 用小数累加器控制每秒水花数，生成频率与帧率无关
        accSmall += smallPerSecond[desired] * dt;
        while (accSmall >= 1f)
        {
            accSmall -= 1f;
            SpawnRandom(false);
        }
        accLarge += largePerSecond[desired] * dt;
        while (accLarge >= 1f)
        {
            accLarge -= 1f;
            SpawnRandom(true);
        }

        AnimatePool(smallPool, smallFrames, dt);
        AnimatePool(largePool, largeFrames, dt);
    }

    int CurrentPhaseIndex()
    {
        return Mathf.Clamp(gameManager != null ? gameManager.CurrentDuelPhase : 1, 1, 3) - 1;
    }

    void BuildPools()
    {
        if (splashLayer == null)
        {
            return;
        }
        smallPool = BuildPool(smallPoolSize, "SmallSplash", 143, 136);
        largePool = BuildPool(largePoolSize, "LargeSplash", 142, 136);
    }

    Splash[] BuildPool(int count, string label, int width, int height)
    {
        Splash[] pool = new Splash[Mathf.Max(1, count)];
        for (int i = 0; i < pool.Length; i++)
        {
            GameObject go = new GameObject(label + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(splashLayer, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(width, height);
            Image img = go.GetComponent<Image>();
            img.raycastTarget = false;
            img.preserveAspect = false;
            img.enabled = false;
            Splash s = new Splash { image = img, rt = rt, large = label.StartsWith("Large") };
            pool[i] = s;
        }
        return pool;
    }

    void Prewarm(Splash[] pool, int count)
    {
        if (pool == null || pool.Length == 0) return;
        for (int i = 0; i < count && i < pool.Length; i++)
        {
            Splash s = pool[i];
            Vector2 p = s.large ? SampleGround() : SampleSmallPoint();
            float scale = s.large ? largeScale[phaseIndex] : smallScale[phaseIndex];
            float frameStep = s.large ? largeFrameStep[phaseIndex] : smallFrameStep[phaseIndex];
            Activate(s, p, scale, frameStep, Random.Range(0f, frameStep * 7f));
        }
    }

    void SpawnRandom(bool large)
    {
        Splash[] pool = large ? largePool : smallPool;
        if (pool == null || pool.Length == 0) return;
        Splash pick = null;
        for (int i = 0; i < pool.Length; i++)
            if (!pool[i].active) { pick = pool[i]; break; }
        if (pick == null) return;

        Vector2 p = large ? SampleGround() : SampleSmallPoint();
        float scale = large ? largeScale[phaseIndex] : smallScale[phaseIndex];
        float frameStep = large ? largeFrameStep[phaseIndex] : smallFrameStep[phaseIndex];
        Activate(pick, p, scale, frameStep, 0f);
    }

    void Activate(Splash s, Vector2 topLeftPoint, float scale, float frameStep, float age)
    {
        float baseW = s.large ? 142f : 143f;
        float baseH = 136f;
        float half = baseW * scale * 0.5f;
        s.rt.sizeDelta = new Vector2(baseW * scale, baseH * scale);
        s.rt.anchoredPosition = new Vector2(
            Mathf.Clamp(topLeftPoint.x, half * 0.35f, 1920f - half * 0.35f),
            -topLeftPoint.y);
        s.rt.localScale = new Vector3(Random.value < 0.5f ? -1f : 1f, 1f, 1f);
        s.age = age;
        s.frameStep = Mathf.Max(0.01f, frameStep);
        s.active = true;
        s.image.enabled = true;
        s.image.color = new Color(1f, 1f, 1f, 0.95f);
        s.image.sprite = FrameFor(s, 0);
    }

    Sprite FrameFor(Splash s, int index)
    {
        Sprite[] frames = s.large ? largeFrames : smallFrames;
        if (frames == null || frames.Length == 0) return null;
        return frames[Mathf.Clamp(index, 0, frames.Length - 1)];
    }

    void AnimatePool(Splash[] pool, Sprite[] frames, float dt)
    {
        if (pool == null || frames == null) return;
        for (int i = 0; i < pool.Length; i++)
        {
            Splash s = pool[i];
            if (!s.active) continue;
            s.age += dt;
            int index = Mathf.FloorToInt(s.age / s.frameStep);
            if (index >= frames.Length)
            {
                s.active = false;
                s.image.enabled = false;
                continue;
            }
            s.image.sprite = frames[index];
        }
    }

    Vector2 SampleSmallPoint()
    {
        if (Random.value < 0.56f) return SampleInPolygon(tableSurface);
        return SampleGround();
    }

    Vector2 SampleGround()
    {
        return Random.value < 0.5f ? SampleInPolygon(groundLeft) : SampleInPolygon(groundRight);
    }

    Vector2 SampleInPolygon(Vector2[] poly)
    {
        if (poly == null || poly.Length < 3) return new Vector2(960f, 800f);
        float minX = poly[0].x, maxX = poly[0].x, minY = poly[0].y, maxY = poly[0].y;
        for (int i = 1; i < poly.Length; i++)
        {
            minX = Mathf.Min(minX, poly[i].x); maxX = Mathf.Max(maxX, poly[i].x);
            minY = Mathf.Min(minY, poly[i].y); maxY = Mathf.Max(maxY, poly[i].y);
        }
        for (int attempt = 0; attempt < 32; attempt++)
        {
            Vector2 p = new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
            if (PointInPolygon(p, poly)) return p;
        }
        return new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
    }

    static bool PointInPolygon(Vector2 p, Vector2[] poly)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            if (((poly[i].y > p.y) != (poly[j].y > p.y)) &&
                (p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x))
                inside = !inside;
        }
        return inside;
    }
}
