using UnityEngine;

public class CampaignManager : MonoBehaviour
{
    [Header("Уровни кампании (5 штук)")]
    [SerializeField] private LevelData[] levels = new LevelData[5];

    [Header("UI панели")]
    [SerializeField] private GameObject campaignPanel;
    [SerializeField] private GameObject levelIntroPanel;
    [SerializeField] private GameObject levelResultPanel;

    [Header("UI элементы Intro")]
    [SerializeField] private TMPro.TextMeshProUGUI introLevelNumberText;
    [SerializeField] private TMPro.TextMeshProUGUI introLevelTitleText;
    [SerializeField] private TMPro.TextMeshProUGUI introDescriptionText;
    [SerializeField] private TMPro.TextMeshProUGUI introAttemptsText;
    [SerializeField] private GameObject introAttemptsRoot;  // контейнер «Попыток: 3» (если хочешь скрывать)

    [Header("UI элементы Result")]
    [SerializeField] private TMPro.TextMeshProUGUI resultTitleText;
    [SerializeField] private TMPro.TextMeshProUGUI resultMessageText;
    [SerializeField] private UnityEngine.UI.Image[] resultStars; // 3 штуки
    [SerializeField] private Sprite starEmptySprite;
    [SerializeField] private Sprite starFilledSprite;
    [SerializeField] private UnityEngine.UI.Button resultNextButton;
    [SerializeField] private TMPro.TextMeshProUGUI resultNextButtonText;

    [Header("Ссылки на игровые системы")]
    [SerializeField] private GameModeManager gameModeManager;
    [SerializeField] private GameTimer gameTimer;
    [SerializeField] private ScoreManager scoreManager;

    [Header("Кубок")]
    [SerializeField] private GameObject trophyARPanel;

    [SerializeField] private TMPro.TextMeshProUGUI hudAttemptsText;
    // Состояние
    private int currentLevelIndex = -1;
    private int attemptsLeft = 3;
    private bool levelActive = false;
    private int starsEarnedThisRun = 0;
    private int totalStarsThisRun = 0;
    private bool lastResultWasSuccess = false;

    public int CurrentLevelIndex => currentLevelIndex;
    public int AttemptsLeft => attemptsLeft;
    public bool LevelActive => levelActive;

    void Awake()
    {
        if (levels == null || levels.Length == 0)
            InitializeDefaultLevels();
    }
    void Start()
    {
        // При запуске игры все панели кампании скрыты
        if (campaignPanel != null) campaignPanel.SetActive(false);
        if (levelIntroPanel != null) levelIntroPanel.SetActive(false);
        if (levelResultPanel != null) levelResultPanel.SetActive(false);
    }

    void InitializeDefaultLevels()
    {
        levels = new LevelData[5];

        levels[0] = new LevelData
        {
            title = "Снайпер",
            description = "Забей мяч с дистанции не менее 3 метров",
            condition = LevelConditionType.Distance,
            requiredDistance = 3f
        };

        levels[1] = new LevelData
        {
            title = "Дуга",
            description = "Забей мяч по высокой траектории",
            condition = LevelConditionType.Arc,
            requiredArcHeight = 1.5f
        };

        levels[2] = new LevelData
        {
            title = "Сила",
            description = "Забей мяч мощным броском",
            condition = LevelConditionType.Force,
            requiredForce = 1.8f
        };

        levels[3] = new LevelData
        {
            title = "Движение",
            description = "Кольцо движется. Попади!",
            condition = LevelConditionType.MovingX,
            moveSpeedX = 0.5f,
            moveAmplitudeX = 0.5f
        };

        levels[4] = new LevelData
        {
            title = "Мастер",
            description = "Кольцо движется в двух направлениях. Попади!",
            condition = LevelConditionType.MovingXY,
            moveSpeedX = 1.2f,
            moveAmplitudeX = 1f,
            moveSpeedY = 0.8f,
            moveAmplitudeY = 0.4f
        };
    }

    public LevelData GetLevel(int oneBasedIndex)
    {
        if (oneBasedIndex < 1 || oneBasedIndex > levels.Length) return null;
        return levels[oneBasedIndex - 1];
    }

    public int TotalLevels => levels.Length;

    public bool IsLevelUnlocked(int oneBasedIndex)
    {
        if (oneBasedIndex <= 1) return true;
        return CampaignProgress.IsLevelCompleted(oneBasedIndex - 1);
    }

    /// <summary>Клик по карточке — показать LevelIntroPanel.</summary>
    public void OpenLevelIntro(int oneBasedIndex)
    {
        if (!IsLevelUnlocked(oneBasedIndex))
        {
            Debug.Log($"[Campaign] Уровень {oneBasedIndex} заблокирован");
            return;
        }

        currentLevelIndex = oneBasedIndex;
        LevelData data = GetLevel(oneBasedIndex);

        if (introLevelNumberText != null)
            introLevelNumberText.text = $"УРОВЕНЬ {oneBasedIndex}";
        if (introLevelTitleText != null)
            introLevelTitleText.text = data.title;
        if (introDescriptionText != null)
            introDescriptionText.text = data.description;
        if (introAttemptsText != null)
            introAttemptsText.text = "Попыток: 3";

        ShowPanel(levelIntroPanel);
    }

