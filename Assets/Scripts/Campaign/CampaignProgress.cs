using UnityEngine;

public static class CampaignProgress
{
    private const string KEY_PREFIX_COMPLETED = "Camp_LevelCompleted_";
    private const string KEY_PREFIX_STARS = "Camp_LevelStars_";
    private const string KEY_TROPHY = "Camp_TrophyEarned";

    /// <summary>Пройден ли уровень (N — 1-индексный).</summary>
    public static bool IsLevelCompleted(int levelIndex)
    {
        return PlayerPrefs.GetInt(KEY_PREFIX_COMPLETED + levelIndex, 0) == 1;
    }

    public static void SetLevelCompleted(int levelIndex)
    {
        PlayerPrefs.SetInt(KEY_PREFIX_COMPLETED + levelIndex, 1);
        PlayerPrefs.Save();
    }

    /// <summary>Лучший результат по звёздам (0-3).</summary>
    public static int GetStars(int levelIndex)
    {
        return PlayerPrefs.GetInt(KEY_PREFIX_STARS + levelIndex, 0);
    }

    /// <summary>
    /// Обновляет звёзды за уровень. Возвращает разницу (сколько добавилось к общему счёту).
    /// Например, было 1, стало 3 → вернёт 2.
    /// </summary>
    public static int UpdateStars(int levelIndex, int newStars)
    {
        int oldStars = GetStars(levelIndex);
        if (newStars <= oldStars) return 0; // нет улучшения

        PlayerPrefs.SetInt(KEY_PREFIX_STARS + levelIndex, newStars);
        PlayerPrefs.Save();
        return newStars - oldStars;
    }

    /// <summary>Проверка: все 5 уровней на 3 звезды?</summary>
    public static bool IsTrophyEarned(int totalLevels)
    {
        if (PlayerPrefs.GetInt(KEY_TROPHY, 0) == 1) return true;

        for (int i = 1; i <= totalLevels; i++)
        {
            if (GetStars(i) < 3) return false;
        }

        // Все на 3★ — выдаём кубок
        PlayerPrefs.SetInt(KEY_TROPHY, 1);
        PlayerPrefs.Save();
        return true;
    }

    public static bool HasTrophy()
    {
        return PlayerPrefs.GetInt(KEY_TROPHY, 0) == 1;
    }

    /// <summary>Сумма всех звёзд кампании.</summary>
    public static int GetTotalCampaignStars(int totalLevels)
    {
        int sum = 0;
        for (int i = 1; i <= totalLevels; i++)
            sum += GetStars(i);
        return sum;
    }

    /// <summary>Для отладки — сбросить прогресс кампании.</summary>
    public static void ResetAll(int totalLevels)
    {
        for (int i = 1; i <= totalLevels; i++)
        {
            PlayerPrefs.DeleteKey(KEY_PREFIX_COMPLETED + i);
            PlayerPrefs.DeleteKey(KEY_PREFIX_STARS + i);
        }
        PlayerPrefs.DeleteKey(KEY_TROPHY);
        PlayerPrefs.Save();
        Debug.Log("[Campaign] Прогресс сброшен");
    }
}