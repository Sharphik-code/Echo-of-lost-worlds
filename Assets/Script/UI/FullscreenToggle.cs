using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class FullscreenToggle : MonoBehaviour
{
    private Button button;
    private Text buttonText; // Если используете TextMeshPro, замените на TMP_Text

    [Header("Тексты кнопки (запасные, русский)")]
    public string fullscreenModeText = "<ОКОННЫЙ РЕЖИМ>";
    public string windowedModeText = "<ПОЛНЫЙ ЭКРАН>";

    [Header("Переводы для состояния «Полный экран»")]
    public List<LanguageTextPair> fullscreenTranslations = new List<LanguageTextPair>();

    [Header("Переводы для состояния «Оконный режим»")]
    public List<LanguageTextPair> windowedTranslations = new List<LanguageTextPair>();

    void Start()
    {
        button = GetComponent<Button>();
        buttonText = GetComponentInChildren<Text>();

        // Восстанавливаем сохранённую настройку
        if (PlayerPrefs.HasKey("Fullscreen"))
        {
            bool savedFullscreen = PlayerPrefs.GetInt("Fullscreen") == 1;
            Screen.fullScreen = savedFullscreen;
        }

        UpdateButtonText();

        // Подписываемся на смену языка
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
        LanguageManager.OnLanguageChanged += OnLanguageChanged;

        button.onClick.AddListener(ToggleFullscreen);
    }

    void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    void ToggleFullscreen()
    {
        bool newFullscreen = !Screen.fullScreen;
        Screen.fullScreen = newFullscreen;
        PlayerPrefs.SetInt("Fullscreen", newFullscreen ? 1 : 0);
        PlayerPrefs.Save();
        UpdateButtonText();
    }

    void UpdateButtonText()
    {
        if (buttonText == null) return;

        if (Screen.fullScreen)
            buttonText.text = GetLocalizedText(fullscreenTranslations, fullscreenModeText);
        else
            buttonText.text = GetLocalizedText(windowedTranslations, windowedModeText);
    }

    private string GetLocalizedText(List<LanguageTextPair> translations, string fallback)
    {
        // Если LanguageManager ещё не загружен, используем fallback
        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var pair in translations)
        {
            if (pair.languageCode == currentLang)
                return pair.text;
        }

        // Перевод не найден
        bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
        if (isDefault)
            return fallback;

        // Для других языков — добавляем пометку
        string baseText = fallback;
        foreach (var pair in translations)
        {
            if (pair.languageCode == LanguageManager.DefaultLanguage || pair.languageCode == "ru")
            {
                baseText = pair.text;
                break;
            }
        }
        return baseText;
    }

    private void OnLanguageChanged()
    {
        UpdateButtonText();
    }
}