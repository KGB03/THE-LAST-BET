using UnityEngine;

[System.Serializable]
public class StoryCue
{
    public int page;          // 0-based page index; -1 = act start (currently only page cues are used)
    public float delay = 0f;
    public float volume = 0.8f;
    public AudioClip clip;
}

[System.Serializable]
public class StoryMusicCue
{
    public int page;
    public float delay;
    public float volume = 0.25f;
    public float fadeDuration = 0.8f;
    public AudioClip clip;
}

[System.Serializable]
public class StoryAct
{
    public bool useImage;
    public bool useRain;
    public Texture2D background;
    public string[] pages;

    public AudioClip music;
    public float musicVolume = 0.25f;
    public float musicVolumeEnd = 0f;
    public float musicRampDuration = 0f;

    public AudioClip ambience;
    public float ambienceVolume = 0.25f;

    // 0 = use the global page/act fade duration. Act 14 uses 3.3s.
    public float fadeOutDuration = 0f;
    public float rainVolumeOverride = -1f;
    public float fontSizeOverride = 0f;

    public StoryCue[] cues;
    // Played after the previous act has faded to black, before this act's image appears.
    public StoryCue[] enterCues;
    public float blackLeadIn = 0f;
    public StoryMusicCue[] musicCues;
}
