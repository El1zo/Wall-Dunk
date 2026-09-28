using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject hud; // основная панель (счёт, таймер, кнопки)

    [Header("Ссылки")]
    [SerializeField] private GameTimer gameTimer;

    private bool isPaused = false;

    public bool IsPaused => isPaused;

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    /// <summary>Открыть меню паузы.</summary>
    public void PauseGame()
    {
        if (isPaused) return;

        GameModeManager gmm = FindFirstObjectByType<GameModeManager>();
        if (gmm != null && gmm.CurrentMode == GameMode.Streak)
        {
            StreakManager sm = FindFirstObjectByType<StreakManager>();
            if (sm != null && sm.IsWaitingForHit)
            {
                Debug.Log("[AR] ⛔ Пауза недоступна — мяч в полёте");
                return;
            }
        }

        isPaused = true;
        Time.timeScale = 0f; // Останавливаем физику и анимации
        if (pausePanel != null) pausePanel.SetActive(true);

        // Ставим таймер на паузу
        if (gameTimer != null) gameTimer.PauseTimer();

        BallThrower thrower = FindFirstObjectByType<BallThrower>();
        if (thrower != null) thrower.PrepareForPause();
        
        Debug.Log("[AR] ⏸️ Пауза");
    }

    /// <summary>Продолжить игру.</summary>
    public void ResumeGame()
    {
        if (!isPaused) return;

        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);

        // Возобновляем таймер, если он был запущен
        if (gameTimer != null && gameTimer.IsRunning == false && gameTimer.HasStarted())
        {
            gameTimer.StartTimer();
        }
        BallThrower thrower = FindFirstObjectByType<BallThrower>();
        StreakManager streak = FindFirstObjectByType<StreakManager>();
        GameModeManager gmm = FindFirstObjectByType<GameModeManager>();

        bool shouldSpawn = true;
        if (gmm != null && gmm.CurrentMode == GameMode.Streak
            && streak != null && streak.IsWaitingForHit)
        {
            shouldSpawn = false; // в Стрике ждём попадания — не выдаём мяч
        }

        if (shouldSpawn && thrower != null) thrower.SpawnBall();
        
        Debug.Log("[AR] ▶️ Продолжаем");
    }

    /// <summary>Полный рестарт: счёт = 0, таймер = 60, кольцо убрано.</summary>
    public void RestartGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);

        // Вызываем полный сброс через HoopPlacer
        HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
        if (placer != null) placer.ResetGame();

        Debug.Log("[AR] 🔄 Рестарт");
    }

    /// <summary>Выход в главное меню (пока просто рестарт сцены).</summary>
    public void GoToMainMenu()
    {
        isPaused = false;

        GameModeManager gmm = FindFirstObjectByType<GameModeManager>();
        if (gmm != null) gmm.ShowMainMenu();

        HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
        if (placer != null) placer.ResetGame();

        Debug.Log("[AR] 🏠 Возврат в главное меню");
    }
}