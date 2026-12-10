using UnityEngine;
using System.Collections.Generic;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance { get; private set; }

    [Header("Supported Languages")]
    public string[] supportedLanguages = { "ru", "en" };

    [Header("Default Language")]
    public string defaultLanguage = "ru";

    public static string CurrentLanguage { get; private set; } = "ru";
    public static string DefaultLanguage { get; private set; } = "ru";

    public static event System.Action OnLanguageChanged;

    private const string LanguagePrefKey = "SelectedLanguage";

    private void Awake()
    {
        // Стандартный синглтон без DontDestroyOnLoad
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // DontDestroyOnLoad НЕ используется – объект будет уничтожен при смене сцены

        DefaultLanguage = defaultLanguage;
        LoadLanguage();
    }

    private void LoadLanguage()
    {
        string savedLang = defaultLanguage;

        if (PlayerPrefs.HasKey(LanguagePrefKey))
        {
            string saved = PlayerPrefs.GetString(LanguagePrefKey);
            if (IsLanguageSupported(saved))
                savedLang = saved;
        }
        else
        {
            PlayerPrefs.SetString(LanguagePrefKey, defaultLanguage);
            PlayerPrefs.Save();
        }

        SetLanguageInternal(savedLang);
    }

    public void SetLanguage(string languageCode)
    {
        if (!IsLanguageSupported(languageCode))
        {
            Debug.LogWarning($"Language '{languageCode}' is not supported.");
            return;
        }

        if (CurrentLanguage == languageCode)
            return;

        SetLanguageInternal(languageCode);
    }

    private void SetLanguageInternal(string languageCode)
    {
        CurrentLanguage = languageCode;
        PlayerPrefs.SetString(LanguagePrefKey, languageCode);
        PlayerPrefs.Save();

        OnLanguageChanged?.Invoke();
    }

    public bool IsLanguageSupported(string code)
    {
        foreach (string lang in supportedLanguages)
            if (lang == code) return true;
        return false;
    }

    // Для uGUI Dropdown
    public void SetupDropdown(UnityEngine.UI.Dropdown dropdown)
    {
        if (dropdown == null) return;
        dropdown.ClearOptions();
        List<UnityEngine.UI.Dropdown.OptionData> options = new List<UnityEngine.UI.Dropdown.OptionData>();
        int selectedIndex = 0;
        for (int i = 0; i < supportedLanguages.Length; i++)
        {
            string code = supportedLanguages[i];
            options.Add(new UnityEngine.UI.Dropdown.OptionData(code.ToUpper()));
            if (code == CurrentLanguage) selectedIndex = i;
        }
        dropdown.options = options;
        dropdown.value = selectedIndex;
        dropdown.RefreshShownValue();
        dropdown.onValueChanged.RemoveAllListeners();
        dropdown.onValueChanged.AddListener(index =>
        {
            if (index >= 0 && index < supportedLanguages.Length)
                SetLanguage(supportedLanguages[index]);
        });
    }

    // Для TextMeshPro TMP_Dropdown
    public void SetupDropdown(TMPro.TMP_Dropdown dropdown)
    {
        if (dropdown == null) return;
        dropdown.ClearOptions();
        List<TMPro.TMP_Dropdown.OptionData> options = new List<TMPro.TMP_Dropdown.OptionData>();
        int selectedIndex = 0;
        for (int i = 0; i < supportedLanguages.Length; i++)
        {
            string code = supportedLanguages[i];
            options.Add(new TMPro.TMP_Dropdown.OptionData(code.ToUpper()));
            if (code == CurrentLanguage) selectedIndex = i;
        }
        dropdown.options = options;
        dropdown.value = selectedIndex;
        dropdown.RefreshShownValue();
        dropdown.onValueChanged.RemoveAllListeners();
        dropdown.onValueChanged.AddListener(index =>
        {
            if (index >= 0 && index < supportedLanguages.Length)
                SetLanguage(supportedLanguages[index]);
        });
    }
}