using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const string KEY_SFX = "SFXVolume";
    private const string KEY_MUSIC = "MusicVolume";
    private const string KEY_MUSIC_ENABLED = "MusicEnabled";

    [Header("Источники")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    private float sfxVolume = 1f;
    private float musicVolume = 1f;
    private bool musicEnabled = true;

    public float SFXVolume => sfxVolume;
    public float MusicVolume => musicVolume;
    public bool MusicEnabled => musicEnabled;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadSettings();
    }

    void LoadSettings()
    {
        sfxVolume = PlayerPrefs.GetFloat(KEY_SFX, 1f);
        musicVolume = PlayerPrefs.GetFloat(KEY_MUSIC, 0.7f);
        musicEnabled = PlayerPrefs.GetInt(KEY_MUSIC_ENABLED, 1) == 1;

        ApplyVolumes();
    }

    // ===== ЗВУКИ (SFX) =====
    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KEY_SFX, sfxVolume);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    // ===== МУЗЫКА =====
    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KEY_MUSIC, musicVolume);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    public void SetMusicEnabled(bool enabled)
    {
        musicEnabled = enabled;
        PlayerPrefs.SetInt(KEY_MUSIC_ENABLED, enabled ? 1 : 0);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
        ApplyVolumes();
    }

    public void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
    }

    void ApplyVolumes()
    {
        if (musicSource != null)
            musicSource.volume = musicEnabled ? musicVolume : 0f;

        if (sfxSource != null)
            sfxSource.volume = sfxVolume;
    }
}