using UnityEngine;
using System.Collections.Generic;

public class CommercialBuildingBehaviour : MonoBehaviour
{
    [Header("Настройки коммерческого здания")]
    public int maxWorkers = 8;
    public float incomePerWorker = 10f;
    public float workStartTime = 8f;
    public float workEndTime = 18f;
    public float workerSpawnInterval = 5f;

    [Header("Требования")]
    public float roadCheckRadius = 15f;
    public float electricityConsumption = 5f;
    public float waterConsumption = 3f;
    public float woodConsumption = 2f;
    public float fuelConsumption = 1f;
    public bool isBuilt = false;

    [Header("Модель здания")]
    public GameObject buildingModelPrefab;

    [Header("Настройки трансформации модели")]
    public Vector3 modelPositionOffset = Vector3.zero;
    public Vector3 modelRotationOffset = Vector3.zero;
    public Vector3 modelScale = Vector3.one;

    [Header("Улучшения")]
    public int level = 1;
    public int maxLevel = 3;
    public int[] upgradeCosts = { 1500, 3000, 6000 };
    public int[] workersPerLevel = { 8, 12, 18 };
    public float[] incomeMultiplier = { 1f, 1.25f, 1.6f };
    public GameObject[] levelModels;

    [Header("Текущее состояние")]
    public int currentWorkers = 0;
    public bool hasRoadAccess = false;
    public bool isActive = false;
    public float incomeTimer = 0f;
    public float workerTimer = 0f;

    [Header("Списки")]
    private List<CitizenAI> workers = new List<CitizenAI>();
    private GameObject currentBuildingModel;
    private ZoneBehaviour zoneBehaviour;
    private ResourceManagerStrat resourceManager;
    private float lastIncomeTime = 0f;

    void Start()
    {
        workerTimer = Random.Range(0f, workerSpawnInterval);
        incomeTimer = 0f;

        zoneBehaviour = GetComponent<ZoneBehaviour>();
        if (zoneBehaviour == null)
        {
            zoneBehaviour = gameObject.AddComponent<ZoneBehaviour>();
            zoneBehaviour.zoneType = ZoneBehaviour.BuildingType.Commercial;
        }

        resourceManager = ResourceManagerStrat.Instance;
        isBuilt = false;

        Debug.Log($"Коммерческое здание {name} создано");
    }

    void Update()
    {
        workerTimer -= Time.deltaTime;
        incomeTimer -= Time.deltaTime;

        if (workerTimer <= 0)
        {
            CheckConditions();
            UpdateBuildingState();
            TryHireWorkers();
            workerTimer = workerSpawnInterval;
        }

        if (incomeTimer <= 0 && isActive && isBuilt && currentWorkers > 0)
        {
            GenerateIncome();
            incomeTimer = 60f;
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
            Debug.Log($"Коммерческое здание {name}: {(isActive ? "активировано" : "деактивировано")}");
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
        Debug.Log($"Коммерческое здание {name}: разрушено (ручной снос)");
    }

    void BuildBuilding()
    {
        isBuilt = true;

        if (buildingModelPrefab != null && currentBuildingModel == null)
        {
            UpdateBuildingModel();
        }

        Debug.Log($"Коммерческое здание {name}: построено! Условия: дорога={hasRoadAccess}");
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
        if (!isActive || !isBuilt || currentWorkers >= maxWorkers)
        {
            return;
        }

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
                bool otherFull = (otherInd != null && otherInd.currentWorkers >= otherInd.maxWorkers) ||
                                 (otherCom != null && otherCom != this && otherCom.currentWorkers >= otherCom.maxWorkers);
                bool otherInactive = (otherInd != null && !otherInd.isActive) ||
                                     (otherCom != null && otherCom != this && !otherCom.isActive);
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

        if (availableCitizens.Count == 0)
        {
            return;
        }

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
                {
                    continue;
                }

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
            Debug.Log($"Коммерческое здание {name}: доход {totalIncome:F0}$ от {currentWorkers} работников (x{multiplier})");
        }
    }

    public bool HasAvailableJobs()
    {
        return currentWorkers < maxWorkers && isActive && isBuilt;
    }

    public bool UpgradeBuilding()
    {
        if (level >= maxLevel)
        {
            Debug.Log($"Коммерческое здание {name} уже максимального уровня ({maxLevel})");
            return false;
        }

        if (upgradeCosts == null || upgradeCosts.Length == 0)
        {
            Debug.LogError($"Массив upgradeCosts не назначен для коммерческого здания {name}");
            return false;
        }

        int upgradeCost = 0;
        if (level <= upgradeCosts.Length)
        {
            upgradeCost = upgradeCosts[level - 1];
        }
        else
        {
            upgradeCost = upgradeCosts[upgradeCosts.Length - 1] * level;
        }

        if (resourceManager == null || !resourceManager.HasEnoughResource(ResourceType.Money, upgradeCost))
        {
            Debug.Log($"Недостаточно денег для улучшения. Нужно: ${upgradeCost}");
            return false;
        }

        resourceManager.ModifyResource(ResourceType.Money, -upgradeCost);
        level++;

        if (workersPerLevel != null && workersPerLevel.Length >= level)
        {
            int oldMax = maxWorkers;
            maxWorkers = workersPerLevel[level - 1];
            Debug.Log($"Максимальное количество работников увеличено: {oldMax} → {maxWorkers}");
        }

        UpdateBuildingModel();

        Debug.Log($"Коммерческое здание {name} улучшено до уровня {level}. Стоимость улучшения: ${upgradeCost}");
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
            stateColor = isActive ? Color.blue : Color.yellow;
        else if (hasRoadAccess)
            stateColor = new Color(0.5f, 0.5f, 1f);

        Gizmos.color = stateColor;
        Gizmos.DrawWireCube(transform.position + Vector3.up * 3f, Vector3.one);
    }
}