using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class TextLocalizationEntry
{
    [Tooltip("Исходный текст (например, русский), который нужно заменить")]
    public string sourceText;

    [Tooltip("Переводы для разных языков")]
    public List<LanguageTextPair> translations = new List<LanguageTextPair>();
}

public class TextLocalizerByContent : MonoBehaviour
{
    [Header("Список ключевых текстов и их переводов")]
    public List<TextLocalizationEntry> entries = new List<TextLocalizationEntry>();

    private Text uiText;

    private void Awake()
    {
        uiText = GetComponent<Text>();
    }

    private void OnEnable()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
        LanguageManager.OnLanguageChanged += OnLanguageChanged;

        // Применяем перевод сразу (если текст совпадает)
        TryLocalize();
    }

    private void OnDisable()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        TryLocalize();
    }

    /// <summary>
    /// Проверяет текущий текст и, если он совпадает с одним из sourceText,
    /// заменяет его на перевод для текущего языка.
    /// Если совпадений нет — ничего не делает.
    /// </summary>
    public void TryLocalize()
    {
        if (uiText == null || entries == null || entries.Count == 0)
            return;

        string currentText = uiText.text;

        // Ищем совпадение с исходным текстом
        foreach (var entry in entries)
        {
            if (entry == null || entry.sourceText == null)
                continue;

            if (currentText == entry.sourceText)
            {
                string localized = GetLocalizedText(entry);
                if (localized != null)
                {
                    uiText.text = localized;
                }
                // Текст обновлён, выходим
                return;
            }
        }
        // Не нашли совпадений — ничего не делаем
    }

    private string GetLocalizedText(TextLocalizationEntry entry)
    {
        string currentLang = LanguageManager.CurrentLanguage;

        // Если переводов нет, возвращаем исходный текст (или с пометкой, если язык не дефолтный)
        if (entry.translations == null || entry.translations.Count == 0)
        {
            return GetFallbackText(entry.sourceText, currentLang);
        }

        // Ищем точный перевод для текущего языка
        foreach (var pair in entry.translations)
        {
            if (pair.languageCode == currentLang && !string.IsNullOrEmpty(pair.text))
                return pair.text;
        }

        // Перевода нет — возвращаем исходный с пометкой для не дефолтного языка
        return GetFallbackText(entry.sourceText, currentLang);
    }

    private string GetFallbackText(string source, string currentLang)
    {
        bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
        if (isDefault)
            return source;
        else
            return source + " (не переведено)";
    }
}