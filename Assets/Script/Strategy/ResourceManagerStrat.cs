using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

// ================== НОВОЕ: Локализованные строки для ресурсов и UI ==================
[System.Serializable]
public class LocalizedResourceStrings
{
    public string languageCode;          // "ru", "en" и т.д.
    public string moneyLabel = "Деньги";
    public string electricityLabel = "Электричество";
    public string waterLabel = "Вода";
    public string goodsLabel = "Товары";
    public string satisfactionLabel = "Счастье";
    public string woodLabel = "Дерево";
    public string fuelLabel = "Топливо";
    public string citizensSuffix = "жителей";
    public string populationTitle = "Население:";
    public string housesLabel = "Дома:";
    public string workingLabel = "Работает:";
    public string unemployedLabel = "Безработные:";

    [Header("Краткие единицы (после числа)")]
    public string goodsShort = "товаров";
    public string woodShort = "дерева";
    public string fuelShort = "топлива";

    [Header("Длинные единицы")]
    public string goodsUnit = "товаров";
    public string woodUnit = "ед. дерева";
    public string fuelUnit = "ед. топлива";
}
// ===================================================================================

public enum ResourceType
{
    Money,
    Electricity,
    Water,
    Goods,
    Satisfaction,
    Wood,
    Fuel
}

[System.Serializable]
public class Resource
{
    public ResourceType type;
    public float amount;
    public float productionRate;
    public float consumptionRate;

    public float GetNetRate() => productionRate - consumptionRate;
}

public class ResourceManagerStrat : MonoBehaviour
{
    public static ResourceManagerStrat Instance;

    [Header("Ресурсы")]
    public Resource[] resources;

    [Header("Настройки налогов")]
    public float taxInterval = 60f;
    public float taxPerCitizen = 10f;

    [Header("UI Тексты")]
    public Text moneyText;
    public Text electricityText;
    public Text waterText;
    public Text goodsText;
    public Text satisfactionText;
    public Text woodText;
    public Text fuelText;
    public Text woodText2;
    public Text fuelText2;
    public Text citizensText;
    public Text populationText;

    [Header("Население")]
    public int totalCitizens = 0;
    public int totalHouses = 0;
    public int workingCitizens = 0;
    public int unemployedCitizens = 0;

    [Header("Настройки счастья")]
    public float baseHappiness = 50f;
    public float happinessDecayRate = 0.1f;
    public float maxHappiness = 100f;
    public float minHappiness = 0f;

    [Header("Настройки ресурсов")]
    public float woodGatheringRate = 1f;
    public float fuelProductionRate = 0.5f;
    public float goodsConsumptionRate = 0.2f;

    [Header("Обмен ресурсами")]
    public float woodToFuelRatio = 2f;
    public float fuelToElectricityRatio = 1f;
    public float goodsToMoneyRatio = 5f;
    public float exchangeFeePercent = 10f;

    // ================== НОВОЕ: Локализация статических строк ==================
    [Header("Локализация подписей")]
    public List<LocalizedResourceStrings> localizedStrings = new List<LocalizedResourceStrings>();
    // ========================================================================

    private float taxTimer = 0f;
    private float happinessTimer = 0f;
    private bool isInitialized = false;

    public float Satis; 

    private void Awake()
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