    /// <summary>Начать уровень — из LevelIntroPanel.</summary>
    public void ConfirmStartLevel()
    {
        CampaignLevelLogic logic = FindFirstObjectByType<CampaignLevelLogic>();
        if (logic != null) logic.ForceHideHint();
        if (currentLevelIndex < 1) return;

        ShowPanel(null);

        attemptsLeft = 3;
        levelActive = true;
        starsEarnedThisRun = 0;
        totalStarsThisRun = 0;

        if (gameTimer != null) gameTimer.ResetTimer();
        if (scoreManager != null) scoreManager.ResetScore();

        // Передаём управление GameModeManager
        if (gameModeManager != null)
            gameModeManager.StartCampaignLevel();
        // Если кольцо уже стоит — выдаём мяч
        HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
        BallThrower thrower = FindFirstObjectByType<BallThrower>();
        if (placer != null && placer.IsHoopPlaced && thrower != null)
        {
            thrower.SpawnBall();
            Debug.Log("[Campaign] Кольцо уже стоит — выдан мяч");
        }

        Debug.Log($"[Campaign] ▶️ Старт уровня {currentLevelIndex}");
        UpdateAttemptsHUD();
    }

    /// <summary>Засчитать успех (вызывается, когда попадание + условие выполнено).</summary>
    public void CompleteLevel()
    {
        if (hudAttemptsText != null) hudAttemptsText.gameObject.SetActive(false);
        if (!levelActive) return;
        levelActive = false;

        int stars = 0;
        if (attemptsLeft == 3) stars = 3;
        else if (attemptsLeft == 2) stars = 2;
        else if (attemptsLeft == 1) stars = 1;

        CampaignProgress.SetLevelCompleted(currentLevelIndex);
        int addedStars = CampaignProgress.UpdateStars(currentLevelIndex, stars);

        if (addedStars > 0)
        {
            StarManager sm = FindFirstObjectByType<StarManager>();
            if (sm != null) sm.AddStars(addedStars);
        }

        ShowResult(true, stars, addedStars);
        Debug.Log($"[Campaign] 🏆 Уровень {currentLevelIndex} пройден. Звёзд: {stars} (+{addedStars})");

        if (CampaignProgress.IsTrophyEarned(TotalLevels))
            Debug.Log("[Campaign] 🏆🏆 КУБОК ПОЛУЧЕН!");
    }

    /// <summary>Провал уровня.</summary>
    public void FailLevel()
    {
        if (hudAttemptsText != null) hudAttemptsText.gameObject.SetActive(false);
        if (!levelActive && currentLevelIndex < 1) return;
        levelActive = false;
        ShowResult(false, 0, 0);
        Debug.Log($"[Campaign] 💀 Уровень {currentLevelIndex} провален");
    }

    /// <summary>Потратить попытку. Возвращает true, если попытки ещё есть.</summary>
    public bool ConsumeAttempt()
    {
        if (!levelActive) return false;

        attemptsLeft--;
        UpdateAttemptsHUD();
        Debug.Log($"[Campaign] Попыток осталось: {attemptsLeft}");

        if (attemptsLeft <= 0)
        {
            FailLevel();
            return false;
        }
        return true;
    }

    /// <summary>Выход из кампании (возврат в список уровней).</summary>
    public void ExitCampaign()
    {
        levelActive = false;
        currentLevelIndex = -1;

        // Убираем кольцо и мячи (чтобы движение не продолжалось в фоне)
        HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
        if (placer != null) placer.RemoveHoop();

        BallThrower thrower = FindFirstObjectByType<BallThrower>();
        if (thrower != null) thrower.ClearBalls();

        if (gameModeManager != null)
        {
            gameModeManager.SetGameActive(false);
            gameModeManager.HideHUD();
        }

        ShowPanel(campaignPanel);
    }

    // ===== UI =====
    void ShowResult(bool success, int stars, int addedStars)
    {
        lastResultWasSuccess = success;
        if (resultTitleText != null)
            resultTitleText.text = success ? "УРОВЕНЬ ПРОЙДЕН!" : "ПРОВАЛ";

        if (resultMessageText != null)
        {
            if (success)
                resultMessageText.text = addedStars > 0
                    ? $"Новых звёзд: {addedStars}"
                    : "Результат не улучшен";
            else
                resultMessageText.text = "Попробуй ещё раз!";
        }

        if (resultStars != null)
        {
            for (int i = 0; i < resultStars.Length; i++)
            {
                if (resultStars[i] == null) continue;
                resultStars[i].sprite = (i < stars) ? starFilledSprite : starEmptySprite;
            }
        }

        if (resultNextButtonText != null)
            resultNextButtonText.text = success ? "Дальше" : "Ещё раз";

        ShowPanel(levelResultPanel);
    }

