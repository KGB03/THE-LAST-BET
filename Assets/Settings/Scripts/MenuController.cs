using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 主菜单按钮：开始游戏 / 退出（可选键盘：回车开始，Esc 退出）
public class MenuController : MonoBehaviour
{
    bool _starting;

    public void StartGame()
    {
        if (_starting) return;
        _starting = true;
        StartCoroutine(LoadStoryAfterClick());
    }

    IEnumerator LoadStoryAfterClick()
    {
        // 点击「开始游戏」的同一帧立刻黑屏、切断所有声音，不再做 4.3 秒淡出
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null) canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            GameObject fadeGo = new GameObject("FadeToBlack", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            fadeGo.transform.SetParent(canvas.transform, false);
            fadeGo.transform.SetAsLastSibling();
            Image fadeImage = fadeGo.GetComponent<Image>();
            fadeImage.color = Color.black;
            fadeImage.raycastTarget = true;
            RectTransform rt = fadeGo.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        // 停止所有菜单音源，包括叠在播放的一次性音效
        AudioSource[] menuSources = FindObjectsOfType<AudioSource>();
        for (int i = 0; i < menuSources.Length; i++)
        {
            if (menuSources[i] != null) menuSources[i].Stop();
        }

        // 让黑帧先渲染出来，再加载已经是黑屏的剧情
        yield return null;
        SceneManager.LoadScene("StoryScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            StartGame();

        if (Input.GetKeyDown(KeyCode.Escape))
            QuitGame();
    }
}
