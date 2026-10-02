using UnityEngine;

public class MovingHoop : MonoBehaviour
{
    private Vector3 startLocalPos;
    private float speedX, ampX, speedY, ampY;
    private float timeOffset;
    private bool isMoving = false;

    /// <summary>
    /// Настроить движение кольца.
    /// Всё в локальных осях родителя: X — вдоль стены, Y — вверх.
    /// </summary>
    public void Setup(float speedX, float ampX, float speedY, float ampY)
    {
        startLocalPos = transform.localPosition;
        this.speedX = speedX;
        this.ampX = ampX;
        this.speedY = speedY;
        this.ampY = ampY;
        timeOffset = Time.time;
        isMoving = true;

        Debug.Log($"[MovingHoop] Запуск. X: speed={speedX}, amp={ampX} | Y: speed={speedY}, amp={ampY}");
    }

    public void Stop()
    {
        isMoving = false;
        transform.localPosition = startLocalPos;
    }

    void Update()
    {
        if (!isMoving) return;

        // Не двигаемся, если уровень не активен (вышли в меню/список уровней)
        CampaignManager cm = FindFirstObjectByType<CampaignManager>();
        if (cm == null || !cm.LevelActive)
            return;

        float t = Time.time - timeOffset;
        float offsetX = Mathf.Sin(t * speedX * Mathf.PI * 2f) * ampX;
        float offsetY = Mathf.Sin(t * speedY * Mathf.PI * 2f) * ampY;

        transform.localPosition = startLocalPos + Vector3.right * offsetX + Vector3.up * offsetY;
    }
}