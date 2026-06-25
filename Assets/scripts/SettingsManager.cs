using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;


    void Start()
    {
        // Загружаем сохранённые значения (по умолчанию 0.5 = 50%)
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 0.5f);

        // Настраиваем Music Slider
        if (musicSlider != null)
        {
            musicSlider.value = musicVol;
            musicSlider.onValueChanged.AddListener(OnMusicChange);
        }

        // Настраиваем SFX Slider
        if (sfxSlider != null)
        {
            sfxSlider.value = sfxVol;
            sfxSlider.onValueChanged.AddListener(OnSFXChange);
        }

        // Применяем громкость сразу
        ApplyMusicVolume(musicVol);
        ApplySFXVolume(sfxVol);

    }

    // Вызывается когда двигаем Music Slider
    void OnMusicChange(float value)
    {
        // Сохраняем значение
        PlayerPrefs.SetFloat("MusicVolume", value);
        PlayerPrefs.Save();

        // Применяем громкость
        ApplyMusicVolume(value);

    }

    // Вызывается когда двигаем SFX Slider
    void OnSFXChange(float value)
    {
        // Сохраняем значение
        PlayerPrefs.SetFloat("SFXVolume", value);
        PlayerPrefs.Save();

        // Применяем громкость
        ApplySFXVolume(value);

    }

    // Применяет громкость музыки
    void ApplyMusicVolume(float volume)
    {
        if (GameManager.Instance != null && GameManager.Instance.musicSource != null)
        {
            GameManager.Instance.musicSource.volume = volume;
            Debug.Log("Music volume set to: " + volume);
        }
    }

    // Применяет громкость звуков
    void ApplySFXVolume(float volume)
    {
        if (GameManager.Instance != null && GameManager.Instance.sfxSource != null)
        {
            GameManager.Instance.sfxSource.volume = volume;
            Debug.Log("SFX volume set to: " + volume);
        }
    }
}