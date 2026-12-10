using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class BuildingPreset
{
    [Header("Основные характеристики")]
    public ZoneBehaviour.BuildingType buildingType;
    public string displayName = "Здание";
    public string buildingName = "Название здания";
    public string description = "Описание здания";

    [Header("Локализация")]
    public List<LanguageTextPair> localizedName = new List<LanguageTextPair>();
    public List<LanguageTextPair> localizedDisplayName = new List<LanguageTextPair>();
    public List<LanguageTextPair> localizedDescription = new List<LanguageTextPair>();

    [Header("Для декораций")]
    public bool isDecoration = false;
    public DecorationBehaviour.DecorationType decorationType = DecorationBehaviour.DecorationType.Other;

    [Header("Модель здания")]
    public GameObject buildingModel;
    public Vector3 modelScale = Vector3.one;
    public Vector3 modelPositionOffset = Vector3.zero;
    public Vector3 modelRotationOffset = Vector3.zero;

    [Header("Спавн и размещение")]
    [Range(0f, 1f)] public float spawnProbability = 0.3f;
    public int minCount = 1;
    public int maxCount = 5;
    public bool useFixedCount = false;

    [Header("Требования к размещению")]
    public bool requireRoadAccess = false;
    public float minDistanceFromRoad = 10f;
    public float minDistanceFromOtherBuildings = 20f;

    [Header("Стоимость постройки")]
    public int buildCost = 1000;
    public int woodCost = 0;
    public int fuelCost = 0;
    public int electricityCost = 0;

    [Header("Параметры здания")]
    // Для дома
    public int maxResidents = 10;
    public float residentSpawnInterval = 30f;

    // Для коммерческого
    public int maxWorkers = 8;
    public float incomePerWorker = 10f;

    // Для промышленного
    public float goodsProduction = 2f;

    [Header("Потребление ресурсов")]
    public float electricityConsumption = 5f; // В минуту
    public float waterConsumption = 3f; // В минуту
    public float woodConsumption = 0f; // В минуту
    public float fuelConsumption = 0f; // В минуту

    [Header("Производство ресурсов")]
    public float electricityProduction = 0f; // В минуту
    public float waterProduction = 0f; // В минуту
    public float goodsProductionPerWorker = 0f; // В минуту
    public float woodProduction = 0f; // В минуту (для лесопилки)
    public float fuelProduction = 0f; // В минуту (для нефтяной вышки)
    public float moneyProduction = 0f; // В минуту

    [Header("Влияние на счастье")]
    public float happinessEffect = 0f; // Процент изменения счастья в зоне действия
    public float happinessRadius = 20f; // Радиус влияния на счастье
    public bool affectsHappiness = false;
    public float decorationBonus = 0f; // Бонус к счастью для декораций

    [Header("Предоставление")]
    public bool providesElectricity = false;
    public bool providesWater = false;

    [Header("Улучшения")]
    public bool canBeUpgraded = true;
    public int maxLevel = 3;
    public int[] upgradeCosts = { 1000, 2000, 4000 };
    public int[] workersPerLevel = { 5, 8, 12 };
    public int[] residentsPerLevel = { 10, 15, 20 };
    public float[] productionMultiplier = { 1f, 1.5f, 2f };
    public float[] consumptionMultiplier = { 1f, 1.2f, 1.4f };
    public GameObject[] levelModels;

    // ================== ЛОКАЛИЗАЦИЯ ==================
    public string GetLocalizedName()
    {
        if (localizedName == null || localizedName.Count == 0)
            return buildingName;

        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var pair in localizedName)
        {
            if (pair.languageCode == currentLang && !string.IsNullOrEmpty(pair.text))
                return pair.text;
        }

        bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
        if (isDefault)
            return buildingName;
        else
            return buildingName;
    }

    public string GetLocalizedDisplayName()
    {
        if (localizedDisplayName == null || localizedDisplayName.Count == 0)
            return displayName;

        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var pair in localizedDisplayName)
        {
            if (pair.languageCode == currentLang && !string.IsNullOrEmpty(pair.text))
                return pair.text;
        }

        bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
        if (isDefault)
            return displayName;
        else
            return displayName;
    }

    public string GetLocalizedDescription()
    {
        if (localizedDescription == null || localizedDescription.Count == 0)
            return description;

        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var pair in localizedDescription)
        {
            if (pair.languageCode == currentLang && !string.IsNullOrEmpty(pair.text))
                return pair.text;
        }

        bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
        if (isDefault)
            return description;
        else
            return description;
    }
    // ========================================================
}
