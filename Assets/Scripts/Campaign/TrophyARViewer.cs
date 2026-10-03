using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class TrophyARViewer : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private Camera arCamera;
    [SerializeField] private GameObject trophyPrefab;

    [Header("UI")]
    [SerializeField] private GameObject trophyHintText;      // «Наведи камеру...»
    [SerializeField] private GameObject trophyLockedText;    // «Пройди все на 3★...»

    [Header("Настройки")]
    [SerializeField] private float trophyScale = 1f;
    [SerializeField] private float rotationSpeed = 30f;

    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private GameObject currentTrophy;
    private bool canPlaceTrophy = false;

    void OnEnable()
    {
        // Сбрасываем состояние
        if (currentTrophy != null) Destroy(currentTrophy);

        // Проверяем, получен ли кубок
        canPlaceTrophy = CampaignProgress.HasTrophy();

        if (canPlaceTrophy)
        {
            if (trophyHintText != null) trophyHintText.SetActive(true);
            if (trophyLockedText != null) trophyLockedText.SetActive(false);
        }
        else
        {
            if (trophyHintText != null) trophyHintText.SetActive(false);
            if (trophyLockedText != null)
            {
                trophyLockedText.SetActive(true);

                // Обновляем текст с прогрессом
                CampaignManager cm = FindFirstObjectByType<CampaignManager>();
                TMPro.TextMeshProUGUI txt = trophyLockedText.GetComponent<TMPro.TextMeshProUGUI>();
                if (cm != null && txt != null)
                {
                    int earned = 0;
                    for (int i = 1; i <= cm.TotalLevels; i++)
                        if (CampaignProgress.GetStars(i) >= 3) earned++;

                    txt.text = $"Пройди все {cm.TotalLevels} уровней на 3 звезды и тут что-то произойдет\nПрогресс: {earned}/{cm.TotalLevels}";
                }
            }
        }
    }

    void Update()
    {
        // Вращаем кубок
        if (currentTrophy != null)
            currentTrophy.transform.Rotate(Vector3.up, rotationSpeed * Time.unscaledDeltaTime, Space.World);

        // Если кубок ещё не поставлен и его можно ставить
        if (currentTrophy != null) return;
        if (!canPlaceTrophy) return;

        Vector2 tapPos = Vector2.zero;
        bool tapped = false;

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            tapPos = Input.GetTouch(0).position;
            tapped = true;
        }
        else if (Input.GetMouseButtonDown(0))
        {
            tapPos = Input.mousePosition;
            tapped = true;
        }

        if (!tapped) return;

        if (UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(
                Input.touchCount > 0 ? Input.GetTouch(0).fingerId : -1))
            return;

        Debug.Log($"[Trophy] Тап. canPlace={canPlaceTrophy}, raycastMgr={(raycastManager != null)}, arCamera={(arCamera != null)}, prefab={(trophyPrefab != null)}");

        if (raycastManager != null && raycastManager.Raycast(tapPos, hits, TrackableType.PlaneWithinPolygon))
        {
            // Ищем первую горизонтальную плоскость (пол, стол)
            Pose? validPose = null;

            foreach (var hit in hits)
            {
                ARPlane plane = hit.trackable as ARPlane;
                if (plane != null && plane.alignment == PlaneAlignment.HorizontalUp)
                {
                    validPose = hit.pose;
                    break;
                }
            }

            if (!validPose.HasValue)
            {
                Debug.Log("[Trophy] Горизонтальная плоскость не найдена — тапни по полу/столу");
                return;
            }

            Pose hitPose = validPose.Value;

            // Проверка дистанции
            float distance = Vector3.Distance(arCamera.transform.position, hitPose.position);
            if (distance < 0.5f)
            {
                Debug.Log("[Trophy] Слишком близко — тапни дальше");
                return;
            }

            currentTrophy = Instantiate(trophyPrefab, hitPose.position, hitPose.rotation);
            currentTrophy.transform.localScale = Vector3.one * trophyScale;
            currentTrophy.transform.position += Vector3.up * 0.05f;

            currentTrophy.AddComponent<ARAnchor>();

            if (trophyHintText != null) trophyHintText.SetActive(false);
            Debug.Log("[Trophy] Кубок установлен!");
        }
        else
        {
            Debug.Log("[Trophy] Raycast НЕ попал ни в одну плоскость");
        }
    }
    void OnDisable()
    {
        if (currentTrophy != null)
        {
            Destroy(currentTrophy);
            currentTrophy = null;
            Debug.Log("[Trophy] Кубок удалён при выходе");
        }
    }
}