    void ShowPanel(GameObject panel)
    {
        Debug.Log($"[Campaign] ShowPanel: {panel?.name ?? "NULL"}");

        if (campaignPanel != null) campaignPanel.SetActive(campaignPanel == panel);
        if (levelIntroPanel != null) levelIntroPanel.SetActive(levelIntroPanel == panel);
        if (levelResultPanel != null) levelResultPanel.SetActive(levelResultPanel == panel);
        if (trophyARPanel != null) trophyARPanel.SetActive(trophyARPanel == panel);

        Debug.Log($"[Campaign] trophyARPanel.active = {(trophyARPanel != null ? trophyARPanel.activeSelf.ToString() : "null")}");
    }

    /// <summary>Кнопка «Дальше» / «Ещё раз» в результате.</summary>
    public void OnResultNextClicked()
    {
        if (lastResultWasSuccess)
        {
            // Победа — убираем кольцо, чтобы на новом уровне поставить новое
            HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
            if (placer != null) placer.RemoveHoop();

            BallThrower thrower = FindFirstObjectByType<BallThrower>();
            if (thrower != null) thrower.ClearBalls();

            int next = currentLevelIndex + 1;
            if (next <= TotalLevels)
                OpenLevelIntro(next);
            else
                ExitCampaign();
        }
        else
        {
            // Провал — тоже убираем (перезапуск будет как новый старт)
            HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
            if (placer != null) placer.RemoveHoop();

            BallThrower thrower = FindFirstObjectByType<BallThrower>();
            if (thrower != null) thrower.ClearBalls();

            OpenLevelIntro(currentLevelIndex);
        }
    }

    public void OnResultMenuClicked()
    {
        ExitCampaign();
    }
    public void ExitToPlayPanel()
    {
        levelActive = false;
        currentLevelIndex = -1;

        // Убираем кольцо и мячи
        HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
        if (placer != null) placer.RemoveHoop();

        BallThrower thrower = FindFirstObjectByType<BallThrower>();
        if (thrower != null) thrower.ClearBalls();

        // Показываем PlayPanel
        if (gameModeManager != null) gameModeManager.ShowPlayPanel();
    }
    void UpdateAttemptsHUD()
    {
        if (hudAttemptsText == null) return;

        if (!levelActive)
        {
            hudAttemptsText.gameObject.SetActive(false);
            return;
        }

        hudAttemptsText.gameObject.SetActive(true);
        hudAttemptsText.text = $"Попытки: {attemptsLeft}";
    }
    public void ForceResetCampaign()
    {
        levelActive = false;
        currentLevelIndex = -1;
    }

    public void OpenTrophyAR()
    {
        ShowPanel(trophyARPanel);
        Debug.Log("[Campaign] Открыт AR-просмотр кубка");
    }

    public void CloseTrophyAR()
    {
        ShowPanel(campaignPanel);
    }

    /// <summary>
    /// Перезапускает текущий уровень кампании заново — 3 попытки, кольцо сбрасывается.
    /// Вызывается кнопкой "Заново" из паузы.
    /// </summary>
    public void RestartCurrentLevel()
    {
        Debug.Log($"[Campaign] 🔄 Перезапуск уровня {currentLevelIndex}");
        // Скрываем старую подсказку
        CampaignLevelLogic logic = FindFirstObjectByType<CampaignLevelLogic>();
        if (logic != null) logic.ForceHideHint();

        // Закрываем паузу
        Time.timeScale = 1f;

        // Сбрасываем попытки
        attemptsLeft = 3;
        levelActive = true;
        starsEarnedThisRun = 0;
        totalStarsThisRun = 0;

        // Сбрасываем счёт
        if (scoreManager != null) scoreManager.ResetScore();

        // НЕ убираем кольцо, НЕ показываем интро — сразу запускаем уровень
        if (gameModeManager != null) gameModeManager.StartCampaignLevel();

        // Если кольцо уже стоит — выдаём мяч
        HoopPlacer placer = FindFirstObjectByType<HoopPlacer>();
        BallThrower thrower = FindFirstObjectByType<BallThrower>();
        if (placer != null && placer.IsHoopPlaced && thrower != null)
        {
            thrower.SpawnBall();
            Debug.Log("[Campaign] Кольцо уже стоит — мяч выдан");
        }

        Debug.Log($"[Campaign] ▶️ Уровень {currentLevelIndex} перезапущен, попыток: {attemptsLeft}");
    }

    void Update()
    {
        // Автоматически обновляем видимость надписи попыток
        if (hudAttemptsText == null) return;

        bool shouldShow = levelActive;
        if (hudAttemptsText.gameObject.activeSelf != shouldShow)
            hudAttemptsText.gameObject.SetActive(shouldShow);

        if (shouldShow)
            hudAttemptsText.text = $"Попытки: {attemptsLeft}";
    }

    [ContextMenu("DEBUG: Дать кубок")]
    public void DebugGiveTrophy()
    {
        PlayerPrefs.SetInt("Camp_TrophyEarned", 1);
        for (int i = 1; i <= 5; i++)
            PlayerPrefs.SetInt("Camp_LevelStars_" + i, 3);
        PlayerPrefs.Save();
        Debug.Log("[Campaign] Кубок выдан (debug)");
    }
}