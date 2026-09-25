using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CollectionManager : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private StarManager starManager;
    [SerializeField] private GameModeManager gameModeManager;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI starsCounterText;
    [SerializeField] private GameObject ballCardPrefab;
    [SerializeField] private Transform ballsGridParent;

    [Header("Скины мячей")]
    [Tooltip("Имена и цены должны совпадать с массивом Ball Skin Prefabs в BallThrower")]
    [SerializeField] private string[] ballNames = { "Skyfi", "FIBA", "Black", "Smile" };
    [SerializeField] private int[] ballPrices = { 0, 5, 10, 15 };
    [SerializeField]
    private Color[] ballPreviewColors = {
        Color.white, Color.blue, Color.black, Color.yellow
    };

    void OnEnable()
    {
        RefreshUI();
    }

    void RefreshUI()
    {
        // Счётчик звёзд
        if (starsCounterText != null && starManager != null)
            starsCounterText.text = $"{starManager.TotalStars}";

        // Пересобираем сетку
        RebuildGrid();
    }

    void RebuildGrid()
    {
        if (ballsGridParent == null || ballCardPrefab == null) return;

        // Очищаем старые карточки
        foreach (Transform child in ballsGridParent)
            Destroy(child.gameObject);

        // Создаём новые
        for (int i = 0; i < ballNames.Length; i++)
        {
            GameObject card = Instantiate(ballCardPrefab, ballsGridParent);
            SetupCard(card, i);
        }
    }

    void SetupCard(GameObject card, int index)
    {
        // Достаём элементы
        Transform previewT = card.transform.Find("Preview");
        Transform nameT = card.transform.Find("NameText");
        Transform priceT = card.transform.Find("PriceText");
        Transform lockT = card.transform.Find("LockOverlay");
        Transform buttonT = card.transform.Find("ActionButton");

        Image preview = previewT?.GetComponent<Image>();
        TextMeshProUGUI nameText = nameT?.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI priceText = priceT?.GetComponent<TextMeshProUGUI>();
        GameObject lockOverlay = lockT?.gameObject;
        Button button = buttonT?.GetComponent<Button>();
        TextMeshProUGUI buttonText = buttonT?.GetComponentInChildren<TextMeshProUGUI>();

        bool unlocked = starManager.IsBallUnlocked(index);
        bool selected = starManager.SelectedBallIndex == index;
        int price = ballPrices[index];

        // Настройка визуала
        if (nameText != null) nameText.text = ballNames[index];
        if (preview != null) preview.color = ballPreviewColors[index];
        if (lockOverlay != null) lockOverlay.SetActive(!unlocked);

        // Настройка кнопки
        button.onClick.RemoveAllListeners();

        if (!unlocked)
        {
            priceText.text = $"{price}";
            buttonText.text = "Купить";
            int capturedIndex = index;
            button.onClick.AddListener(() => BuyBall(capturedIndex));
        }
        else if (!selected)
        {
            priceText.text = "";
            buttonText.text = "Выбрать";
            int capturedIndex = index;
            button.onClick.AddListener(() => SelectBall(capturedIndex));
        }
        else
        {
            priceText.text = "";
            buttonText.text = "Выбрано";
            // Кнопка без действия
        }
    }

    void BuyBall(int index)
    {
        int price = ballPrices[index];

        if (!starManager.TrySpendStars(price))
        {
            Debug.Log("[AR] Не хватает звёзд!");
            return;
        }

        starManager.UnlockBall(index);
        Debug.Log($"[AR] 🔓 Куплен мяч #{index}: {ballNames[index]}");
        RefreshUI();
    }

    void SelectBall(int index)
    {
        starManager.SelectBall(index);
        Debug.Log($"[AR] ✅ Выбран мяч #{index}: {ballNames[index]}");
        RefreshUI();
    }
}