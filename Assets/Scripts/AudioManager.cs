using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const string KEY_SFX = "SFXVolume";
    private const string KEY_MUSIC = "MusicVolume";
    private const string KEY_MENU_MUSIC_ENABLED = "MenuMusicEnabled";
    private const string KEY_MUSIC_IN_GAMEPLAY = "MusicInGameplay";
    private const string KEY_PHONK_MODE = "PhonkMode";

    [Header("Источники")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Музыка — плейлист меню (случайно)")]
    [SerializeField] private AudioClip[] menuMusicPlaylist;

    [Header("Игровые звуки (SFX)")]
    [SerializeField] private AudioClip throwSound;
    [SerializeField] private AudioClip bounceFloor;
    [SerializeField] private AudioClip bounceBackboard;
    [SerializeField] private AudioClip hitRim;
    [SerializeField] private AudioClip netSwish;
    [SerializeField] private AudioClip hoopPlacedSuccess;
    [SerializeField] private AudioClip hoopPlacedFail;
    [SerializeField] private AudioClip gameOverWhistle;

    [Header("UI звуки")]
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip buySuccess;
    [SerializeField] private AudioClip buyFail;
    [SerializeField] private AudioClip countdownBeep;

    [Header("Музыка — фонк-плейлист")]
    [SerializeField] private AudioClip[] phonkMusicPlaylist;
    // ===== Состояние =====
    private float sfxVolume = 1f;
    private float musicVolume = 1f;
    private bool menuMusicEnabled = true;      // музыка в меню/паузе
    private bool musicInGameplay = false;      // музыка в геймплее
    private int lastMusicIndex = -1;
    private bool phonkMode = false;

    // ===== Публичные свойства =====
    public float SFXVolume => sfxVolume;
    public float MusicVolume => musicVolume;
    public bool MenuMusicEnabled => menuMusicEnabled;
    public bool MusicInGameplay => musicInGameplay;
    public bool PhonkMode => phonkMode;

    // ===== Корутины =====
    private Coroutine fadeCoroutine;
    private Coroutine musicLoopCoroutine;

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
        sfxVolume = PlayerPrefs.GetFloat(KEY_SFX, 0.8f);
        musicVolume = PlayerPrefs.GetFloat(KEY_MUSIC, 0.2f);
        menuMusicEnabled = PlayerPrefs.GetInt(KEY_MENU_MUSIC_ENABLED, 1) == 1;
        musicInGameplay = PlayerPrefs.GetInt(KEY_MUSIC_IN_GAMEPLAY, 1) == 1;
        phonkMode = PlayerPrefs.GetInt(KEY_PHONK_MODE, 0) == 1;
        ApplyVolumes();
    }

    // ==================== SFX ====================
    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
    }
    public void PlayError() => PlaySFX(hoopPlacedFail, 1.2f);
    public void PlayThrow() => PlaySFX(throwSound);
    public void PlayBounceFloor(float volume = 1f) => PlaySFX(bounceFloor, volume);
    public void PlayBounceBackboard(float volume = 1f) => PlaySFX(bounceBackboard, volume);
    public void PlayHitRim(float volume = 1f) => PlaySFX(hitRim, volume);
    public void PlayNetSwish() => PlaySFX(netSwish, 1.2f);
    public void PlayHoopPlacedSuccess() => PlaySFX(hoopPlacedSuccess);
    public void PlayHoopPlacedFail() => PlaySFX(hoopPlacedFail);
    public void PlayGameOverWhistle() => PlaySFX(gameOverWhistle, 1.2f);

    public void PlayClick() => PlaySFX(clickSound, 0.8f);
    public void PlayBuySuccess() => PlaySFX(buySuccess);
    public void PlayBuyFail() => PlaySFX(buyFail);
    public void PlayCountdownBeep() => PlaySFX(countdownBeep, 1.2f);
    // ==================== НАСТРОЙКИ ====================
    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KEY_SFX, sfxVolume);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KEY_MUSIC, musicVolume);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    /// <summary>Тумблер "Музыка в меню" (и на паузе).</summary>
    public void SetMenuMusicEnabled(bool enabled)
    {
        menuMusicEnabled = enabled;
        PlayerPrefs.SetInt(KEY_MENU_MUSIC_ENABLED, enabled ? 1 : 0);
        PlayerPrefs.Save();

        if (!enabled)
        {
            FadeOutMusic(0.3f);
        }
        // Если включаем в меню — PlayRandomMenuMusic вызовется из ShowMainMenu()
        Debug.Log($"[Audio] Музыка в меню: {(enabled ? "вкл" : "выкл")}");
    }

    /// <summary>Тумблер "Музыка в игре".</summary>
    public void SetMusicInGameplay(bool enabled)
    {
        musicInGameplay = enabled;
        PlayerPrefs.SetInt(KEY_MUSIC_IN_GAMEPLAY, enabled ? 1 : 0);
        PlayerPrefs.Save();
        Debug.Log($"[Audio] Музыка в игре: {(enabled ? "вкл" : "выкл")}");
    }

    // ==================== МУЗЫКА ====================
    /// <summary>Запускает случайный трек из плейлиста меню (если музыка в меню включена).</summary>
    public void PlayRandomMenuMusic()
    {
        if (musicSource == null || menuMusicPlaylist == null || menuMusicPlaylist.Length == 0) return;
        if (musicSource.isPlaying) return;

        // Если громкость 0 — не запускаем (но и не блокируем — если пользователь поднимет, следующий вызов сработает)
        if (musicVolume <= 0f) return;

        if (musicLoopCoroutine != null) StopCoroutine(musicLoopCoroutine);
        musicLoopCoroutine = StartCoroutine(MusicLoopCoroutine());
    }

    private System.Collections.IEnumerator MusicLoopCoroutine()
    {
        while (true)
        {
            // Выбираем плейлист в зависимости от режима
            AudioClip[] playlist = (phonkMode && phonkMusicPlaylist != null && phonkMusicPlaylist.Length > 0)
                ? phonkMusicPlaylist
                : menuMusicPlaylist;

            if (playlist == null || playlist.Length == 0) yield break;

            int idx = Random.Range(0, playlist.Length);
            if (playlist.Length > 1 && idx == lastMusicIndex)
                idx = (idx + 1) % playlist.Length;

            lastMusicIndex = idx;
            musicSource.clip = playlist[idx];
            musicSource.loop = false;
            musicSource.volume = musicVolume;
            musicSource.Play();
            Debug.Log($"[Audio] ▶️ Трек #{idx} ({(phonkMode ? "фонк" : "обычный")})");

            float elapsed = 0f;
            while (elapsed < musicSource.clip.length - 0.1f)
            {
                if (!musicSource.isPlaying) break;
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
        }
    }

    /// <summary>Плавно гасит музыку и останавливает цикл.</summary>
    public void FadeOutMusic(float duration = 1f)
    {
        if (musicSource == null) return;

        if (musicLoopCoroutine != null)
        {
            StopCoroutine(musicLoopCoroutine);
            musicLoopCoroutine = null;
        }

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeOutCoroutine(duration));
    }

    private System.Collections.IEnumerator FadeOutCoroutine(float duration)
    {
        float startVol = musicSource.volume;
        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(startVol, 0f, t / duration);
            yield return null;
        }

        musicSource.volume = 0f;
        musicSource.Stop();
    }

    /// <summary>Плавно поднимает громкость музыки (если клип уже установлен).</summary>
    public void FadeInMusic(float duration = 1f)
    {
        if (musicSource == null) return;
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeInCoroutine(duration));
    }

    private System.Collections.IEnumerator FadeInCoroutine(float duration)
    {
        if (!musicSource.isPlaying && musicSource.clip != null)
            musicSource.Play();

        float startVol = musicSource.volume;
        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(startVol, musicVolume, t / duration);
            yield return null;
        }

        musicSource.volume = musicVolume;
    }

    /// <summary>Полная остановка музыки (без фейда).</summary>
    public void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();

        if (musicLoopCoroutine != null)
        {
            StopCoroutine(musicLoopCoroutine);
            musicLoopCoroutine = null;
        }

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }
    }

    void ApplyVolumes()
    {
        // Громкость музыки применяется всегда — вне зависимости от тумблеров.
        // Тумблеры управляют тем, ЗАПУСКАТЬ ли музыку, а не её громкостью.
        if (musicSource != null && musicSource.isPlaying)
            musicSource.volume = musicVolume;

        if (sfxSource != null)
            sfxSource.volume = sfxVolume;
    }

    public void SetPhonkMode(bool enabled)
    {
        phonkMode = enabled;
        PlayerPrefs.SetInt(KEY_PHONK_MODE, enabled ? 1 : 0);
        PlayerPrefs.Save();

        Debug.Log($"[Audio] Фонк режим: {(enabled ? "вкл" : "выкл")}");

        // Если сейчас играет музыка — переключаем плейлист
        if (musicSource != null && musicSource.isPlaying)
        {
            FadeOutMusic(0.5f);
            // Через 0.6 сек запустим новый трек
            Invoke(nameof(RestartMusicAfterSwitch), 0.6f);
        }
    }

    void RestartMusicAfterSwitch()
    {
        if (menuMusicEnabled)
            PlayRandomMenuMusic();
    }

}