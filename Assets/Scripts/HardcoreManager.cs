using UnityEngine;
using TMPro;

public class HardcoreManager : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private GameModeManager gameModeManager;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private BallThrower ballThrower;
    [SerializeField] private HoopPlacer hoopPlacer;
    [SerializeField] private GameObject gameOverPanel;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI hudAttemptsText;

    [Header("Настройки")]
    [SerializeField] private int maxAttempts = 3;
    [SerializeField] private float missTimeout = 2f;

    [Header("Скорость кольца")]
    [SerializeField] private float baseSpeedX = 0.5f;
    [SerializeField] private float baseAmplitudeX = 0.5f;
    [SerializeField] private float baseSpeedY = 0.4f;
    [SerializeField] private float baseAmplitudeY = 0.3f;
    [Tooltip("Во сколько раз увеличивается скорость за каждое попадание")]
    [SerializeField] private float speedGrowthPerHit = 1.15f;

    [Header("Позиция текста попыток")]
    [Tooltip("Насколько пикселей опустить текст попыток в хардкоре")]
    [SerializeField] private float attemptsYOffset = -120f;

    private Vector2 attemptsOriginalPos;
    private bool attemptsPositionSaved = false;

    // Состояние
    private int attemptsLeft = 3;
    private bool active = false;
    private bool waitingForResult = false;
    private float waitStartTime = 0f;
    private float currentSpeedMultiplier = 1f;

    public bool IsActive => active;
    public int AttemptsLeft => attemptsLeft;
    public bool WaitingForResult => waitingForResult;

    void OnEnable()
    {
        if (scoreManager != null) scoreManager.OnScore += OnScore;
        if (ballThrower != null) ballThrower.OnBallThrown += OnThrow;
    }

    void OnDisable()
    {
        if (scoreManager != null) scoreManager.OnScore -= OnScore;
        if (ballThrower != null) ballThrower.OnBallThrown -= OnThrow;
    }

    void Update()
    {
        if (!active) return;

        if (waitingForResult && Time.time - waitStartTime > missTimeout)
        {
            waitingForResult = false;
            OnMiss();
        }
    }

    // ===== СТАРТ РЕЖИМА =====
    public void StartHardcore()
    {
        Debug.Log("[Hardcore] ▶️ Старт режима");

        // Сдвигаем текст попыток ниже (чтобы не перекрывал счёт)
        if (hudAttemptsText != null && !attemptsPositionSaved)
        {
            RectTransform rt = hudAttemptsText.GetComponent<RectTransform>();
            if (rt != null)
            {
                attemptsOriginalPos = rt.anchoredPosition;
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, rt.anchoredPosition.y + attemptsYOffset);
                attemptsPositionSaved = true;
            }
        }

        attemptsLeft = maxAttempts;
        active = true;
        waitingForResult = false;
        currentSpeedMultiplier = 1f;

        if (scoreManager != null) scoreManager.ResetScore();
        UpdateAttemptsHUD();
    }

    // ===== СОБЫТИЯ =====
    void OnThrow()
    {
        if (!active) return;

        waitingForResult = true;
        waitStartTime = Time.time;
        Debug.Log("[Hardcore] Бросок зафиксирован");
    }

    void OnScore()
    {
        if (!active) return;
        if (!waitingForResult) return;

        waitingForResult = false;
        Debug.Log($"[Hardcore] ✅ Попадание! Осталось попыток: {attemptsLeft}");

        // Увеличиваем скорость кольца
        currentSpeedMultiplier *= speedGrowthPerHit;
        ApplySpeed();

        // Выдаём новый мяч
        if (ballThrower != null) ballThrower.SpawnBall();
    }

    void OnMiss()
    {
        attemptsLeft--;
        Debug.Log($"[Hardcore] ❌ Промах. Осталось попыток: {attemptsLeft}");
        UpdateAttemptsHUD();

        if (attemptsLeft <= 0)
        {
            EndHardcore();
            return;
        }

        // Выдаём новый мяч
        if (ballThrower != null) ballThrower.SpawnBall();
    }

    void EndHardcore()
    {
        Debug.Log("[Hardcore] 💀 Поражение");
        active = false;
        waitingForResult = false;

        if (hudAttemptsText != null) hudAttemptsText.gameObject.SetActive(false);

        // Звук поражения
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameOverWhistle();

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // ===== СКОРОСТЬ =====
    void ApplySpeed()
    {
        if (hoopPlacer == null) return;

        Transform root = hoopPlacer.CurrentHoopTransform;
        if (root == null) return;

        // MovingHoop висит на дочернем объекте HoopVisual
        Transform visual = root.Find("HoopVisual");
        if (visual == null)
        {
            Debug.LogWarning("[Hardcore] HoopVisual не найден");
            return;
        }

        MovingHoop mover = visual.GetComponent<MovingHoop>();
        if (mover != null)
        {
            mover.UpdateSpeed(currentSpeedMultiplier);
            Debug.Log($"[Hardcore] Скорость кольца обновлена: x{currentSpeedMultiplier:F2}");
        }
        else
        {
            Debug.LogWarning("[Hardcore] MovingHoop не найден на HoopVisual");
        }
    }

    // ===== UI =====
    void UpdateAttemptsHUD()
    {
        if (hudAttemptsText == null) return;
        hudAttemptsText.gameObject.SetActive(true);
        hudAttemptsText.text = $"Попытки: {attemptsLeft}";
    }

    // ===== ДЛЯ ПЕРЕЗАПУСКА =====
    public void ForceReset()
    {
        Debug.Log("[Hardcore] ForceReset");

        active = false;
        waitingForResult = false;

        // Возвращаем текст попыток на исходную позицию
        if (hudAttemptsText != null && attemptsPositionSaved)
        {
            RectTransform rt = hudAttemptsText.GetComponent<RectTransform>();
            if (rt != null)
                rt.anchoredPosition = attemptsOriginalPos;

            attemptsPositionSaved = false;
        }

        if (hudAttemptsText != null) hudAttemptsText.gameObject.SetActive(false);
    }

}