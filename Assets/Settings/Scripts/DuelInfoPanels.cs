using UnityEngine;
using UnityEngine.UI;

// 右上角 i（游戏说明书）与齿轮（设置/音量）面板
public class DuelInfoPanels : MonoBehaviour
{
    public GameManager gameManager;
    public DuelMusicController music;

    public GameObject manualRoot;
    public GameObject settingsRoot;
    public Text musicVolumeText;
    public Text rainVolumeText;

    void Start()
    {
        if (manualRoot != null) manualRoot.SetActive(false);
        if (settingsRoot != null) settingsRoot.SetActive(false);
        RefreshLabels();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsRoot != null && settingsRoot.activeSelf) CloseSettings();
            else if (manualRoot != null && manualRoot.activeSelf) CloseManual();
        }
    }

    public void OpenManual()
    {
        if (gameManager != null && gameManager.IsGameOver) return;
        if (settingsRoot != null) settingsRoot.SetActive(false);
        if (manualRoot != null) manualRoot.SetActive(true);
    }

    public void CloseManual()
    {
        if (manualRoot != null) manualRoot.SetActive(false);
    }

    public void OnManualBackdrop()
    {
        CloseManual();
    }

    public void OpenSettings()
    {
        if (gameManager != null && gameManager.IsGameOver) return;
        if (manualRoot != null) manualRoot.SetActive(false);
        if (settingsRoot != null) settingsRoot.SetActive(true);
        RefreshLabels();
    }

    public void CloseSettings()
    {
        if (settingsRoot != null) settingsRoot.SetActive(false);
    }

    public void OnSettingsBackdrop()
    {
        CloseSettings();
    }

    public void MusicDown() { ChangeMusic(-0.1f); }
    public void MusicUp() { ChangeMusic(0.1f); }
    public void RainDown() { ChangeRain(-0.1f); }
    public void RainUp() { ChangeRain(0.1f); }

    private void ChangeMusic(float d)
    {
        if (music == null) return;
        music.musicVolume = Mathf.Clamp01(Mathf.Round((music.musicVolume + d) * 10f) / 10f);
        if (music != null) music.RefreshVolumeNow();
        RefreshLabels();
    }

    private void ChangeRain(float d)
    {
        if (music == null) return;
        music.rainVolume = Mathf.Clamp01(Mathf.Round((music.rainVolume + d) * 10f) / 10f);
        if (music != null) music.RefreshVolumeNow();
        RefreshLabels();
    }

    private void RefreshLabels()
    {
        if (musicVolumeText != null && music != null)
            musicVolumeText.text = Mathf.RoundToInt(music.musicVolume * 100f) + "%";
        if (rainVolumeText != null && music != null)
            rainVolumeText.text = Mathf.RoundToInt(music.rainVolume * 100f) + "%";
    }
}
