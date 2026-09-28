using UnityEngine;

public class BallSoundController : MonoBehaviour
{
    [Tooltip("Минимальная скорость удара, при которой звук ещё слышен")]
    [SerializeField] private float minImpactSpeed = 1.5f;

    [Tooltip("Скорость, при которой звук максимально громкий")]
    [SerializeField] private float maxImpactSpeed = 10f;

    [Tooltip("Минимальная громкость (0-1)")]
    [SerializeField] private float minVolume = 0.15f;

    [Tooltip("Максимальная громкость (0-1)")]
    [SerializeField] private float maxVolume = 1f;

    private void OnCollisionEnter(Collision collision)
    {
        float speed = collision.relativeVelocity.magnitude;

        // Слишком слабый удар — не играем вообще
        if (speed < minImpactSpeed) return;

        // Нормализуем скорость в диапазон 0..1
        float t = Mathf.InverseLerp(minImpactSpeed, maxImpactSpeed, speed);

        // Интерполируем громкость
        float volume = Mathf.Lerp(minVolume, maxVolume, t);

        SurfaceSound surface = collision.gameObject.GetComponent<SurfaceSound>();
        if (surface == null)
            surface = collision.gameObject.GetComponentInParent<SurfaceSound>();

        if (surface != null)
            surface.PlaySound(volume);
        else if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBounceFloor(volume);
    }
}