    private void Start()
    {
        Initialize();

        // Подписываемся на смену языка для мгновенного обновления UI
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
        LanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    public void Initialize()
    {
        if (isInitialized) return;

        if (resources == null || resources.Length == 0)
        {
            resources = new Resource[]
            {
                new Resource { type = ResourceType.Money, amount = 10000f },
                new Resource { type = ResourceType.Electricity, amount = 100f, productionRate = 0f },
                new Resource { type = ResourceType.Water, amount = 100f, productionRate = 0f },
                new Resource { type = ResourceType.Goods, amount = 50f, productionRate = 0f },
                new Resource { type = ResourceType.Satisfaction, amount = baseHappiness },
                new Resource { type = ResourceType.Wood, amount = 100f, productionRate = 0f },
                new Resource { type = ResourceType.Fuel, amount = 50f, productionRate = 0f }
            };
        }

        taxTimer = taxInterval;
        happinessTimer = 5f;

        StartCoroutine(CountHouses());

        UpdateUI();

        isInitialized = true;
        Debug.Log("ResourceManagerStrat инициализирован");
    }

    private void Update()
    {
        woodText = woodText2;
        fuelText = fuelText2;

        float deltaTime = Time.deltaTime;

        foreach (var resource in resources)
        {
            if (resource.type != ResourceType.Money && resource.type != ResourceType.Satisfaction)
            {
                resource.amount += resource.GetNetRate() * deltaTime / 60f;
                resource.amount = Mathf.Clamp(resource.amount, 0, float.MaxValue);
            }
        }

        taxTimer -= Time.deltaTime;
        if (taxTimer <= 0)
        {
            CollectTaxes();
            taxTimer = taxInterval;
        }

        happinessTimer -= Time.deltaTime;
        if (happinessTimer <= 0)
        {
            UpdateHappiness();
            happinessTimer = 5f;
        }

        UpdateUI();
    }

    private void CollectTaxes()
    {
        float taxAmount = totalCitizens * taxPerCitizen;
        float happinessModifier = GetResourceAmount(ResourceType.Satisfaction) / 100f;
        taxAmount *= happinessModifier;

        ModifyResource(ResourceType.Money, taxAmount);
        Debug.Log($"Собрано налогов: {ResourceFormatter.FormatResource(ResourceType.Money, taxAmount)} от {totalCitizens} жителей");
    }

    private void UpdateHappiness()
    {
        HouseBehaviour[] houses = FindObjectsOfType<HouseBehaviour>();
        float totalResidentsInHouses = 0f;
        float weightedNeighborScore = 0f;
        float totalHouseHappinessBonus = 0f;

        foreach (var house in houses)
        {
            if (house.isBuilt && house.currentResidents > 0)
            {
                totalResidentsInHouses += house.currentResidents;
                weightedNeighborScore += house.neighborHappinessScore * house.currentResidents;
                totalHouseHappinessBonus += house.happinessBonus;
            }
        }

        float avgNeighborScore = totalResidentsInHouses > 0 ? weightedNeighborScore / totalResidentsInHouses : 0f;

        float satisfaction = 50f;

        satisfaction += avgNeighborScore * 0.5f;
        satisfaction += Mathf.Min(totalHouseHappinessBonus, 20f);

        if (totalCitizens > 0)
        {
            float unemploymentRate = (float)unemployedCitizens / totalCitizens;
            satisfaction -= unemploymentRate * 30f;
        }

        CommercialBuildingBehaviour[] commercials = FindObjectsOfType<CommercialBuildingBehaviour>();
        int activeCommercials = 0;
        foreach (var c in commercials)
        {
            if (c.isBuilt && c.isActive) activeCommercials++;
        }
        if (activeCommercials > 0)
        {
            satisfaction += Mathf.Min(activeCommercials * 3f, 10f);
        }

        if (workingCitizens > 0 && totalCitizens > 0)
        {
            float employmentRate = (float)workingCitizens / totalCitizens;
            satisfaction += employmentRate * 5f;
        }

        if (goods > 0)
        {
            satisfaction += 3f;
        }

        if (electricity <= 0f)
        {
            satisfaction -= 25f;
        }
        else if (electricity < 20f)
        {
            satisfaction -= 10f;
        }

        if (water <= 0f)
        {
            satisfaction -= 25f;
        }
        else if (water < 20f)
        {
            satisfaction -= 10f;
        }

        float targetSatisfaction = Mathf.Clamp(satisfaction, minHappiness, maxHappiness);
        float currentSatisfaction = GetResourceAmount(ResourceType.Satisfaction);
        ModifyResource(ResourceType.Satisfaction, targetSatisfaction - currentSatisfaction);

        Satis = currentSatisfaction;
        Debug.Log($"[Счастье] База:50 | Соседи:{avgNeighborScore * 0.5f:F1} | Дома:+{Mathf.Min(totalHouseHappinessBonus, 20f):F1} | Безработица:{(totalCitizens > 0 ? -unemployedCitizens / (float)totalCitizens * 30f : 0f):F1} | Коммерции:{(activeCommercials > 0 ? Mathf.Min(activeCommercials * 3f, 10f) : 0f):F1} | Занятость:{(workingCitizens > 0 && totalCitizens > 0 ? workingCitizens / (float)totalCitizens * 5f : 0f):F1} | Товары:{(goods > 0 ? 3f : 0f):F1} => Цель:{targetSatisfaction:F1} | Было:{currentSatisfaction:F1} => Стало:{currentSatisfaction:F1}");
    }

    // ========== ОБМЕН РЕСУРСОВ (без изменений) ==========
    public bool ExchangeWoodForFuel(float woodAmount)
    {
        float woodNeeded = woodAmount;
        float fuelReceived = woodAmount / woodToFuelRatio * (1f - exchangeFeePercent / 100f);

        if (HasEnoughResource(ResourceType.Wood, woodNeeded))
        {
            ModifyResource(ResourceType.Wood, -woodNeeded);
            ModifyResource(ResourceType.Fuel, fuelReceived);
            Debug.Log($"Обмен: {ResourceFormatter.FormatResource(ResourceType.Wood, woodNeeded)} → {ResourceFormatter.FormatResource(ResourceType.Fuel, fuelReceived)}");
            return true;
        }
        return false;
    }

    public bool ExchangeFuelForElectricity(float fuelAmount)
    {
        float fuelNeeded = fuelAmount;
        float electricityReceived = fuelAmount * fuelToElectricityRatio * (1f - exchangeFeePercent / 100f);

        if (HasEnoughResource(ResourceType.Fuel, fuelNeeded))
        {
            ModifyResource(ResourceType.Fuel, -fuelNeeded);
            ModifyResource(ResourceType.Electricity, electricityReceived);
            Debug.Log($"Обмен: {ResourceFormatter.FormatResource(ResourceType.Fuel, fuelNeeded)} → {ResourceFormatter.FormatResource(ResourceType.Electricity, electricityReceived)}");
            return true;
        }
        return false;
    }

    public bool ExchangeGoodsForMoney(float goodsAmount)
    {
        float goodsNeeded = goodsAmount;
        float moneyReceived = goodsAmount * goodsToMoneyRatio * (1f - exchangeFeePercent / 100f);

        if (HasEnoughResource(ResourceType.Goods, goodsNeeded))
        {
            ModifyResource(ResourceType.Goods, -goodsNeeded);
            ModifyResource(ResourceType.Money, moneyReceived);
            Debug.Log($"Обмен: {ResourceFormatter.FormatResource(ResourceType.Goods, goodsNeeded)} → {ResourceFormatter.FormatResource(ResourceType.Money, moneyReceived)}");
            return true;
        }
        return false;
    }

    public bool ExchangeMoneyForHappiness(float moneyAmount)
    {
        float moneyNeeded = moneyAmount;
        float happinessReceived = moneyAmount / 100f;

        if (HasEnoughResource(ResourceType.Money, moneyNeeded) && satisfaction < maxHappiness)
        {
            ModifyResource(ResourceType.Money, -moneyNeeded);
            ModifyResource(ResourceType.Satisfaction, happinessReceived);
            Debug.Log($"Обмен: {ResourceFormatter.FormatResource(ResourceType.Money, moneyNeeded)} → {ResourceFormatter.FormatResource(ResourceType.Satisfaction, happinessReceived)}");
            return true;
        }
        return false;
    }

    public bool ExchangeResources(ResourceType fromResource, float fromAmount, ResourceType toResource, float toAmount)
    {
        if (HasEnoughResource(fromResource, fromAmount))
        {
            ModifyResource(fromResource, -fromAmount);
            ModifyResource(toResource, toAmount);
            Debug.Log($"Обмен: {ResourceFormatter.FormatResource(fromResource, fromAmount)} → {ResourceFormatter.FormatResource(toResource, toAmount)}");
            return true;
        }
        return false;
    }

    public bool HasEnoughResource(ResourceType type, float amount)
    {
        return GetResourceAmount(type) >= amount;
    }

    public void ModifyResource(ResourceType type, float amount)
    {
        switch (type)
        {
            case ResourceType.Money: money += amount; money = Mathf.Max(money, 0); break;
            case ResourceType.Electricity: electricity += amount; electricity = Mathf.Max(electricity, 0); break;
            case ResourceType.Water: water += amount; water = Mathf.Max(water, 0); break;
            case ResourceType.Goods: goods += amount; goods = Mathf.Max(goods, 0); break;
            case ResourceType.Satisfaction:
                float satBefore = satisfaction;
                satisfaction += amount;
                satisfaction = Mathf.Clamp(satisfaction, minHappiness, maxHappiness);
                if (Mathf.Abs(amount) > 0.5f)
                    Debug.LogWarning($"[SatTrace] {amount:+0.00;-0.00} ({satBefore:F1}→{satisfaction:F1}) from: {new System.Diagnostics.StackTrace(true).GetFrame(1)}");
                break;
            case ResourceType.Wood: wood += amount; wood = Mathf.Max(wood, 0); break;
            case ResourceType.Fuel: fuel += amount; fuel = Mathf.Max(fuel, 0); break;
        }
    }

    public void SetCitizenCount(int count) { totalCitizens = count; UpdateUI(); }
    public void AddCitizens(int amount) { totalCitizens += amount; UpdateUI(); }
    public void RemoveCitizens(int amount) { totalCitizens = Mathf.Max(0, totalCitizens - amount); UpdateUI(); }
    public void SetUnemployedCitizens(int count) { unemployedCitizens = count; }

    IEnumerator CountHouses()
    {
        while (true)
        {
            HouseBehaviour[] houses = FindObjectsOfType<HouseBehaviour>();
            totalHouses = houses.Length;

            CitizenAI[] citizens = FindObjectsOfType<CitizenAI>();
            workingCitizens = 0;
            foreach (var citizen in citizens)
            {
                if (citizen.currentState == CitizenAI.CitizenState.Working ||
                    citizen.currentState == CitizenAI.CitizenState.GoingToWork)
                {
                    workingCitizens++;
                }
            }
            unemployedCitizens = Mathf.Max(0, totalCitizens - workingCitizens);
            yield return new WaitForSeconds(5f);
        }
    }

    private void UpdateUI()
    {
        float rawSatisfaction = GetResourceAmount(ResourceType.Satisfaction);
        if (satisfactionText)
        {
            string formatted = ResourceFormatter.FormatResourceShort(ResourceType.Satisfaction, rawSatisfaction);
            satisfactionText.text = formatted;
            Debug.Log($"[UI Счастье] raw={rawSatisfaction:F2} => \"{formatted}\" | actualAfterSet=\"{satisfactionText.text}\" | obj=\"{satisfactionText.gameObject.name}\" | enabled={satisfactionText.enabled} | GO.active={satisfactionText.gameObject.activeInHierarchy}");
            satisfactionText.text = Satis.ToString() + "%";
        }
        if (moneyText) moneyText.text = ResourceFormatter.FormatResourceShort(ResourceType.Money, money);
        if (electricityText) electricityText.text = ResourceFormatter.FormatResourceShort(ResourceType.Electricity, electricity);
        if (waterText) waterText.text = ResourceFormatter.FormatResourceShort(ResourceType.Water, water);
        if (goodsText) goodsText.text = ResourceFormatter.FormatResourceShort(ResourceType.Goods, goods);
        if (woodText) woodText.text = ResourceFormatter.FormatResourceShort(ResourceType.Wood, wood);
        if (fuelText) fuelText.text = ResourceFormatter.FormatResourceShort(ResourceType.Fuel, fuel);

        // Обновляем статические строки с учётом языка
        LocalizedResourceStrings loc = GetLocalizedStrings();

        if (citizensText) citizensText.text = $"{totalCitizens} {loc.citizensSuffix}";
        if (populationText) populationText.text =
            $"{loc.populationTitle} {totalCitizens}\n" +
            $"{loc.housesLabel} {totalHouses}\n" +
            $"{loc.workingLabel} {workingCitizens}\n" +
            $"{loc.unemployedLabel} {unemployedCitizens}";
    }

    // ================== НОВОЕ: Методы локализации ==================
    public LocalizedResourceStrings GetLocalizedStrings()
    {
        string currentLang = LanguageManager.CurrentLanguage;

        // Ищем точный перевод
        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang)
                return loc;
        }

