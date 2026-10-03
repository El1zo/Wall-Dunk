using UnityEngine;

public enum GameMode
{
    TimeAttack,
    Streak,
    Training,
    Campaign,
    HardcoreStreak
}

public class GameModeManager : MonoBehaviour
{
    [Header("Панели меню")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject playPanel;
    [SerializeField] private GameObject collectionPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Игровой UI")]
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject pauseButton;
    [SerializeField] private GameObject timerText;
    [SerializeField] private GameObject scoreText;

    [Header("Ссылки")]
    [SerializeField] private GameTimer gameTimer;
    [SerializeField] private ScoreManager scoreManager;

    [Header("Другие панели")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject campaignPanel;
    private GameMode currentMode;
    private bool gameStarted = false;

    public GameMode CurrentMode => currentMode;
    public bool GameStarted => gameStarted;

    void Start()
    {
        // Показываем главное меню, скрываем всё остальное
        ShowMainMenu();
        Time.timeScale = 0f;
    }

    // ====== ГЛАВНОЕ МЕНЮ ======
    public void ShowMainMenu()
    {
        gameStarted = false;
        SetActiveOnly(mainMenuPanel);

        StreakManager streak = FindFirstObjectByType<StreakManager>();
        if (streak != null) streak.ResetStreak();
        if (hud != null) hud.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        Time.timeScale = 1f;

        HandleMenuMusic();   // ← заменяем старый блок

        Debug.Log("[AR] 🏠 Главное меню");
    }

    public void ShowPlayPanel()
    {
        gameStarted = false;
        SetActiveOnly(playPanel);
        HandleMenuMusic();
    }

    public void ShowCollectionPanel()
    {
        gameStarted = false;
        SetActiveOnly(collectionPanel);
        HandleMenuMusic();
    }

    public void ShowSettingsPanel()
    {
        gameStarted = false;
        SetActiveOnly(settingsPanel);
        HandleMenuMusic();
    }

    public void ShowCampaignPanel()
    {
        gameStarted = false;

        HardcoreManager hm = FindFirstObjectByType<HardcoreManager>();
        if (hm != null) hm.ForceReset();

        SetActiveOnly(campaignPanel);
        HandleMenuMusic();
    }

    public void SetGameActive(bool active)
    {
        gameStarted = active;
    }

    public void QuitGame()
    {
        Debug.Log("[AR] Выход из игры");
        Application.Quit();
        // В редакторе Unity закрой Play вручную, Application.Quit не работает
    }

    // ====== ЗАПУСК РЕЖИМА ======
    public void StartTimeAttack() => StartMode(GameMode.TimeAttack);
    public void StartStreak() => StartMode(GameMode.Streak);
    public void StartTraining() => StartMode(GameMode.Training);

    void StartMode(GameMode mode)
    {
        HardcoreManager hmReset = FindFirstObjectByType<HardcoreManager>();
        if (hmReset != null) hmReset.ForceReset();
        StreakManager sm = FindFirstObjectByType<StreakManager>();
        if (sm != null) sm.ResetStreak();
        currentMode = mode;
        gameStarted = true;
        Time.timeScale = 1f;

        // Сбрасываем кампанию, если игрок вышел из неё не через ExitCampaign
        CampaignManager cm = FindFirstObjectByType<CampaignManager>();
        if (cm != null) cm.ForceResetCampaign();

        currentMode = mode;
        gameStarted = true;

        SetActiveOnly(null); // Скрываем все панели меню
        if (hud != null) hud.SetActive(true);
        if (pauseButton != null) pauseButton.SetActive(true);

        switch (mode)
        {
            case GameMode.TimeAttack:
                if (timerText != null) timerText.SetActive(true);
                if (scoreText != null) scoreText.SetActive(true);
                if (gameTimer != null) gameTimer.ResetTimer();
                if (scoreManager != null) scoreManager.ResetScore();
                break;

            case GameMode.Streak:
                if (timerText != null) timerText.SetActive(false);
                if (scoreText != null) scoreText.SetActive(true);
                if (scoreManager != null) scoreManager.ResetScore();
                if (gameTimer != null) gameTimer.ResetTimer();   
                break;

            case GameMode.Training:
                if (timerText != null) timerText.SetActive(false);
                if (scoreText != null) scoreText.SetActive(false);
                if (gameTimer != null) gameTimer.ResetTimer();   
                break;
            case GameMode.HardcoreStreak:
                if (timerText != null) timerText.SetActive(false);
                if (scoreText != null) scoreText.SetActive(true);
                if (scoreManager != null) scoreManager.ResetScore();
                if (gameTimer != null) gameTimer.ResetTimer();

                HardcoreManager hm = FindFirstObjectByType<HardcoreManager>();
                if (hm != null) hm.StartHardcore();
                break;
        }
        if (AudioManager.Instance != null)
        {
            if (AudioManager.Instance.MusicInGameplay)
                AudioManager.Instance.PlayRandomMenuMusic();
            else
                AudioManager.Instance.FadeOutMusic(1f);
        }
        // Если кольцо уже стоит — выдаём мяч
        HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
        BallThrower thrower = FindFirstObjectByType<BallThrower>();
        if (placer != null && placer.IsHoopPlaced && thrower != null)
        {
            thrower.ClearBalls();
            thrower.SpawnBall();
            Debug.Log("[GameMode] Кольцо уже стоит — выдан мяч");
        }
        Debug.Log($"[AR] 🎮 Режим выбран: {mode}");
    }

    /// <summary>
    /// Полный рестарт текущего режима. Скрывает все панели, сбрасывает время,
    /// счёт, кольцо, стрик и заново запускает выбранный режим.
    /// </summary>
    public void RestartCurrentMode()
    {
        Debug.Log("[AR] 🔄 Рестарт текущего режима");

        // === Кампания ===
        if (currentMode == GameMode.Campaign)
        {
            CampaignManager cm = FindFirstObjectByType<CampaignManager>();
            if (cm != null)
            {
                cm.RestartCurrentLevel();
                return;
            }
        }

        // === Хардкор ===
        if (currentMode == GameMode.HardcoreStreak)
        {
            Time.timeScale = 1f;
            if (pausePanel != null) pausePanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);

            HardcoreManager hm = FindFirstObjectByType<HardcoreManager>();
            if (hm != null)
            {
                hm.ForceReset();
                hm.StartHardcore();
            }

            // Сбрасываем скорость кольца
            HoopPlacer placerH = FindFirstObjectByType<HoopPlacer>();
            if (placerH != null) placerH.ResetHoopSpeed();

            BallThrower throwerH = FindFirstObjectByType<BallThrower>();
            if (throwerH != null) throwerH.ClearBalls();

            // Если кольцо стоит — выдаём мяч
            if (placerH != null && placerH.IsHoopPlaced && throwerH != null)
                throwerH.SpawnBall();

            Debug.Log("[AR] 🔄 Хардкор перезапущен");
            return;
        }

        // === Обычные режимы ===
        Time.timeScale = 1f;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        StreakManager streak = FindFirstObjectByType<StreakManager>();
        if (streak != null) streak.ResetStreak();

        ScoreManager score = FindFirstObjectByType<ScoreManager>();
        if (score != null) score.ResetScore();

        GameTimer timer = FindFirstObjectByType<GameTimer>();
        if (timer != null) timer.ResetTimer();

        BallThrower thrower = FindFirstObjectByType<BallThrower>();
        if (thrower != null) thrower.ClearBalls();

        if (gameStarted)
        {
            StartMode(currentMode);

            HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
            if (placer != null && placer.IsHoopPlaced && thrower != null)
            {
                thrower.SpawnBall();
            }
        }
        else
        {
            ShowMainMenu();
        }
    }
    /// <summary>Оставляет включённой только одну панель (или ничего, если null).</summary>
    void SetActiveOnly(GameObject panelToShow)
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(mainMenuPanel == panelToShow);
        if (playPanel != null) playPanel.SetActive(playPanel == panelToShow);
        if (collectionPanel != null) collectionPanel.SetActive(collectionPanel == panelToShow);
        if (settingsPanel != null) settingsPanel.SetActive(settingsPanel == panelToShow);
        if (campaignPanel != null) campaignPanel.SetActive(campaignPanel == panelToShow);
    }

