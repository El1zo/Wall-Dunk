using UnityEngine;

public class StreakManager : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private BallThrower ballThrower;
    [SerializeField] private GameModeManager gameModeManager;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Настройки")]
    [Tooltip("Сколько секунд даётся на попадание после броска")]
    [SerializeField] private float hitWindow = 2f;

    private int streak = 0;
    private bool waitingForHit = false;
    private float waitElapsed = 0f;
    public bool IsWaitingForHit => waitingForHit;

    void OnEnable()
    {
        if (scoreManager != null) scoreManager.OnScore += OnScored;
        if (ballThrower != null) ballThrower.OnBallThrown += OnThrown;
    }

    void OnDisable()
    {
        if (scoreManager != null) scoreManager.OnScore -= OnScored;
        if (ballThrower != null) ballThrower.OnBallThrown -= OnThrown;
    }

    void OnThrown()
    {
        // Только в режиме Streak
        if (gameModeManager == null || gameModeManager.CurrentMode != GameMode.Streak) return;

        if (waitingForHit)
        {
            // Предыдущий бросок не засчитан — поражение
            EndStreak();
            return;
        }

        waitingForHit = true;
        waitElapsed = 0f;
    }

    void OnScored()
    {
        if (gameModeManager == null || gameModeManager.CurrentMode != GameMode.Streak) return;
        if (!waitingForHit) return;

        waitingForHit = false;
        streak++;
        Debug.Log($"[AR] 🔥 Стрик: {streak}");

        // Выдаём новый мяч — игрок продолжает серию
        if (ballThrower != null) ballThrower.SpawnBall();
    }

    void Update()
    {
        if (!waitingForHit) return;

        // Если игра не запущена (меню, пауза) — не считаем
        if (gameModeManager == null || !gameModeManager.GameStarted) return;

        // Только в режиме Streak
        if (gameModeManager.CurrentMode != GameMode.Streak) return;

        waitElapsed += Time.deltaTime;
        if (waitElapsed > hitWindow)
        {
            EndStreak();
        }
    }

    void EndStreak()
    {
        // Если игра уже не активна — не показываем панель
        if (gameModeManager == null || !gameModeManager.GameStarted) return;

        waitingForHit = false;
        Debug.Log($"[AR] 💀 Стрик окончен. Итог: {streak}");

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayGameOverWhistle();
        Time.timeScale = 0f;
    }

    public int CurrentStreak => streak;

    public void ResetStreak()
    {
        streak = 0;
        waitingForHit = false;  
        waitElapsed = 0f;      
        Debug.Log("[AR] 🔄 Стрик сброшен");
    }
}