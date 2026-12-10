using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance;

    private Dictionary<string, Dictionary<string, string>> _languageData;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadLanguageData();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadLanguageData()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("Languages");

        if (jsonFile == null)
        {
            Debug.LogError("Languages.json not found in Resources!");
            return;
        }

        _languageData = JsonUtility.FromJson<Dictionary<string, Dictionary<string, string>>>(jsonFile.text);
    }

    public string GetText(string key, string language = "en")
    {
        if (_languageData != null && _languageData.ContainsKey(language))
        {
            if (_languageData[language].ContainsKey(key))
            {
                return _languageData[language][key];
            }
            else
            {
                Debug.LogWarning($"Key '{key}' not found in language '{language}'");
            }
        }
        else
        {
            Debug.LogWarning($"Language '{language}' not found!");
        }

        return "[" + key + "]"; // Возвращает ключ, если перевод не найден
    }
}