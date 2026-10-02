using UnityEngine;
using System;
public class BallThrower : MonoBehaviour
{
    [Header("Тайминги")]
    [SerializeField] private float inputLockDuration = 0.1f;
    [SerializeField] private float respawnDelay = 0.3f;

    [Header("Ссылки")]
    [SerializeField] private Camera arCamera;
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private GameTimer gameTimer;
    [SerializeField] private GameModeManager gameModeManager;

    [Header("Скины мячей")]
    [SerializeField] private GameObject[] ballSkinPrefabs;

    [Header("Позиция мяча в руке")]
    [SerializeField] private float holdDistance = 0.8f;
    [SerializeField] private float downOffset = 0.35f;

    [Header("Настройки броска")]
    [SerializeField] private float minSwipeDistance = 80f;
    [SerializeField] private float throwForceMultiplier = 1.2f;

    [Header("Траектория броска")]
    [Tooltip("Множитель подъёма вверх. 0.5 = плавный бросок, 1.0 = высокая дуга")]
    [SerializeField] private float throwArcMultiplier = 0.5f;

    public event Action OnBallThrown;
    private GameObject currentBall;
    private float swipeStartTime = 0f;
    private Vector2 swipeStartPos;
    private bool isSwiping = false;
    private float inputLockUntil = 0f; // Блокировка ввода после спавна
    private const string KEY_THROW_MULTIPLIER = "ThrowMultiplier";
    public float LastThrowForce { get; private set; } = 0f;
    public bool HasBallInHand => currentBall != null;
    public float LastThrowStartY { get; private set; } = 0f;
    public float LastThrowAngle { get; private set; } = 0f;

    void Awake()
    {
        throwForceMultiplier = PlayerPrefs.GetFloat(KEY_THROW_MULTIPLIER, 3f);
    }

    public void SpawnBall()
    {
        if (currentBall != null) return;
        if (gameTimer != null && gameTimer.IsGameOver) return; // Игра окончена — мяч не выдаём

        Vector3 spawnPos = GetHoldPosition();
        // Выбираем префаб по индексу выбранного скина
        GameObject prefabToUse = ballPrefab;
        if (ballSkinPrefabs != null && ballSkinPrefabs.Length > 0)
        {
            int idx = PlayerPrefs.GetInt("SelectedBall", 0);
            if (idx < 0 || idx >= ballSkinPrefabs.Length) idx = 0;
            prefabToUse = ballSkinPrefabs[idx];
        }
        currentBall = Instantiate(prefabToUse, spawnPos, Quaternion.identity);

        Rigidbody rb = currentBall.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            // Скорости не трогаем — kinematic-тело и так не двигается
        }

        // Блокируем ввод на 0.3 сек — чтобы тап постановки кольца не стал броском
        inputLockUntil = Time.time + inputLockDuration;

