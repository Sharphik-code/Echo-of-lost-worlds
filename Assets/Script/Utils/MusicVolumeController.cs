using UnityEngine;
using UnityEngine.UI;

public class MusicVolumeController : MonoBehaviour
{
    public Slider volumeSlider; // Ссылка на слайдер в интерфейсе
    public AudioSource[] musicSources; // Массив музыкальных источников
    public string NameSave = "MusicVolume";

    void Start()
    {
        // Инициализируем массив, если он не задан в инспекторе
        if (musicSources == null || musicSources.Length == 0)
        {
            musicSources = FindObjectsOfType<AudioSource>();
        }

        LoadVolume();

        // Инициализация слайдера (берём громкость первого источника при отсутствии сохранений)
        if (musicSources.Length > 0)
        {
            volumeSlider.value = musicSources[0].volume;
        }

        // Подписываемся на изменения слайдера
        volumeSlider.onValueChanged.AddListener(HandleVolumeChanged);
    }

    // Обработчик изменений слайдера
    private void HandleVolumeChanged(float value)
    {
        // Устанавливаем новую громкость для всех источников
        foreach (AudioSource source in musicSources)
        {
            source.volume = value;
        }

        // Сохраняем значение
        PlayerPrefs.SetFloat(NameSave, value);
    }

    // Загрузка сохранённой громкости
    private void LoadVolume()
    {
        if (PlayerPrefs.HasKey(NameSave))
        {
            float savedVolume = PlayerPrefs.GetFloat(NameSave);

            // Применяем значение ко всем источникам
            foreach (AudioSource source in musicSources)
            {
                source.volume = savedVolume;
            }
            volumeSlider.value = savedVolume;
        }
    }
}