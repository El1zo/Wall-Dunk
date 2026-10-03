using UnityEngine;

public class MovingHoop : MonoBehaviour
{
    private Vector3 startLocalPos;
    private float baseSpeedX, baseAmpX, baseSpeedY, baseAmpY;
    private float phaseX = 0f;
    private float phaseY = 0f;
    private bool isMoving = false;
    private float speedMultiplier = 1f;

    public void Setup(float speedX, float ampX, float speedY, float ampY)
    {
        startLocalPos = transform.localPosition;
        baseSpeedX = speedX;
        baseAmpX = ampX;
        baseSpeedY = speedY;
        baseAmpY = ampY;
        phaseX = 0f;
        phaseY = 0f;
        speedMultiplier = 1f;
        isMoving = true;

        Debug.Log($"[MovingHoop] Запуск. X: speed={speedX}, amp={ampX} | Y: speed={speedY}, amp={ampY}");
    }

    public void UpdateSpeed(float multiplier)
    {
        speedMultiplier = multiplier;
        Debug.Log($"[MovingHoop] Множитель скорости: x{multiplier:F2}");
    }

    public void Stop()
    {
        isMoving = false;
        transform.localPosition = startLocalPos;
    }

    void Update()
    {
        if (!isMoving) return;

        float speedX = baseSpeedX * speedMultiplier;
        float speedY = baseSpeedY * speedMultiplier;

        // Накапливаем фазу — при смене скорости позиция не дёргается
        phaseX += speedX * Time.deltaTime * Mathf.PI * 2f;
        phaseY += speedY * Time.deltaTime * Mathf.PI * 2f;

        float offsetX = Mathf.Sin(phaseX) * baseAmpX;
        float offsetY = Mathf.Sin(phaseY) * baseAmpY;

        transform.localPosition = startLocalPos + Vector3.right * offsetX + Vector3.up * offsetY;
    }
    /// <summary>
    /// Сбрасывает скорость к базовой (для перезапуска Хардкора).
    /// </summary>
    public void ResetSpeed()
    {
        speedMultiplier = 1f;
        phaseX = 0f;
        phaseY = 0f;
        Debug.Log("[MovingHoop] Скорость сброшена");
    }
}