using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    public enum TriggerType { Top, Bottom }

    [Tooltip("Верхний триггер (над кольцом) или нижний (под кольцом)")]
    public TriggerType type;

    private HoopScore hoopScore;

    void Start()
    {
        hoopScore = GetComponentInParent<HoopScore>();

        if (hoopScore == null)
            Debug.LogError($"[AR] Не найден HoopScore у родителя триггера {name}!");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;

        if (type == TriggerType.Top)
            hoopScore.OnBallEnteredTop(other);
        else
            hoopScore.OnBallEnteredBottom(other);
    }
}