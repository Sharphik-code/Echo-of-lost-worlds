using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class UpgradeWindowLocalizedStrings
{
    public string languageCode = "ru";
    public string bonePointsLabel = "Костяных очков";
    public string upgradeArmsButtonText = "Улучшить руки";
    public string upgradeLegsButtonText = "Улучшить ноги";
    public string closeButtonText = "Закрыть";
    public string notEnoughPointsError = "Недостаточно костяных очков!";
    public string upgradeSuccessMessage = "Улучшение применено!";
}

public class UpgradeWindowUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject upgradeWindow;
    [SerializeField] private Text bonePointsText;
    [SerializeField] private Button upgradeArmsButton;
    [SerializeField] private Button upgradeLegsButton;
    [SerializeField] private Button closeButton;

    [Header("Тексты кнопок (русский, запасной)")]
    [SerializeField] private Text armsButtonText;
    [SerializeField] private Text legsButtonText;
    [SerializeField] private Text closeButtonTextUI;

    [Header("Настройки локализации")]
    [SerializeField] private List<UpgradeWindowLocalizedStrings> localizedStrings = new List<UpgradeWindowLocalizedStrings>();

    [Header("Settings")]
    [SerializeField] private KeyCode toggleKey = KeyCode.Q;

    public TopDownCharacterController TDCC;
    public UndertaleStyleSwordAttack USSA;

    // Системы
    private SkeletonUpgradeSystem upgradeSystem;
    private PlayerExperience playerExp;

    // Для проверки состояния окна
    public bool IsWindowActive => upgradeWindow.activeSelf;

    public GameObject podskaz;

    private void Start()
    {
        // Находим системы
        upgradeSystem = FindObjectOfType<SkeletonUpgradeSystem>();
        playerExp = FindObjectOfType<PlayerExperience>();

        // Назначаем обработчики кнопок
        upgradeArmsButton.onClick.AddListener(UpgradeArms);
        upgradeLegsButton.onClick.AddListener(UpgradeLegs);
        closeButton.onClick.AddListener(ToggleWindow);

        // Закрываем окно при старте
        upgradeWindow.SetActive(false);

        // Подписка на смену языка
        LanguageManager.OnLanguageChanged += OnLanguageChanged;

        // Применяем локализацию
        UpdateAllTexts();
    }

    private void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        UpdateAllTexts();

        // Если окно открыто, обновляем UI
        if (IsWindowActive)
        {
            UpdateUI();
        }
    }

    private UpgradeWindowLocalizedStrings GetLocalization()
    {
        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang)
                return loc;
        }

        // Ищем русский
        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == "ru" || loc.languageCode == LanguageManager.DefaultLanguage)
                return loc;
        }

        return new UpgradeWindowLocalizedStrings();
    }

    private void UpdateAllTexts()
    {
        UpgradeWindowLocalizedStrings loc = GetLocalization();

        // Обновляем текст на кнопках
        if (armsButtonText != null)
            armsButtonText.text = loc.upgradeArmsButtonText;

        if (legsButtonText != null)
            legsButtonText.text = loc.upgradeLegsButtonText;

        if (closeButtonTextUI != null)
            closeButtonTextUI.text = loc.closeButtonText;

        // Обновляем текст костяных очков, если окно открыто
        if (IsWindowActive)
        {
            UpdateUI();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleWindow();
        }
    }

    public void ToggleWindow()
    {
        if (podskaz != null)
            podskaz.SetActive(false);

        bool newState = !upgradeWindow.activeSelf;

        if (newState && (PauseMenu.GameIsPaused || Time.timeScale <= 0f))
            return;

        upgradeWindow.SetActive(newState);

        // Ставим игру на паузу если окно открыто
        Time.timeScale = newState ? 0f : 1f;

        // Обновляем UI если окно открывается
        if (newState)
        {
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        if (playerExp != null && bonePointsText != null)
        {
            UpgradeWindowLocalizedStrings loc = GetLocalization();
            bonePointsText.text = $"{loc.bonePointsLabel}: {playerExp.BonePoints}";
        }
    }

    private void UpgradeArms()
    {
        if (upgradeSystem != null && upgradeSystem.UpgradeArm())
        {
            UpdateUI();
            PlayUpgradeEffect(upgradeArmsButton.transform);
            USSA.UpArms();
            TDCC.DownSpeed();
        }
        else
        {
            PlayErrorEffect();
        }
    }

    private void UpgradeLegs()
    {
        if (upgradeSystem != null && upgradeSystem.UpgradeLeg())
        {
            UpdateUI();
            TDCC.UpSpeed();
            USSA.DownArms();
        }
        else
        {
            PlayErrorEffect();
        }
    }

    private void PlayUpgradeEffect(Transform parent)
    {
        UpgradeWindowLocalizedStrings loc = GetLocalization();
        Debug.Log(loc.upgradeSuccessMessage);
    }

    private void PlayErrorEffect()
    {
        UpgradeWindowLocalizedStrings loc = GetLocalization();
        Debug.Log(loc.notEnoughPointsError);
    }
}