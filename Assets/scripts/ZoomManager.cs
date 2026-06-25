using UnityEngine;

public class ZoomManager : MonoBehaviour
{
    public static ZoomManager Instance;

    private GameObject currentZoomObject;
    private Camera currentZoomCamera;
    private Canvas currentButtonCanvas;
    private Collider2D currentCollider;
    private BaseClock currentClock;
    private Camera returnToCamera;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ActivateZoom(GameObject zoomObject, Camera zoomCamera, Camera returnCamera, Canvas buttonCanvas, Collider2D clockCollider, BaseClock clock)
    {
        // Если уже активен зум на этом же объекте - игнорируем
        if (currentZoomObject == zoomObject)
        {
            Debug.Log($"ZoomManager: Zoom already active for {zoomObject.name}, ignoring");
            return;
        }

        // Если активен другой зум - деактивируем его
        if (currentZoomObject != null)
        {
            Debug.Log($"ZoomManager: Deactivating previous zoom for {currentZoomObject.name}");

            // ЗАПОМИНАЕМ КАКУЮ КАМЕРУ ВОЗВРАЩАТЬ ПОСЛЕ ДЕАКТИВАЦИИ
            Camera prevReturnCamera = returnToCamera;

            // Деактивируем старый зум (но НЕ возвращаем Main Camera!)
            if (currentZoomCamera != null)
                currentZoomCamera.gameObject.SetActive(false);

            if (currentCollider != null)
                currentCollider.enabled = true;

            if (currentButtonCanvas != null)
                currentButtonCanvas.gameObject.SetActive(false);

            if (currentClock != null)
                currentClock.enabled = true;

            // НЕ ВКЛЮЧАЕМ СТАРУЮ КАМЕРУ ВОЗВРАТА!
            // Вместо этого сразу переключаемся на новую

            // Сбрасываем текущий зум
            currentZoomObject = null;
            currentZoomCamera = null;
            returnToCamera = null;
            currentButtonCanvas = null;
            currentCollider = null;
            currentClock = null;
        }

        Debug.Log($"ZoomManager: Activating zoom for {zoomObject.name}");

        currentZoomObject = zoomObject;
        currentZoomCamera = zoomCamera;
        returnToCamera = returnCamera;
        currentButtonCanvas = buttonCanvas;
        currentCollider = clockCollider;
        currentClock = clock;

        // Включаем камеру зума
        if (currentZoomCamera != null)
        {
            currentZoomCamera.gameObject.SetActive(true);
            Debug.Log($"Zoom camera activated: {currentZoomCamera.name}");
        }
        else
        {
            Debug.LogError("Zoom camera is null!");
        }

        // Выключаем основную камеру
        if (returnToCamera != null)
        {
            returnToCamera.gameObject.SetActive(false);
            Debug.Log($"Return camera deactivated: {returnToCamera.name}");
        }
        else
        {
            Debug.LogWarning("Return camera is null!");
        }

        // Отключаем коллайдер объекта
        if (currentCollider != null)
        {
            currentCollider.enabled = false;
            Debug.Log($"Collider disabled: {currentCollider.name}");
        }

        // Показываем Canvas
        if (currentButtonCanvas != null)
        {
            currentButtonCanvas.gameObject.SetActive(true);
            Debug.Log($"Canvas activated: {currentButtonCanvas.name}");
        }

        // Отключаем взаимодействие с часами
        if (currentClock != null)
        {
            currentClock.enabled = false;
        }
    }

    public void DeactivateZoom()
    {
        if (currentZoomObject == null)
        {
            Debug.Log("ZoomManager: No active zoom to deactivate");
            return;
        }

        Debug.Log($"ZoomManager: Deactivating zoom for {currentZoomObject.name}");

        // Включаем коллайдер обратно
        if (currentCollider != null)
        {
            currentCollider.enabled = true;
        }

        // Выключаем зум-камеру
        if (currentZoomCamera != null)
        {
            currentZoomCamera.gameObject.SetActive(false);
            Debug.Log($"Zoom camera deactivated: {currentZoomCamera.name}");
        }

        // Возвращаем основную камеру
        if (returnToCamera != null)
        {
            returnToCamera.gameObject.SetActive(true);
            Debug.Log($"Main camera activated: {returnToCamera.name}");
        }

        // Скрываем Canvas
        if (currentButtonCanvas != null)
        {
            currentButtonCanvas.gameObject.SetActive(false);
        }

        // Уведомляем ClockUI
        if (currentZoomObject != null)
        {
            ClockUI clockUI = currentZoomObject.GetComponentInParent<ClockUI>();
            if (clockUI != null)
                clockUI.DeactivateZoom();
        }

        // Включаем взаимодействие с часами
        if (currentClock != null)
        {
            currentClock.enabled = true;
        }

        // Сбрасываем
        currentZoomObject = null;
        currentZoomCamera = null;
        returnToCamera = null;
        currentButtonCanvas = null;
        currentCollider = null;
        currentClock = null;
    }

    public void ForceDeactivateZoom()
    {
        if (currentZoomCamera != null)
            currentZoomCamera.gameObject.SetActive(false);

        if (returnToCamera != null)
            returnToCamera.gameObject.SetActive(true);

        if (currentButtonCanvas != null)
            currentButtonCanvas.gameObject.SetActive(false);

        if (currentCollider != null)
            currentCollider.enabled = true;

        if (currentClock != null)
            currentClock.enabled = true;

        currentZoomObject = null;
        currentZoomCamera = null;
        returnToCamera = null;
        currentButtonCanvas = null;
        currentCollider = null;
        currentClock = null;

        Debug.Log("ZoomManager: Force deactivated zoom");
    }

    public Camera GetReturnCamera()
    {
        return returnToCamera;
    }

    public bool IsZoomActiveForObject(GameObject obj)
    {
        return currentZoomObject != null && currentZoomObject == obj;
    }

    public bool IsZoomActive()
    {
        return currentZoomObject != null;
    }

    public GameObject GetCurrentZoomObject()
    {
        return currentZoomObject;
    }
}