using UnityEngine;
using System.Collections.Generic;

public class IndustrialBuildingBehaviour : MonoBehaviour
{
    public enum IndustrialType
    {
        Factory,      // Обычная фабрика - производит товары
        WoodMill,     // Лесопилка - производит дерево
        OilRig,       // Нефтяная вышка - производит топливо
        PowerPlant    // Электростанция - производит электричество
    }

    [Header("Тип промышленного здания")]
    public IndustrialType industrialType = IndustrialType.Factory;
    public bool isBuilt = false;

    [Header("Настройки производства")]
    public int maxWorkers = 12;
    public float incomePerWorker = 15f;
    public float goodsProductionPerWorker = 2f;
    public float woodProductionPerWorker = 0f;    // Для лесопилок
    public float fuelProductionPerWorker = 0f;    // Для нефтяных вышек
    public float electricityProduction = 0f;      // Для электростанций

    [Header("Требования")]
    public float roadCheckRadius = 15f;
    public float electricityConsumption = 10f;
    public float waterConsumption = 5f;
    public float woodConsumption = 0f;
    public float fuelConsumption = 0f;

    [Header("Модель здания")]
    public GameObject buildingModelPrefab;
    public Vector3 modelPositionOffset = Vector3.zero;
    public Vector3 modelRotationOffset = Vector3.zero;
    public Vector3 modelScale = Vector3.one;

    [Header("Улучшения")]
    public int level = 1;
    public int maxLevel = 3;
    public int[] upgradeCosts = { 2000, 4000, 8000 };
    public int[] workersPerLevel = { 12, 18, 25 };
    public float[] incomeMultiplier = { 1f, 1.2f, 1.5f };
    public float[] goodsMultiplier = { 1f, 1.3f, 1.7f };
    public float[] woodMultiplier = { 1f, 1.5f, 2f };
    public float[] fuelMultiplier = { 1f, 1.5f, 2f };
    public GameObject[] levelModels;

    [Header("Текущее состояние")]
    public int currentWorkers = 0;
    public bool hasRoadAccess = false;
    public bool isActive = false;
    public float incomeTimer = 0f;
    public float goodsTimer = 0f;
    public float woodTimer = 0f;
    public float fuelTimer = 0f;
    public float workerTimer = 0f;

    [Header("Списки")]
    private List<CitizenAI> workers = new List<CitizenAI>();
    private GameObject currentBuildingModel;
    private ZoneBehaviour zoneBehaviour;
    private ResourceManagerStrat resourceManager;

    void Start()
    {
        workerTimer = Random.Range(0f, 5f);
        incomeTimer = 0f;
        goodsTimer = 0f;
        woodTimer = 0f;
        fuelTimer = 0f;

        zoneBehaviour = GetComponent<ZoneBehaviour>();
        if (zoneBehaviour == null)
        {
            zoneBehaviour = gameObject.AddComponent<ZoneBehaviour>();
            zoneBehaviour.zoneType = ZoneBehaviour.BuildingType.Industrial;
        }

        resourceManager = ResourceManagerStrat.Instance;
        isBuilt = false;

        Debug.Log($"Промышленное здание {name} создано (Тип: {industrialType})");
    }

    void Update()
    {
        workerTimer -= Time.deltaTime;
        incomeTimer -= Time.deltaTime;
        goodsTimer -= Time.deltaTime;
        woodTimer -= Time.deltaTime;
        fuelTimer -= Time.deltaTime;

        if (workerTimer <= 0)
        {
            CheckConditions();
            UpdateBuildingState();
            TryHireWorkers();
            workerTimer = 5f;
        }

        // Доход от обычных фабрик
        if (incomeTimer <= 0 && isActive && isBuilt && currentWorkers > 0 && industrialType == IndustrialType.Factory)
        {
            GenerateIncome();
            incomeTimer = 60f;
        }

        // Производство товаров (обычные фабрики)
        if (goodsTimer <= 0 && isActive && isBuilt && currentWorkers > 0 && industrialType == IndustrialType.Factory)
        {
            ProduceGoods();
            goodsTimer = 60f;
        }

        // Производство дерева (лесопилки)
        if (woodTimer <= 0 && isActive && isBuilt && currentWorkers > 0 && industrialType == IndustrialType.WoodMill)
        {
            ProduceWood();
            woodTimer = 60f;
        }

        // Производство топлива (нефтяные вышки)
        if (fuelTimer <= 0 && isActive && isBuilt && currentWorkers > 0 && industrialType == IndustrialType.OilRig)
        {
            ProduceFuel();
            fuelTimer = 60f;
        }

        // Производство электричества (электростанции)
        if (electricityProduction > 0 && isActive && isBuilt)
        {
            ProduceElectricity();
        }

        // Потребление ресурсов
        if (isActive && isBuilt && resourceManager != null)
        {
            float deltaTime = Time.deltaTime / 60f;
            
            resourceManager.ModifyResource(ResourceType.Electricity, -electricityConsumption * deltaTime);
            resourceManager.ModifyResource(ResourceType.Water, -waterConsumption * deltaTime);
            resourceManager.ModifyResource(ResourceType.Wood, -woodConsumption * deltaTime);
            resourceManager.ModifyResource(ResourceType.Fuel, -fuelConsumption * deltaTime);
        }
    }

