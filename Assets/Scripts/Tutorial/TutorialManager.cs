using UnityEngine;
using TMPro;
using UnityEngine.XR.ARFoundation;

public class TutorialManager : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private GameModeManager gameModeManager;
    [SerializeField] private HoopPlacer hoopPlacer;
    [SerializeField] private BallThrower ballThrower;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private ARPlaneManager planeManager;

    [Header("UI — используем существующий HintPanel")]
    [SerializeField] private GameObject hintPanel;
    [SerializeField] private TextMeshProUGUI hintText;

    // Состояние
    private int currentStep = 0;
    private bool active = false;
    private float stepStartTime = 0f;

    public bool IsActive => active;

    void OnEnable()
    {
        if (ballThrower != null) ballThrower.OnBallThrown += OnBallThrown;
        if (scoreManager != null) scoreManager.OnScore += OnScore;
    }

    void OnDisable()
    {
        if (ballThrower != null) ballThrower.OnBallThrown -= OnBallThrown;
        if (scoreManager != null) scoreManager.OnScore -= OnScore;
    }

    public void StartTutorial()
    {
        Debug.Log("[Tutorial] ▶️ Старт обучения");
        active = true;
        currentStep = 0;

        if (hintPanel != null) hintPanel.SetActive(true);

        if (gameModeManager != null)
            gameModeManager.StartTraining();

        ShowStep(0);
    }

    void Update()
    {
        if (!active) return;
        CheckStepCompletion();
    }

    void CheckStepCompletion()
    {
        switch (currentStep)
        {
            case 0: // Сканирование
                if (planeManager != null && planeManager.trackables.count > 0 && Time.time - stepStartTime > 5f)
                    NextStep();
                break;

            case 1: // Постановка кольца
                if (hoopPlacer != null && hoopPlacer.IsHoopPlaced)
                    NextStep();
                break;

            case 2: // Бросок — через OnBallThrown
                break;

            case 3: // Попадание — через OnScore
                break;

            case 4: // Кнопка паузы
                if (Time.time - stepStartTime > 6.5f)
                    NextStep();
                break;

            case 5: // Убрать кольцо
                if (Time.time - stepStartTime > 6f)
                    NextStep();
                break;

            case 6: // Кнопка сброса локации
                if (Time.time - stepStartTime > 6.5f)
                    NextStep();
                break;

            case 7: // Завершение
                if (Time.time - stepStartTime > 5f)
                    FinishTutorial();
                break;
        }
    }

    void OnBallThrown()
    {
        if (!active || currentStep != 2) return;
        NextStep();
    }

    void OnScore()
    {
        if (!active || currentStep != 3) return;

        // Убираем мяч, чтобы текст подсказки не перекрывался
        if (ballThrower != null) ballThrower.ClearBalls();

        NextStep();
    }

    void NextStep()
    {
        currentStep++;
        if (currentStep >= 8)
        {
            FinishTutorial();
            return;
        }
        ShowStep(currentStep);
    }

    void ShowStep(int step)
    {
        stepStartTime = Time.time;
        ShowHint(GetStepText(step));
        Debug.Log($"[Tutorial] Шаг {step}");
    }

    string GetStepText(int step)
    {
        switch (step)
        {
            case 0: return "Медленно наведи камеру на пол и стены. Подожди, пока появятся точки-плоскости.";
            case 1: return "Наведи камеру на стену и тапни по ней, чтобы поставить кольцо.";
            case 2: return "Сделай свайп вверх по экрану, чтобы бросить мяч.";
            case 3: return "Попади мячом в кольцо! Это сложнее, чем кажется.";
            case 4: return "Чтобы приостановить игру нажми на кнопку паузы справа.";
            case 5: return "Нажми на кнопку справа внизу с иконкой корзины, чтобы убрать кольцо.";
            case 6: return "Кнопка сброса локации слева внизу помогает, если комната распознана неправильно.";
            case 7: return "Обучение завершено! Ты готов играть. Удачи!";
            default: return "";
        }
    }

    void ShowHint(string message)
    {
        if (hintPanel != null) hintPanel.SetActive(true);
        if (hintText != null) hintText.text = message;
    }

    void HideHint()
    {
        if (hintPanel != null) hintPanel.SetActive(false);
    }

    public void FinishTutorial()
    {
        Debug.Log("[Tutorial] ✅ Обучение завершено");
        active = false;
        HideHint();

        // Убираем кольцо и мяч
        if (hoopPlacer != null) hoopPlacer.RemoveHoop();
        if (ballThrower != null) ballThrower.ClearBalls();

        if (gameModeManager != null)
        {
            gameModeManager.SetGameActive(false);
            gameModeManager.HideHUD();
            gameModeManager.ShowMainMenu();
        }
    }
    /// <summary>
    /// Принудительно останавливает обучение без вызова ShowMainMenu.
    /// Вызывается, когда игрок выходит из обучения через паузу.
    /// </summary>
    public void ForceStopTutorial()
    {
        Debug.Log("[Tutorial] ⛔ Обучение прервано");
        active = false;
        HideHint();
    }
}