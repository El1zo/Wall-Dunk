using UnityEngine;

public class CampaignLevelLogic : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private CampaignManager campaignManager;
    [SerializeField] private GameModeManager gameModeManager;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private BallThrower ballThrower;
    [SerializeField] private HoopPlacer hoopPlacer;
    [SerializeField] private Camera arCamera;

    [Header("UI — подсказка")]
    [SerializeField] private GameObject hintPanel;
    [SerializeField] private TMPro.TextMeshProUGUI hintText;

    [Header("Настройки")]
    [Tooltip("Через сколько секунд после броска считать промах")]
    [SerializeField] private float missTimeout = 3f;


    // Состояние
    private GameObject trackedBall;
    private float maxBallYThisThrow = 0f;
    private bool waitingForResult = false;
    private float waitStartTime = 0f;
    public bool WaitingForResult => waitingForResult;
    private bool lastThrowValid = true;  // прошёл ли бросок вообще (для Снайпера)

    void OnEnable()
    {
        Debug.Log($"[Campaign] OnEnable. ballThrower={(ballThrower != null)}, scoreManager={(scoreManager != null)}");
        if (scoreManager != null) scoreManager.OnScore += OnScore;
        if (ballThrower != null) ballThrower.OnBallThrown += OnThrow;
        if (hintPanel != null) hintPanel.SetActive(false);
    }

    void OnDisable()
    {
        if (scoreManager != null) scoreManager.OnScore -= OnScore;
        if (ballThrower != null) ballThrower.OnBallThrown -= OnThrow;
    }

    void Update()
    {
        if (campaignManager == null || !campaignManager.LevelActive) return;
        if (gameModeManager == null || gameModeManager.CurrentMode != GameMode.Campaign) return;

        if (waitingForResult && Time.time - waitStartTime > missTimeout)
        {
            waitingForResult = false;
            OnMiss();
        }
    }

    void TrackBallHeight()
    {
        if (trackedBall == null)
            trackedBall = GameObject.FindGameObjectWithTag("Ball");

        if (trackedBall == null) return;

        float y = trackedBall.transform.position.y;
        if (y > maxBallYThisThrow) maxBallYThisThrow = y;

        // Дополнительно: если мяч уже летит вниз, фиксируем пик точно
        Rigidbody rb = trackedBall.GetComponent<Rigidbody>();
        if (rb != null && rb.linearVelocity.y < 0f && waitingForResult)
        {
            // Мяч начал падать — фиксируем максимум ещё раз
            if (y > maxBallYThisThrow) maxBallYThisThrow = y;
        }
    }

    // ====== СОБЫТИЯ ======

    void OnThrow()
    {
        if (campaignManager == null || !campaignManager.LevelActive) return;

        waitingForResult = true;
        waitStartTime = Time.time;

        Debug.Log($"[Campaign] Бросок. Угол = {ballThrower.LastThrowAngle:F1}°");
    }

    void OnScore()
    {
        if (campaignManager == null || !campaignManager.LevelActive) return;
        if (!waitingForResult) return;

        waitingForResult = false;

        LevelData data = campaignManager.GetLevel(campaignManager.CurrentLevelIndex);
        if (data == null) return;

        bool conditionMet = CheckCondition(data);

        if (conditionMet)
        {
            Debug.Log("[Campaign] ✅ Условие выполнено!");
            campaignManager.CompleteLevel();
        }
        else
        {
            Debug.Log("[Campaign] ❌ Условие не выполнено");
            bool attemptLeft = campaignManager.ConsumeAttempt();
            if (!attemptLeft) return; // FailLevel уже вызван — без подсказки

            ShowHint(GetFailHint(data));
            if (ballThrower != null) ballThrower.SpawnBall();
        }
    }

    void OnMiss()
    {
        Debug.Log("[Campaign] ❌ Промах");

        LevelData data = campaignManager.GetLevel(campaignManager.CurrentLevelIndex);
        string hint = "Промах! Попробуй ещё.";
        bool attemptLeft = campaignManager.ConsumeAttempt();
        if (!attemptLeft) return;

        ShowHint("Промах! Попробуй ещё.");
        if (ballThrower != null) ballThrower.SpawnBall();
    }

    // ====== ПРОВЕРКА УСЛОВИЙ ======

    bool CheckCondition(LevelData data)
    {
        switch (data.condition)
        {
            case LevelConditionType.Distance:
                return CheckDistance(data);

            case LevelConditionType.Arc:
                return CheckArc(data);

            case LevelConditionType.Force:
                return CheckForce(data);

            case LevelConditionType.MovingX:
            case LevelConditionType.MovingXY:
                return true; // для движущихся — попадание и есть успех

            default:
                return true;
        }
    }

    bool CheckDistance(LevelData data)
    {
        Vector3 hoopPos = hoopPlacer.CurrentHoopPosition;
        float distance = Vector3.Distance(arCamera.transform.position, hoopPos);
        bool ok = distance >= data.requiredDistance;
        Debug.Log($"[Campaign] Дистанция: {distance:F2} м (нужно ≥ {data.requiredDistance})");
        return ok;
    }

    bool CheckArc(LevelData data)
    {
        float angle = ballThrower.LastThrowAngle;
        bool ok = angle >= data.requiredArcHeight;
        Debug.Log($"[Campaign] Дуга: угол броска = {angle:F1}° (нужно ≥ {data.requiredArcHeight}°)");
        return ok;
    }

    bool CheckForce(LevelData data)
    {
        float force = ballThrower.LastThrowForce;
        bool ok = force >= data.requiredForce;
        Debug.Log($"[Campaign] Сила броска: {force:F2} (нужно ≥ {data.requiredForce})");
        return ok;
    }

    string GetFailHint(LevelData data)
    {
        switch (data.condition)
        {
            case LevelConditionType.Distance:
                return $"Слишком близко! Отойди на {data.requiredDistance:F0} м";
            case LevelConditionType.Arc:
                return "Слишком низкая траектория! Брось выше";
            case LevelConditionType.Force:
                return "Слишком слабо! Свайпни сильнее";
            default:
                return "Условие не выполнено";
        }
    }

    // ====== ПОДСКАЗКА ======

    public void ShowHint(string message)
    {
        if (hintPanel == null || hintText == null) return;

        hintText.text = message;
        hintPanel.SetActive(true);
        CancelInvoke(nameof(HideHint));
        Invoke(nameof(HideHint), 2f); // подсказка на 2 сек
    }

    void HideHint()
    {
        if (hintPanel != null) hintPanel.SetActive(false);
    }
    public void ShowExternalHint(string message)
    {
        ShowHint(message);
    }
    public void ForceHideHint()
    {
        if (hintPanel != null) hintPanel.SetActive(false);
    }
}