    void CheckConditions()
    {
        CheckRoadAccess();
    }

    void CheckRoadAccess()
    {
        Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, roadCheckRadius);
        hasRoadAccess = false;

        foreach (Collider col in nearbyColliders)
        {
            ZoneBehaviour zone = col.GetComponent<ZoneBehaviour>();
            if (zone != null && zone.zoneType == ZoneBehaviour.BuildingType.Road)
            {
                hasRoadAccess = true;
                break;
            }
        }
    }

    void UpdateBuildingState()
    {
        bool wasActive = isActive;

        bool hasEnoughResources = true;
        if (resourceManager != null)
        {
            hasEnoughResources = resourceManager.electricity > electricityConsumption &&
                                 resourceManager.water > waterConsumption &&
                                 resourceManager.wood > woodConsumption &&
                                 resourceManager.fuel > fuelConsumption;
        }

        isActive = hasRoadAccess && hasEnoughResources;

        if (!isBuilt && isActive)
            BuildBuilding();
        else if (isBuilt && wasActive != isActive)
            Debug.Log($"Промышленное здание {name}: {(isActive ? "активировано" : "деактивировано")}");
    }

    public void DemolishBuilding()
    {
        if (!isBuilt) return;

        isBuilt = false;
        isActive = false;

        if (currentBuildingModel != null)
        {
            Destroy(currentBuildingModel);
            currentBuildingModel = null;
        }

        FireWorkers();
        Debug.Log($"Промышленное здание {name}: разрушено (ручной снос)");
    }

    void BuildBuilding()
    {
        isBuilt = true;

        if (buildingModelPrefab != null && currentBuildingModel == null)
        {
            UpdateBuildingModel();
        }

        Debug.Log($"Промышленное здание {name}: построено!");
    }

    void UpdateBuildingModel()
    {
        if (currentBuildingModel != null)
        {
            Destroy(currentBuildingModel);
        }

        GameObject modelToUse = buildingModelPrefab;
        if (levelModels != null && levelModels.Length >= level && levelModels[level - 1] != null)
        {
            modelToUse = levelModels[level - 1];
        }

        if (modelToUse != null)
        {
            currentBuildingModel = Instantiate(
                modelToUse,
                transform.position,
                transform.rotation,
                transform
            );

            ApplyModelTransformation();
        }
        
        BuildingHighlight highlight = GetComponent<BuildingHighlight>();
        if (highlight != null)
        {
            highlight.RefreshRenderers();
        }
    }

    void ApplyModelTransformation()
    {
        if (currentBuildingModel == null) return;

        currentBuildingModel.transform.localPosition = modelPositionOffset;
        currentBuildingModel.transform.localRotation = Quaternion.Euler(modelRotationOffset);
        currentBuildingModel.transform.localScale = modelScale;
    }

    

    void TryHireWorkers()
    {
        if (!isActive || !isBuilt || currentWorkers >= maxWorkers) return;

        GameObject[] allCars = GameObject.FindGameObjectsWithTag("Car");
        List<CitizenAI> availableCitizens = new List<CitizenAI>();

        foreach (GameObject car in allCars)
        {
            CitizenAI citizen = car.GetComponent<CitizenAI>();
            if (citizen == null) continue;

            bool isAvailable = citizen.workplace == null || citizen.workplace == zoneBehaviour;

            if (!isAvailable && citizen.workplace != null)
            {
                IndustrialBuildingBehaviour otherInd = citizen.workplace.GetComponent<IndustrialBuildingBehaviour>();
                CommercialBuildingBehaviour otherCom = citizen.workplace.GetComponent<CommercialBuildingBehaviour>();
                bool otherFull = (otherInd != null && otherInd != this && otherInd.currentWorkers >= otherInd.maxWorkers) ||
                                 (otherCom != null && otherCom.currentWorkers >= otherCom.maxWorkers);
                bool otherInactive = (otherInd != null && otherInd != this && !otherInd.isActive) ||
                                     (otherCom != null && !otherCom.isActive);
                if (otherFull || otherInactive) isAvailable = true;
            }

            if (isAvailable)
            {
                if (citizen.home != null && citizen.home.isActive && citizen.home.isBuilt)
                {
                    availableCitizens.Add(citizen);
                }
            }
        }

        if (availableCitizens.Count == 0) return;

        int workersNeeded = maxWorkers - currentWorkers;
        int workersToHire = Mathf.Min(workersNeeded, availableCitizens.Count);

        for (int i = 0; i < workersToHire; i++)
        {
            if (availableCitizens.Count > 0)
            {
                int randomIndex = Random.Range(0, availableCitizens.Count);
                CitizenAI worker = availableCitizens[randomIndex];
                availableCitizens.RemoveAt(randomIndex);

                if (worker.workplace == zoneBehaviour && workers.Contains(worker))
                    continue;

                worker.workplace = zoneBehaviour;

                if (!workers.Contains(worker))
                {
                    workers.Add(worker);
                    currentWorkers++;
                }

                if (!worker.IsWorking() && !worker.IsGoingToWork())
                {
                    worker.StartWorkCycle();
                }
            }
        }
    }

    void FireWorkers()
    {
        foreach (CitizenAI worker in workers)
        {
            if (worker != null)
            {
                worker.workplace = null;
            }
        }

        workers.Clear();
        currentWorkers = 0;
    }

    void GenerateIncome()
    {
        if (!isActive || !isBuilt || currentWorkers <= 0) return;

        float multiplier = 1f;
        if (incomeMultiplier != null && incomeMultiplier.Length >= level)
        {
            multiplier = incomeMultiplier[level - 1];
        }

        float totalIncome = currentWorkers * incomePerWorker * multiplier;

        if (resourceManager != null)
        {
            resourceManager.ModifyResource(ResourceType.Money, totalIncome);
            Debug.Log($"Фабрика {name}: доход {totalIncome:F0}$");
        }
    }

    void ProduceGoods()
    {
        if (!isActive || !isBuilt || currentWorkers <= 0) return;

        float multiplier = 1f;
        if (goodsMultiplier != null && goodsMultiplier.Length >= level)
        {
            multiplier = goodsMultiplier[level - 1];
        }

        float totalGoods = currentWorkers * goodsProductionPerWorker * multiplier;

        if (resourceManager != null)
        {
            resourceManager.ModifyResource(ResourceType.Goods, totalGoods);
            Debug.Log($"Фабрика {name}: произведено {totalGoods:F0} товаров");
        }
    }

    void ProduceWood()
    {
        if (!isActive || !isBuilt || currentWorkers <= 0) return;

        float multiplier = 1f;
        if (woodMultiplier != null && woodMultiplier.Length >= level)
        {
            multiplier = woodMultiplier[level - 1];
        }

        float totalWood = currentWorkers * woodProductionPerWorker * multiplier;

        if (resourceManager != null)
        {
            resourceManager.ModifyResource(ResourceType.Wood, totalWood);
            Debug.Log($"Лесопилка {name}: произведено {totalWood:F0} дерева");
        }
    }

    void ProduceFuel()
    {
        if (!isActive || !isBuilt || currentWorkers <= 0) return;

        float multiplier = 1f;
        if (fuelMultiplier != null && fuelMultiplier.Length >= level)
        {
            multiplier = fuelMultiplier[level - 1];
        }

        float totalFuel = currentWorkers * fuelProductionPerWorker * multiplier;

        if (resourceManager != null)
        {
            resourceManager.ModifyResource(ResourceType.Fuel, totalFuel);
            Debug.Log($"Нефтяная вышка {name}: произведено {totalFuel:F0} топлива");
        }
    }

    void ProduceElectricity()
    {
        if (!isActive || !isBuilt) return;

        float totalElectricity = electricityProduction * (Time.deltaTime / 60f);

        if (resourceManager != null)
        {
            resourceManager.ModifyResource(ResourceType.Electricity, totalElectricity);
        }
    }

    public bool UpgradeBuilding()
    {
        if (level >= maxLevel)
        {
            Debug.Log($"Здание {name} уже максимального уровня");
            return false;
        }

        int upgradeCost = upgradeCosts.Length >= level ? upgradeCosts[level - 1] : 2000 * level;

        if (resourceManager == null || !resourceManager.HasEnoughResource(ResourceType.Money, upgradeCost))
        {
            Debug.Log($"Недостаточно денег для улучшения");
            return false;
        }

        resourceManager.ModifyResource(ResourceType.Money, -upgradeCost);
        level++;

        if (workersPerLevel != null && workersPerLevel.Length >= level)
        {
            maxWorkers = workersPerLevel[level - 1];
        }

        UpdateBuildingModel();
        Debug.Log($"Здание {name} улучшено до уровня {level}");
        return true;
    }

    void OnDestroy()
    {
        FireWorkers();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = hasRoadAccess ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, roadCheckRadius);

        Color stateColor = Color.gray;
        if (isBuilt)
            stateColor = isActive ? GetTypeColor() : Color.yellow;
        else if (hasRoadAccess)
            stateColor = new Color(1f, 0.5f, 0.5f);

        Gizmos.color = stateColor;
        Gizmos.DrawWireCube(transform.position + Vector3.up * 3f, Vector3.one);
    }

    Color GetTypeColor()
    {
        switch (industrialType)
        {
            case IndustrialType.Factory: return Color.red;
            case IndustrialType.WoodMill: return new Color(0.6f, 0.4f, 0.1f); // Коричневый
            case IndustrialType.OilRig: return Color.black;
            case IndustrialType.PowerPlant: return Color.yellow;
            default: return Color.white;
        }
    }
}