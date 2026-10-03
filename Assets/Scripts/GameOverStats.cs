using UnityEngine;
using TMPro;

public class GameOverStats : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameModeManager gameModeManager;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI statsText;
    [SerializeField] private TextMeshProUGUI starsValueText;
    [SerializeField] private StarManager starManager;
    private bool starsAddedForThisRun = false;

    void OnEnable()
    {
        int score = (scoreManager != null) ? scoreManager.CurrentScore : 0;

        // Определяем ключ рекорда по режиму
        string recordKey = "BestScore_TimeAttack";
        if (gameModeManager != null)
        {
            if (gameModeManager.CurrentMode == GameMode.Streak)
                recordKey = "BestScore_Streak";
            else if (gameModeManager.CurrentMode == GameMode.HardcoreStreak)
                recordKey = "BestScore_HardcoreStreak";
        }

        int bestScore = PlayerPrefs.GetInt(recordKey, 0);

        int stars = CalculateStars(score);

        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt(recordKey, bestScore);
            PlayerPrefs.Save();
        }

        if (starManager != null && stars > 0 && !starsAddedForThisRun)
        {
            starManager.AddStars(stars);
            starsAddedForThisRun = true;
        }

        if (statsText != null)
            statsText.text = $"Счёт: {score}\nРекорд: {bestScore}";

        if (starsValueText != null)
            starsValueText.text = $"Звёзды: +{stars}";

        Debug.Log($"[AR] 🏁 Режим: {gameModeManager.CurrentMode}, Счёт: {score}, Звёзды: {stars}, Рекорд: {bestScore}");
    }

    int CalculateStars(int score)
    {
        if (gameModeManager == null) return 0;

        if (gameModeManager.CurrentMode == GameMode.TimeAttack)
        {
            if (score >= 50) return 10;
            if (score >= 45) return 9;
            if (score >= 40) return 8;
            if (score >= 35) return 7;
            if (score >= 30) return 6;
            if (score >= 25) return 5;
            if (score >= 20) return 4;
            if (score >= 15) return 3;
            if (score >= 10) return 2;
            if (score >= 5) return 1;
            return 0;
        }
        else if (gameModeManager.CurrentMode == GameMode.Streak)
        {
            return Mathf.Clamp(score / 2, 0, 10);
        }
        else if (gameModeManager.CurrentMode == GameMode.HardcoreStreak)
        {
            // 2 звезды за попадание, максимум 10
            return Mathf.Clamp(score * 2, 0, 10);
        }

        return 0;
    }
    void OnDisable()
    {
        starsAddedForThisRun = false;
    }
}