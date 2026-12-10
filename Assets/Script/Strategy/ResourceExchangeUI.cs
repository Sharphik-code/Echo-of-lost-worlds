using UnityEngine;
using UnityEngine.UI;

public class ResourceExchangeUI : MonoBehaviour
{
    public static ResourceExchangeUI Instance;

    [Header("Основная панель")]
    public GameObject exchangePanel;
    public Text panelTitleText;

    [Header("Кнопки обмена (ресурсы на ресурсы)")]
    public Button woodToFuelButton;
    public Button fuelToElectricityButton;
    public Button goodsToMoneyButton;
    public Button moneyToHappinessButton;

    [Header("Кнопки покупки (деньги на ресурсы)")]
    public Button buyWoodButton;
    public Button buyFuelButton;
    public Button buyElectricityButton;
    public Button buyWaterButton;
    public Button buyGoodsButton;
    public Button closeButton;

    [Header("Настройки количества для обмена")]
    public float woodToFuelAmount = 20f;
    public float fuelToElectricityAmount = 10f;
    public float goodsToMoneyAmount = 5f;
    public float moneyToHappinessAmount = 100f;

    [Header("Настройки покупки за деньги")]
    public float buyWoodAmount = 10f;      // Сколько дерева покупаем
    public float buyWoodPrice = 50f;       // Стоимость в деньгах

    public float buyFuelAmount = 5f;
    public float buyFuelPrice = 75f;

    public float buyElectricityAmount = 20f;
    public float buyElectricityPrice = 100f;

    public float buyWaterAmount = 15f;
    public float buyWaterPrice = 30f;

    public float buyGoodsAmount = 3f;
    public float buyGoodsPrice = 200f;

    [Header("Тексты кнопок обмена")]
    public Text woodToFuelText;
    public Text fuelToElectricityText;
    public Text goodsToMoneyText;
    public Text moneyToHappinessText;

    [Header("Тексты кнопок покупки")]
    public Text buyWoodText;
    public Text buyFuelText;
    public Text buyElectricityText;
    public Text buyWaterText;
    public Text buyGoodsText;

    [Header("Уведомления")]
    public GameObject notificationPanel;
    public Text notificationText;
    public float notificationDuration = 2f;

    [Header("Обмен валют")]
    public Button buyCoinsButton;          // Новая кнопка "Купить монеты"
    public Text buyCoinsText;              // Текст на кнопке
    public int moneyForCoin = 100000;      // 100000 денег = 1 монета
    public int minMoneyToExchange = 100000; // Минимальная сумма для обмена

    private ResourceManagerStrat resourceManager;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        resourceManager = ResourceManagerStrat.Instance;

        // Настраиваем кнопки обмена
        if (woodToFuelButton != null)
            woodToFuelButton.onClick.AddListener(() => ExchangeWoodForFuel());

        if (fuelToElectricityButton != null)
            fuelToElectricityButton.onClick.AddListener(() => ExchangeFuelForElectricity());

        if (goodsToMoneyButton != null)
            goodsToMoneyButton.onClick.AddListener(() => ExchangeGoodsForMoney());

        if (moneyToHappinessButton != null)
            moneyToHappinessButton.onClick.AddListener(() => ExchangeMoneyForHappiness());

        // Настраиваем кнопки покупки
        if (buyWoodButton != null)
            buyWoodButton.onClick.AddListener(() => BuyWood());

        if (buyFuelButton != null)
            buyFuelButton.onClick.AddListener(() => BuyFuel());

        if (buyElectricityButton != null)
            buyElectricityButton.onClick.AddListener(() => BuyElectricity());

        if (buyWaterButton != null)
            buyWaterButton.onClick.AddListener(() => BuyWater());

        if (buyGoodsButton != null)
            buyGoodsButton.onClick.AddListener(() => BuyGoods());

        if (closeButton != null)
            closeButton.onClick.AddListener(HidePanel);

        // Обновляем тексты кнопок
        UpdateButtonTexts();

        // Скрываем панель при старте
        if (exchangePanel != null)
            exchangePanel.SetActive(false);

        if (notificationPanel != null)
            notificationPanel.SetActive(false);

