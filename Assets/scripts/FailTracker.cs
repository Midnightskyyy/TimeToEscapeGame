using UnityEngine;

public class FailTracker : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private int maxAttempts = 5;

    private int wrongAttempts = 0;
    private bool isGameOver = false;

    public static FailTracker Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        wrongAttempts = PlayerPrefs.GetInt("WrongAttempts", 0);
        UpdateUI();
    }

    // 👇 ТОЛЬКО ДЛЯ ПРОВЕРКИ ВРЕМЕНИ (нажатие на кнопку проверки)
    public void RegisterWrongTimeAttempt()
    {
        if (isGameOver) return;

        wrongAttempts++;
        PlayerPrefs.SetInt("WrongAttempts", wrongAttempts);
        PlayerPrefs.Save();

        Debug.Log($"Wrong time attempts: {wrongAttempts}/{maxAttempts}");
        UpdateUI();

        // ИГРАЕМ ЗВУК ОШИБКИ
        if (GameManager.Instance != null)
            GameManager.Instance.PlayWrongSound();

        if (wrongAttempts >= maxAttempts)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        isGameOver = true;
        Debug.Log("GAME OVER! Too many wrong time attempts!");

        if (GameManager.Instance != null)
            GameManager.Instance.Lose();
    }

    // 👇 ИЗМЕНЯЕМ С private НА public
    public void UpdateUI()
    {
        // Обновите ваш UI здесь
        Debug.Log($"Wrong attempts: {wrongAttempts}/{maxAttempts}");

        // Пример обновления текста:
        // если у вас есть Text component, раскомментируйте:
        // if (attemptsText != null)
        //     attemptsText.text = $"Ошибок: {wrongAttempts}/{maxAttempts}";
    }

    public void ResetTracker()
    {
        wrongAttempts = 0;
        isGameOver = false;
        PlayerPrefs.SetInt("WrongAttempts", 0);
        PlayerPrefs.Save();
        UpdateUI();
    }

    public int GetAttempts()
    {
        return wrongAttempts;
    }

    public int GetMaxAttempts()
    {
        return maxAttempts;
    }
}