        Debug.Log("[AR] Мяч выдан игроку.");
        TrailRenderer trail = currentBall.GetComponent<TrailRenderer>();
        if (trail != null) trail.emitting = false;
    }

    public void ClearBalls()
    {
        if (currentBall != null) { Destroy(currentBall); currentBall = null; }

        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");
        foreach (var b in balls) Destroy(b);

        CancelInvoke(nameof(SpawnBall));
        Debug.Log("[AR] Все мячи удалены.");
    }

    Vector3 GetHoldPosition()
    {
        return arCamera.transform.position
             + arCamera.transform.forward * holdDistance
             + arCamera.transform.up * -downOffset;
    }

    void Update()
    {
        if (currentBall != null)
        {
            Rigidbody rb = currentBall.GetComponent<Rigidbody>();
            if (rb != null && rb.isKinematic)
                currentBall.transform.position = GetHoldPosition();
        }
        HandleInput();
    }

    void HandleInput()
    {
        if (currentBall == null) return;
        if (Time.time < inputLockUntil) return;

        PauseManager pause = FindFirstObjectByType<PauseManager>();
        if (pause != null && pause.IsPaused) return;

        // Проверка кампании: заблокирован ли бросок (например, слишком близко на Снайпере)
        if (IsCampaignThrowBlocked()) return;

        // === Мышь ===
        if (Input.GetMouseButtonDown(0))
        {
            swipeStartPos = Input.mousePosition;
            swipeStartTime = Time.time;
            isSwiping = true;
        }
        if (Input.GetMouseButtonUp(0) && isSwiping)
        {
            isSwiping = false;
            Vector2 swipeDelta = (Vector2)Input.mousePosition - swipeStartPos;
            if (swipeDelta.magnitude >= minSwipeDistance && swipeDelta.y > 0)
                ThrowBall(swipeDelta);
        }

        // === Тапы ===
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                swipeStartPos = touch.position;
                swipeStartTime = Time.time;
                isSwiping = true;
            }
            else if (touch.phase == TouchPhase.Ended && isSwiping)
            {
                isSwiping = false;
                Vector2 swipeDelta = touch.position - swipeStartPos;
                if (swipeDelta.magnitude >= minSwipeDistance && swipeDelta.y > 0)
                    ThrowBall(swipeDelta);
            }
        }
    }

    void ThrowBall(Vector2 swipeDelta)
    {
        if (currentBall == null) return;


        if (gameTimer != null && gameTimer.IsGameOver) return;

        Rigidbody rb = currentBall.GetComponent<Rigidbody>();
        if (rb == null) return;

        // Таймер запускаем только в режиме «На время»
        if (gameModeManager != null
            && gameModeManager.CurrentMode == GameMode.TimeAttack
            && gameTimer != null
            && !gameTimer.IsRunning)
        {
            gameTimer.StartTimer();
        }
        LastThrowStartY = currentBall.transform.position.y;

        // === Сила свайпа ===
        float swipeDuration = Time.time - swipeStartTime;
        if (swipeDuration < 0.05f) swipeDuration = 0.05f;

        float swipeSpeed = swipeDelta.magnitude / swipeDuration;
        float normalizedDistance = swipeDelta.magnitude / Screen.height;
        float normalizedSpeed = Mathf.Clamp(swipeSpeed / 1500f, 0.4f, 1.2f);
        float force = normalizedDistance * normalizedSpeed * throwForceMultiplier;

        // === Направление с учётом горизонтального свайпа ===
        // Свайп влево (отрицательный x) → мяч летит левее, вправо → правее.
        float horizontalRatio = swipeDelta.x / Screen.width;        // примерно -1..1
        float maxAngle = 25f;                                       // максимальный поворот в градусах
        float angle = horizontalRatio * maxAngle;

        // Базовая направление: вперёд от камеры + вверх
        Vector3 baseDirection = (arCamera.transform.forward + Vector3.up * throwArcMultiplier).normalized;

        // Поворачиваем вокруг вертикальной оси (Y) на угол angle
        Vector3 throwDirection = Quaternion.AngleAxis(angle, Vector3.up) * baseDirection;
        // Угол подъёма над горизонталью (0° — горизонтально, 90° — вертикально вверх)
        LastThrowAngle = 90f - Vector3.Angle(throwDirection, Vector3.up);

        Debug.Log($"[AR] Бросок: сила={force:F2}, угол={angle:F1}°");
        LastThrowForce = force;

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.AddForce(throwDirection * force, ForceMode.Impulse);
        rb.AddTorque(arCamera.transform.right * -3f, ForceMode.Impulse);

        TrailRenderer trail = currentBall.GetComponent<TrailRenderer>();
        if (trail != null) trail.emitting = true;
        currentBall = null;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayThrow();
        OnBallThrown?.Invoke();

        // В режиме Стрик — ждём результат (попадение или поражение)
        if (gameModeManager != null &&
    (gameModeManager.CurrentMode == GameMode.Streak ||
     gameModeManager.CurrentMode == GameMode.Campaign))
        {
            Debug.Log($"[AR] {gameModeManager.CurrentMode}: ждём результат броска.");
            // Не спавним мяч — ждём вызова SpawnBall() из StreakManager или CampaignLevelLogic
        }
        else
        {
            Invoke(nameof(SpawnBall), respawnDelay);
        }
    }
    /// <summary>Убирает мяч из руки и сбрасывает свайп при паузе.</summary>
    public void PrepareForPause()
    {
        isSwiping = false;

        if (currentBall != null)
        {
            Rigidbody rb = currentBall.GetComponent<Rigidbody>();
            if (rb != null && rb.isKinematic)
            {
                Destroy(currentBall);
                currentBall = null;
                Debug.Log("[AR] Мяч убран из руки (пауза)");
            }
        }
    }
    public void SetThrowMultiplier(float value)
    {
        throwForceMultiplier = Mathf.Clamp(value, 1f, 5f);
        PlayerPrefs.SetFloat(KEY_THROW_MULTIPLIER, throwForceMultiplier);
        PlayerPrefs.Save();
        Debug.Log($"[AR] Множитель броска: {throwForceMultiplier:F1}");
    }

    private float lastBlockHintTime = -999f;

    bool IsCampaignThrowBlocked()
    {
        CampaignManager cm = FindFirstObjectByType<CampaignManager>();
        if (cm == null || !cm.LevelActive) return false;

        GameModeManager gmm = FindFirstObjectByType<GameModeManager>();
        if (gmm == null || gmm.CurrentMode != GameMode.Campaign) return false;

        LevelData data = cm.GetLevel(cm.CurrentLevelIndex);
        if (data == null || data.condition != LevelConditionType.Distance) return false;

        HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
        if (placer == null || !placer.IsHoopPlaced) return false;

        float dist = Vector3.Distance(arCamera.transform.position, placer.CurrentHoopPosition);
        if (dist < data.requiredDistance)
        {
            // Показываем подсказку не чаще раза в 2 секунды
            if (Time.time - lastBlockHintTime > 2f)
            {
                lastBlockHintTime = Time.time;
                CampaignLevelLogic logic = FindFirstObjectByType<CampaignLevelLogic>();
                if (logic != null)
                    logic.ShowExternalHint($"Слишком близко! Отойди на {data.requiredDistance:F0} м");
            }
            return true;
        }

        return false;
    }
    public float GetThrowMultiplier() => throwForceMultiplier;
}