        // Если перевод не найден, возвращаем русский вариант (язык по умолчанию)
        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == "ru" || loc.languageCode == LanguageManager.DefaultLanguage)
                return loc;
        }

        // Если список пуст, возвращаем "заглушку" с русскими значениями
        return new LocalizedResourceStrings();
    }

    // Обработчик смены языка – мгновенное обновление UI
    private void OnLanguageChanged()
    {
        UpdateUI();
    }
    // ===============================================================

    // Свойства быстрого доступа
    public float money
    {
        get => GetResourceAmount(ResourceType.Money);
        set { Resource r = System.Array.Find(resources, res => res.type == ResourceType.Money); if (r != null) r.amount = value; }
    }
    public float electricity
    {
        get => GetResourceAmount(ResourceType.Electricity);
        set { Resource r = System.Array.Find(resources, res => res.type == ResourceType.Electricity); if (r != null) r.amount = value; }
    }
    public float water
    {
        get => GetResourceAmount(ResourceType.Water);
        set { Resource r = System.Array.Find(resources, res => res.type == ResourceType.Water); if (r != null) r.amount = value; }
    }
    public float goods
    {
        get => GetResourceAmount(ResourceType.Goods);
        set { Resource r = System.Array.Find(resources, res => res.type == ResourceType.Goods); if (r != null) r.amount = value; }
    }
    public float satisfaction
    {
        get => GetResourceAmount(ResourceType.Satisfaction);
        set { Resource r = System.Array.Find(resources, res => res.type == ResourceType.Satisfaction); if (r != null) r.amount = value; }
    }
    public float wood
    {
        get => GetResourceAmount(ResourceType.Wood);
        set { Resource r = System.Array.Find(resources, res => res.type == ResourceType.Wood); if (r != null) r.amount = value; }
    }
    public float fuel
    {
        get => GetResourceAmount(ResourceType.Fuel);
        set { Resource r = System.Array.Find(resources, res => res.type == ResourceType.Fuel); if (r != null) r.amount = value; }
    }

    public float GetResourceAmount(ResourceType type)
    {
        Resource resource = System.Array.Find(resources, r => r.type == type);
        return resource != null ? resource.amount : 0;
    }

    public void SetResourceProduction(ResourceType type, float productionRate)
    {
        Resource resource = System.Array.Find(resources, r => r.type == type);
        if (resource != null) resource.productionRate = productionRate;
    }

    public void SetResourceConsumption(ResourceType type, float consumptionRate)
    {
        Resource resource = System.Array.Find(resources, r => r.type == type);
        if (resource != null) resource.consumptionRate = consumptionRate;
    }

    public void AddMoney(float amount) => ModifyResource(ResourceType.Money, amount);
}