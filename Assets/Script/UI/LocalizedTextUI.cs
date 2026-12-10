using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class LanguageTextPair
{
    public string languageCode;
    [TextArea(1, 3)]
    public string text;
}

public class LocalizedTextUI : MonoBehaviour
{
    [Header("Translations")]
    public List<LanguageTextPair> translations = new List<LanguageTextPair>();

    [Header("Fallback")]
    public string fallbackText = "Текст";

    private Text uiText;

    private void Awake()
    {
        uiText = GetComponent<Text>();
    }

    private void OnEnable()
    {
        // Подписываемся на событие всегда, даже если LanguageManager ещё не создан
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
        LanguageManager.OnLanguageChanged += OnLanguageChanged;

        // Сразу применяем текущий язык (статическое поле доступно всегда)
        UpdateText();
    }

    private void OnDisable()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        UpdateText();
    }

    private void UpdateText()
    {
        if (uiText == null) return;

        string currentLang = LanguageManager.CurrentLanguage;
        uiText.text = GetLocalizedText(currentLang);
    }

    private string GetLocalizedText(string langCode)
    {
        foreach (var pair in translations)
        {
            if (pair.languageCode == langCode)
                return pair.text;
        }

        // Если перевод не найден
        bool isDefault = (langCode == LanguageManager.DefaultLanguage) || (langCode == "ru");
        if (isDefault)
        {
            // Для языка по умолчанию (русского) возвращаем запасной текст
            return fallbackText;
        }
        else
        {
            // Для остальных языков добавляем пометку
            // Пытаемся взять текст языка по умолчанию из переводов, иначе fallbackText
            string baseText = fallbackText;
            foreach (var pair in translations)
            {
                if (pair.languageCode == LanguageManager.DefaultLanguage)
                {
                    baseText = pair.text;
                    break;
                }
            }
            return baseText;
        }
    }
}