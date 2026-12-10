using UnityEngine;
using UnityEngine.UI;

public class Trader : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject tradeWindow;           // Окно торговли (панель)
    public GameObject hintText;               // Подсказка (Press E)
    public Button[] tradeButtons;              // Массив кнопок (перетащите в инспекторе)

    [Header("Trade Items")]
    public TradeItem[] items;                  // Массив товаров (настраивается)

    [Header("Player Settings")]
    public string playerTag = "Player";

    private InventorySystem playerInventory;
    private bool playerInRange = false;

    void Start()
    {
        // Скрываем окно и подсказку при старте
        if (tradeWindow != null)
            tradeWindow.SetActive(false);
        if (hintText != null)
            hintText.SetActive(false);

        // Находим инвентарь игрока
        playerInventory = FindObjectOfType<InventorySystem>();

        // Привязываем кнопки к товарам
        SetupButtons();
    }

    void SetupButtons()
    {
        // Убедимся, что количество кнопок соответствует количеству товаров
        if (tradeButtons.Length != items.Length)
        {
            Debug.LogWarning("Количество кнопок не совпадает с количеством товаров!");
            return;
        }

        for (int i = 0; i < tradeButtons.Length; i++)
        {
            int index = i; // Захватываем индекс для замыкания
            Button btn = tradeButtons[i];

            // Удаляем старые слушатели, чтобы не дублировать при повторных вызовах
            btn.onClick.RemoveAllListeners();

            // Добавляем новый слушатель
            btn.onClick.AddListener(() => BuyItem(index));

            // Опционально: можно изменить текст кнопки на название и цену
            Text btnText = btn.GetComponentInChildren<Text>();
            if (btnText != null && items[i] != null)
            {
                btnText.text = $"{items[i].itemName} - {items[i].price} монет";
            }
        }
    }

    void BuyItem(int itemIndex)
    {
        if (itemIndex < 0 || itemIndex >= items.Length)
        {
            Debug.LogError("Неверный индекс товара");
            return;
        }

        TradeItem item = items[itemIndex];

        // Проверяем, хватает ли монет
        if (MoneyText.Coins >= item.price)
        {
            // Списываем монеты
            MoneyText.Coins -= item.price;

            // Добавляем предмет в инвентарь, если указан префаб
            if (item.itemPrefab != null && playerInventory != null)
            {
                bool added = playerInventory.TryAddItem(item.itemPrefab);
                if (!added)
                {
                    Debug.Log("Инвентарь полон, предмет не добавлен");
                    // При желании можно вернуть деньги
                    // MoneyText.Coins += item.price;
                }
            }

            // Выполняем дополнительное действие с объектом (если задано)
            if (item.targetObject != null)
            {
                if (item.destroyAfterPurchase)
                    Destroy(item.targetObject);
                else
                    item.targetObject.SetActive(item.activateOnPurchase);
            }

            Debug.Log($"Приобретён {item.itemName}");
        }
        else
        {
            Debug.Log("Недостаточно монет!");
        }
    }

    void OpenTradeWindow()
    {
        tradeWindow.SetActive(true);
        if (hintText != null)
            hintText.SetActive(false);
    }

    public void CloseTradeWindow()
    {
        tradeWindow.SetActive(false);
        if (playerInRange && hintText != null)
            hintText.SetActive(true);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && tradeWindow != null && !tradeWindow.activeSelf)
            OpenTradeWindow();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = true;
            if (hintText != null && (tradeWindow == null || !tradeWindow.activeSelf))
                hintText.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = false;
            if (hintText != null)
                hintText.SetActive(false);
            if (tradeWindow != null && tradeWindow.activeSelf)
                CloseTradeWindow();
        }
    }

    [System.Serializable]
    public class TradeItem
    {
        public string itemName;                 // Название (для отображения)
        public int price;                        // Цена в монетах
        public GameObject itemPrefab;            // Префаб предмета (для добавления в инвентарь)
        public GameObject targetObject;          // Объект для активации/деактивации (опционально)
        public bool activateOnPurchase;          // true = активировать, false = деактивировать
        public bool destroyAfterPurchase;        // true = уничтожить объект (игнорирует activateOnPurchase)
    }
}