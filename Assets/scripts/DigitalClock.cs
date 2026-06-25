using UnityEngine;
using UnityEngine.UI;

public class DigitalClock : BaseClock
{
    [Header("Digital Clock Settings")]
    public Text hourText;
    public Text minuteText;
    public int correctHours;
    public int correctMinutes;

    private int hours;
    private int minutes;
    private bool isRequiredObjectActive = false;

    void Start()
    {
        Debug.Log($"=== DIGITAL CLOCK START: {saveID} ===");

        hours = 0;
        minutes = 0;

        UpdateDisplay();
        UpdateAnglesFromTime();

        if (isSolved)
        {
            ApplySolvedState();
        }
    }

    void Update()
    {
        if (requiredObject != null)
        {
            bool wasActive = isRequiredObjectActive;
            isRequiredObjectActive = requiredObject.activeSelf;
        }
    }

    public override void TryIncrement()
    {
        if (isSolved) return;
        if (GameManager.Instance != null && GameManager.Instance.isPaused) return;

        if (requiredObject != null && !requiredObject.activeSelf)
        {
            Debug.Log($"DigitalClock: Required object {requiredObject.name} is not active yet");
            return;
        }

        IncrementTime();

        if (GameManager.Instance != null)
            GameManager.Instance.SaveGame();
    }

    public override void IncrementTime()
    {
        minutes += 5;
        if (minutes >= 60)
        {
            minutes = 0;
            hours++;
            if (hours >= 24) hours = 0;
        }

        UpdateDisplay();
        UpdateAnglesFromTime();
        Debug.Log($"DigitalClock: Time set to {hours:00}:{minutes:00}");
    }

    void UpdateDisplay()
    {
        if (hourText != null)
            hourText.text = hours.ToString("00");
        if (minuteText != null)
            minuteText.text = minutes.ToString("00");
    }

    void UpdateAnglesFromTime()
    {
        currentMinuteAngle = (minutes / 60f) * 360f;
        currentHourAngle = ((hours % 12) / 12f) * 360f + (minutes / 60f) * 30f;
    }

    public override bool CheckSolution()
    {
        if (requiredObject != null && !requiredObject.activeSelf)
        {
            Debug.Log($"DigitalClock: Required object {requiredObject.name} is not active");
            return false;
        }

        bool solved = (hours == correctHours && minutes == correctMinutes);

        if (solved && !isSolved)
        {
            isSolved = true;
            Debug.Log($"DigitalClock SOLVED! Time {hours:00}:{minutes:00} matches {correctHours:00}:{correctMinutes:00}");

            // ❌ УБИРАЕМ РЕГИСТРАЦИЮ ОТСЮДА
            // if (GameManager.Instance != null)
            //     GameManager.Instance.RegisterClockSolved();

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayCorrectClock();

            enabled = false;
        }
        else if (!solved)
        {
            Debug.Log($"DigitalClock: Wrong time {hours:00}:{minutes:00}, expected {correctHours:00}:{correctMinutes:00}");
        }

        return solved;
    }

    public void OnCheckButtonPressed()
    {
        Debug.Log($"DigitalClock: Check button pressed for {saveID}");

        if (isSolved)
        {
            Debug.Log($"DigitalClock: Already solved!");
            return;
        }

        if (requiredObject != null && !requiredObject.activeSelf)
        {
            Debug.Log($"DigitalClock: Required object {requiredObject.name} is not active");
            if (GameManager.Instance != null)
                GameManager.Instance.PlayWrongSound();
            return;
        }

        // ✅ ВЫЗЫВАЕМ ПРОВЕРКУ — РЕГИСТРАЦИЯ БУДЕТ В BaseClock
        CheckAndSolve();
    }

    public override void ApplySolvedState()
    {
        if (!isSolved) return;

        Debug.Log($"DigitalClock {saveID}: Applying solved state - setting to correct time {correctHours:00}:{correctMinutes:00}");

        hours = correctHours;
        minutes = correctMinutes;

        UpdateDisplay();
        UpdateAnglesFromTime();

        enabled = false;

        Debug.Log($"DigitalClock {saveID}: Applied correct time - {hours:00}:{minutes:00}");
    }

    public void SetTime(int newHours, int newMinutes)
    {
        hours = newHours;
        minutes = newMinutes;
        UpdateDisplay();
        UpdateAnglesFromTime();
    }
}