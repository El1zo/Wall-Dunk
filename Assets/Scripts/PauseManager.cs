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

        // === Блокировка паузы в Стрике, Кампании и Хардкоре, пока мяч в полёте ===
        GameModeManager gmm = FindFirstObjectByType<GameModeManager>();
        if (gmm != null &&
            (gmm.CurrentMode == GameMode.Streak ||
             gmm.CurrentMode == GameMode.Campaign ||
             gmm.CurrentMode == GameMode.HardcoreStreak))
        {
            bool inFlight = false;

            if (gmm.CurrentMode == GameMode.Streak)
            {
                StreakManager sm = FindFirstObjectByType<StreakManager>();
                if (sm != null && sm.IsWaitingForHit) inFlight = true;
            }
            else if (gmm.CurrentMode == GameMode.HardcoreStreak)
            {
                HardcoreManager hm = FindFirstObjectByType<HardcoreManager>();
                if (hm != null && hm.WaitingForResult) inFlight = true;
            }
            else if (gmm.CurrentMode == GameMode.Campaign)
            {
                CampaignLevelLogic logic = FindFirstObjectByType<CampaignLevelLogic>();
                if (logic != null && logic.WaitingForResult) inFlight = true;
            }

            if (inFlight)
            {
                Debug.Log("[AR] ⛔ Пауза недоступна — мяч в полёте");
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayError();
                return;
            }
        }

        // === Открываем паузу ===
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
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

        GameModeManager gmm = FindFirstObjectByType<GameModeManager>();
        if (gmm == null) return;

        // === Кампания ===
        if (gmm.CurrentMode == GameMode.Campaign)
        {
            CampaignManager cm = FindFirstObjectByType<CampaignManager>();
            if (cm != null) cm.RestartCurrentLevel();
            return;
        }

        // === Хардкор ===
        if (gmm.CurrentMode == GameMode.HardcoreStreak)
        {
            HardcoreManager hm = FindFirstObjectByType<HardcoreManager>();
            if (hm != null)
            {
                hm.ForceReset();
                hm.StartHardcore();
            }

            // Сбрасываем скорость кольца
            HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
            if (placer != null) placer.ResetHoopSpeed();

            BallThrower thrower = FindFirstObjectByType<BallThrower>();
            if (thrower != null) thrower.ClearBalls();

            if (placer != null && placer.IsHoopPlaced && thrower != null)
                thrower.SpawnBall();

            Debug.Log("[AR] 🔄 Хардкор перезапущен из паузы");
            return;
        }

        // === Обычные режимы ===
        StreakManager streak = FindFirstObjectByType<StreakManager>();
        if (streak != null) streak.ResetStreak();

        ScoreManager score = FindFirstObjectByType<ScoreManager>();
        if (score != null) score.ResetScore();

        GameTimer timer = FindFirstObjectByType<GameTimer>();
        if (timer != null) timer.ResetTimer();

        HoopPlacer placerNormal = FindFirstObjectByType<HoopPlacer>();
        BallThrower throwerNormal = FindFirstObjectByType<BallThrower>();
        if (placerNormal != null && placerNormal.IsHoopPlaced && throwerNormal != null)
        {
            throwerNormal.ClearBalls();
            throwerNormal.SpawnBall();
        }
    }

    /// <summary>Выход в главное меню (пока просто рестарт сцены).</summary>
    public void GoToMainMenu()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null) pausePanel.SetActive(false);

        // === Если активно обучение — выходим в главное меню ===
        TutorialManager tm = FindFirstObjectByType<TutorialManager>();
        if (tm != null && tm.IsActive)
        {
            tm.ForceStopTutorial();

            GameModeManager gmmTut = FindFirstObjectByType<GameModeManager>();
            if (gmmTut != null)
            {
                gmmTut.SetGameActive(false);
                gmmTut.HideHUD();
                gmmTut.ShowMainMenu();
            }

            HoopPlacer placerT = FindFirstObjectByType<HoopPlacer>();
            if (placerT != null) placerT.RemoveHoop();

            BallThrower throwerT = FindFirstObjectByType<BallThrower>();
            if (throwerT != null) throwerT.ClearBalls();

            Debug.Log("[AR] 🏠 Выход из обучения → главное меню");
            return;
        }

        // === Обычные режимы ===
        GameModeManager gmm = FindFirstObjectByType<GameModeManager>();
        if (gmm == null) return;

        if (gmm.CurrentMode == GameMode.Campaign)
        {
            CampaignManager cm = FindFirstObjectByType<CampaignManager>();
            if (cm != null) cm.ExitCampaign();
            else gmm.ShowCampaignPanel();
        }
        else
        {
            gmm.ExitToPlayPanel();
        }

        Debug.Log("[AR] ⏸️ Выход из паузы → " + gmm.CurrentMode);
    }
}