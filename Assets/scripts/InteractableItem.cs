using UnityEngine;
using System.Collections;

public class InteractableItem : MonoBehaviour
{
    [Header("Основные настройки")]
    public string saveID;
    public Sprite inventoryIcon;

    [Header("Состояния предмета")]
    public GameObject activeState;
    public GameObject inactiveState;

    [Header("Типы взаимодействия")]
    public bool isPickupOnly = false;
    public bool requiresItemUse = false;
    public string requiredItemID;

    [Header("Настройки камеры (для лупы)")]
    public bool switchCameraOnUse = false;
    public Camera zoomCamera;
    public Camera returnCamera;
    public Canvas buttonCanvas;
    public bool closeOnSecondClick = false;

    [Header("Настройки часов")]
    [SerializeField] private bool isClock = false;
    [SerializeField] private BaseClock clockComponent;
    [SerializeField] private float clockRepeatDelay = 0.5f;
    [SerializeField] private float clockRepeatRate = 0.1f;

    [Header("Настройки кликов (защита от свайпов)")]
    [SerializeField] private float clickDelay = 0.05f;

    [HideInInspector] public bool isAlternateState = false;
    [HideInInspector] public bool isInInventory = false;

    private bool isZoomActive = false;
    private Coroutine clockRepeatCoroutine;
    private Coroutine clickDelayCoroutine;
    private bool isClickPending = false;

    public static bool IsClockRepeating { get; private set; } = false;

    void OnMouseDown()
    {
        if (RoomSwitcher.IsSwiping)
        {
            Debug.Log($"🚫 Swipe in progress - ignoring OnMouseDown on {gameObject.name}");
            return;
        }

        if (isClickPending)
        {
            Debug.Log($"🚫 Click already pending on {gameObject.name}");
            return;
        }

        isClickPending = true;
        if (clickDelayCoroutine != null)
            StopCoroutine(clickDelayCoroutine);

        clickDelayCoroutine = StartCoroutine(DelayedClick());
    }

    private IEnumerator DelayedClick()
    {
        yield return new WaitForSeconds(clickDelay);

        if (RoomSwitcher.IsSwiping)
        {
            Debug.Log($"🚫 Swipe started during delay - canceling click on {gameObject.name}");
            isClickPending = false;
            clickDelayCoroutine = null;
            yield break;
        }

        isClickPending = false;
        clickDelayCoroutine = null;
        OnClick();
    }

    void OnMouseUp()
    {
        if (isClock)
        {
            StopClockRepeat();
            Debug.Log($"🛑 Clock repeat stopped on mouse up for {gameObject.name}");
        }
    }

    void OnMouseExit()
    {
        if (isClickPending)
        {
            Debug.Log($"🖱️ Mouse exit before click executed - canceling");
            if (clickDelayCoroutine != null)
            {
                StopCoroutine(clickDelayCoroutine);
                clickDelayCoroutine = null;
            }
            isClickPending = false;
        }

        if (isClock)
        {
            StopClockRepeat();
            Debug.Log($"🛑 Clock repeat stopped on mouse exit for {gameObject.name}");
        }
    }

    void Update()
    {
        // Если палец не касается экрана — останавливаем повтор
        if (isClock && IsClockRepeating && Input.touchCount == 0 && !Input.GetMouseButton(0))
        {
            Debug.Log($"🛑 No touch/mouse detected - stopping clock repeat on {gameObject.name}");
            StopClockRepeat();
        }

        if (ZoomManager.Instance != null)
        {
            bool isZoomActiveGlobal = ZoomManager.Instance.IsZoomActiveForObject(gameObject);

            if (isZoomActive && !isZoomActiveGlobal)
            {
                isZoomActive = false;
                if (isClock)
                {
                    StopClockRepeat();
                }
            }
            else if (!isZoomActive && isZoomActiveGlobal)
            {
                isZoomActive = true;
            }
        }
    }

