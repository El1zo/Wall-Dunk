using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;

    private int score = 0;

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
        Debug.Log($"[AR] Счёт: {score}");
    }

    public void ResetScore()
    {
        score = 0;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Счёт: {score}";
    }
}