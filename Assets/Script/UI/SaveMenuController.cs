using UnityEngine;
using UnityEngine.UI;

public class SaveMenuController : MonoBehaviour
{
    [Header("Слоты сохранений")]
    [SerializeField] private SaveSlotUI[] saveSlots = new SaveSlotUI[4]; // 4 слота

    [Header("Кнопка закрытия")]
    [SerializeField] private Button closeButton; // кнопка "Назад" или "Закрыть"

    private void Start()
    {
        // Подписка на кнопку закрытия (если есть)
        if (closeButton != null)
            closeButton.onClick.AddListener(CloseMenu);
    }

    private void OnEnable()
    {
        // При открытии меню обновляем все слоты
        RefreshAllSlots();
    }

    /// <summary>
    /// Обновляет отображение всех слотов.
    /// </summary>
    public void RefreshAllSlots()
    {
        foreach (var slot in saveSlots)
        {
            if (slot != null)
                slot.UpdateDisplay();
        }
    }

    /// <summary>
    /// Закрывает меню (деактивирует объект).
    /// </summary>
    public void CloseMenu()
    {
        gameObject.SetActive(false);
    }
}