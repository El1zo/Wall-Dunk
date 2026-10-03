using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CollectionManager : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private StarManager starManager;

    [Header("UI — общее")]
    [SerializeField] private TextMeshProUGUI starsCounterText;
    [SerializeField] private GameObject ballsGrid;
    [SerializeField] private GameObject hoopsGrid;
    [SerializeField] private GameObject ballCardPrefab;
    [SerializeField] private GameObject hoopCardPrefab;
    [SerializeField] private Transform ballsGridParent;
    [SerializeField] private Transform hoopsGridParent;

    [Header("Скины — мячи")]
    [SerializeField] private string[] ballNames;
    [SerializeField] private int[] ballPrices;
    [SerializeField] private Sprite[] ballPreviewSprites;

    [Header("Скины — кольца")]
    [SerializeField] private string[] hoopNames;
    [SerializeField] private int[] hoopPrices;
    [SerializeField] private Sprite[] hoopPreviewSprites;

    void OnEnable()
    {
        RefreshUI();
        ShowBallsTab();
    }

    public void ShowBallsTab()
    {
        if (ballsGrid != null) ballsGrid.SetActive(true);
        if (hoopsGrid != null) hoopsGrid.SetActive(false);
        RebuildBallsGrid();
    }

    public void ShowHoopsTab()
    {
        if (ballsGrid != null) ballsGrid.SetActive(false);
        if (hoopsGrid != null) hoopsGrid.SetActive(true);
        RebuildHoopsGrid();
    }

    void RefreshUI()
    {
        if (starsCounterText != null && starManager != null)
            starsCounterText.text = $"{starManager.TotalStars}";
    }

    // ===== МЯЧИ =====
    void RebuildBallsGrid()
    {
        if (ballsGridParent == null || ballCardPrefab == null) return;

        foreach (Transform child in ballsGridParent)
            Destroy(child.gameObject);

        for (int i = 0; i < ballNames.Length; i++)
        {
            GameObject card = Instantiate(ballCardPrefab, ballsGridParent);
            SetupBallCard(card, i);
        }
    }

    void SetupBallCard(GameObject card, int index)
    {
        Transform previewT = card.transform.Find("Preview");
        Transform nameT = card.transform.Find("NameText");
        Transform priceT = card.transform.Find("Price/PriceText");
        Transform lockT = card.transform.Find("LockOverlay");
        Transform buttonT = card.transform.Find("ActionButton");
        GameObject priceContainer = card.transform.Find("Price")?.gameObject;

        Image preview = previewT?.GetComponent<Image>();
        TextMeshProUGUI nameText = nameT?.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI priceText = priceT?.GetComponent<TextMeshProUGUI>();
        GameObject lockOverlay = lockT?.gameObject;
        Button button = buttonT?.GetComponent<Button>();
        TextMeshProUGUI buttonText = buttonT?.GetComponentInChildren<TextMeshProUGUI>();

        bool unlocked = starManager.IsBallUnlocked(index);
        bool selected = starManager.SelectedBallIndex == index;
        int price = ballPrices[index];

        if (nameText != null) nameText.text = ballNames[index];

        if (preview != null && index < ballPreviewSprites.Length && ballPreviewSprites[index] != null)
        {
            preview.sprite = ballPreviewSprites[index];
            preview.color = Color.white;
            preview.preserveAspect = true;
        }

        if (lockOverlay != null) lockOverlay.SetActive(!unlocked);

        button.onClick.RemoveAllListeners();

        bool unlockedForSound = starManager.IsBallUnlocked(index);
        if (unlockedForSound)
        {
            button.onClick.AddListener(() =>
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            });
        }

        if (!unlocked)
        {
            if (priceContainer != null) priceContainer.SetActive(true);
            priceText.text = $"{price}";
            buttonText.text = "Купить";
            int captured = index;
            button.onClick.AddListener(() => BuyBall(captured));
        }
        else if (!selected)
        {
            if (priceContainer != null) priceContainer.SetActive(false);
            buttonText.text = "Выбрать";
            int captured = index;
            button.onClick.AddListener(() => SelectBall(captured));
        }
        else
        {
            if (priceContainer != null) priceContainer.SetActive(false);
            buttonText.text = "Выбрано";
        }
    }

    void BuyBall(int index)
    {
        if (!starManager.TrySpendStars(ballPrices[index]))
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayBuyFail();
            Debug.Log("[AR] Не хватает звёзд!");
            return;
        }
        starManager.UnlockBall(index);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayBuySuccess();
        RefreshUI();
        RebuildBallsGrid();
    }

    void SelectBall(int index)
    {
        starManager.SelectBall(index);
        RebuildBallsGrid();
    }

    // ===== КОЛЬЦА =====
    void RebuildHoopsGrid()
    {
        if (hoopsGridParent == null || hoopCardPrefab == null) return;

        foreach (Transform child in hoopsGridParent)
            Destroy(child.gameObject);

        for (int i = 0; i < hoopNames.Length; i++)
        {
            GameObject card = Instantiate(hoopCardPrefab, hoopsGridParent);
            SetupHoopCard(card, i);
        }
    }

    void SetupHoopCard(GameObject card, int index)
    {
        Transform previewT = card.transform.Find("Preview");
        Transform nameT = card.transform.Find("NameText");
        Transform priceT = card.transform.Find("Price/PriceText");
        Transform lockT = card.transform.Find("LockOverlay");
        Transform buttonT = card.transform.Find("ActionButton");
        GameObject priceContainer = card.transform.Find("Price")?.gameObject;

        Image preview = previewT?.GetComponent<Image>();
        TextMeshProUGUI nameText = nameT?.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI priceText = priceT?.GetComponent<TextMeshProUGUI>();
        GameObject lockOverlay = lockT?.gameObject;
        Button button = buttonT?.GetComponent<Button>();
        TextMeshProUGUI buttonText = buttonT?.GetComponentInChildren<TextMeshProUGUI>();

        bool unlocked = starManager.IsHoopUnlocked(index);
        bool selected = starManager.SelectedHoopIndex == index;
        int price = hoopPrices[index];

        if (nameText != null) nameText.text = hoopNames[index];

        if (preview != null && index < hoopPreviewSprites.Length && hoopPreviewSprites[index] != null)
        {
            preview.sprite = hoopPreviewSprites[index];
            preview.color = Color.white;
            preview.preserveAspect = true;
        }

        if (lockOverlay != null) lockOverlay.SetActive(!unlocked);

        button.onClick.RemoveAllListeners();

        button.onClick.RemoveAllListeners();

        // Звук клика — только если кольцо уже куплено
        bool unlockedForSound = starManager.IsHoopUnlocked(index);
        if (unlockedForSound)
        {
            button.onClick.AddListener(() =>
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            });
        }

        
        if (!unlocked)
        {
            if (priceContainer != null) priceContainer.SetActive(true);
            priceText.text = $"{price}";
            buttonText.text = "Купить";
            int captured = index;
            button.onClick.AddListener(() => BuyHoop(captured));
        }
        else if (!selected)
        {
            if (priceContainer != null) priceContainer.SetActive(false);
            buttonText.text = "Выбрать";
            int captured = index;
            button.onClick.AddListener(() => SelectHoop(captured));
        }
        else
        {
            if (priceContainer != null) priceContainer.SetActive(false);
            buttonText.text = "Выбрано";
        }
    }

    void BuyHoop(int index)
    {
        if (!starManager.TrySpendStars(hoopPrices[index]))
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayBuyFail();
            Debug.Log("[AR] Не хватает звёзд!");
            return;
        }
        starManager.UnlockHoop(index);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayBuySuccess();
        RefreshUI();
        RebuildHoopsGrid();
    }

    void SelectHoop(int index)
    {
        starManager.SelectHoop(index);
        RebuildHoopsGrid();
    }
}