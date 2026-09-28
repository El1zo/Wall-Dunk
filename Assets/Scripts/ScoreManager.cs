using UnityEngine;
using TMPro;
using System;
public class ScoreManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;

    private int score = 0;
    public int CurrentScore => score;
    public event Action OnScore;
    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
        OnScore?.Invoke();

        HapticHelper.Vibrate();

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
            scoreText.text = $"{score}";
    }
}