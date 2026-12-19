using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource uiSource;

    [Header("BGM Clips")]
    [SerializeField] private AudioClip titleBGM;
    [SerializeField] private AudioClip fieldBGM;
    [SerializeField] private AudioClip bossBGM;
    [SerializeField] private AudioClip victoryBGM;
    [SerializeField] private AudioClip gameOverBGM;

    [Header("UI Sound Effects")]
    [SerializeField] private AudioClip buttonClickSFX;

    [Header("BGM Volume")]
    [SerializeField, Range(0f, 1f)]
    private float titleVolume = 0.35f;

    [SerializeField, Range(0f, 1f)]
    private float fieldVolume = 0.25f;

    [SerializeField, Range(0f, 1f)]
    private float bossVolume = 0.45f;

    [SerializeField, Range(0f, 1f)]
    private float victoryVolume = 0.4f;

    [SerializeField, Range(0f, 1f)]
    private float gameOverVolume = 0.35f;

    [Header("UI Volume")]
    [SerializeField, Range(0f, 1f)]
    private float uiVolume = 0.5f;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private void Awake()
    {
        // Prevent duplicate AudioManager instances.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Check required AudioSource references.
        if (bgmSource == null || uiSource == null)
        {
            Debug.LogError(
                "AudioManager: AudioSource references are missing."
            );
        }
    }

    private void OnDestroy()
    {
        // Clear the reference when the scene is unloaded.
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // Play title screen music.
    public void PlayTitleBGM()
    {
        PlayBGM(titleBGM, titleVolume, true);
    }

    // Play normal arena music.
    public void PlayFieldBGM()
    {
        PlayBGM(fieldBGM, fieldVolume, true);
    }

    // Play dragon boss battle music.
    public void PlayBossBGM()
    {
        PlayBGM(bossBGM, bossVolume, true);
    }

    // Play victory music once.
    public void PlayVictoryBGM()
    {
        PlayBGM(victoryBGM, victoryVolume, false);
    }

    // Play game over music once.
    public void PlayGameOverBGM()
    {
        PlayBGM(gameOverBGM, gameOverVolume, false);
    }

    // Change and play the selected BGM.
    private void PlayBGM(
        AudioClip clip,
        float volume,
        bool loop)
    {
        if (bgmSource == null || clip == null)
            return;

        // Prevent restarting the same music.
        if (bgmSource.clip == clip &&
            bgmSource.isPlaying)
        {
            return;
        }

        bgmSource.Stop();

        bgmSource.clip = clip;
        bgmSource.volume = volume;
        bgmSource.loop = loop;

        bgmSource.Play();

        if (showDebugLogs)
        {
            Debug.Log($"BGM Playing: {clip.name}");
        }
    }

    // Stop the current BGM.
    public void StopBGM()
    {
        if (bgmSource != null)
        {
            bgmSource.Stop();
        }
    }

    // Play the common UI button sound.
    public void PlayButtonClick()
    {
        if (uiSource == null || buttonClickSFX == null)
            return;

        uiSource.PlayOneShot(buttonClickSFX, uiVolume);
    }
}
