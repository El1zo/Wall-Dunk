using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что это мяч
        if (!other.CompareTag("Ball")) return;

        // Проверяем, что мяч летит вниз (сверху вниз, а не снизу вверх)
        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb != null && rb.linearVelocity.y < 0)
        {
            scoreManager.AddScore(1);
            Debug.Log("[AR] Попадание! +1 очко");
        }
    }
    public void SetScoreManager(ScoreManager manager)
    {
        scoreManager = manager;
    }
}