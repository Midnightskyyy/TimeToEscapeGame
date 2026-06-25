using UnityEngine;

public class RoomSwitcher : MonoBehaviour
{
    [Header("Swipe Settings")]
    [SerializeField] private float swipeThreshold = 80f;
    [SerializeField] private float swipeDeadZone = 20f;

    public static bool IsSwiping { get; private set; } = false;

    private Vector2 startTouch;
    private Vector2 endTouch;
    private bool isSwiping = false;
    private bool touchIsSwipe = false;

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.isPaused || !GameManager.Instance.gameActive) return;

        // 🛡️ БЛОКИРУЕМ СВАЙПЫ, ЕСЛИ КРУТЯТСЯ ЧАСЫ
        if (InteractableItem.IsClockRepeating)
        {
            return;
        }

        // ========== МОБИЛЬНЫЕ УСТРОЙСТВА ==========
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                startTouch = touch.position;
                isSwiping = true;
                touchIsSwipe = false;
                IsSwiping = false;
            }
            else if (touch.phase == TouchPhase.Moved && isSwiping)
            {
                Vector2 delta = touch.position - startTouch;
                if (delta.magnitude > swipeThreshold)
                {
                    touchIsSwipe = true;
                    IsSwiping = true;
                }
            }
            else if (touch.phase == TouchPhase.Ended && isSwiping)
            {
                endTouch = touch.position;
                if (touchIsSwipe)
                {
                    DetectSwipe();
                }
                isSwiping = false;
                IsSwiping = false;
            }
            else if (touch.phase == TouchPhase.Canceled)
            {
                isSwiping = false;
                IsSwiping = false;
            }
        }

        // ========== МЫШЬ (ПК) ==========
        if (Input.GetMouseButtonDown(0))
        {
            startTouch = Input.mousePosition;
            isSwiping = true;
            touchIsSwipe = false;
            IsSwiping = false;
        }
        if (Input.GetMouseButton(0) && isSwiping)
        {
            Vector2 delta = (Vector2)Input.mousePosition - startTouch;
            if (delta.magnitude > swipeThreshold)
            {
                touchIsSwipe = true;
                IsSwiping = true;
            }
        }
        if (Input.GetMouseButtonUp(0) && isSwiping)
        {
            endTouch = Input.mousePosition;
            if (touchIsSwipe)
            {
                DetectSwipe();
            }
            isSwiping = false;
            IsSwiping = false;
        }

        // Клавиатура
        if (Input.GetKeyDown(KeyCode.LeftArrow)) GameManager.Instance.PreviousRoom();
        if (Input.GetKeyDown(KeyCode.RightArrow)) GameManager.Instance.NextRoom();
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            HandleVerticalInput();
        }
    }

    private void DetectSwipe()
    {
        Vector2 swipeDelta = endTouch - startTouch;
        float distance = swipeDelta.magnitude;

        if (distance < swipeDeadZone || distance < swipeThreshold)
            return;

        if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
        {
            if (swipeDelta.x > 0)
                GameManager.Instance.PreviousRoom();
            else
                GameManager.Instance.NextRoom();
        }
        else
        {
            HandleVerticalInput();
        }
    }

    private void HandleVerticalInput()
    {
        if (ZoomManager.Instance != null && ZoomManager.Instance.IsZoomActive())
        {
            ZoomManager.Instance.DeactivateZoom();
        }
    }
}