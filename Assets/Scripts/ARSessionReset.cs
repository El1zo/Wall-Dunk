using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARSessionReset : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private ARSession arSession;
    [SerializeField] private HoopPlacer hoopPlacer;
    [SerializeField] private BallThrower ballThrower;

    public void ResetARSession()
    {
        Debug.Log("[AR] 🔄 Сброс AR-сессии");

        // Убираем кольцо и мячи
        if (hoopPlacer != null) hoopPlacer.RemoveHoop();
        if (ballThrower != null) ballThrower.ClearBalls();

        // Сбрасываем сессию
        if (arSession != null)
        {
            arSession.Reset();
        }
        else
        {
            Debug.LogWarning("[AR] ARSession не назначен!");
        }

        // Вибрация (если включена)
        HapticHelper.Vibrate();
    }
}