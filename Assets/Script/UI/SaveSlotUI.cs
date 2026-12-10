using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

public class SaveSlotUI : MonoBehaviour
{
    [Header("Настройки слота")]
    [SerializeField] private int slotNumber = 1;

    [Header("UI Элементы")]
    [SerializeField] private Text slotTitleText;
    [SerializeField] private Text infoText;
    [SerializeField] private Text timeText;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button clearButton;
    [SerializeField] private Button editNameButton;      // кнопка редактирования имени слота

    [Header("Подтверждение удаления")]
    [SerializeField] private GameObject confirmationPanel; // панель подтверждения (префаб или объект в сцене)
    [SerializeField] private Button confirmDeleteButton;
    [SerializeField] private Button cancelDeleteButton;

    [Header("Редактирование имени")]
    [SerializeField] private InputField nameInputField;    // опционально: поле для ввода имени
    [SerializeField] private GameObject nameEditPanel;     // панель для редактирования имени

    [Header("Глитч-эффект")]
    [SerializeField] private Image targetImage;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material glitchMaterial;

    [Header("Настройки новой игры")]
    [SerializeField] private string startingSceneName = "GameScene";

    private const string CUSTOM_NAME_KEY = "SlotName_{0}";

    private void Start()
    {
        if (newGameButton != null) newGameButton.onClick.AddListener(OnNewGameButton);
        if (loadButton != null) loadButton.onClick.AddListener(OnLoadButton);
        if (clearButton != null) clearButton.onClick.AddListener(OnClearButton);
        if (editNameButton != null) editNameButton.onClick.AddListener(OnEditNameButton);

        if (confirmDeleteButton != null) confirmDeleteButton.onClick.AddListener(ConfirmDelete);
        if (cancelDeleteButton != null) cancelDeleteButton.onClick.AddListener(CancelDelete);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);

        if (nameEditPanel != null) nameEditPanel.SetActive(false);
        if (nameInputField != null) nameInputField.onEndEdit.AddListener(OnNameInputEndEdit);