    public void OnClick()
    {
        if (RoomSwitcher.IsSwiping)
        {
            Debug.Log($"🚫 Swipe in progress - ignoring OnClick on {gameObject.name}");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager.Instance is null!");
            return;
        }

        if (GameManager.Instance.isPaused)
        {
            Debug.Log("Game is paused, ignoring click");
            return;
        }

        // ========== ЛОГИКА ЧАСОВ ==========
        if (isClock && clockComponent != null)
        {
            Debug.Log($"Clock logic: calling TryIncrement() on {clockComponent.name}");
            clockComponent.TryIncrement();
            StartClockRepeat();
        }

        Inventory inv = FindObjectOfType<Inventory>();
        if (inv == null)
        {
            Debug.LogError("Inventory not found!");
            return;
        }

        // ========== ПРОВЕРКА НА НУЖНЫЙ ПРЕДМЕТ ==========
        if (requiresItemUse)
        {
            if (string.IsNullOrEmpty(inv.selectedItem))
            {
                Debug.Log("No item selected in inventory!");
                return;
            }

            if (inv.selectedItem != requiredItemID)
            {
                Debug.Log($"Wrong item! Selected '{inv.selectedItem}', need '{requiredItemID}'");
                return;
            }
        }

        // ========== ПЕРЕКЛЮЧЕНИЕ КАМЕРЫ ==========
        if (switchCameraOnUse && !isZoomActive)
        {
            if (ZoomManager.Instance == null)
            {
                Debug.LogError("ZoomManager.Instance is null!");
            }
            else if (zoomCamera == null)
            {
                Debug.LogError($"zoomCamera is null on {gameObject.name}!");
            }
            else if (returnCamera == null)
            {
                Debug.LogError($"returnCamera is null on {gameObject.name}!");
            }
            else
            {
                Debug.Log($"Activating zoom for {gameObject.name}, zoomCamera={zoomCamera.name}");
                ZoomManager.Instance.ActivateZoom(
                    gameObject, zoomCamera, returnCamera,
                    buttonCanvas, null, null
                );
                isZoomActive = true;
            }
        }

        // ========== ОСНОВНАЯ ЛОГИКА ==========

        bool hasStateChanged = false;
        if (activeState != null || inactiveState != null)
        {
            Debug.Log($"=== SWITCHING STATE for {gameObject.name} ===");
            SwitchState();
            hasStateChanged = true;
        }

        if (isPickupOnly)
        {
            Debug.Log($"=== PICKUP ITEM: {saveID} ===");
            inv.AddItem(saveID, inventoryIcon);
            isInInventory = true;
            gameObject.SetActive(false);
            Debug.Log($"Item {saveID} picked up and disabled");
            GameManager.Instance.SaveGame();
            return;
        }

        if (requiresItemUse)
        {
            Debug.Log($"=== USING ITEM ON OBJECT: {gameObject.name} ===");

            if (!hasStateChanged)
            {
                SwitchState();
            }

            inv.UseSelectedItem();
            GameManager.Instance.SaveGame();
            Debug.Log($"Item used, object state changed, game saved");
            return;
        }

        if (!isClock && !isPickupOnly && !requiresItemUse)
        {
            Debug.Log($"=== SWITCHING STATE for {gameObject.name} ===");
            SwitchState();
            GameManager.Instance.SaveGame();
        }
    }

    private void StartClockRepeat()
    {
        StopClockRepeat();
        IsClockRepeating = true;
        clockRepeatCoroutine = StartCoroutine(RepeatClockIncrement());
        Debug.Log($"▶️ Clock repeat started for {gameObject.name}");
    }

    private void StopClockRepeat()
    {
        if (clockRepeatCoroutine != null)
        {
            StopCoroutine(clockRepeatCoroutine);
            clockRepeatCoroutine = null;
            Debug.Log($"🛑 Clock repeat coroutine stopped (StopCoroutine)");
        }
        IsClockRepeating = false;
    }

    private IEnumerator RepeatClockIncrement()
    {
        yield return new WaitForSeconds(clockRepeatDelay);

        while (true)
        {
            bool isTouching = Input.touchCount > 0 || Input.GetMouseButton(0);

            if (!isTouching)
            {
                Debug.Log($"🛑 Touch lost - stopping clock repeat on {gameObject.name}");
                IsClockRepeating = false;
                yield break;
            }

            if (clockComponent != null && !GameManager.Instance.isPaused)
            {
                clockComponent.TryIncrement();
                Debug.Log($"ClockClick: повторный поворот");
            }
            yield return new WaitForSeconds(clockRepeatRate);
        }
    }

    void SwitchState()
    {
        Debug.Log($"SwitchState called on {gameObject.name}, isAlternateState={isAlternateState}");

        isAlternateState = true;

        if (activeState != null)
        {
            activeState.SetActive(true);
            Debug.Log($"Active state enabled: {activeState.name}");
        }

        if (inactiveState != null)
        {
            inactiveState.SetActive(false);
            Debug.Log($"Inactive state disabled: {inactiveState.name}");
        }
    }

    // ✅ ВОССТАНАВЛИВАЕМ ПРАВИЛЬНУЮ ApplyState()
    public void ApplyState()
    {
        Debug.Log($"ApplyState called on {gameObject.name}, isAlternateState={isAlternateState}, isInInventory={isInInventory}");

        if (isAlternateState)
        {
            if (activeState != null)
            {
                activeState.SetActive(true);
                Debug.Log($"Active state enabled: {activeState.name}");
            }
            if (inactiveState != null)
            {
                inactiveState.SetActive(false);
                Debug.Log($"Inactive state disabled: {inactiveState.name}");
            }
        }
        else
        {
            if (activeState != null)
            {
                activeState.SetActive(false);
                Debug.Log($"Active state disabled: {activeState.name}");
            }
            if (inactiveState != null)
            {
                inactiveState.SetActive(true);
                Debug.Log($"Inactive state enabled: {inactiveState.name}");
            }
        }

        if (isInInventory)
        {
            Debug.Log($"Item {gameObject.name} is in inventory, disabling");
            gameObject.SetActive(false);
        }
    }
}