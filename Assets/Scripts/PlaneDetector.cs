using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Скрипт отслеживает обнаруженные AR-плоскости и окрашивает их в зависимости от типа.
/// </summary>
public class PlaneDetector : MonoBehaviour
{
    [Header("Ссылка на менеджер плоскостей")]
    [SerializeField] private ARPlaneManager planeManager;

    [Header("Цвета для разных типов поверхностей")]
    [SerializeField] private Color floorColor = new Color(0f, 1f, 0f, 0.3f);    // Зелёный — пол
    [SerializeField] private Color wallColor = new Color(0f, 0.5f, 1f, 0.3f);   // Синий — стена
    [SerializeField] private Color tableColor = new Color(1f, 0.5f, 0f, 0.3f);  // Оранжевый — стол/стул
    [SerializeField] private Color defaultColor = new Color(1f, 1f, 1f, 0.3f);  // Белый — неизвестно

    // Словарь для хранения рендереров каждой плоскости
    private Dictionary<ARPlane, MeshRenderer> planeRenderers = new Dictionary<ARPlane, MeshRenderer>();

    void OnEnable()
    {
        // Подписываемся на событие изменения плоскостей
        planeManager.planesChanged += OnPlanesChanged;
    }

    void OnDisable()
    {
        // Отписываемся, чтобы не было утечек памяти
        planeManager.planesChanged -= OnPlanesChanged;
    }

    /// <summary>
    /// Вызывается каждый раз, когда AR-система добавляет, обновляет или удаляет плоскость.
    /// </summary>
    void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        // Обработка добавленных плоскостей
        foreach (var plane in args.added)
        {
            var renderer = plane.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                planeRenderers[plane] = renderer;
                UpdatePlaneColor(plane);
            }

            Debug.Log($"[AR] Обнаружена плоскость: {plane.alignment} | Классификация: {plane.classification} | Размер: {plane.size}");
        }

        // Обновление цвета у изменённых плоскостей
        foreach (var plane in args.updated)
        {
            UpdatePlaneColor(plane);
        }

        // Удаление данных об исчезнувших плоскостях
        foreach (var plane in args.removed)
        {
            planeRenderers.Remove(plane);
        }
    }

    /// <summary>
    /// Определяет цвет плоскости на основе её классификации.
    /// </summary>
    void UpdatePlaneColor(ARPlane plane)
    {
        if (!planeRenderers.TryGetValue(plane, out var renderer)) return;

        Color color = defaultColor;

        // Сначала пробуем определить по классификации (ARCore умеет это на новых телефонах)
        switch (plane.classification)
        {
            case PlaneClassification.Floor:
                color = floorColor;
                break;
            case PlaneClassification.Wall:
                color = wallColor;
                break;
            case PlaneClassification.Table:
            case PlaneClassification.Seat:
                color = tableColor;
                break;
        }

        // Если классификация не определена, смотрим на ориентацию плоскости
        if (plane.classification == PlaneClassification.None)
        {
            if (plane.alignment == PlaneAlignment.HorizontalUp)
                color = floorColor;   // Лежит горизонтально — пол или стол
            else if (plane.alignment == PlaneAlignment.Vertical)
                color = wallColor;    // Стоит вертикально — стена
        }

        renderer.material.color = color;
    }
}