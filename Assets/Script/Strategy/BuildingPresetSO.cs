using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewBuildingPreset", menuName = "Building Presets/New Preset")]
public class BuildingPresetSO : ScriptableObject
{
    [Header("Основные характеристики")]
    public string buildingName = "Название здания";
    public string description = "Описание здания";

    [Header("Локализация")]
    public List<LanguageTextPair> localizedName = new List<LanguageTextPair>();
    public List<LanguageTextPair> localizedDescription = new List<LanguageTextPair>();

    [Header("Стоимость")]
    public int buildCost = 1000;
    public int woodCost = 0;
    public int fuelCost = 0;

    [Header("Рабочие")]
    public int maxWorkers = 5;
    public float electricityConsumption = 5f;
    public float waterConsumption = 3f;
    public float woodConsumption = 0f;
    public float fuelConsumption = 0f;

    [Header("Производство")]
    public float woodProduction = 10f;
    public float fuelProduction = 0f;
    public float electricityProduction = 0f;
    public float goodsProduction = 0f;

    [Header("Влияние на счастье")]
    public float happinessEffect = 0f;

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
