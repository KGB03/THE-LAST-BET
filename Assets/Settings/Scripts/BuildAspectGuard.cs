using UnityEngine;

// 对赌界面按 1920x1080 制作
// 在原生 1920x1200 全屏窗口中，CanvasScaler.Expand 会纵向放大画布
// 拉伸背景，而 HUD 和恶魔仍停在 1080p 坐标
// 打包版必须保持与编辑器一致的 16:9 构图
public static class BuildAspectGuard
{
    // 场景载入完成后再运行，不依赖场景里的任何对象引用
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureSixteenNine()
    {
        Debug.Log("[BuildAspectGuard] launch screen " + Screen.width + "x" + Screen.height
            + " fullScreen=" + Screen.fullScreen);
#if !UNITY_EDITOR
        // 只在打包版的全屏窗口里纠正，编辑器直接跳过
        if (!Screen.fullScreen || Screen.width <= 0 || Screen.height <= 0) return;

        const float targetAspect = 16f / 9f;
        float aspect = (float)Screen.width / Screen.height;
        if (Mathf.Abs(aspect - targetAspect) <= 0.01f) return;

        int targetHeight = Mathf.RoundToInt(Screen.width / targetAspect);
        if (targetHeight > 0 && targetHeight <= Screen.height)
        {
            Screen.SetResolution(Screen.width, targetHeight, FullScreenMode.FullScreenWindow);
            Debug.Log("[BuildAspectGuard] " + Screen.width + "x" + Screen.height
                + " -> " + Screen.width + "x" + targetHeight + " (16:9 design framing)");
        }
#endif
    }
}
