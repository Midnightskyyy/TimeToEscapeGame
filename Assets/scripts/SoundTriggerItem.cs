using UnityEngine;
using System.Collections;

public class SoundTriggerItem : MonoBehaviour
{
    [Header("Условие активации")]
    [SerializeField] private GameObject requiredObject; // Объект, который должен быть активен

    [Header("Настройки звука")]
    [SerializeField] private AudioClip soundClip;
    [SerializeField][Range(0f, 1f)] private float volume = 1f;

    [Header("Настройки воспроизведения")]
    [SerializeField] private bool playOnStart = false;

    private bool isPlaying = false;
    private Coroutine playCoroutine;

    void Start()
    {
        // Если нужно включить при старте
        if (playOnStart && requiredObject != null && requiredObject.activeSelf)
        {
            TryPlaySound();
        }
    }

    void OnMouseDown()
    {
        TryPlaySound();
    }

    public void TryPlaySound()
    {
        // Проверяем, активен ли требуемый объект
        if (requiredObject != null && !requiredObject.activeSelf)
        {
            Debug.Log($"SoundTriggerItem: Required object {requiredObject.name} is not active!");
            return;
        }

        // Проверяем, не играет ли уже звук
        if (isPlaying)
        {
            Debug.Log("SoundTriggerItem: Sound is already playing, waiting...");
            return;
        }

        // Проверяем наличие аудиоклипа
        if (soundClip == null)
        {
            Debug.LogError("SoundTriggerItem: No sound clip assigned!");
            return;
        }

        // Проверяем наличие AudioManager
        if (AudioManager.Instance == null)
        {
            Debug.LogError("SoundTriggerItem: AudioManager.Instance is null!");
            return;
        }

        // Запускаем воспроизведение
        if (playCoroutine != null)
            StopCoroutine(playCoroutine);

        playCoroutine = StartCoroutine(PlaySoundRoutine());
    }

    private IEnumerator PlaySoundRoutine()
    {
        isPlaying = true;
        Debug.Log($"SoundTriggerItem: Playing sound {soundClip.name} via AudioManager");

        // Используем AudioManager для воспроизведения
        if (AudioManager.Instance != null && AudioManager.Instance.sfxSource != null)
        {
            float originalVolume = AudioManager.Instance.sfxSource.volume;
            AudioManager.Instance.sfxSource.volume = volume;
            AudioManager.Instance.sfxSource.PlayOneShot(soundClip);
            AudioManager.Instance.sfxSource.volume = originalVolume;
        }
        else
        {
            Debug.LogError("SoundTriggerItem: AudioManager or sfxSource is null!");
            isPlaying = false;
            yield break;
        }

        // Ждём окончания воспроизведения
        yield return new WaitForSeconds(soundClip.length);

        isPlaying = false;
        playCoroutine = null;

        Debug.Log($"SoundTriggerItem: Sound {soundClip.name} finished playing");
    }

    // Проверяем, играет ли звук
    public bool IsPlaying()
    {
        return isPlaying;
    }

    // Останавливаем воспроизведение (если нужно)
    public void StopSound()
    {
        if (playCoroutine != null)
        {
            StopCoroutine(playCoroutine);
            playCoroutine = null;
        }

        isPlaying = false;

        if (AudioManager.Instance != null && AudioManager.Instance.sfxSource != null)
        {
            AudioManager.Instance.sfxSource.Stop();
        }

        Debug.Log($"SoundTriggerItem: Sound stopped manually");
    }
}