using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ShopLocalizedStrings
{
    public string languageCode = "ru";
    public string buyFormat = "Купить ({0} монет)";   // {0} заменяется на цену
    public string currencyName = "монет";              // для возможного использования отдельно
}

public class ShopPanel : MonoBehaviour
{
    [Header("Настройки магазина")]
    public GameObject shopPanel; // Панель магазина
    public Button[] buyButtons; // Кнопки покупки
    public int[] itemPrices; // Цены предметов
    public GameObject[] itemPrefabs; // Префабы предметов для выдачи
    
    [Header("Ссылки")]
    public MoneyText moneySystem; // Система монет
    public InventoryManager inventoryManager; // Менеджер инвентаря

    [Header("Локализация")]
    public List<ShopLocalizedStrings> localizedStrings = new List<ShopLocalizedStrings>();

    private void Start()
    {
        // Скрываем панель при старте
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
        
        // Настраиваем кнопки покупки
        for (int i = 0; i < buyButtons.Length; i++)
        {
            int index = i;
            buyButtons[i].onClick.AddListener(() => BuyItem(index));
        }
        
        UpdateShopUI();

        // Подписка на смену языка
        LanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        UpdateShopUI();
    }

    private ShopLocalizedStrings GetLocalization()
    {
        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang)
                return loc;
        }

        // Русский как запасной
        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == "ru" || loc.languageCode == LanguageManager.DefaultLanguage)
                return loc;
        }

        // Если список пуст – возвращаем русский вариант по умолчанию
        return new ShopLocalizedStrings();
    }

    private void Update()
    {
        UpdateShopUI();
        // Открытие/закрытие магазина по клавише B
        if (Input.GetKeyDown(KeyCode.B))
        {
            ToggleShop();
        }
    }
    
    public void ToggleShop()
    {
        if (shopPanel != null)
        {
            bool isActive = !shopPanel.activeSelf;
            shopPanel.SetActive(isActive);
            
            if (isActive)
            {
                UpdateShopUI();
            }
        }
    }
    
    public void BuyItem(int itemIndex)
    {
        // Проверяем валидность индекса
        if (itemIndex < 0 || itemIndex >= itemPrices.Length || itemIndex >= itemPrefabs.Length)
        {
            Debug.LogError("Неверный индекс предмета: " + itemIndex);
            return;
        }
        
        int price = itemPrices[itemIndex];
        GameObject itemPrefab = itemPrefabs[itemIndex];
        
        // Проверяем достаточно ли монет
        if (MoneyText.Coins >= price)
        {
            // Пытаемся добавить предмет в инвентарь
            if (inventoryManager != null && inventoryManager.AddItemToInventory(itemPrefab))
            {
                // Списание монет
                MoneyText.Coins -= price;
                PlayerPrefs.SetInt("money", MoneyText.Coins);
                
                Debug.Log("Куплен предмет: " + itemPrefab.name + " за " + price + " монет");
                
                // Обновляем UI
                UpdateShopUI();
            }
            else
            {
                Debug.Log("Инвентарь полон или предмет не может быть добавлен");
            }
        }
        else
        {
            Debug.Log("Недостаточно монет! Нужно: " + price + ", есть: " + MoneyText.Coins);
        }
    }
    
    private void UpdateShopUI()
    {
        ShopLocalizedStrings loc = GetLocalization();
        string format = loc.buyFormat;

        // Обновляем состояние кнопок в зависимости от количества монет
        for (int i = 0; i < buyButtons.Length; i++)
        {
            if (i < itemPrices.Length)
            {
                // Делаем кнопку неактивной, если не хватает монет
                buyButtons[i].interactable = (MoneyText.Coins >= itemPrices[i]);
                
                // Обновляем текст кнопки с учётом локализации
                Text buttonText = buyButtons[i].GetComponentInChildren<Text>();
                if (buttonText != null)
                {
                    buttonText.text = string.Format(format, itemPrices[i]);
                }
            }
        }
    }
    
    // Метод для открытия магазина из других скриптов
    public void OpenShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
            UpdateShopUI();
        }
    }
    
    // Метод для закрытия магазина
    public void CloseShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }
}