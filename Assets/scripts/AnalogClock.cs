using UnityEngine;

public class AnalogClock : BaseClock
{
    private float lastMinuteAngle = 0f;

    void Start()
    {
        lastMinuteAngle = currentMinuteAngle;

        if (isSolved)
        {
            ApplySolvedState();
        }
    }

    public override void TryIncrement()
    {
        if (isSolved)
        {
            Debug.Log($"AnalogClock {saveID}: Already solved!");
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.isPaused) return;

        if (requiredObject != null && !requiredObject.activeInHierarchy)
        {
            Debug.Log($"AnalogClock {saveID}: Required object {requiredObject.name} is not active");
            return;
        }

        // ❌ УДАЛЯЕМ ПРОВЕРКУ CanIncrementClock()
        // InteractableItem parentItem = GetComponent<InteractableItem>();
        // if (parentItem != null && !parentItem.CanIncrementClock())
        // {
        //     Debug.Log($"⏰ Clock repeat not active - ignoring TryIncrement on {saveID}");
        //     return;
        // }

        IncrementTime();

        if (GameManager.Instance != null)
            GameManager.Instance.SaveGame();
    }

    public override void IncrementTime()
    {
        float oldMinuteAngle = currentMinuteAngle;

        currentMinuteAngle += minuteStepAngle;

        bool shouldMoveHour = false;

        if (minuteStepAngle < 0)
        {
            if (currentMinuteAngle <= hourTriggerAngle && oldMinuteAngle > hourTriggerAngle)
            {
                shouldMoveHour = true;
            }
            if (oldMinuteAngle < 0 && currentMinuteAngle >= 0)
            {
                shouldMoveHour = true;
            }
        }
        else if (minuteStepAngle > 0)
        {
            if (currentMinuteAngle >= hourTriggerAngle && oldMinuteAngle < hourTriggerAngle)
            {
                shouldMoveHour = true;
            }
            if (oldMinuteAngle > 0 && currentMinuteAngle <= 0)
            {
                shouldMoveHour = true;
            }
        }

        if (shouldMoveHour)
        {
            currentHourAngle += hourStepAngle;
            Debug.Log($"Hour hand moved! Now hour={currentHourAngle}°");
        }

        if (currentMinuteAngle <= -360f)
        {
            currentMinuteAngle += 360f;
            Debug.Log($"Minute normalized: +360°, now {currentMinuteAngle}°");
        }

        if (currentHourAngle <= -360f)
        {
            currentHourAngle += 360f;
            Debug.Log($"Hour normalized: +360°, now {currentHourAngle}°");
        }

        if (minuteHand != null)
            minuteHand.localRotation = Quaternion.Euler(0, 0, currentMinuteAngle);
        if (hourHand != null)
            hourHand.localRotation = Quaternion.Euler(0, 0, currentHourAngle);

        lastMinuteAngle = currentMinuteAngle;

        Debug.Log($"Minute: {currentMinuteAngle:F1}°, Hour: {currentHourAngle:F1}°");
    }

    public override bool CheckSolution()
    {
        bool minuteMatch = Mathf.Abs(currentMinuteAngle - correctMinuteAngle) < 0.1f;
        bool hourMatch = Mathf.Abs(currentHourAngle - correctHourAngle) < 0.1f;

        Debug.Log($"currentMinuteAngle = {currentMinuteAngle:F1}°, correctMinuteAngle = {correctMinuteAngle:F1}°, match = {minuteMatch}");
        Debug.Log($"currentHourAngle = {currentHourAngle:F1}°, correctHourAngle = {correctHourAngle:F1}°, match = {hourMatch}");

        return minuteMatch && hourMatch;
    }

    public void OnCheckButtonPressed()
    {
        Debug.Log($"AnalogClock: Check button pressed for {saveID}");

        if (isSolved)
        {
            Debug.Log($"AnalogClock: Already solved!");
            return;
        }

        if (requiredObject != null && !requiredObject.activeSelf)
        {
            Debug.Log($"AnalogClock: Required object {requiredObject.name} is not active");
            if (GameManager.Instance != null)
                GameManager.Instance.PlayWrongSound();
            return;
        }

        CheckAndSolve();
    }

    public override void ApplySolvedState()
    {
        if (!isSolved) return;

        Debug.Log($"AnalogClock {saveID}: Applying solved state - setting to correct angles");

        currentMinuteAngle = correctMinuteAngle;
        currentHourAngle = correctHourAngle;

        if (minuteHand != null)
            minuteHand.localRotation = Quaternion.Euler(0, 0, currentMinuteAngle);
        if (hourHand != null)
            hourHand.localRotation = Quaternion.Euler(0, 0, currentHourAngle);

        lastMinuteAngle = currentMinuteAngle;

        Debug.Log($"AnalogClock {saveID}: Applied correct angles - minute={currentMinuteAngle}, hour={currentHourAngle}");
    }
}