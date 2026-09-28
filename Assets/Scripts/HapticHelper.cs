using UnityEngine;

public static class HapticHelper
{
    private const string KEY_HAPTIC_ENABLED = "HapticEnabled";

    public static bool IsEnabled
    {
        get => PlayerPrefs.GetInt(KEY_HAPTIC_ENABLED, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(KEY_HAPTIC_ENABLED, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    /// <summary>Вибрация с учётом настройки.</summary>
    public static void Vibrate()
    {
        if (!IsEnabled) return;
        Handheld.Vibrate();
    }
}