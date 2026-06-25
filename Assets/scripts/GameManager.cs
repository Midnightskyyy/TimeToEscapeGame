using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Notification Panel")]
    [SerializeField] private NotificationPanel notificationPanel;
    [Header("Continue Button")]
    [SerializeField] private Button continueButton;
    public static GameManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject pausePanel;
    public GameObject hudPanel;
    public GameObject losePanel;
    public GameObject winPanel;

    [Header("Audio")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip wrongActionClip;
    public AudioClip correctClockClip;
    public AudioClip loseClip;
    public AudioClip winClip;

    [Header("Game State")]
    public int clocksSolved = 0;
    public int totalClocks = 10;
    public bool gameActive = false;
    public bool isPaused = false;

    private string currentRoom = "";
    private string[] rooms = { "Room1", "Room2", "Room3", "Room4" };
    private SaveData globalSave;
    private string saveKey = "ClockTowerGlobalSave";
    private bool isLoading = false;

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

    void Start()
    {
        if (!PlayerPrefs.HasKey("FirstLaunch"))
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.SetInt("FirstLaunch", 1);
            PlayerPrefs.Save();
        }

        FindUIPanels();
        SetupAudio();
        ShowMainMenu();
        SceneManager.sceneLoaded += OnSceneLoaded;
        SetupEndGamePanelClick();

        // 👇 ДОБАВЛЯЕМ: проверяем, не загружена ли IntroScene
        if (SceneManager.GetActiveScene().name == "IntroScene")
        {
            // Если мы на IntroScene, скрываем всё UI GameManager
            HideAllPanels();
        }
    }
    public void StartNewGameWithIntro()
    {
        Debug.Log("=== START NEW GAME WITH INTRO ===");

        // Сбрасываем сохранения
        if (PlayerPrefs.HasKey(saveKey))
        {
            PlayerPrefs.DeleteKey(saveKey);
            PlayerPrefs.Save();
        }

        // Сбрасываем состояние
        clocksSolved = 0;
        gameActive = false;
        isPaused = false;
        globalSave = null;

        // ✅ ОЧИЩАЕМ ИНВЕНТАРЬ
        Inventory inventory = FindObjectOfType<Inventory>();
        if (inventory != null)
        {
            inventory.ClearInventory();
            Debug.Log("Inventory cleared for new game with intro");
        }

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        SceneManager.LoadSceneAsync("IntroScene", LoadSceneMode.Additive);
        Debug.Log("IntroScene loaded additively over UIScene");
    }
    private void HideAllPanels()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
    }


    private void SetupEndGamePanelClick()
    {
        if (losePanel != null)
        {
            Button btn = losePanel.GetComponent<Button>();
            if (btn == null)
                btn = losePanel.AddComponent<Button>();

            btn.transition = Selectable.Transition.None;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => {
                Debug.Log("Lose panel clicked");
                OnEndGamePanelClick();
            });
        }

        if (winPanel != null)
        {
            Button btn = winPanel.GetComponent<Button>();
            if (btn == null)
                btn = winPanel.AddComponent<Button>();

            btn.transition = Selectable.Transition.None;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => {
                Debug.Log("Win panel clicked");
                OnEndGamePanelClick();
            });
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"Scene loaded: {scene.name}, gameActive={gameActive}, isLoading={isLoading}");

        if (scene.name.StartsWith("Room") && gameActive && !isLoading)
        {
            StartCoroutine(ApplySaveAfterDelay());
        }
    }

    private System.Collections.IEnumerator ApplySaveAfterDelay()
    {
        isLoading = true;
        yield return new WaitForSeconds(0.2f);

        LoadGlobalSave();
        ApplyCurrentRoomState();

        isLoading = false;
    }

    private void LoadGlobalSave()
    {
        if (PlayerPrefs.HasKey(saveKey))
        {
            string json = PlayerPrefs.GetString(saveKey);
            globalSave = JsonUtility.FromJson<SaveData>(json);

            if (globalSave != null)
            {
                clocksSolved = globalSave.clocksSolved;
                Debug.Log($"Loaded global save: clocksSolved={clocksSolved}");
                Debug.Log($"Loaded rooms count: {globalSave.roomStates.Count}");
                foreach (var room in globalSave.roomStates)
                {
                    Debug.Log($"  - Room: {room.roomName}, items: {room.itemStates.Count}, clocks: {room.clockStates.Count}, safes: {room.safeStates.Count}");
                }
            }
        }
        else
        {
            Debug.Log("No global save found");
            globalSave = null;
        }
    }

    private void ApplyCurrentRoomState()
    {
        if (globalSave == null)
        {
            Debug.Log("No save to apply");
            RefreshGameUI();
            return;
        }

        Debug.Log($"=== APPLYING STATE FOR ROOM: {currentRoom} ===");

        RoomSaveData roomSave = globalSave.roomStates.Find(r => r.roomName == currentRoom);
        if (roomSave == null)
        {
            Debug.Log($"No save for room {currentRoom}, keeping defaults");
            RefreshGameUI();
            return;
        }

        // ========== ВОССТАНАВЛИВАЕМ ПРЕДМЕТЫ ==========
        InteractableItem[] allItems = FindObjectsOfType<InteractableItem>(true);
        foreach (InteractableItem item in allItems)
        {
            if (!string.IsNullOrEmpty(item.saveID))
            {
                ItemState saved = roomSave.itemStates.Find(s => s.saveID == item.saveID);
                if (saved != null)
                {
                    item.isAlternateState = saved.isAlternateState;
                    item.isInInventory = saved.isInInventory;
                    item.ApplyState();
                    Debug.Log($"Restored item: {item.saveID}");
                }
            }
        }

        // ========== ВОССТАНАВЛИВАЕМ ЧАСЫ ==========
        BaseClock[] allClocks = FindObjectsOfType<BaseClock>(true);
        foreach (BaseClock clock in allClocks)
        {
            if (!string.IsNullOrEmpty(clock.saveID))
            {
                ClockSaveData saved = roomSave.clockStates.Find(c => c.saveID == clock.saveID);
                if (saved != null)
                {
                    clock.isSolved = saved.isSolved;
                    clock.SetAnglesFromSave(saved.currentMinuteAngle, saved.currentHourAngle);
                    Debug.Log($"Restored clock: {clock.saveID}, isSolved={saved.isSolved}");

                    if (clock.isSolved)
                    {
                        clock.ApplySolvedState();
                        Debug.Log($"Applied solved state for clock: {clock.saveID}");
                    }
                }
            }
        }

        // ========== ВОССТАНАВЛИВАЕМ СЕЙФЫ ==========
        SafeController[] allSafes = FindObjectsOfType<SafeController>(true);
        foreach (SafeController safe in allSafes)
        {
            if (!string.IsNullOrEmpty(safe.saveID))
            {
                SafeSaveData saved = roomSave.safeStates.Find(s => s.saveID == safe.saveID);
                if (saved != null)
                {
                    safe.ApplySavedState(saved.isUnlocked);
                    Debug.Log($"Restored safe: {safe.saveID}, isUnlocked={saved.isUnlocked}");
                }
            }
        }

        // ========== ВОССТАНАВЛИВАЕМ ИНВЕНТАРЬ ==========
        Inventory inventory = FindObjectOfType<Inventory>();
        if (inventory != null && globalSave.inventoryItems != null)
        {
            // Очищаем текущий инвентарь
            inventory.ClearInventory();

            // ✅ СОЗДАЁМ СПИСОК ВСЕХ ПРЕДМЕТОВ В СЦЕНЕ
            InteractableItem[] allInteractableItems = FindObjectsOfType<InteractableItem>(true);

            // Проходим по всем сохранённым предметам
            foreach (string itemId in globalSave.inventoryItems)
            {
                Sprite foundSprite = null;

                // ✅ СНАЧАЛА ПЫТАЕМСЯ ВЗЯТЬ ИЗ ItemDatabase
                if (ItemDatabase.Instance != null)
                {
                    foundSprite = ItemDatabase.Instance.GetSprite(itemId);
                    if (foundSprite != null)
                    {
                        Debug.Log($"Found sprite in ItemDatabase for: {itemId}");
                    }
                }

                // ✅ ЕСЛИ В БАЗЕ НЕТ — ИЩЕМ В СЦЕНЕ
                if (foundSprite == null)
                {
                    foreach (InteractableItem item in allInteractableItems)
                    {
                        if (item.saveID == itemId && item.inventoryIcon != null)
                        {
                            foundSprite = item.inventoryIcon;
                            Debug.Log($"Found sprite in scene for: {itemId}");
                            break;
                        }
                    }
                }

                // Добавляем предмет в инвентарь
                if (foundSprite != null)
                {
                    inventory.AddItem(itemId, foundSprite);
                }
                else
                {
                    // Если спрайт не найден, добавляем без спрайта
                    inventory.items.Add(itemId);
                    Debug.LogWarning($"Sprite not found for item: {itemId}");
                }
            }

            inventory.RefreshUI();
            Debug.Log($"Restored inventory: {inventory.items.Count} items");
        }

        RefreshGameUI();
        Debug.Log($"Applied state for room {currentRoom}");
    }
    void FindUIPanels()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            mainMenuPanel = canvas.transform.Find("MainMenuPanel")?.gameObject;
            settingsPanel = canvas.transform.Find("SettingsPanel")?.gameObject;
            pausePanel = canvas.transform.Find("PausePanel")?.gameObject;
            hudPanel = canvas.transform.Find("HUD")?.gameObject;
            losePanel = canvas.transform.Find("LosePanel")?.gameObject;
            winPanel = canvas.transform.Find("WinPanel")?.gameObject;
        }
    }

    void SetupAudio()
    {
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }

        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 0.5f);

        musicSource.volume = musicVol;
        sfxSource.volume = sfxVol;
        musicSource.Play();
    }

    void RefreshGameUI()
    {
        InventoryUI invUI = FindObjectOfType<InventoryUI>();
        if (invUI != null) invUI.RefreshUI();

        ClockCounter counter = FindObjectOfType<ClockCounter>();
        if (counter != null) counter.UpdateCounter(clocksSolved);

        // Обновляем FailTracker UI
        FailTracker tracker = FindObjectOfType<FailTracker>();
        if (tracker != null) tracker.UpdateUI();
    }

    public void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.name != "" && scene.name.StartsWith("Room"))
            {
                SceneManager.UnloadSceneAsync(scene);
            }
        }
        currentRoom = "";

        gameActive = false;
        isPaused = false;
        Time.timeScale = 1;

        ResetFailTracker();
        SetupContinueButton();
    }

    private void SetupContinueButton()
    {
        if (continueButton == null && mainMenuPanel != null)
        {
            Transform btn = mainMenuPanel.transform.Find("ContinueButton");
            if (btn != null) continueButton = btn.GetComponent<Button>();
        }

        if (continueButton != null)
        {
            bool hasSave = HasSaveGame();
            continueButton.onClick.RemoveAllListeners();

            if (hasSave)
            {
                continueButton.onClick.AddListener(() => ContinueGame());
            }
            else
            {
                continueButton.onClick.AddListener(() => { Debug.Log("No save to continue"); });
            }

            continueButton.interactable = hasSave;
            Debug.Log($"Continue button interactable: {hasSave}");
        }
    }

    public void ShowHUD()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
    }

    public void ShowSettings()
    {
        if (pausePanel != null && pausePanel.activeSelf) pausePanel.SetActive(false);
        else if (gameActive && !isPaused && hudPanel != null) hudPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pausePanel != null && !pausePanel.activeSelf && gameActive && isPaused) pausePanel.SetActive(true);
        else if (gameActive && !isPaused && hudPanel != null) hudPanel.SetActive(true);
        else if (!gameActive && mainMenuPanel != null && !mainMenuPanel.activeSelf) mainMenuPanel.SetActive(true);
    }

    public void Pause()
    {
        if (!gameActive || isPaused) return;
        isPaused = true;
        if (hudPanel != null) hudPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void Resume()
    {
        if (!isPaused) return;
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);
        Time.timeScale = 1;
    }

    public void Lose()
    {
        if (!gameActive) return;
        gameActive = false;

        if (hudPanel != null) hudPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(true);

        ResetAllSaves();

        if (sfxSource != null && loseClip != null) sfxSource.PlayOneShot(loseClip);

        for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.name != "" && scene.name.StartsWith("Room"))
            {
                Debug.Log($"Unloading room: {scene.name}");
                SceneManager.UnloadSceneAsync(scene);
            }
        }
        currentRoom = "";

        StartCoroutine(CloseEndGamePanelAfterDelayCoroutine(5f));
    }

    public void Win()
    {
        if (!gameActive) return;
        gameActive = false;

        if (hudPanel != null) hudPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(true);

        ResetAllSaves();

        if (sfxSource != null && winClip != null) sfxSource.PlayOneShot(winClip);

        for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.name != "" && scene.name.StartsWith("Room"))
            {
                Debug.Log($"Unloading room: {scene.name}");
                SceneManager.UnloadSceneAsync(scene);
            }
        }
        currentRoom = "";

        StartCoroutine(CloseEndGamePanelAfterDelayCoroutine(5f));
    }

    private System.Collections.IEnumerator CloseEndGamePanelAfterDelayCoroutine(float delay)
    {
        float elapsed = 0f;
        while (elapsed < delay)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        CloseEndGamePanel();
    }

    public void CloseEndGamePanel()
    {
        StopAllCoroutines();

        if (losePanel != null) losePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        ShowMainMenu();
        ResetFailTracker();

        Debug.Log("End game panel closed, showing main menu");
    }

    public void OnEndGamePanelClick()
    {
        if ((losePanel != null && losePanel.activeSelf) || (winPanel != null && winPanel.activeSelf))
        {
            Debug.Log("End game panel clicked - closing");
            CloseEndGamePanel();
        }
    }

    private void ResetFailTracker()
    {
        FailTracker tracker = FindObjectOfType<FailTracker>();
        if (tracker != null)
        {
            tracker.ResetTracker();
            Debug.Log("FailTracker reset");
        }
    }
    public void ShowNotification(string message)
    {
        if (notificationPanel != null)
        {
            notificationPanel.ShowPanel(message);
            Debug.Log($"📢 Notification shown: {message}");
        }
        else
        {
            Debug.LogWarning("NotificationPanel is null!");
        }
    }
    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ==================== ROOM MANAGEMENT ====================

    public void NewGame()
    {
        Debug.Log("=== NEW GAME (from IntroManager) ===");

        if (PlayerPrefs.HasKey(saveKey))
        {
            PlayerPrefs.DeleteKey(saveKey);
            PlayerPrefs.Save();
        }

        clocksSolved = 0;
        gameActive = true;
        isPaused = false;
        globalSave = null;

        ResetFailTracker();

        for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.name != "" && scene.name.StartsWith("Room"))
            {
                Debug.Log($"Unloading room: {scene.name}");
                SceneManager.UnloadSceneAsync(scene);
            }
        }

        currentRoom = "Room1";
        Debug.Log($"Loading room: {currentRoom}");
        SceneManager.LoadSceneAsync(currentRoom, LoadSceneMode.Additive);

        ShowHUD();
        Time.timeScale = 1;

        // ✅ ОЧИЩАЕМ ИНВЕНТАРЬ ПРИ НОВОЙ ИГРЕ
        Inventory inventory = FindObjectOfType<Inventory>();
        if (inventory != null)
        {
            inventory.ClearInventory();
            Debug.Log("Inventory cleared for new game");
        }

        RefreshGameUI();

        if (continueButton != null)
        {
            continueButton.interactable = false;
            continueButton.onClick.RemoveAllListeners();
            continueButton.onClick.AddListener(() => { Debug.Log("No save to continue"); });
        }

        Debug.Log("New Game Started!");
    }
    public void StartGameAfterIntro()
    {
        Debug.Log("=== START GAME AFTER INTRO ===");

        gameActive = true;
        isPaused = false;
        Time.timeScale = 1;

        currentRoom = "Room1";
        SceneManager.LoadSceneAsync(currentRoom, LoadSceneMode.Additive);

        ShowHUD();
        RefreshGameUI();
        ResetFailTracker();
        SaveGame();
    }

    public void ContinueGame()
    {
        Debug.Log("=== CONTINUE GAME ===");

        if (!HasSaveGame())
        {
            NewGame();
            return;
        }

        LoadGlobalSave();

        if (globalSave == null || string.IsNullOrEmpty(globalSave.currentRoom))
        {
            NewGame();
            return;
        }

        gameActive = true;
        isPaused = false;
        currentRoom = globalSave.currentRoom;
        clocksSolved = globalSave.clocksSolved;

        Debug.Log($"ContinueGame: loading room={currentRoom}, clocksSolved={clocksSolved}");

        for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.name != "" && scene.name.StartsWith("Room"))
            {
                SceneManager.UnloadSceneAsync(scene);
            }
        }

        SceneManager.LoadSceneAsync(currentRoom, LoadSceneMode.Additive);
        ShowHUD();
        Time.timeScale = 1;
    }

    public void LoadRoom(string roomName)
    {
        if (!gameActive) return;

        // Выключаем зум перед переходом
        if (ZoomManager.Instance != null && ZoomManager.Instance.IsZoomActive())
        {
            ZoomManager.Instance.DeactivateZoom();
            Debug.Log("Zoom deactivated before room switch");
        }

        SaveCurrentRoomState();

        if (!string.IsNullOrEmpty(currentRoom))
        {
            SceneManager.UnloadSceneAsync(currentRoom);
        }

        currentRoom = roomName;
        SceneManager.LoadSceneAsync(roomName, LoadSceneMode.Additive);
    }

    private void SaveCurrentRoomState()
    {
        if (string.IsNullOrEmpty(currentRoom)) return;

        if (globalSave == null)
        {
            globalSave = new SaveData();
            globalSave.roomStates = new List<RoomSaveData>();
        }

        globalSave.currentRoom = currentRoom;
        globalSave.clocksSolved = clocksSolved;

        Inventory inventory = FindObjectOfType<Inventory>();
        if (inventory != null)
        {
            globalSave.inventoryItems = new List<string>(inventory.items);
        }

        RoomSaveData roomSave = globalSave.roomStates.Find(r => r.roomName == currentRoom);
        if (roomSave == null)
        {
            roomSave = new RoomSaveData();
            roomSave.roomName = currentRoom;
            roomSave.itemStates = new List<ItemState>();
            roomSave.clockStates = new List<ClockSaveData>();
            roomSave.safeStates = new List<SafeSaveData>();
            globalSave.roomStates.Add(roomSave);
        }
        else
        {
            roomSave.itemStates.Clear();
            roomSave.clockStates.Clear();
            roomSave.safeStates.Clear();
        }

        // Сохраняем предметы
        InteractableItem[] allItems = FindObjectsOfType<InteractableItem>(true);
        foreach (InteractableItem item in allItems)
        {
            if (!string.IsNullOrEmpty(item.saveID))
            {
                ItemState state = new ItemState
                {
                    saveID = item.saveID,
                    isAlternateState = item.isAlternateState,
                    isInInventory = item.isInInventory
                };
                roomSave.itemStates.Add(state);
            }
        }

        // Сохраняем часы
        BaseClock[] allClocks = FindObjectsOfType<BaseClock>(true);
        foreach (BaseClock clock in allClocks)
        {
            if (!string.IsNullOrEmpty(clock.saveID))
            {
                ClockSaveData csd = new ClockSaveData
                {
                    saveID = clock.saveID,
                    isSolved = clock.isSolved,
                    currentMinuteAngle = clock.currentMinuteAngle,
                    currentHourAngle = clock.currentHourAngle
                };
                roomSave.clockStates.Add(csd);
            }
        }

        // Сохраняем сейфы
        SafeController[] allSafes = FindObjectsOfType<SafeController>(true);
        foreach (SafeController safe in allSafes)
        {
            if (!string.IsNullOrEmpty(safe.saveID))
            {
                SafeSaveData ssd = new SafeSaveData
                {
                    saveID = safe.saveID,
                    isUnlocked = safe.IsUnlocked()
                };
                roomSave.safeStates.Add(ssd);
                Debug.Log($"Saved safe: {safe.saveID}, isUnlocked={ssd.isUnlocked}");
            }
        }

        string json = JsonUtility.ToJson(globalSave);
        PlayerPrefs.SetString(saveKey, json);
        PlayerPrefs.Save();

        if (continueButton != null) continueButton.interactable = true;

        Debug.Log($"Saved room {currentRoom}: items={roomSave.itemStates.Count}, clocks={roomSave.clockStates.Count}, safes={roomSave.safeStates.Count}");
        Debug.Log($"Total rooms saved: {globalSave.roomStates.Count}");
    }

    private void ResetAllSaves()
    {
        Debug.Log("=== RESETTING ALL SAVES ===");

        if (PlayerPrefs.HasKey(saveKey))
        {
            PlayerPrefs.DeleteKey(saveKey);
            PlayerPrefs.Save();
        }

        clocksSolved = 0;
        globalSave = null;

        if (continueButton != null)
        {
            continueButton.interactable = false;
            continueButton.onClick.RemoveAllListeners();
            continueButton.onClick.AddListener(() => { Debug.Log("No save to continue"); });
        }

        Debug.Log("All saves reset");
    }

    public void NextRoom()
    {
        if (!gameActive) return;
        if (HasActiveSpecialCamera())
        {
            ReturnToMainCamera();
            return;
        }

        int currentIndex = System.Array.IndexOf(rooms, currentRoom);
        int nextIndex = (currentIndex + 1) % rooms.Length;
        LoadRoom(rooms[nextIndex]);
    }

    public void PreviousRoom()
    {
        if (!gameActive) return;
        if (HasActiveSpecialCamera())
        {
            ReturnToMainCamera();
            return;
        }

        int currentIndex = System.Array.IndexOf(rooms, currentRoom);
        int prevIndex = currentIndex - 1;
        if (prevIndex < 0) prevIndex = rooms.Length - 1;
        LoadRoom(rooms[prevIndex]);
    }

    private bool HasActiveSpecialCamera()
    {
        if (ZoomManager.Instance != null && ZoomManager.Instance.IsZoomActive()) return true;
        Camera[] allCams = FindObjectsOfType<Camera>(true);
        foreach (Camera cam in allCams)
        {
            if (cam.gameObject.activeInHierarchy && cam.tag != "MainCamera") return true;
        }
        return false;
    }

    private void ReturnToMainCamera()
    {
        if (ZoomManager.Instance != null && ZoomManager.Instance.IsZoomActive())
        {
            ZoomManager.Instance.DeactivateZoom();
        }
        else
        {
            Camera[] allCams = FindObjectsOfType<Camera>(true);
            foreach (Camera cam in allCams)
            {
                if (cam.tag == "MainCamera") cam.gameObject.SetActive(true);
                else if (cam.tag != "MainCamera") cam.gameObject.SetActive(false);
            }
        }
    }
    public void SaveGame()
    {
        SaveCurrentRoomState();
    }

    public bool HasSaveGame()
    {
        return PlayerPrefs.HasKey(saveKey);
    }

    void OnApplicationQuit()
    {
        if (gameActive) SaveCurrentRoomState();
    }

    public void RegisterClockSolved()
    {
        clocksSolved++;
        Debug.Log($"Clock solved! Total: {clocksSolved}/{totalClocks}");
        RefreshGameUI();
        SaveCurrentRoomState();
    }

    public void PlayWrongSound()
    {
        if (sfxSource != null && wrongActionClip != null)
            sfxSource.PlayOneShot(wrongActionClip);
    }

    public void PlayCorrectSound()
    {
        if (sfxSource != null && correctClockClip != null)
            sfxSource.PlayOneShot(correctClockClip);
    }
}