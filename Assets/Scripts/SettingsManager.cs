using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private BallThrower ballThrower;

    [Header("UI — звук")]
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Toggle menuMusicToggle;
    [SerializeField] private TextMeshProUGUI menuMusicToggleLabel;
    [SerializeField] private Toggle gameplayMusicToggle;
    [SerializeField] private TextMeshProUGUI gameplayMusicToggleLabel;

    [Header("UI — управление")]
    [SerializeField] private Slider throwSlider;

    [Header("UI — вибрация")]
    [SerializeField] private Toggle hapticToggle;
    [SerializeField] private TextMeshProUGUI hapticToggleLabel;

    [SerializeField] private Toggle phonkModeToggle;
    [SerializeField] private TextMeshProUGUI phonkModeToggleLabel;

    void OnEnable()
    {
        if (audioManager == null) return;

        // === Громкость SFX ===
        if (sfxSlider != null)
        {
            sfxSlider.value = audioManager.SFXVolume;
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener(OnSFXChanged);
        }

        // === Громкость музыки ===
        if (musicSlider != null)
        {
            musicSlider.value = audioManager.MusicVolume;
            musicSlider.onValueChanged.RemoveAllListeners();
            musicSlider.onValueChanged.AddListener(OnMusicChanged);
        }

        // === Музыка в меню ===
        if (menuMusicToggle != null)
        {
            menuMusicToggle.isOn = audioManager.MenuMusicEnabled;
            menuMusicToggle.onValueChanged.RemoveAllListeners();
            menuMusicToggle.onValueChanged.AddListener(OnMenuMusicToggled);
            UpdateMenuMusicLabel(audioManager.MenuMusicEnabled);
        }

        // === Музыка в игре ===
        if (gameplayMusicToggle != null)
        {
            gameplayMusicToggle.isOn = audioManager.MusicInGameplay;
            gameplayMusicToggle.onValueChanged.RemoveAllListeners();
            gameplayMusicToggle.onValueChanged.AddListener(OnGameplayMusicToggled);
            UpdateGameplayMusicLabel(audioManager.MusicInGameplay);
        }

        // === Сила броска ===
        if (throwSlider != null && ballThrower != null)
        {
            throwSlider.value = ballThrower.GetThrowMultiplier();
            throwSlider.onValueChanged.RemoveAllListeners();
            throwSlider.onValueChanged.AddListener(OnThrowChanged);
        }

        // === Вибрация ===
        if (hapticToggle != null)
        {
            hapticToggle.isOn = HapticHelper.IsEnabled;
            hapticToggle.onValueChanged.RemoveAllListeners();
            hapticToggle.onValueChanged.AddListener(OnHapticToggled);
            UpdateHapticLabel(HapticHelper.IsEnabled);
        }
        if (phonkModeToggle != null && audioManager != null)
        {
            phonkModeToggle.isOn = audioManager.PhonkMode;
            phonkModeToggle.onValueChanged.RemoveAllListeners();
            phonkModeToggle.onValueChanged.AddListener(OnPhonkModeToggled);
            UpdatePhonkModeLabel(audioManager.PhonkMode);
        }
    }

    // ==================== ЗВУК ====================
    void OnSFXChanged(float value)
    {
        if (audioManager != null) audioManager.SetSFXVolume(value);
    }

    void OnMusicChanged(float value)
    {
        if (audioManager != null) audioManager.SetMusicVolume(value);
    }

    // ==================== МУЗЫКА В МЕНЮ ====================
    void OnMenuMusicToggled(bool enabled)
    {
        if (audioManager != null) audioManager.SetMenuMusicEnabled(enabled);
        UpdateMenuMusicLabel(enabled);
    }

    void UpdateMenuMusicLabel(bool enabled)
    {
        if (menuMusicToggleLabel != null)
            menuMusicToggleLabel.text = enabled ? "Музыка в меню вкл." : "Музыка в меню выкл.";
    }

    // ==================== МУЗЫКА В ИГРЕ ====================
    void OnGameplayMusicToggled(bool enabled)
    {
        if (audioManager != null) audioManager.SetMusicInGameplay(enabled);
        UpdateGameplayMusicLabel(enabled);
    }

    void UpdateGameplayMusicLabel(bool enabled)
    {
        if (gameplayMusicToggleLabel != null)
            gameplayMusicToggleLabel.text = enabled ? "Музыка в игре вкл." : "Музыка в игре выкл.";
    }

    // ==================== СИЛА БРОСКА ====================
    void OnThrowChanged(float value)
    {
        if (ballThrower != null) ballThrower.SetThrowMultiplier(value);
    }

    // ==================== ВИБРАЦИЯ ====================
    void OnHapticToggled(bool enabled)
    {
        HapticHelper.IsEnabled = enabled;
        UpdateHapticLabel(enabled);
    }

    void UpdateHapticLabel(bool enabled)
    {
        if (hapticToggleLabel != null)
            hapticToggleLabel.text = enabled ? "Вибрация вкл." : "Вибрация выкл.";
    }

    void OnPhonkModeToggled(bool enabled)
    {
        if (audioManager != null) audioManager.SetPhonkMode(enabled);
        UpdatePhonkModeLabel(enabled);
    }

    void UpdatePhonkModeLabel(bool enabled)
    {
        if (phonkModeToggleLabel != null)
            phonkModeToggleLabel.text = enabled ? "Фонк вкл." : "Фонк выкл.";
    }
}