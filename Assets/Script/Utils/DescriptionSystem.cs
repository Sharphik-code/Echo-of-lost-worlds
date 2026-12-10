using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

// Новый класс для локализованного описания
[System.Serializable]
public class LocalizedDescription
{
    [TextArea(1, 5)]
    public string defaultText; // русский текст (используется, если перевод не найден)
    public List<LanguageTextPair> translations = new List<LanguageTextPair>();
}

public class DescriptionSystem : MonoBehaviour
{
    [Header("UI Объекты (Текст/Картинки)")]
    [SerializeField] private Graphic[] clickableUIObjects; // Сюда перетащите ваши текстовые объекты
    [SerializeField] private string[] descriptions; // Старый массив (оставлен для обратной совместимости)

    [Header("Локализованные описания (приоритетнее старого массива)")]
    [SerializeField] private LocalizedDescription[] localizedDescriptions;

    [Header("UI панель описания")]
    [SerializeField] private GameObject descriptionPanel;
    [SerializeField] private Text descriptionText;
    [SerializeField] private Button closeButton;

    private Dictionary<GameObject, int> objectToIndex = new Dictionary<GameObject, int>();
    private int currentDescriptionIndex = -1; // Индекс открытого сейчас описания, -1 если закрыто

    private void Start()
    {
        if (descriptionPanel != null)
            descriptionPanel.SetActive(false);

        if (closeButton != null)
            closeButton.onClick.AddListener(ClosePanel);

        // Инициализируем словарь для быстрого поиска
        for (int i = 0; i < clickableUIObjects.Length; i++)
        {
            if (clickableUIObjects[i] != null)
            {
                GameObject obj = clickableUIObjects[i].gameObject;
                objectToIndex[obj] = i;

                // Добавляем компонент для отлова клика, если его нет
                if (!obj.GetComponent<GraphicRaycaster>())
                {
                    clickableUIObjects[i].raycastTarget = true;
                }

                // Добавляем скрипт-прослойку для обработки клика
                var trigger = obj.AddComponent<ClickProxy>();
                trigger.OnClicked += () => ShowDescription(objectToIndex[obj]);
            }
        }

        // Подписываемся на смену языка
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
        LanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void Update()
    {
        // Закрытие на пустом месте (не по UI)
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && !EventSystem.current.IsPointerOverGameObject())
            {
                ClosePanel();
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
            ClosePanel();
    }

    private void ShowDescription(int index)
    {
        // Проверяем, что индекс в допустимых пределах
        bool hasLocalized = (localizedDescriptions != null && localizedDescriptions.Length > 0 && index < localizedDescriptions.Length);
        bool hasLegacy = (descriptions != null && descriptions.Length > 0 && index < descriptions.Length);

        if (!hasLocalized && !hasLegacy) return;

        // Получаем текст описания
        string text = GetDescriptionText(index);

        if (descriptionText != null)
            descriptionText.text = text.Replace("\\n", "\n");

        if (descriptionPanel != null)
            descriptionPanel.SetActive(true);

        currentDescriptionIndex = index; // запоминаем, какое описание открыто
    }

    // Новый метод получения описания с учётом локализации
    private string GetDescriptionText(int index)
    {
        // Приоритет: локализованные описания
        if (localizedDescriptions != null && index < localizedDescriptions.Length && localizedDescriptions[index] != null)
        {
            LocalizedDescription locDesc = localizedDescriptions[index];
            string currentLang = LanguageManager.CurrentLanguage;

            foreach (var t in locDesc.translations)
            {
                if (t.languageCode == currentLang)
                    return t.text;
            }

            // Перевод не найден
            bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
            if (isDefault)
                return locDesc.defaultText;
            else
                return locDesc.defaultText + " (не переведено)";
        }

        // Иначе используем старый массив
        if (descriptions != null && index < descriptions.Length)
            return descriptions[index];

        return "";
    }

    public void ClosePanel()
    {
        if (descriptionPanel != null)
            descriptionPanel.SetActive(false);
        currentDescriptionIndex = -1;
    }

    private void OnLanguageChanged()
    {
        // Если панель открыта, обновляем текст описания
        if (currentDescriptionIndex >= 0 && descriptionPanel != null && descriptionPanel.activeSelf)
        {
            string newText = GetDescriptionText(currentDescriptionIndex);
            if (descriptionText != null)
                descriptionText.text = newText.Replace("\\n", "\n");
        }
    }
}

// Вспомогательный класс для отлова кликов на UI
public class ClickProxy : MonoBehaviour, IPointerClickHandler
{
    public System.Action OnClicked;
    public void OnPointerClick(PointerEventData eventData) => OnClicked?.Invoke();
}