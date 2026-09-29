using UnityEngine;

public class AppPauseHandler : MonoBehaviour
{
    private bool wasMusicPlaying = false;

    void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            // Свернули
            Debug.Log("[App] Свёрнуто");

            // Ставим на паузу через PauseManager (сработает наша логика)
            PauseManager pm = FindFirstObjectByType<PauseManager>();
            if (pm != null)
            {
                // Вызываем паузу только если игра идёт
                GameModeManager gmm = FindFirstObjectByType<GameModeManager>();
                if (gmm != null && gmm.GameStarted)
                {
                    pm.PauseGame();
                }
            }

            // Плавно гасим музыку
            if (AudioManager.Instance != null)
                AudioManager.Instance.FadeOutMusic(0.3f);
        }
        else
        {
            // Вернулись — ничего не делаем, игрок сам жмёт «Продолжить» в панели паузы
            Debug.Log("[App] Возврат из свёрнутого");
        }
    }
}