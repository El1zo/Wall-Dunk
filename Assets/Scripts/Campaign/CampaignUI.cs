using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CampaignUI : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private CampaignManager campaignManager;

    [Header("Контейнер")]
    [SerializeField] private Transform levelsContainer;
    [SerializeField] private GameObject levelCardPrefab;

    [Header("Иконки звёзд")]
    [SerializeField] private Sprite starEmptySprite;
    [SerializeField] private Sprite starFilledSprite;

    [Header("Кубок")]
    [SerializeField] private GameObject trophyIcon;

    void OnEnable()
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        RebuildLevels();
        UpdateTrophy();
    }

    void RebuildLevels()
    {
        if (levelsContainer == null || levelCardPrefab == null || campaignManager == null) return;

        // Очистка
        foreach (Transform child in levelsContainer)
            Destroy(child.gameObject);

        // Создание карточек
        int total = campaignManager.TotalLevels;
        for (int i = 1; i <= total; i++)
        {
            GameObject card = Instantiate(levelCardPrefab, levelsContainer);
            SetupCard(card, i);
        }
    }

    void SetupCard(GameObject card, int levelIndex)
    {
        LevelData data = campaignManager.GetLevel(levelIndex);
        if (data == null) return;

        bool unlocked = campaignManager.IsLevelUnlocked(levelIndex);
        int stars = CampaignProgress.GetStars(levelIndex);

        // Заголовок
        Transform titleT = card.transform.Find("LevelTitleText");
        if (titleT != null)
        {
            TextMeshProUGUI title = titleT.GetComponent<TextMeshProUGUI>();
            if (title != null)
                title.text = $"Уровень {levelIndex} {data.title}";
        }

        // Звёзды
        Transform starsContainerT = card.transform.Find("StarsContainer");
        if (starsContainerT != null)
        {
            for (int s = 0; s < 3; s++)
            {
                Transform starT = starsContainerT.Find("Star" + (s + 1));
                if (starT == null) continue;
                Image starImg = starT.GetComponent<Image>();
                if (starImg != null)
                    starImg.sprite = (s < stars) ? starFilledSprite : starEmptySprite;
            }
        }

        // Замок
        Transform lockT = card.transform.Find("LockIcon");
        if (lockT != null)
            lockT.gameObject.SetActive(!unlocked);

        // Кнопка
        Button button = card.GetComponent<Button>();
        if (button != null)
        {
            button.interactable = unlocked;
            button.onClick.RemoveAllListeners();

            if (unlocked)
            {
                int captured = levelIndex;
                button.onClick.AddListener(() => OnLevelClicked(captured));
            }
        }
    }

    void OnLevelClicked(int levelIndex)
    {
        if (campaignManager != null)
            campaignManager.OpenLevelIntro(levelIndex);
    }

    void UpdateTrophy()
    {
        bool hasTrophy = CampaignProgress.HasTrophy();

        if (trophyIcon != null)
        {
            trophyIcon.SetActive(true);   // ← всегда виден

            // Меняем прозрачность в зависимости от наличия кубка
            Image img = trophyIcon.GetComponent<Image>();
            if (img != null)
                img.color = hasTrophy ? Color.white : new Color(1f, 1f, 1f, 0.3f);
        }
    }
}