        UpdateDisplay();
    }

    private void OnEnable()
    {
        UpdateDisplay();
    }

    // Получить пользовательское имя слота или стандартное
    private string GetSlotDisplayName()
    {
        string customKey = string.Format(CUSTOM_NAME_KEY, slotNumber);
        if (PlayerPrefs.HasKey(customKey))
            return PlayerPrefs.GetString(customKey);
        else
            return $"Слот {slotNumber}";
    }

    // Сохранить пользовательское имя
    private void SetSlotDisplayName(string newName)
    {
        string customKey = string.Format(CUSTOM_NAME_KEY, slotNumber);
        if (string.IsNullOrWhiteSpace(newName))
        {
            // Если имя пустое, удаляем кастомное, вернёмся к стандартному
            PlayerPrefs.DeleteKey(customKey);
        }
        else
        {
            PlayerPrefs.SetString(customKey, newName);
        }
        PlayerPrefs.Save();
        UpdateDisplay();
    }

    private bool IsSlotEmpty()
    {
        string lastScene = ProgressManager.GetLastScene(slotNumber);
        return string.IsNullOrEmpty(lastScene) || lastScene == "MainMenu";
    }

    private string GetLastPlayedTime()
    {
        string key = $"LastPlayed_slot{slotNumber}";
        if (PlayerPrefs.HasKey(key))
        {
            string savedTime = PlayerPrefs.GetString(key);
            if (DateTime.TryParse(savedTime, out DateTime dt))
                return dt.ToString("dd.MM.yyyy HH:mm");
            return savedTime;
        }
        return "никогда";
    }

    public void UpdateDisplay()
    {
        if (slotTitleText != null)
            slotTitleText.text = GetSlotDisplayName();

        bool slotEmpty = IsSlotEmpty();

        if (infoText != null)
        {
            if (slotEmpty)
                infoText.text = "";
            else
            {
                string lastScene = ProgressManager.GetLastScene(slotNumber);
                int money = PlayerPrefs.GetInt($"money_slot{slotNumber}", 0);
                int money2 = PlayerPrefs.GetInt($"money2_slot{slotNumber}", 0);
                float particles = PlayerPrefs.GetFloat($"PlayerParticles_{slotNumber}", 0f);
                int regen = PlayerPrefs.GetInt($"RegenLevel_{slotNumber}", 0);
                int strength = PlayerPrefs.GetInt($"StrengthLevel_{slotNumber}", 0);
                int agility = PlayerPrefs.GetInt($"AgilityLevel_{slotNumber}", 0);
                int endurance = PlayerPrefs.GetInt($"EnduranceLevel_{slotNumber}", 0);

                infoText.text = $"Сцена: {lastScene}\n" +
                                $"Монеты: {money} / {money2}\n" +
                                $"Частицы: {particles}\n" +
                                $"Реген: {regen}  Сила: {strength}  Ловк: {agility}  Вынос: {endurance}";
            }
        }

        if (timeText != null)
        {
            timeText.text = slotEmpty ? "" : "Последнее сохранение: " + GetLastPlayedTime();
        }

        if (newGameButton != null) newGameButton.gameObject.SetActive(slotEmpty);
        if (loadButton != null) loadButton.gameObject.SetActive(!slotEmpty);
        if (clearButton != null) clearButton.gameObject.SetActive(!slotEmpty);

        if (targetImage != null)
        {
            targetImage.material = slotEmpty ? glitchMaterial : normalMaterial;
        }
    }

    // Кнопка "Начать новую игру"
    private void OnNewGameButton()
    {
        SaveManager.SetCurrentSlot(slotNumber);
        SaveManager.Instance.DeleteSlot(slotNumber);
        PlayerPositionLoader.ClearPosition();
        PlayerPrefs.SetString($"LastPlayed_slot{slotNumber}", DateTime.Now.ToString("o"));
        PlayerPrefs.Save();

        if (!string.IsNullOrEmpty(startingSceneName))
            SceneManager.LoadScene(startingSceneName);
        else
            Debug.LogError("Не указано имя стартовой сцены для новой игры!");
    }

    // Кнопка "Загрузить"
    private void OnLoadButton()
    {
        SaveManager.SetCurrentSlot(slotNumber);
        string sceneToLoad = ProgressManager.GetLastScene(slotNumber);
        if (!string.IsNullOrEmpty(sceneToLoad) && sceneToLoad != "MainMenu")
            SceneManager.LoadScene(sceneToLoad);
        else
            Debug.LogWarning("Нет сохранённой сцены для загрузки");
    }

    // Кнопка "Очистить" – показывает панель подтверждения
    private void OnClearButton()
    {
        if (confirmationPanel != null)
            confirmationPanel.SetActive(true);
        else
            ConfirmDelete(); // если панели нет, удаляем сразу
    }

    private void ConfirmDelete()
    {
        SaveManager.Instance.DeleteSlot(slotNumber);
        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);
        UpdateDisplay();
    }

    private void CancelDelete()
    {
        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);
    }

    // Кнопка редактирования имени
    private void OnEditNameButton()
    {
        if (nameEditPanel != null)
        {
            nameEditPanel.SetActive(true);
            if (nameInputField != null)
            {
                nameInputField.text = GetSlotDisplayName();
                nameInputField.Select();
            }
        }
        else if (nameInputField != null)
        {
            // Если нет панели, просто показываем поле ввода (можно активировать его)
            nameInputField.gameObject.SetActive(true);
            nameInputField.text = GetSlotDisplayName();
            nameInputField.Select();
        }
    }

    private void OnNameInputEndEdit(string newName)
    {
        SetSlotDisplayName(newName);
        if (nameEditPanel != null)
            nameEditPanel.SetActive(false);
        else if (nameInputField != null)
            nameInputField.gameObject.SetActive(false);
    }
}