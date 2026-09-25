using UnityEngine;

public class StarManager : MonoBehaviour
{
    private const string KEY_TOTAL_STARS = "TotalStars";
    private const string KEY_SELECTED_BALL = "SelectedBall";
    private const string KEY_SELECTED_HOOP = "SelectedHoop";
    private const string KEY_UNLOCKED_PREFIX = "Unlocked_";

    private int totalStars;
    private int selectedBallIndex;
    private int selectedHoopIndex;

    public int TotalStars => totalStars;
    public int SelectedBallIndex => selectedBallIndex;
    public int SelectedHoopIndex => selectedHoopIndex;

    void Awake()
    {
        totalStars = PlayerPrefs.GetInt(KEY_TOTAL_STARS, 0);
        selectedBallIndex = PlayerPrefs.GetInt(KEY_SELECTED_BALL, 0);
        selectedHoopIndex = PlayerPrefs.GetInt(KEY_SELECTED_HOOP, 0);
        Debug.Log($"[AR] ⭐ Загружено: {totalStars} звёзд");
    }

    public void AddStars(int amount)
    {
        if (amount <= 0) return;
        totalStars += amount;
        PlayerPrefs.SetInt(KEY_TOTAL_STARS, totalStars);
        PlayerPrefs.Save();
        Debug.Log($"[AR] ⭐ +{amount} звёзд. Всего: {totalStars}");
    }

    public bool TrySpendStars(int amount)
    {
        if (totalStars < amount)
        {
            Debug.Log($"[AR] ❌ Не хватает звёзд. Нужно: {amount}, есть: {totalStars}");
            return false;
        }

        totalStars -= amount;
        PlayerPrefs.SetInt(KEY_TOTAL_STARS, totalStars);
        PlayerPrefs.Save();
        Debug.Log($"[AR] ⭐ Потрачено {amount}. Осталось: {totalStars}");
        return true;
    }

    // ===== МЯЧИ =====
    public bool IsBallUnlocked(int index)
    {
        if (index == 0) return true;
        return PlayerPrefs.GetInt(KEY_UNLOCKED_PREFIX + "Ball_" + index, 0) == 1;
    }

    public void UnlockBall(int index)
    {
        PlayerPrefs.SetInt(KEY_UNLOCKED_PREFIX + "Ball_" + index, 1);
        PlayerPrefs.Save();
        Debug.Log($"[AR] 🔓 Открыт мяч #{index}");
    }

    public void SelectBall(int index)
    {
        if (!IsBallUnlocked(index)) return;
        selectedBallIndex = index;
        PlayerPrefs.SetInt(KEY_SELECTED_BALL, index);
        PlayerPrefs.Save();
        Debug.Log($"[AR] ✅ Выбран мяч #{index}");
    }

    // ===== КОЛЬЦА =====
    public bool IsHoopUnlocked(int index)
    {
        if (index == 0) return true;
        return PlayerPrefs.GetInt(KEY_UNLOCKED_PREFIX + "Hoop_" + index, 0) == 1;
    }

    public void UnlockHoop(int index)
    {
        PlayerPrefs.SetInt(KEY_UNLOCKED_PREFIX + "Hoop_" + index, 1);
        PlayerPrefs.Save();
        Debug.Log($"[AR] 🔓 Открыто кольцо #{index}");
    }

    public void SelectHoop(int index)
    {
        if (!IsHoopUnlocked(index)) return;
        selectedHoopIndex = index;
        PlayerPrefs.SetInt(KEY_SELECTED_HOOP, index);
        PlayerPrefs.Save();
        Debug.Log($"[AR] ✅ Выбрано кольцо #{index}");
    }

    /// <summary>Для отладки — полностью сбросить прогресс.</summary>
    public void ResetAllProgress()
    {
        PlayerPrefs.DeleteKey(KEY_TOTAL_STARS);
        PlayerPrefs.DeleteKey(KEY_SELECTED_BALL);
        PlayerPrefs.DeleteKey(KEY_SELECTED_HOOP);
        PlayerPrefs.Save();
        Debug.Log("[AR] 🗑️ Прогресс сброшен");
        Awake();
    }
}