    public void StartCampaignLevel()
    {
        gameStarted = true;
        currentMode = GameMode.Campaign;
        Time.timeScale = 1f;

        SetActiveOnly(null);
        if (hud != null) hud.SetActive(true);
        if (pauseButton != null) pauseButton.SetActive(true);

        if (timerText != null) timerText.SetActive(false);
        if (scoreText != null) scoreText.SetActive(false);

        StreakManager streak = FindFirstObjectByType<StreakManager>();
        if (streak != null) streak.ResetStreak();

        // === Музыка ===
        if (AudioManager.Instance != null)
        {
            if (AudioManager.Instance.MusicInGameplay)
                AudioManager.Instance.PlayRandomMenuMusic();
            else
                AudioManager.Instance.FadeOutMusic(1f);
        }

        Debug.Log("[Campaign] GameModeManager переключён в режим кампании");
    }
    public void ExitToPlayPanel()
    {
        gameStarted = false;
        Time.timeScale = 1f;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (hud != null) hud.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(false);

        HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
        if (placer != null) placer.RemoveHoop();

        BallThrower thrower = FindFirstObjectByType<BallThrower>();
        if (thrower != null) thrower.ClearBalls();

        SetActiveOnly(playPanel);

        HandleMenuMusic();
    }
    public void HideHUD()
    {
        if (hud != null) hud.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(false);
    }
    public void StartHardcoreStreak()
    {
        StartMode(GameMode.HardcoreStreak);
    }

    public void HandleMenuMusic()
    {
        if (AudioManager.Instance == null) return;

        if (AudioManager.Instance.MenuMusicEnabled)
            AudioManager.Instance.PlayRandomMenuMusic();
        else
            AudioManager.Instance.FadeOutMusic(0.5f);
    }

}