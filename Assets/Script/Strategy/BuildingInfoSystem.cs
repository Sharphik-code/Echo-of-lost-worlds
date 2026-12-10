using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class LocalizedBuildingInfoStrings
{
    public string languageCode;

    [Header("Типы зданий")]
    public string uniqueBuildingType = "Уникальное здание";
    public string decorationType = "Декорация";
    public string houseType = "Жилой дом";
    public string commercialType = "Коммерческое здание";
    public string industrialType = "Промышленное здание";
    public string roadType = "Дорога";
    public string unknownType = "Неизвестно";

    [Header("Типы промышленных")]
    public string woodMill = "Лесопилка";
    public string oilRig = "Нефтяная вышка";
    public string powerPlant = "Электростанция";
    public string factory = "Завод";

    [Header("Статусы")]
    public string active = "Активно";
    public string inactive = "Не активно";
    public string notBuilt = "Не построено";

    [Header("Метки")]
    public string workersLabel = "Работники";
    public string levelLabel = "Уровень";
    public string influenceLabel = "Влияние";
    public string residentsLabel = "Жители";
    public string incomeLabel = "Доход";
    public string woodLabel = "Дерево";
    public string fuelLabel = "Топливо";
    public string maxResidentsLabel = "Макс. жители";
    public string maxWorkersLabel = "Макс. работников";
    public string roadDescription = "Соединяет здания";
    public string perMinute = "мин";
    public string coinsForUpgrade = "монет";
    public string upgradeCost = "Стоимость";
    public string moneyCurrency = "денег";
    public string typeLabel = "Тип";
    public string upgradeForCoinsLabel = "Улучшить за";
    public string costLabel = "Стоимость";
}

public class BuildingInfoSystem : MonoBehaviour
{
    public static BuildingInfoSystem Instance;

    [Header("UI элементы")]
    public GameObject buildingInfoPanel;
    public Text buildingNameText;
    public Text buildingTypeText;
    public Text statusText;
    public Text detailsText;
    public Text incomeText;
    public Text residentsText;
    public Text workersText;
    public Text levelText;
    public Text upgradeCostText;
    public Text coinsUpgradeText;
    public Text woodText;
    public Text fuelText;
    public Text happinessText;

    [Header("Кнопки действий")]
    public Button upgradeButton;
    public Button coinsUpgradeButton;
    public Button destroyButton;
    public Button closeButton;

    [Header("Настройки")]
    public LayerMask buildingLayer;
    public float clickCooldown = 0.3f;

    [Header("Настройки улучшения за монеты")]
    public int coinsUpgradeMultiplier = 100000; // 1 монета = 100000 денег

    [Header("Локализация")]
    public List<LocalizedBuildingInfoStrings> localizedStrings = new List<LocalizedBuildingInfoStrings>();

    private Camera mainCamera;
    private GameObject selectedBuilding;
    private ZoneBehaviour selectedZone;
    private HouseBehaviour selectedHouse;
    private CommercialBuildingBehaviour selectedCommercial;
    private IndustrialBuildingBehaviour selectedIndustrial;
    private DecorationBehaviour selectedDecoration;
    private UniqueBuildingBehaviour selectedUnique;
    private float lastClickTime;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        mainCamera = Camera.main;

        if (buildingInfoPanel != null)
            buildingInfoPanel.SetActive(false);

        if (closeButton != null)
            closeButton.onClick.AddListener(HideInfoPanel);

        if (destroyButton != null)
            destroyButton.onClick.AddListener(DestroySelectedBuilding);

        if (upgradeButton != null)
        {
            upgradeButton.onClick.AddListener(UpgradeSelectedBuilding);
            upgradeButton.gameObject.SetActive(false);
        }

        if (coinsUpgradeButton != null)
        {
            coinsUpgradeButton.onClick.AddListener(UpgradeWithCoins);
            coinsUpgradeButton.gameObject.SetActive(false);
        }