        if (buyCoinsButton != null)
        {
            buyCoinsButton.onClick.AddListener(ExchangeMoneyForCoins);
            if (buyCoinsText != null)
                buyCoinsText.text = $"Купить 1 монету за {moneyForCoin} денег";
        }
    }

    void ExchangeMoneyForCoins()
    {
        if (ResourceManagerStrat.Instance == null) return;

        float currentMoney = ResourceManagerStrat.Instance.money;
        if (currentMoney >= minMoneyToExchange)
        {
            ResourceManagerStrat.Instance.ModifyResource(ResourceType.Money, -minMoneyToExchange);
            int coinsToAdd = minMoneyToExchange / moneyForCoin; // предполагаем кратность
            MoneyText.Coins += coinsToAdd;
            ShowNotification($"Куплено {coinsToAdd} монет за {ResourceFormatter.FormatResource(ResourceType.Money, minMoneyToExchange)}");

            // Обновляем состояние кнопок улучшения (после покупки монет может стать доступно улучшение)
            if (BuildingInfoSystem.Instance != null)
                BuildingInfoSystem.Instance.UpdateUpgradeButtons();
        }
        else
        {
            ShowNotification($"Недостаточно денег! Нужно {ResourceFormatter.FormatResource(ResourceType.Money, minMoneyToExchange)}");
        }
    }

    void UpdateButtonTexts()
    {
        // Тексты для обмена ресурсов
        if (woodToFuelText != null)
        {
            float fuelReceived = woodToFuelAmount / resourceManager.woodToFuelRatio *
                               (1f - resourceManager.exchangeFeePercent / 100f);
            woodToFuelText.text = $"Обменять {woodToFuelAmount} дерева\nна {fuelReceived:F0} топлива\n(комиссия {resourceManager.exchangeFeePercent}%)";
        }

        if (fuelToElectricityText != null)
        {
            float electricityReceived = fuelToElectricityAmount * resourceManager.fuelToElectricityRatio *
                                      (1f - resourceManager.exchangeFeePercent / 100f);
            fuelToElectricityText.text = $"Обменять {fuelToElectricityAmount} топлива\nна {electricityReceived:F0} электричества\n(комиссия {resourceManager.exchangeFeePercent}%)";
        }

        if (goodsToMoneyText != null)
        {
            float moneyReceived = goodsToMoneyAmount * resourceManager.goodsToMoneyRatio *
                                (1f - resourceManager.exchangeFeePercent / 100f);
            goodsToMoneyText.text = $"Продать {goodsToMoneyAmount} товаров\nза {ResourceFormatter.FormatResource(ResourceType.Money, moneyReceived)}\n(комиссия {resourceManager.exchangeFeePercent}%)";
        }

        if (moneyToHappinessText != null)
        {
            float happinessReceived = moneyToHappinessAmount / 100f;
            moneyToHappinessText.text = $"Пожертвовать {ResourceFormatter.FormatResource(ResourceType.Money, moneyToHappinessAmount)}\nдля +{happinessReceived:F1}% счастья";
        }

        // Тексты для покупки ресурсов
        if (buyWoodText != null)
        {
            buyWoodText.text = $"Купить {buyWoodAmount} дерева\nза {ResourceFormatter.FormatResource(ResourceType.Money, buyWoodPrice)}";
        }

        if (buyFuelText != null)
        {
            buyFuelText.text = $"Купить {buyFuelAmount} топлива\nза {ResourceFormatter.FormatResource(ResourceType.Money, buyFuelPrice)}";
        }

        if (buyElectricityText != null)
        {
            buyElectricityText.text = $"Купить {buyElectricityAmount} электричества\nза {ResourceFormatter.FormatResource(ResourceType.Money, buyElectricityPrice)}";
        }

        if (buyWaterText != null)
        {
            buyWaterText.text = $"Купить {buyWaterAmount} воды\nза {ResourceFormatter.FormatResource(ResourceType.Money, buyWaterPrice)}";
        }

        if (buyGoodsText != null)
        {
            buyGoodsText.text = $"Купить {buyGoodsAmount} товаров\nза {ResourceFormatter.FormatResource(ResourceType.Money, buyGoodsPrice)}";
        }
    }

    public void ShowPanel()
    {
        if (exchangePanel != null)
        {
            exchangePanel.SetActive(true);
            UpdateButtonTexts();
            UpdateButtonStates();
        }
    }

    public void HidePanel()
    {
        if (exchangePanel != null)
        {
            exchangePanel.SetActive(false);
        }
    }

    public void TogglePanel()
    {
        if (exchangePanel != null)
        {
            bool isActive = exchangePanel.activeSelf;
            exchangePanel.SetActive(!isActive);

            if (!isActive)
            {
                UpdateButtonTexts();
                UpdateButtonStates();
            }
        }
    }

    public void UpdateButtonStates()
    {
        if (resourceManager == null) return;

        // Проверяем достаточно ли ресурсов для обмена
        if (woodToFuelButton != null)
            woodToFuelButton.interactable = resourceManager.HasEnoughResource(ResourceType.Wood, woodToFuelAmount);

        if (fuelToElectricityButton != null)
            fuelToElectricityButton.interactable = resourceManager.HasEnoughResource(ResourceType.Fuel, fuelToElectricityAmount);

        if (goodsToMoneyButton != null)
            goodsToMoneyButton.interactable = resourceManager.HasEnoughResource(ResourceType.Goods, goodsToMoneyAmount);

        if (moneyToHappinessButton != null)
            moneyToHappinessButton.interactable = resourceManager.HasEnoughResource(ResourceType.Money, moneyToHappinessAmount) &&
                                                 resourceManager.satisfaction < resourceManager.maxHappiness;

        // Проверяем достаточно ли денег для покупки
        if (buyWoodButton != null)
            buyWoodButton.interactable = resourceManager.HasEnoughResource(ResourceType.Money, buyWoodPrice);

        if (buyFuelButton != null)
            buyFuelButton.interactable = resourceManager.HasEnoughResource(ResourceType.Money, buyFuelPrice);

        if (buyElectricityButton != null)
            buyElectricityButton.interactable = resourceManager.HasEnoughResource(ResourceType.Money, buyElectricityPrice);

        if (buyWaterButton != null)
            buyWaterButton.interactable = resourceManager.HasEnoughResource(ResourceType.Money, buyWaterPrice);

        if (buyGoodsButton != null)
            buyGoodsButton.interactable = resourceManager.HasEnoughResource(ResourceType.Money, buyGoodsPrice);
    }

    // ========== МЕТОДЫ ОБМЕНА ==========

    void ExchangeWoodForFuel()
    {
        if (resourceManager.ExchangeWoodForFuel(woodToFuelAmount))
        {
            ShowNotification($"Обмен успешен! Получено {ResourceFormatter.FormatResource(ResourceType.Fuel, woodToFuelAmount / resourceManager.woodToFuelRatio * (1f - resourceManager.exchangeFeePercent / 100f))}");
            UpdateButtonStates();
        }
        else
        {
            ShowNotification($"Недостаточно дерева! Нужно {ResourceFormatter.FormatResource(ResourceType.Wood, woodToFuelAmount)}");
        }
    }

    void ExchangeFuelForElectricity()
    {
        if (resourceManager.ExchangeFuelForElectricity(fuelToElectricityAmount))
        {
            ShowNotification($"Обмен успешен! Получено {ResourceFormatter.FormatResource(ResourceType.Electricity, fuelToElectricityAmount * resourceManager.fuelToElectricityRatio * (1f - resourceManager.exchangeFeePercent / 100f))}");
            UpdateButtonStates();
        }
        else
        {
            ShowNotification($"Недостаточно топлива! Нужно {ResourceFormatter.FormatResource(ResourceType.Fuel, fuelToElectricityAmount)}");
        }
    }

    void ExchangeGoodsForMoney()
    {
        if (resourceManager.ExchangeGoodsForMoney(goodsToMoneyAmount))
        {
            ShowNotification($"Продажа успешна! Получено {ResourceFormatter.FormatResource(ResourceType.Money, goodsToMoneyAmount * resourceManager.goodsToMoneyRatio * (1f - resourceManager.exchangeFeePercent / 100f))}");
            UpdateButtonStates();
        }
        else
        {
            ShowNotification($"Недостаточно товаров! Нужно {ResourceFormatter.FormatResource(ResourceType.Goods, goodsToMoneyAmount)}");
        }
    }

    void ExchangeMoneyForHappiness()
    {
        if (resourceManager.ExchangeMoneyForHappiness(moneyToHappinessAmount))
        {
            ShowNotification($"Пожертвование принято! Счастье +{moneyToHappinessAmount / 100f:F1}%");
            UpdateButtonStates();
        }
        else if (resourceManager.satisfaction >= resourceManager.maxHappiness)
        {
            ShowNotification("Счастье и так максимальное!");
        }
        else
        {
            ShowNotification($"Недостаточно денег! Нужно {ResourceFormatter.FormatResource(ResourceType.Money, moneyToHappinessAmount)}");
        }
    }

    // ========== МЕТОДЫ ПОКУПКИ ==========

    void BuyWood()
    {
        if (resourceManager.HasEnoughResource(ResourceType.Money, buyWoodPrice))
        {
            resourceManager.ModifyResource(ResourceType.Money, -buyWoodPrice);
            resourceManager.ModifyResource(ResourceType.Wood, buyWoodAmount);

            ShowNotification($"Куплено {ResourceFormatter.FormatResource(ResourceType.Wood, buyWoodAmount)} за {ResourceFormatter.FormatResource(ResourceType.Money, buyWoodPrice)}");
            UpdateButtonStates();
        }
        else
        {
            ShowNotification($"Недостаточно денег! Нужно {ResourceFormatter.FormatResource(ResourceType.Money, buyWoodPrice)}");
        }
    }

    void BuyFuel()
    {
        if (resourceManager.HasEnoughResource(ResourceType.Money, buyFuelPrice))
        {
            resourceManager.ModifyResource(ResourceType.Money, -buyFuelPrice);
            resourceManager.ModifyResource(ResourceType.Fuel, buyFuelAmount);

            ShowNotification($"Куплено {ResourceFormatter.FormatResource(ResourceType.Fuel, buyFuelAmount)} за {ResourceFormatter.FormatResource(ResourceType.Money, buyFuelPrice)}");
            UpdateButtonStates();
        }
        else
        {
            ShowNotification($"Недостаточно денег! Нужно {ResourceFormatter.FormatResource(ResourceType.Money, buyFuelPrice)}");
        }
    }

    void BuyElectricity()
    {
        if (resourceManager.HasEnoughResource(ResourceType.Money, buyElectricityPrice))
        {
            resourceManager.ModifyResource(ResourceType.Money, -buyElectricityPrice);
            resourceManager.ModifyResource(ResourceType.Electricity, buyElectricityAmount);

            ShowNotification($"Куплено {ResourceFormatter.FormatResource(ResourceType.Electricity, buyElectricityAmount)} за {ResourceFormatter.FormatResource(ResourceType.Money, buyElectricityPrice)}");
            UpdateButtonStates();
        }
        else
        {
            ShowNotification($"Недостаточно денег! Нужно {ResourceFormatter.FormatResource(ResourceType.Money, buyElectricityPrice)}");
        }
    }

    void BuyWater()
    {
        if (resourceManager.HasEnoughResource(ResourceType.Money, buyWaterPrice))
        {
            resourceManager.ModifyResource(ResourceType.Money, -buyWaterPrice);
            resourceManager.ModifyResource(ResourceType.Water, buyWaterAmount);

            ShowNotification($"Куплено {ResourceFormatter.FormatResource(ResourceType.Water, buyWaterAmount)} за {ResourceFormatter.FormatResource(ResourceType.Money, buyWaterPrice)}");
            UpdateButtonStates();
        }
        else
        {
            ShowNotification($"Недостаточно денег! Нужно {ResourceFormatter.FormatResource(ResourceType.Money, buyWaterPrice)}");
        }
    }

    void BuyGoods()
    {
        if (resourceManager.HasEnoughResource(ResourceType.Money, buyGoodsPrice))
        {
            resourceManager.ModifyResource(ResourceType.Money, -buyGoodsPrice);
            resourceManager.ModifyResource(ResourceType.Goods, buyGoodsAmount);

            ShowNotification($"Куплено {ResourceFormatter.FormatResource(ResourceType.Goods, buyGoodsAmount)} за {ResourceFormatter.FormatResource(ResourceType.Money, buyGoodsPrice)}");
            UpdateButtonStates();
        }
        else
        {
            ShowNotification($"Недостаточно денег! Нужно {ResourceFormatter.FormatResource(ResourceType.Money, buyGoodsPrice)}");
        }
    }

    // ========== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ==========

    void ShowNotification(string message)
    {
        if (notificationPanel != null && notificationText != null)
        {
            notificationText.text = message;
            notificationPanel.SetActive(true);

            CancelInvoke("HideNotification");
            Invoke("HideNotification", notificationDuration);
        }
    }

    void HideNotification()
    {
        if (notificationPanel != null)
        {
            notificationPanel.SetActive(false);
        }
    }

    // ========== ПУБЛИЧНЫЕ МЕТОДЫ ДЛЯ ВНЕШНЕГО ВЫЗОВА ==========

    /// <summary>
    /// Быстрый обмен через прямое указание параметров
    /// </summary>
    public void QuickExchange(ResourceType fromType, float fromAmount, ResourceType toType, float toAmount)
    {
        if (resourceManager.ExchangeResources(fromType, fromAmount, toType, toAmount))
        {
            ShowNotification($"Обмен успешен! Получено {ResourceFormatter.FormatResource(toType, toAmount)}");
            UpdateButtonStates();
        }
        else
        {
            ShowNotification($"Недостаточно {GetResourceName(fromType)}!");
        }
    }

    string GetResourceName(ResourceType type)
    {
        switch (type)
        {
            case ResourceType.Money: return "денег";
            case ResourceType.Electricity: return "электричества";
            case ResourceType.Water: return "воды";
            case ResourceType.Goods: return "товаров";
            case ResourceType.Satisfaction: return "счастья";
            case ResourceType.Wood: return "дерева";
            case ResourceType.Fuel: return "топлива";
            default: return "ресурса";
        }
    }
}