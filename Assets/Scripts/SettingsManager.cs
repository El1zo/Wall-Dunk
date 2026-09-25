using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private AudioManager audioManager;

    [Header("UI")]
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TextMeshProUGUI musicToggleLabel;
    [SerializeField] private Slider throwSlider;
    [SerializeField] private BallThrower ballThrower;

    void OnEnable()
    {
        if (audioManager == null) return;

        // Загружаем текущие значения в UI
        if (sfxSlider != null)
        {
            sfxSlider.value = audioManager.SFXVolume;
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener(OnSFXChanged);
        }

        if (musicSlider != null)
        {
            musicSlider.value = audioManager.MusicVolume;
            musicSlider.onValueChanged.RemoveAllListeners();
            musicSlider.onValueChanged.AddListener(OnMusicChanged);
        }

        if (musicToggle != null)
        {
            musicToggle.isOn = audioManager.MusicEnabled;
            musicToggle.onValueChanged.RemoveAllListeners();
            musicToggle.onValueChanged.AddListener(OnMusicToggled);
        }

        if (throwSlider != null && ballThrower != null)
        {
            throwSlider.value = ballThrower.GetThrowMultiplier();
            throwSlider.onValueChanged.RemoveAllListeners();
            throwSlider.onValueChanged.AddListener(OnThrowChanged);
        }

        UpdateToggleLabel(audioManager.MusicEnabled);
    }

    void OnSFXChanged(float value)
    {
        if (audioManager != null) audioManager.SetSFXVolume(value);
    }

    void OnMusicChanged(float value)
    {
        if (audioManager != null) audioManager.SetMusicVolume(value);
    }

    void OnMusicToggled(bool enabled)
    {
        if (audioManager != null) audioManager.SetMusicEnabled(enabled);
        UpdateToggleLabel(enabled);
    }

    void UpdateToggleLabel(bool enabled)
    {
        if (musicToggleLabel != null)
            musicToggleLabel.text = enabled ? "Музыка вкл." : "Музыка выкл.";
    }
    void OnThrowChanged(float value)
    {
        if (ballThrower != null) ballThrower.SetThrowMultiplier(value);
    }
}