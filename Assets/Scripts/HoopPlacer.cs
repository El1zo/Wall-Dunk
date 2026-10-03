using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class HoopPlacer : MonoBehaviour
{
    [Header("Ссылки на AR")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private Camera arCamera;

    [Header("Ссылки на другие скрипты")]
    [SerializeField] private BallThrower ballThrower;
    [SerializeField] private GameTimer gameTimer;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameModeManager gameModeManager;

    [Header("Префаб кольца")]
    [SerializeField] private GameObject hoopPrefab;
    [SerializeField] private float hoopScale = 0.3f;

    [Header("Скины колец")]
    [SerializeField] private GameObject[] hoopSkinPrefabs;

    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private GameObject currentHoop;
    private bool hoopPlaced = false;
    public Vector3 CurrentHoopPosition => currentHoop != null ? currentHoop.transform.position : Vector3.zero;
    public bool IsHoopPlaced => hoopPlaced;
    public Transform CurrentHoopTransform => currentHoop != null ? currentHoop.transform : null;
    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (gameModeManager == null || !gameModeManager.GameStarted) return;
        if (hoopPlaced) return;

        if (Input.touchCount == 0 && !Input.GetMouseButtonDown(0)) return;

        Vector2 screenPos = Vector2.zero;

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            screenPos = Input.GetTouch(0).position;
        else if (Input.GetMouseButtonDown(0))
            screenPos = Input.mousePosition;
        else
            return;

        // === ЗАЩИТА: тап по UI-элементу не считается тапом по стене ===
        if (IsPointerOverUI(screenPos)) return;

        TryPlaceHoop(screenPos);
    }

    bool IsPointerOverUI(Vector2 screenPos)
    {
        // Для нового Input System
        if (UnityEngine.EventSystems.EventSystem.current == null) return false;
        return UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(
            Input.touchCount > 0 ? Input.GetTouch(0).fingerId : -1);
    }

    void TryPlaceHoop(Vector2 screenPosition)
    {

        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            ARPlane plane = hits[0].trackable as ARPlane;

            if (plane == null) { Debug.Log("[AR] Луч попал не в плоскость."); return; }

            if (plane.alignment != PlaneAlignment.Vertical)
            {
                Debug.Log($"[AR] ❌ Только стены! ({plane.alignment})");

                // Звук ошибки — работает во всех режимах
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayHoopPlacedFail();

                // Подсказка — только если есть CampaignLevelLogic (в кампании)
                CampaignLevelLogic logic = FindFirstObjectByType<CampaignLevelLogic>();
                if (logic != null)
                    logic.ShowExternalHint("Наведи камеру на стену и тапни");

                return;
            }

            Pose hitPose = hits[0].pose;
            Vector3 forwardDirection = hitPose.up;
            forwardDirection.y = 0;
            if (forwardDirection == Vector3.zero) forwardDirection = Vector3.forward;

            Quaternion spawnRotation = Quaternion.LookRotation(forwardDirection, Vector3.up);

            GameObject prefabToUse = hoopPrefab;
            if (hoopSkinPrefabs != null && hoopSkinPrefabs.Length > 0)
            {
                int idx = PlayerPrefs.GetInt("SelectedHoop", 0);
                if (idx < 0 || idx >= hoopSkinPrefabs.Length) idx = 0;
                prefabToUse = hoopSkinPrefabs[idx];
            }
            currentHoop = Instantiate(prefabToUse, hitPose.position, spawnRotation);
            currentHoop.transform.localScale = Vector3.one * hoopScale;
            currentHoop.AddComponent<ARAnchor>();

            SetupMovingHoopIfNeeded();

            
            hoopPlaced = true;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayHoopPlacedSuccess();
            Debug.Log("[AR] ✅ Кольцо установлено!");

            // Мяч выдаём сразу, но таймер пока НЕ запускаем
            if (ballThrower != null) ballThrower.SpawnBall();
        }
        else
        {
            Debug.Log("[AR] Луч не попал в плоскость.");
        }
    }

    /// <summary>
    /// Убирает кольцо и мячи, но СОХРАНЯЕТ счёт и время.
    /// Вызывается кнопкой "Убрать кольцо".
    /// </summary>
    public void RemoveHoop()
    {
        Debug.Log("[AR] 🗑️ Убираем кольцо (пауза)");

        if (currentHoop != null) Destroy(currentHoop);
        currentHoop = null;
        hoopPlaced = false;

        if (ballThrower != null) ballThrower.ClearBalls();

        // ПАУЗА, а не сброс — время сохраняется!
        if (gameTimer != null) gameTimer.PauseTimer();
    }

    /// <summary>
    /// Полный сброс (для меню паузы в будущем).
    /// </summary>
    public void ResetGame()
    {
        RemoveHoop();
        if (scoreManager != null) scoreManager.ResetScore();
        if (gameTimer != null) gameTimer.ResetTimer();
        Debug.Log("[AR] 🔄 Полный сброс игры");
    }
    void SetupMovingHoopIfNeeded()
    {
        GameModeManager gmm = FindFirstObjectByType<GameModeManager>();
        if (gmm == null) return;

        // === Кампания ===
        if (gmm.CurrentMode == GameMode.Campaign)
        {
            CampaignManager cm = FindFirstObjectByType<CampaignManager>();
            if (cm == null || !cm.LevelActive) return;

            LevelData data = cm.GetLevel(cm.CurrentLevelIndex);
            if (data == null) return;

            if (data.condition != LevelConditionType.MovingX &&
                data.condition != LevelConditionType.MovingXY)
                return;

            Transform visual = currentHoop.transform.Find("HoopVisual");
            if (visual == null) return;

            MovingHoop mover = visual.GetComponent<MovingHoop>();
            if (mover == null) mover = visual.gameObject.AddComponent<MovingHoop>();

            mover.Setup(data.moveSpeedX, data.moveAmplitudeX, data.moveSpeedY, data.moveAmplitudeY);
            return;
        }

        // === Хардкор ===
        if (gmm.CurrentMode == GameMode.HardcoreStreak)
        {
            Transform visual = currentHoop.transform.Find("HoopVisual");
            if (visual == null) return;

            MovingHoop mover = visual.GetComponent<MovingHoop>();
            if (mover == null) mover = visual.gameObject.AddComponent<MovingHoop>();

            HardcoreManager hm = FindFirstObjectByType<HardcoreManager>();
            if (hm != null)
                mover.Setup(0.5f, 0.5f, 0.4f, 0.3f); // базовые параметры
            else
                mover.Setup(0.5f, 0.5f, 0.4f, 0.3f);

            Debug.Log("[MovingHoop] Хардкор: движение запущено");
        }
    }
    /// <summary>
    /// Сбрасывает скорость движения текущего кольца (для Хардкора).
    /// </summary>
    public void ResetHoopSpeed()
    {
        if (currentHoop == null) return;

        Transform visual = currentHoop.transform.Find("HoopVisual");
        if (visual == null) return;

        MovingHoop mover = visual.GetComponent<MovingHoop>();
        if (mover != null)
            mover.ResetSpeed();
    }
}