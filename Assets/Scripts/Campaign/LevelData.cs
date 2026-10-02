using UnityEngine;

public enum LevelConditionType
{
    Distance,    // Снайпер
    Arc,         // Дуга
    Force,       // Сила
    MovingX,     // Движение по X
    MovingXY     // Движение по X и Y
}

[System.Serializable]
public class LevelData
{
    public string title = "Уровень";
    [TextArea] public string description = "Описание условия";

    public LevelConditionType condition;

    [Header("Параметры условия")]
    public float requiredDistance = 3f;      // Для Distance: минимум метров
    public float requiredArcHeight = 1.5f;   // Для Arc: превышение над кольцом
    public float requiredForce = 1.8f;       // Для Force: минимальная сила свайпа

    [Header("Движение кольца (для Moving)")]
    public float moveSpeedX = 0.5f;
    public float moveAmplitudeX = 0.5f;
    public float moveSpeedY = 0f;            // 0 = нет движения по Y
    public float moveAmplitudeY = 0f;

    [Header("Награда")]
    public int maxStars = 3;                 // Максимум звёзд за уровень
}