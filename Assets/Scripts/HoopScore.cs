using System.Collections.Generic;
using UnityEngine;

public class HoopScore : MonoBehaviour
{
    [Tooltip("За сколько секунд мяч должен пролететь от верхнего триггера до нижнего")]
    [SerializeField] private float passWindow = 2f;

    [Tooltip("Через сколько секунд удалить мяч после попадания")]
    [SerializeField] private float destroyDelay = 1f;
    [SerializeField] private bool hasNet = true;

    private ScoreManager scoreManager;

    // Состояние для каждого мяча: 0 = ничего, 1 = прошёл верх, 2 = уже забил
    private Dictionary<int, int> ballState = new Dictionary<int, int>();
    private Dictionary<int, float> topPassTimes = new Dictionary<int, float>();

    void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
        if (scoreManager == null)
            Debug.LogError("[AR] ScoreManager не найден!");
    }

    public void OnBallEnteredTop(Collider ball)
    {
        int id = ball.gameObject.GetInstanceID();
        Rigidbody rb = ball.GetComponent<Rigidbody>();

        // Пропускаем только если мяч явно летит вверх с заметной скоростью
        if (rb != null && rb.linearVelocity.y > 1.5f)
        {
            Debug.Log("[AR] Верх: мяч явно летит вверх. Игнорируем.");
            return;
        }

        // Если мяч уже забил — игнор
        if (ballState.TryGetValue(id, out int state) && state == 2)
        {
            Debug.Log($"[TOP] Мяч ID={id} уже забивал. Игнор.");
            return;
        }

        ballState[id] = 1;
        topPassTimes[id] = Time.time;
        Debug.Log($"[TOP] ✅ Мяч ID={id} прошёл верхний триггер.");
    }

    public void OnBallEnteredBottom(Collider ball)
    {
        int id = ball.gameObject.GetInstanceID();

        // Мяч должен иметь состояние "прошёл верх" (1)
        if (!ballState.TryGetValue(id, out int state) || state != 1)
        {
            Debug.Log($"[BOT] ❌ Мяч ID={id} не проходил через верхний триггер. Очко НЕ засчитано.");
            return;
        }

        // Проверяем временное окно
        if (!topPassTimes.ContainsKey(id) || Time.time - topPassTimes[id] > passWindow)
        {
            Debug.Log($"[BOT] ❌ Мяч ID={id} пролетел слишком долго. Очко НЕ засчитано.");
            ballState[id] = 0;
            topPassTimes.Remove(id);
            return;
        }

        // Засчитываем
        ballState[id] = 2;
        if (hasNet && AudioManager.Instance != null)
            AudioManager.Instance.PlayNetSwish();
        scoreManager.AddScore(1);
        // Проигрываем анимацию сетки
        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null)
        {
            anim.SetTrigger("PlayScore");
        }
        Debug.Log($"[BOT] 🏀 ГОЛ! Мяч ID={id}. +1 очко.");

        Destroy(ball.gameObject, destroyDelay);
    }
}