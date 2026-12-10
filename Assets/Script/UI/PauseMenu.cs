using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[System.Serializable]
public class PauseMenuLocalizedStrings
{
    public string languageCode = "ru";
    public string resumeText = "Играть";
    public string settingsText = "Настройки";
    public string exitText = "Выйти";
}

public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;
    public GameObject pauseMenuUI;
    public GameObject blurEffect;

    public GameObject PanelSettings;

    // Кнопки (текстовые поля)
    public Text resume;
    public Text settings;
    public Text exit;
    public Text resume2;
    public Text settings2;
    public Text exit2;

    [Header("Локализация")]
    public List<PauseMenuLocalizedStrings> localizedStrings = new List<PauseMenuLocalizedStrings>();

    void Start()
    {
        // Применяем локализацию при старте
        UpdateButtonTexts();

        // Подписка на смену языка
        LanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UpdateButtonTexts();
            if (GameIsPaused)
                Resume();
            else
                Pause();
        }
        resume2.text = resume.text;
        settings2.text = settings.text;
        exit2.text = exit.text;
    }

    private void OnLanguageChanged()
    {
        UpdateButtonTexts();
    }

    private void UpdateButtonTexts()
    {
        PauseMenuLocalizedStrings loc = GetLocalization();

        if (resume != null) resume.text = loc.resumeText;
        if (settings != null) settings.text = loc.settingsText;
        if (exit != null) exit.text = loc.exitText;
    }

    private PauseMenuLocalizedStrings GetLocalization()
    {
        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang)
                return loc;
        }

        // Ищем русский как запасной
        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == "ru" || loc.languageCode == LanguageManager.DefaultLanguage)
                return loc;
        }

        // Если список пуст, возвращаем русские значения по умолчанию
        return new PauseMenuLocalizedStrings();
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        PanelSettings.SetActive(false);
        //blurEffect.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;
    }

    void Pause()
    {
        if (GameIsPaused) return;
        if (Time.timeScale <= 0f) return;
        pauseMenuUI.SetActive(true);
        //blurEffect.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && !GameIsPaused)
        {
            Pause();
        }
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("0Меню");
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}