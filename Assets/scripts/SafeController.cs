using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SafeController : MonoBehaviour
{
    [Header("Настройки сейфа")]
    [SerializeField] private string correctCode = "10102026";
    [SerializeField] private int maxInputLength = 8;

    [Header("UI элементы")]
    [SerializeField] private Text displayText;
    [SerializeField] private Button[] numberButtons;
    [SerializeField] private Button clearButton;
    [SerializeField] private Button checkButton;

    [Header("Состояния сейфа")]
    [SerializeField] private GameObject lockedState;
    [SerializeField] private GameObject unlockedState;

    [Header("Сохранение")]
    public string saveID = "safe_1";
    [SerializeField] private bool startUnlocked = false;

    [Header("Звуки")]
    [SerializeField] private AudioClip correctSound;
    [SerializeField] private AudioClip wrongSound;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private float soundVolume = 0.7f;

    private string currentInput = "";
    private bool isUnlocked = false;
    private bool isInitialized = false;

    void Start()
    {
        InitializeButtons();
        // ❌ УДАЛЯЕМ LoadState() - теперь грузим из общего сохранения
        // LoadState();
        UpdateUI();
        isInitialized = true;
    }

    void InitializeButtons()
    {
        for (int i = 0; i < numberButtons.Length && i < 10; i++)
        {
            int digit = i;
            numberButtons[i].onClick.AddListener(() => OnDigitPressed(digit));
        }

        if (clearButton != null)
            clearButton.onClick.AddListener(OnClearPressed);

        if (checkButton != null)
            checkButton.onClick.AddListener(OnCheckPressed);
    }

    void OnDigitPressed(int digit)
    {
        if (isUnlocked)
        {
            PlaySound(clickSound);
            return;
        }

        if (currentInput.Length >= maxInputLength)
        {
            PlaySound(wrongSound);
            return;
        }

        currentInput += digit.ToString();
        UpdateDisplay();
        PlaySound(clickSound);
    }

    void OnClearPressed()
    {
        if (isUnlocked)
        {
            PlaySound(clickSound);
            return;
        }

        currentInput = "";
        UpdateDisplay();
        PlaySound(clickSound);
    }

    void OnCheckPressed()
    {
        if (isUnlocked)
        {
            PlaySound(clickSound);
            return;
        }

        if (currentInput == correctCode)
        {
            UnlockSafe();
        }
        else
        {
            // ❌ НЕПРАВИЛЬНЫЙ ВВОД — ТОЛЬКО ЗВУК (НЕ СЧИТАЕМ ОШИБКОЙ)
            PlaySound(wrongSound);
            currentInput = "";
            UpdateDisplay();
            Debug.Log($"Safe: Wrong code entered");
            // ❌ НЕ РЕГИСТРИРУЕМ ОШИБКУ!
        }
    }

    void UnlockSafe()
    {
        isUnlocked = true;
        PlaySound(correctSound);

        if (lockedState != null)
            lockedState.SetActive(false);

        if (unlockedState != null)
            unlockedState.SetActive(true);

        currentInput = "";
        UpdateDisplay();

        // ✅ СОХРАНЯЕМ ЧЕРЕЗ GameManager (общее сохранение)
        if (GameManager.Instance != null)
            GameManager.Instance.SaveGame();
    }

    void UpdateDisplay()
    {
        if (displayText != null)
        {
            if (isUnlocked)
            {
                displayText.text = "OPEN";
                displayText.color = Color.green;
            }
            else
            {
                displayText.text = currentInput.PadRight(maxInputLength, '_');
                displayText.color = new Color32(0x26, 0xC3, 0xB6, 0xFF);
            }
        }
    }

    void UpdateUI()
    {
        if (lockedState != null)
            lockedState.SetActive(!isUnlocked);

        if (unlockedState != null)
            unlockedState.SetActive(isUnlocked);

        UpdateDisplay();

        bool interactable = !isUnlocked;
        foreach (Button btn in numberButtons)
        {
            if (btn != null)
                btn.interactable = interactable;
        }

        if (clearButton != null)
            clearButton.interactable = interactable;

        if (checkButton != null)
            checkButton.interactable = interactable;
    }

    // ========== ЗВУКИ ==========

    void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        if (AudioManager.Instance != null && AudioManager.Instance.sfxSource != null)
        {
            float originalVolume = AudioManager.Instance.sfxSource.volume;
            AudioManager.Instance.sfxSource.volume = soundVolume;
            AudioManager.Instance.sfxSource.PlayOneShot(clip);
            AudioManager.Instance.sfxSource.volume = originalVolume;
        }
        else
        {
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
            }
            audioSource.volume = soundVolume;
            audioSource.PlayOneShot(clip);
        }
    }

    // ========== СОХРАНЕНИЕ ==========

    // ❌ УДАЛЯЕМ LoadState() И SaveState() - они больше не нужны

    public bool IsUnlocked()
    {
        return isUnlocked;
    }

    public void ResetSafe()
    {
        isUnlocked = startUnlocked;
        currentInput = "";
        UpdateUI();
    }

    // ✅ ЭТОТ МЕТОД ВЫЗЫВАЕТСЯ ИЗ GameManager ПРИ ЗАГРУЗКЕ
    public void ApplySavedState(bool unlocked)
    {
        isUnlocked = unlocked;
        currentInput = "";
        UpdateUI();
        Debug.Log($"Safe {saveID}: Applied state isUnlocked={unlocked}");
    }
}