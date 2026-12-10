using UnityEngine;
using UnityEngine.UI;

public class SimplePurchaseButton : MonoBehaviour
{
    [Header("Настройки предмета")]
    public int price;                // Цена предмета
    public GameObject itemPrefab;    // Префаб предмета, который будет добавлен в инвентарь

    [Header("Ссылки на системы")]
    public MoneyText moneySystem;       // Ссылка на скрипт с деньгами (где лежит Coins)
    public InventoryManager inventoryManager; // Ссылка на менеджер инвентаря

    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(Purchase);
        }
        else
        {
            Debug.LogError("SimplePurchaseButton: компонент Button не найден на объекте!");
        }
    }

    // Метод, вызываемый при нажатии на кнопку
    private void Purchase()
    {
        // Проверяем, что все ссылки заданы
        if (moneySystem == null || inventoryManager == null || itemPrefab == null)
        {
            Debug.LogError("SimplePurchaseButton: не заданы ссылки на moneySystem, inventoryManager или itemPrefab!");
            return;
        }

        // Проверяем, хватает ли монет
        if (MoneyText.Coins >= price)
        {
            // Пытаемся добавить предмет в инвентарь
            if (inventoryManager.AddItemToInventory(itemPrefab))
            {
                // Списание монет
                MoneyText.Coins -= price;
                PlayerPrefs.SetInt("money", MoneyText.Coins); // Сохраняем новое значение

                Debug.Log($"Куплен предмет {itemPrefab.name} за {price} монет.");

                // При необходимости здесь можно обновить отображение денег в UI,
                // если это не делается автоматически в MoneyText (например, вызвать метод обновления)
                // moneySystem.UpdateMoneyDisplay(); 
            }
            else
            {
                Debug.Log("Не удалось добавить предмет: инвентарь полон или другой ошибка.");
            }
        }
        else
        {
            Debug.Log($"Недостаточно монет! Нужно: {price}, есть: {MoneyText.Coins}");
        }
    }
}