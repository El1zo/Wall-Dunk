using UnityEngine;

public class MovingHoop : MonoBehaviour
{
    private Vector3 startLocalPos;
    private float baseSpeedX, baseAmpX, baseSpeedY, baseAmpY;
    private float timeOffset;
    private bool isMoving = false;
    private float speedMultiplier = 1f;

    public void Setup(float speedX, float ampX, float speedY, float ampY)
    {
        startLocalPos = transform.localPosition;
        baseSpeedX = speedX;
        baseAmpX = ampX;
        baseSpeedY = speedY;
        baseAmpY = ampY;
        timeOffset = Time.time;
        speedMultiplier = 1f;
        isMoving = true;

        Debug.Log($"[MovingHoop] Запуск. X: speed={speedX}, amp={ampX} | Y: speed={speedY}, amp={ampY}");
    }

    public void UpdateSpeed(float multiplier)
    {
        speedMultiplier = multiplier;
    }

    public void Stop()
    {
        isMoving = false;
        transform.localPosition = startLocalPos;
    }

    void Update()
    {
        if (!isMoving) return;

        float t = Time.time - timeOffset;

        float speedX = baseSpeedX * speedMultiplier;
        float speedY = baseSpeedY * speedMultiplier;

        float offsetX = Mathf.Sin(t * speedX * Mathf.PI * 2f) * baseAmpX;
        float offsetY = Mathf.Sin(t * speedY * Mathf.PI * 2f) * baseAmpY;

        transform.localPosition = startLocalPos + Vector3.right * offsetX + Vector3.up * offsetY;
    }
}