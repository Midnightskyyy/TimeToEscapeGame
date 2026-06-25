using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioSource sfxSource;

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

    public void PlayWrong()
    {
        if (GameManager.Instance != null && GameManager.Instance.wrongActionClip != null)
        {
            GameManager.Instance.sfxSource.PlayOneShot(GameManager.Instance.wrongActionClip);
        }
    }

    public void PlayCorrectClock()
    {
        if (GameManager.Instance != null && GameManager.Instance.correctClockClip != null)
        {
            GameManager.Instance.sfxSource.PlayOneShot(GameManager.Instance.correctClockClip);
        }
    }

    // ДОБАВЬТЕ ЭТОТ МЕТОД
    public void PlayCorrect()
    {
        PlayCorrectClock(); // Просто вызываем существующий метод
    }
}