        if (upgradeCostText != null) upgradeCostText.gameObject.SetActive(false);
        if (coinsUpgradeText != null) coinsUpgradeText.gameObject.SetActive(false);
        if (woodText != null) woodText.gameObject.SetActive(false);
        if (fuelText != null) fuelText.gameObject.SetActive(false);
        if (happinessText != null) happinessText.gameObject.SetActive(false);

        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
        LanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        if (buildingInfoPanel != null && buildingInfoPanel.activeSelf)
        {
            UpdateBuildingInfo();
            UpdateUpgradeButtons();
        }
    }

    LocalizedBuildingInfoStrings GetLocalizedStrings()
    {
        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang)
                return loc;
        }

        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == "ru" || loc.languageCode == LanguageManager.DefaultLanguage)
                return loc;
        }

        return new LocalizedBuildingInfoStrings();
    }

    void Update()
    {
        if (CanSelectBuilding() && Input.GetMouseButtonDown(0) && !IsPointerOverUI())
        {
            if (Time.time - lastClickTime < clickCooldown)
                return;

            lastClickTime = Time.time;

            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 1000f, buildingLayer))
                SelectBuilding(hit.collider.gameObject);
            else
                HideInfoPanel();
        }
    }

    bool CanSelectBuilding()
    {
        if (BuildingSystem.Instance != null && BuildingSystem.Instance.currentMode != BuildingSystem.BuildMode.None)
            return false;
        if (DemolitionSystem.Instance != null && DemolitionSystem.Instance.isDemolitionMode)
            return false;
        return true;
    }

    public void SelectBuilding(GameObject building)
    {
        selectedBuilding = building;

        selectedUnique = building.GetComponentInParent<UniqueBuildingBehaviour>();
        selectedZone = building.GetComponentInParent<ZoneBehaviour>();
        selectedHouse = building.GetComponentInParent<HouseBehaviour>();
        selectedCommercial = building.GetComponentInParent<CommercialBuildingBehaviour>();
        selectedIndustrial = building.GetComponentInParent<IndustrialBuildingBehaviour>();
        selectedDecoration = building.GetComponentInParent<DecorationBehaviour>();

        Debug.Log($"Выбрано здание: {building.name}" +
                  (selectedHouse != null ? " (жилой дом)" : "") +
                  (selectedCommercial != null ? " (коммерческое)" : "") +
                  (selectedIndustrial != null ? " (промышленное)" : "") +
                  (selectedUnique != null ? " (уникальное)" : "") +
                  (selectedDecoration != null ? " (декорация)" : ""));

        ShowInfoPanel();
        UpdateBuildingInfo();
        UpdateUpgradeButtons();
    }

    void ShowInfoPanel()
    {
        if (buildingInfoPanel != null)
            buildingInfoPanel.SetActive(true);
    }

    void HideInfoPanel()
    {
        if (buildingInfoPanel != null)
            buildingInfoPanel.SetActive(false);

        selectedBuilding = null;
        selectedZone = null;
        selectedHouse = null;
        selectedCommercial = null;
        selectedIndustrial = null;
        selectedDecoration = null;
        selectedUnique = null;
    }

    void UpdateBuildingInfo()
    {
        if (selectedBuilding == null) return;

        ResetAllFields();

        if (selectedUnique != null)
            UpdateUniqueBuildingInfo();
        else if (selectedDecoration != null)
            UpdateDecorationInfo();
        else if (selectedHouse != null)
            UpdateHouseInfo();
        else if (selectedCommercial != null)
            UpdateCommercialInfo();
        else if (selectedIndustrial != null)
            UpdateIndustrialInfo();
        else if (selectedZone != null)
            UpdateZoneInfo();
    }

    void ResetAllFields()
    {
        if (incomeText != null) incomeText.gameObject.SetActive(false);
        if (residentsText != null) residentsText.gameObject.SetActive(false);
        if (workersText != null) workersText.gameObject.SetActive(false);
        if (levelText != null) levelText.gameObject.SetActive(false);
        if (upgradeCostText != null) upgradeCostText.gameObject.SetActive(false);
        if (coinsUpgradeText != null) coinsUpgradeText.gameObject.SetActive(false);
        if (woodText != null) woodText.gameObject.SetActive(false);
        if (fuelText != null) fuelText.gameObject.SetActive(false);
        if (happinessText != null) happinessText.gameObject.SetActive(false);
    }

    void UpdateUniqueBuildingInfo()
    {
        if (selectedUnique == null || selectedUnique.buildingPreset == null) return;

        LocalizedBuildingInfoStrings loc = GetLocalizedStrings();

        if (buildingNameText != null)
            buildingNameText.text = selectedUnique.buildingPreset.GetLocalizedName();

        if (buildingTypeText != null)
            buildingTypeText.text = loc.uniqueBuildingType;

        if (statusText != null)
        {
            string status = selectedUnique.isBuilt ? (selectedUnique.isActive ? loc.active : loc.inactive) : loc.notBuilt;
            statusText.text = status;
            statusText.color = selectedUnique.isActive ? Color.green : (selectedUnique.isBuilt ? Color.yellow : Color.red);
        }

        if (detailsText != null)
            detailsText.text = selectedUnique.buildingPreset.GetLocalizedDescription();

        if (workersText != null)
        {
            workersText.text = $"{loc.workersLabel}: {selectedUnique.currentWorkers}/{selectedUnique.buildingPreset.maxWorkers}";
            workersText.gameObject.SetActive(true);
        }

        if (levelText != null && selectedUnique.buildingPreset.canBeUpgraded)
        {
            levelText.text = $"{loc.levelLabel}: {selectedUnique.level}/{selectedUnique.buildingPreset.maxLevel}";
            levelText.gameObject.SetActive(true);
        }

        if (happinessText != null && selectedUnique.buildingPreset.affectsHappiness)
        {
            happinessText.text = $"{loc.influenceLabel}: +{selectedUnique.buildingPreset.happinessEffect}%";
            happinessText.gameObject.SetActive(true);
        }
    }

    void UpdateDecorationInfo()
    {
        LocalizedBuildingInfoStrings loc = GetLocalizedStrings();

        if (buildingTypeText != null)
            buildingTypeText.text = loc.decorationType;
        if (buildingNameText != null)
            buildingNameText.text = selectedDecoration.GetLocalizedName();
        if (statusText != null)
        {
            statusText.text = loc.active;
            statusText.color = Color.green;
        }
        if (detailsText != null)
            detailsText.text = $"{loc.typeLabel}: {DecorationBehaviour.GetLocalizedDecorationType(selectedDecoration.decorationType)}\n{selectedDecoration.GetLocalizedName()}";
        if (happinessText != null)
        {
            happinessText.text = $"{loc.influenceLabel}: +{selectedDecoration.happinessBonus}%";
            happinessText.gameObject.SetActive(true);
        }
    }

    void UpdateHouseInfo()
    {
        LocalizedBuildingInfoStrings loc = GetLocalizedStrings();

        if (buildingTypeText != null)
            buildingTypeText.text = loc.houseType;
        if (buildingNameText != null)
            buildingNameText.text = selectedHouse.name;
        if (statusText != null)
        {
            string status = selectedHouse.isBuilt ? (selectedHouse.isActive ? loc.active : loc.inactive) : loc.notBuilt;
            statusText.text = status;
            statusText.color = selectedHouse.isActive ? Color.green : (selectedHouse.isBuilt ? Color.yellow : Color.red);
        }
        if (detailsText != null)
            detailsText.text = $"{loc.houseType}\n{loc.maxResidentsLabel}: {selectedHouse.maxResidents}";
        if (levelText != null)
        {
            levelText.text = $"{loc.levelLabel}: {selectedHouse.level}/{selectedHouse.maxLevel}";
            levelText.gameObject.SetActive(true);
        }
        if (incomeText != null && selectedHouse.isActive && selectedHouse.isBuilt && selectedHouse.currentResidents > 0)
        {
            float taxIncome = selectedHouse.currentResidents * selectedHouse.taxPerResident;
            incomeText.text = $"{loc.incomeLabel}: {taxIncome:F0} {loc.moneyCurrency}/{loc.perMinute}";
            incomeText.gameObject.SetActive(true);
        }
        if (residentsText != null)
        {
            residentsText.text = $"{loc.residentsLabel}: {selectedHouse.currentResidents}/{selectedHouse.maxResidents}";
            residentsText.gameObject.SetActive(true);
        }
        if (woodText != null)
        {
            woodText.text = $"{loc.woodLabel}: -{selectedHouse.woodConsumption:F1}/{loc.perMinute}";
            woodText.gameObject.SetActive(true);
        }
        if (fuelText != null)
        {
            fuelText.text = $"{loc.fuelLabel}: -{selectedHouse.fuelConsumption:F1}/{loc.perMinute}";
            fuelText.gameObject.SetActive(true);
        }
    }

    void UpdateCommercialInfo()
    {
        LocalizedBuildingInfoStrings loc = GetLocalizedStrings();

        if (buildingTypeText != null)
            buildingTypeText.text = loc.commercialType;
        if (statusText != null)
        {
            string status = selectedCommercial.isBuilt ? (selectedCommercial.isActive ? loc.active : loc.inactive) : loc.notBuilt;
            statusText.text = status;
            statusText.color = selectedCommercial.isActive ? Color.green : (selectedCommercial.isBuilt ? Color.yellow : Color.red);
        }
        if (detailsText != null)
            detailsText.text = $"{loc.commercialType}\n{loc.maxWorkersLabel}: {selectedCommercial.maxWorkers}";
        if (levelText != null)
        {
            levelText.text = $"{loc.levelLabel}: {selectedCommercial.level}/{selectedCommercial.maxLevel}";
            levelText.gameObject.SetActive(true);
        }
        if (incomeText != null && selectedCommercial.isActive && selectedCommercial.isBuilt && selectedCommercial.currentWorkers > 0)
        {
            float multiplier = (selectedCommercial.incomeMultiplier != null && selectedCommercial.incomeMultiplier.Length >= selectedCommercial.level)
                ? selectedCommercial.incomeMultiplier[selectedCommercial.level - 1] : 1f;
            float income = selectedCommercial.currentWorkers * selectedCommercial.incomePerWorker * multiplier;
            incomeText.text = $"{loc.incomeLabel}: {income:F0} {loc.moneyCurrency}/{loc.perMinute}" + (multiplier > 1f ? $" (x{multiplier:F1})" : "");
            incomeText.gameObject.SetActive(true);
        }
        if (workersText != null)
        {
            workersText.text = $"{loc.workersLabel}: {selectedCommercial.currentWorkers}/{selectedCommercial.maxWorkers}";
            workersText.gameObject.SetActive(true);
        }
        if (woodText != null)
        {
            woodText.text = $"{loc.woodLabel}: -{selectedCommercial.woodConsumption:F1}/{loc.perMinute}";
            woodText.gameObject.SetActive(true);
        }
        if (fuelText != null)
        {
            fuelText.text = $"{loc.fuelLabel}: -{selectedCommercial.fuelConsumption:F1}/{loc.perMinute}";
            fuelText.gameObject.SetActive(true);
        }
    }

    void UpdateIndustrialInfo()
    {
        LocalizedBuildingInfoStrings loc = GetLocalizedStrings();

        if (buildingTypeText != null)
            buildingTypeText.text = loc.industrialType;
        if (statusText != null)
        {
            string status = selectedIndustrial.isBuilt ? (selectedIndustrial.isActive ? loc.active : loc.inactive) : loc.notBuilt;
            statusText.text = status;
            statusText.color = selectedIndustrial.isActive ? Color.green : (selectedIndustrial.isBuilt ? Color.yellow : Color.red);
        }
        if (detailsText != null)
        {
            string typeName = selectedIndustrial.industrialType switch
            {
                IndustrialBuildingBehaviour.IndustrialType.WoodMill => loc.woodMill,
                IndustrialBuildingBehaviour.IndustrialType.OilRig => loc.oilRig,
                IndustrialBuildingBehaviour.IndustrialType.PowerPlant => loc.powerPlant,
                _ => loc.factory
            };
            detailsText.text = $"{typeName}\n{loc.maxWorkersLabel}: {selectedIndustrial.maxWorkers}";
        }
        if (levelText != null)
        {
            levelText.text = $"{loc.levelLabel}: {selectedIndustrial.level}/{selectedIndustrial.maxLevel}";
            levelText.gameObject.SetActive(true);
        }
        if (workersText != null)
        {
            workersText.text = $"{loc.workersLabel}: {selectedIndustrial.currentWorkers}/{selectedIndustrial.maxWorkers}";
            workersText.gameObject.SetActive(true);
        }
        if (woodText != null)
        {
            woodText.text = $"{loc.woodLabel}: -{selectedIndustrial.woodConsumption:F1}/{loc.perMinute}";
            woodText.gameObject.SetActive(true);
        }
        if (fuelText != null)
        {
            fuelText.text = $"{loc.fuelLabel}: -{selectedIndustrial.fuelConsumption:F1}/{loc.perMinute}";
            fuelText.gameObject.SetActive(true);
        }
    }

    void UpdateZoneInfo()
    {
        LocalizedBuildingInfoStrings loc = GetLocalizedStrings();

        if (buildingTypeText != null)
            buildingTypeText.text = GetBuildingTypeName(selectedZone.zoneType);
        if (buildingNameText != null)
            buildingNameText.text = selectedBuilding.name;
        if (statusText != null && selectedZone.zoneType == ZoneBehaviour.BuildingType.Road)
        {
            statusText.text = loc.active;
            statusText.color = Color.green;
        }
        if (detailsText != null && selectedZone.zoneType == ZoneBehaviour.BuildingType.Road)
        {
            detailsText.text = $"{loc.roadType}\n{loc.roadDescription}";
        }
    }

    public void UpdateUpgradeButtons()
    {
        if (upgradeButton != null) upgradeButton.gameObject.SetActive(false);
        if (upgradeCostText != null) upgradeCostText.gameObject.SetActive(false);
        if (coinsUpgradeButton != null) coinsUpgradeButton.gameObject.SetActive(false);
        if (coinsUpgradeText != null) coinsUpgradeText.gameObject.SetActive(false);

        if (selectedBuilding == null) return;

        LocalizedBuildingInfoStrings loc = GetLocalizedStrings();

        bool canUpgrade = false;
        int upgradeCost = 0;
        bool hasEnoughMoney = false;
        bool hasEnoughCoins = false;
        int coinsCost = 0;

        // Уникальное здание
        if (selectedUnique != null && selectedUnique.isBuilt &&
            selectedUnique.buildingPreset != null &&
            selectedUnique.buildingPreset.canBeUpgraded &&
            selectedUnique.level < selectedUnique.buildingPreset.maxLevel)
        {
            canUpgrade = true;
            upgradeCost = (selectedUnique.buildingPreset.upgradeCosts != null && selectedUnique.buildingPreset.upgradeCosts.Length >= selectedUnique.level)
                ? selectedUnique.buildingPreset.upgradeCosts[selectedUnique.level - 1]
                : 1000 * selectedUnique.level;

            if (ResourceManagerStrat.Instance != null)
                hasEnoughMoney = ResourceManagerStrat.Instance.HasEnoughResource(ResourceType.Money, upgradeCost);

            upgradeButton.gameObject.SetActive(true);
            upgradeCostText.gameObject.SetActive(true);
            upgradeCostText.text = $"{loc.upgradeCost}: {upgradeCost} {loc.moneyCurrency}";
            upgradeButton.interactable = hasEnoughMoney;
            upgradeCostText.color = hasEnoughMoney ? Color.green : Color.red;

            if (selectedUnique.allowCoinUpgrade)
            {
                coinsCost = 10;
                hasEnoughCoins = MoneyText.Coins >= coinsCost;
                upgradeButton.gameObject.SetActive(false);
                upgradeCostText.gameObject.SetActive(false);
                coinsUpgradeButton.gameObject.SetActive(true);
                coinsUpgradeText.gameObject.SetActive(true);
                coinsUpgradeText.text = $"{loc.upgradeForCoinsLabel} {coinsCost} {loc.coinsForUpgrade}";
                coinsUpgradeButton.interactable = hasEnoughCoins;
                coinsUpgradeText.color = hasEnoughCoins ? new Color(1f, 0.5f, 0f) : Color.red;
            }
        }
        // Жилой дом
        else if (selectedHouse != null && selectedHouse.level < selectedHouse.maxLevel)
        {
            canUpgrade = true;
            upgradeCost = (selectedHouse.upgradeCosts != null && selectedHouse.upgradeCosts.Length > 0)
                ? selectedHouse.upgradeCosts[Mathf.Min(selectedHouse.level - 1, selectedHouse.upgradeCosts.Length - 1)]
                : 1000 * selectedHouse.level;

            if (ResourceManagerStrat.Instance != null)
                hasEnoughMoney = ResourceManagerStrat.Instance.HasEnoughResource(ResourceType.Money, upgradeCost);

            upgradeButton.gameObject.SetActive(true);
            upgradeCostText.gameObject.SetActive(true);
            upgradeCostText.text = $"{loc.upgradeCost}: {upgradeCost} {loc.moneyCurrency}";
            upgradeButton.interactable = hasEnoughMoney;
            upgradeCostText.color = hasEnoughMoney ? Color.green : Color.red;
        }
        // Коммерческое
        else if (selectedCommercial != null && selectedCommercial.level < selectedCommercial.maxLevel)
        {
            canUpgrade = true;
            upgradeCost = (selectedCommercial.upgradeCosts != null && selectedCommercial.upgradeCosts.Length > 0)
                ? selectedCommercial.upgradeCosts[Mathf.Min(selectedCommercial.level - 1, selectedCommercial.upgradeCosts.Length - 1)]
                : 1500 * selectedCommercial.level;

            if (ResourceManagerStrat.Instance != null)
                hasEnoughMoney = ResourceManagerStrat.Instance.HasEnoughResource(ResourceType.Money, upgradeCost);

            upgradeButton.gameObject.SetActive(true);
            upgradeCostText.gameObject.SetActive(true);
            upgradeCostText.text = $"{loc.upgradeCost}: {upgradeCost} {loc.moneyCurrency}";
            upgradeButton.interactable = hasEnoughMoney;
            upgradeCostText.color = hasEnoughMoney ? Color.green : Color.red;
        }
        // Промышленное
        else if (selectedIndustrial != null && selectedIndustrial.level < selectedIndustrial.maxLevel)
        {
            canUpgrade = true;
            upgradeCost = (selectedIndustrial.upgradeCosts != null && selectedIndustrial.upgradeCosts.Length > 0)
                ? selectedIndustrial.upgradeCosts[Mathf.Min(selectedIndustrial.level - 1, selectedIndustrial.upgradeCosts.Length - 1)]
                : 2000 * selectedIndustrial.level;

            if (ResourceManagerStrat.Instance != null)
                hasEnoughMoney = ResourceManagerStrat.Instance.HasEnoughResource(ResourceType.Money, upgradeCost);

            upgradeButton.gameObject.SetActive(true);
            upgradeCostText.gameObject.SetActive(true);
            upgradeCostText.text = $"{loc.upgradeCost}: {upgradeCost} {loc.moneyCurrency}";
            upgradeButton.interactable = hasEnoughMoney;
            upgradeCostText.color = hasEnoughMoney ? Color.green : Color.red;
        }

        if (canUpgrade)
            Debug.Log($"Здание доступно для улучшения. Стоимость: {upgradeCost}");
        else
            Debug.Log("Улучшение невозможно");
    }

    string GetBuildingTypeName(ZoneBehaviour.BuildingType type)
    {
        LocalizedBuildingInfoStrings loc = GetLocalizedStrings();

        return type switch
        {
            ZoneBehaviour.BuildingType.Residential => loc.houseType,
            ZoneBehaviour.BuildingType.Commercial => loc.commercialType,
            ZoneBehaviour.BuildingType.Industrial => loc.industrialType,
            ZoneBehaviour.BuildingType.Road => loc.roadType,
            _ => loc.unknownType
        };
    }

    void DestroySelectedBuilding()
    {
        if (selectedBuilding != null)
        {
            if (DemolitionSystem.Instance != null)
            {
                DemolitionSystem.Instance.SetDemolitionMode(true);
                DemolitionSystem.Instance.DemolishSpecificBuilding(selectedBuilding);
            }
            HideInfoPanel();
        }
    }

    void UpgradeSelectedBuilding()
    {
        if (selectedBuilding == null) return;

        bool success = false;

        if (selectedUnique != null)
            success = selectedUnique.UpgradeBuilding();
        else if (selectedHouse != null)
            success = selectedHouse.UpgradeHouse();
        else if (selectedCommercial != null)
            success = selectedCommercial.UpgradeBuilding();
        else if (selectedIndustrial != null)
            success = selectedIndustrial.UpgradeBuilding();

        if (success)
        {
            UpdateBuildingInfo();
            UpdateUpgradeButtons();
        }
        else
        {
            Debug.Log("Не удалось улучшить здание");
        }
    }

    void UpgradeWithCoins()
    {
        if (selectedBuilding == null) return;

        if (selectedUnique == null || !selectedUnique.allowCoinUpgrade)
        {
            Debug.Log("Это здание нельзя улучшить за монеты");
            return;
        }

        int upgradeCost = (selectedUnique.buildingPreset.upgradeCosts != null && selectedUnique.buildingPreset.upgradeCosts.Length >= selectedUnique.level)
            ? selectedUnique.buildingPreset.upgradeCosts[selectedUnique.level - 1]
            : 1000 * selectedUnique.level;

        int coinsCost = upgradeCost * coinsUpgradeMultiplier;

        if (MoneyText.Coins >= 10)
        {
            MoneyText.Coins -= 10;
            bool success = selectedUnique.TryUpgradeWithCoins(10); // Стоимость в монетах

            if (success)
            {
                Debug.Log($"Улучшение здания выполнено за 10 монет");
                UpdateBuildingInfo();
                UpdateUpgradeButtons();
            }
            else
            {
                // Возврат монет, если улучшение не удалось
                MoneyText.Coins += 10;
                Debug.Log("Не удалось улучшить здание, монеты возвращены");
            }
        }
        else
        {
            Debug.Log("Недостаточно монет для улучшения");
        }
    }

    bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    public void RefreshUpgradeButtons()
    {
        if (buildingInfoPanel.activeSelf)
            UpdateUpgradeButtons();
    }
}
