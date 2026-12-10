using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Music Audio Sources (assign in inspector)")]
    [SerializeField] private AudioSource[] musicSources;

    [Header("Volume Settings")]
    [SerializeField][Range(0f, 1f)] private float defaultMusicVolume = 0.5f;
    [SerializeField][Range(0f, 1f)] private float defaultSfxVolume = 0.5f;

    [Header("UI Sliders (Optional)")]
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    private List<AudioSource> sfxSources = new List<AudioSource>();
    private float _currentMusicVolume;
    private float _currentSfxVolume;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Автоматически собираем все AudioSource, не отмеченные как музыкальные
        CollectSFXSources();

        LoadVolumes();
        ApplyVolumes();

        // Привязываем слайдеры, если они назначены
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = _currentMusicVolume;
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }
        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = _currentSfxVolume;
            sfxVolumeSlider.onValueChanged.AddListener(SetSfxVolume);
        }
    }

    private void CollectSFXSources()
    {
        AudioSource[] allSources = FindObjectsOfType<AudioSource>();
        sfxSources.Clear();

        HashSet<AudioSource> musicSet = new HashSet<AudioSource>(musicSources ?? new AudioSource[0]);

        foreach (var source in allSources)
        {
            if (!musicSet.Contains(source))
            {
                sfxSources.Add(source);
            }
        }
    }

    private void LoadVolumes()
    {
        _currentMusicVolume = PlayerPrefs.GetFloat("MusicVolume", defaultMusicVolume);
        _currentSfxVolume = PlayerPrefs.GetFloat("SfxVolume", defaultSfxVolume);
    }

    private void ApplyVolumes()
    {
        SetMusicVolume(_currentMusicVolume);
        SetSfxVolume(_currentSfxVolume);
    }

    public void SetMusicVolume(float volume)
    {
        _currentMusicVolume = Mathf.Clamp(volume, 0f, 1f);
        if (musicSources != null)
        {
            foreach (var source in musicSources)
            {
                if (source != null)
                    source.volume = _currentMusicVolume;
            }
        }
        PlayerPrefs.SetFloat("MusicVolume", _currentMusicVolume);
    }

    public void SetSfxVolume(float volume)
    {
        _currentSfxVolume = Mathf.Clamp(volume, 0f, 1f);
        foreach (var source in sfxSources)
        {
            if (source != null)
                source.volume = _currentSfxVolume;
        }
        PlayerPrefs.SetFloat("SfxVolume", _currentSfxVolume);
    }

    // Примеры методов воспроизведения (можно расширить под свои нужды)
    public void PlayMusic(AudioClip clip, int sourceIndex = 0)
    {
        if (musicSources == null || musicSources.Length == 0) return;
        if (sourceIndex < 0 || sourceIndex >= musicSources.Length) return;

        var source = musicSources[sourceIndex];
        if (source.clip == clip && source.isPlaying) return;
        source.clip = clip;
        source.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSources.Count == 0) return;
        // Используем первый попавшийся источник для проигрывания через PlayOneShot
        sfxSources[0].PlayOneShot(clip);
    }

    public float GetMusicVolume() => _currentMusicVolume;
    public float GetSfxVolume() => _currentSfxVolume;

    private void OnDestroy()
    {
        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.RemoveListener(SetSfxVolume);

        if (Instance == this)
            Instance = null;
    }
}