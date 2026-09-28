using UnityEngine;

public class SurfaceSound : MonoBehaviour
{
    public enum SurfaceType { Floor, Backboard, Rim, Net }

    [SerializeField] private SurfaceType surfaceType = SurfaceType.Floor;
    [SerializeField] private AudioClip customClip;

    [Tooltip("Минимальная пауза между звуками этого объекта (сек)")]
    [SerializeField] private float cooldown = 0.25f;

    private float lastPlayTime = -999f;

    public void PlaySound(float volume = 1f)
    {
        if (AudioManager.Instance == null) return;
        if (Time.time - lastPlayTime < cooldown) return;

        lastPlayTime = Time.time;

        if (customClip != null)
        {
            AudioManager.Instance.PlaySFX(customClip, volume);
            return;
        }

        switch (surfaceType)
        {
            case SurfaceType.Floor:
                AudioManager.Instance.PlayBounceFloor(volume);
                break;
            case SurfaceType.Backboard:
                AudioManager.Instance.PlayBounceBackboard(volume);
                break;
            case SurfaceType.Rim:
                AudioManager.Instance.PlayHitRim(volume);
                break;
        }
    }
}