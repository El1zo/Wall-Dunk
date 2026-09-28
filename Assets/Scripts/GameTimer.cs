using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Настройки")]
    [SerializeField] private float gameDuration = 60f;

    private float timeLeft;
    private bool isRunning = false;

    public bool IsRunning => isRunning;
    public bool IsGameOver => !isRunning && timeLeft <= 0f;

    private bool countdownPlayed = false;

    void Start()
    {
        timeLeft = gameDuration;
        UpdateUI();
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    public void StartTimer()
    {
        if (isRunning) return;
        if (timeLeft <= 0f) return; // Время вышло — броски запрещены
        countdownPlayed = false;
        isRunning = true;
        UpdateUI();
    }

    public void PauseTimer()
    {
        isRunning = false;
    }

    /// <summary>Полный сброс: время = 60, панель "Игра окончена" скрыта.</summary>
    public void ResetTimer()
    {
        countdownPlayed = false;
        isRunning = false;
        timeLeft = gameDuration;
        UpdateUI();
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Debug.Log("[AR] 🔄 Таймер сброшен.");
    }
    public bool HasStarted()
    {
        return timeLeft < gameDuration;
    }

    void Update()
    {
        if (!isRunning) return;

        timeLeft -= Time.deltaTime;

        // Один раз, когда остаётся 3 секунды — играем клип отсчёта целиком
        if (!countdownPlayed && timeLeft <= 3f && timeLeft > 0f)
        {
            countdownPlayed = true;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayCountdownBeep();
            Debug.Log("[Timer] ▶️ Отсчёт 3-2-1");
        }

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            isRunning = false;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayGameOverWhistle();
            Debug.Log("[AR] ⏰ Игра окончена!");

            if (gameOverPanel != null) gameOverPanel.SetActive(true);
        }
        UpdateUI();
    }

    void UpdateUI()
    {
        if (timerText != null)
            timerText.text = $"{Mathf.CeilToInt(timeLeft)}";
    }
}