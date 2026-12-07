
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingsController : MonoBehaviour
{
    [Header("Audio Mixer")]
    public AudioMixer audioMixer;

    [Header("Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Settings Panel")]
    public GameObject settingsPanel;

    private const string MUSIC_KEY = "MusicVolume";
    private const string SFX_KEY = "SFXVolume";

    private float savedMusicVolume;
    private float savedSFXVolume;
    private float temporaryMusicVolume;
    private float temporarySFXVolume;

    void Start()
    {
        savedMusicVolume = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        savedSFXVolume = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        temporaryMusicVolume = savedMusicVolume;
        temporarySFXVolume = savedSFXVolume;

        musicSlider.SetValueWithoutNotify(savedMusicVolume);
        sfxSlider.SetValueWithoutNotify(savedSFXVolume);

        ApplyVolume("MusicVolume", savedMusicVolume);
        ApplyVolume("SFXVolume", savedSFXVolume);
    }

    public void ChangeSFXVolume(float value)
{
    Debug.Log("NILAI SLIDER SFX: " + value);

    temporarySFXVolume = value;
    ApplyVolume("SFXVolume", value);
}

    public void ChangeMusicVolume(float value)
    {
        temporaryMusicVolume = value;
        ApplyVolume("MusicVolume", value);
    }
    public void ApplySettings()
    {
        savedMusicVolume = temporaryMusicVolume;
        savedSFXVolume = temporarySFXVolume;

        PlayerPrefs.SetFloat(MUSIC_KEY, savedMusicVolume);
        PlayerPrefs.SetFloat(SFX_KEY, savedSFXVolume);
        PlayerPrefs.Save();

        settingsPanel.SetActive(false);
    }

    public void CancelSettings()
    {
        temporaryMusicVolume = savedMusicVolume;
        temporarySFXVolume = savedSFXVolume;

        musicSlider.SetValueWithoutNotify(savedMusicVolume);
        sfxSlider.SetValueWithoutNotify(savedSFXVolume);

        ApplyVolume("MusicVolume", savedMusicVolume);
        ApplyVolume("SFXVolume", savedSFXVolume);

        settingsPanel.SetActive(false);
    }

    void ApplyVolume(string parameter, float value)
{
    Debug.Log("PARAMETER: " + parameter + " | NILAI SLIDER: " + value);

    float decibels = value <= 0.0001f
        ? -80f
        : Mathf.Log10(value) * 20f;

    bool success = audioMixer.SetFloat(parameter, decibels);

    Debug.Log("HASIL DB: " + decibels + " | BERHASIL: " + success);
}
}
