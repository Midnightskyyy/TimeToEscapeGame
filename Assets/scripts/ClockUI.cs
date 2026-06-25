using UnityEngine;

public class ClockUI : MonoBehaviour
{
    public Canvas buttonCanvas;
    public Camera zoomCamera;
    public Camera returnCamera;
    public Collider2D clockCollider;

    private BaseClock clock;
    private GameObject clockFaceObject;  // объект циферблата

    void Start()
    {
        clock = GetComponent<BaseClock>();
        if (clock == null)
            clock = GetComponentInParent<BaseClock>();

        // Находим циферблат
        clockFaceObject = transform.Find("ClockFace")?.gameObject;
        if (clockFaceObject == null)
            clockFaceObject = gameObject;

        if (buttonCanvas != null)
            buttonCanvas.gameObject.SetActive(false);
    }

    void Update()
    {
        // Проверяем, активен ли зум ИМЕННО ДЛЯ ЭТОГО ОБЪЕКТА
        if (ZoomManager.Instance != null && clockFaceObject != null)
        {
            bool isZoomActiveForThis = ZoomManager.Instance.IsZoomActiveForObject(clockFaceObject);

            if (buttonCanvas != null && buttonCanvas.gameObject.activeSelf != isZoomActiveForThis)
            {
                buttonCanvas.gameObject.SetActive(isZoomActiveForThis);
                Debug.Log($"ClockUI on {gameObject.name}: Canvas active = {isZoomActiveForThis}");
            }
        }
    }

    public void DeactivateZoom()
    {
        if (buttonCanvas != null)
            buttonCanvas.gameObject.SetActive(false);
    }
}