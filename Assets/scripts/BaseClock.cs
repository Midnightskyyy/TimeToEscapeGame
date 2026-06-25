using UnityEngine;

public abstract class BaseClock : MonoBehaviour
{
    [Header("Основные настройки")]
    public string saveID;
    public bool isSolved = false;
    public GameObject requiredObject;
    [Header("Уведомление")]
    [TextArea(2, 4)]
    public string notificationMessage = "Часы решены!";

    [Header("Настройки поворота")]
    public float minuteStepAngle = -30f;
    public float hourStepAngle = -30f;
    public float hourTriggerAngle = -60f;

    [Header("Ссылки на стрелки")]
    public Transform minuteHand;
    public Transform hourHand;

    [Header("Правильное время")]
    public float correctMinuteAngle = 0f;
    public float correctHourAngle = 0f;

    public float currentMinuteAngle = 0f;
    public float currentHourAngle = 0f;

    public virtual void TryIncrement()
    {
        if (GameManager.Instance != null && GameManager.Instance.isPaused) return;
        if (isSolved)
        {
            Debug.Log($"Clock {saveID} already solved");
            return;
        }
        if (requiredObject != null && !requiredObject.activeInHierarchy)
        {
            Debug.Log($"Clock {saveID} requires {requiredObject.name} to be active");
            return;
        }

        IncrementTime();

        // ❌ УБИРАЕМ АВТОМАТИЧЕСКУЮ ПРОВЕРКУ ЗДЕСЬ
        // CheckSolution(); // <-- УДАЛИТЬ ЭТУ СТРОКУ

        if (GameManager.Instance != null)
            GameManager.Instance.SaveGame();
    }

    public abstract void IncrementTime();

    // 👇 ЭТОТ МЕТОД ВЫЗЫВАЕТСЯ ИЗ EventSystem И ДОЛЖЕН ПРОВЕРЯТЬ ТОЛЬКО ПО КНОПКЕ
    public void CheckAndSolve()
    {
        if (isSolved)
        {
            Debug.Log($"Clock {saveID} already solved");
            return;
        }

        if (GameManager.Instance == null) return;
        if (GameManager.Instance.isPaused) return;

        if (CheckSolution())
        {
            isSolved = true;
            GameManager.Instance.clocksSolved++;

            ClockCounter counter = FindObjectOfType<ClockCounter>();
            if (counter != null) counter.UpdateCounter(GameManager.Instance.clocksSolved);

            // 👇 ДОБАВЛЯЕМ ПОКАЗ УВЕДОМЛЕНИЯ
            if (!string.IsNullOrEmpty(notificationMessage))
            {
                GameManager.Instance.ShowNotification(notificationMessage);
            }

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayCorrectClock();
            else
                GameManager.Instance.PlayCorrectSound();

            GameManager.Instance.SaveGame();

            Debug.Log($"Clock {saveID} solved! Total: {GameManager.Instance.clocksSolved}/{GameManager.Instance.totalClocks}");

            if (GameManager.Instance.clocksSolved >= GameManager.Instance.totalClocks)
            {
                ExitDoor door = FindObjectOfType<ExitDoor>();
                if (door != null) door.CheckAllClocksSolved();
            }
        }
        else
        {
            Debug.Log($"Clock {saveID} wrong solution");

            if (FailTracker.Instance != null)
                FailTracker.Instance.RegisterWrongTimeAttempt();
        }
    }
    public abstract bool CheckSolution();

    public void SetAnglesFromSave(float minuteAng, float hourAng)
    {
        currentMinuteAngle = minuteAng;
        currentHourAngle = hourAng;

        if (minuteHand != null)
            minuteHand.localRotation = Quaternion.Euler(0, 0, currentMinuteAngle);
        if (hourHand != null)
            hourHand.localRotation = Quaternion.Euler(0, 0, currentHourAngle);

        Debug.Log($"Clock {saveID} restored: minute={currentMinuteAngle}, hour={currentHourAngle}");
    }

    public virtual void ApplySolvedState()
    {
        // По умолчанию ничего не делаем
    }
}