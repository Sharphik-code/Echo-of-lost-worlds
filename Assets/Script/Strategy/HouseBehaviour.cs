using UnityEngine;
using System.Collections.Generic;

public class HouseBehaviour : MonoBehaviour
{
    [Header("Настройки дома")]
    public int maxResidents = 10;
    public float spawnInterval = 30f;
    public int residentsPerSpawn = 2;
    public GameObject carPrefab;
    public Transform carSpawnPoint;

    [Header("Требования")]
    public float roadCheckRadius = 15f;
    public float electricityConsumption = 2f;
    public float waterConsumption = 3f;
    public float woodConsumption = 1f;
    public float fuelConsumption = 0.5f;

    [Header("Модель дома")]
    public GameObject houseModelPrefab;

    [Header("Настройки трансформации модели")]
    public Vector3 modelPositionOffset = Vector3.zero;
    public Vector3 modelRotationOffset = Vector3.zero;
    public Vector3 modelScale = Vector3.one;

    [Header("Улучшения")]
    public int level = 1;
    public int maxLevel = 3;
    public int[] upgradeCosts = { 1000, 2000, 4000 };
    public int[] residentsPerLevel = { 10, 15, 22 };
    public float[] spawnMultiplier = { 1f, 0.8f, 0.6f };
    public GameObject[] levelModels;

    [Header("Налоги")]
    public float taxPerResident = 10f;

    [Header("Влияние на счастье")]
    public float happinessBonus = 1f;
    public bool isBuilt = false;
    public float neighborCheckRadius = 40f;
    public float industrialHappinessPenalty = -20f;
    public float commercialHappinessBonus = 15f;
    public float noBadNeighborsBonus = 10f;
    [HideInInspector] public float neighborHappinessScore = 0f;

    [Header("Потеря жителей от счастья")]
    public float happinessThreshold = 30f;
    public float happinessLossInterval = 30f;

    [Header("Текущее состояние")]
    public int currentResidents = 0;
    public bool hasRoadAccess = false;
    public bool isActive = false;
    public float taxTimer = 0f;
    private float happinessLossTimer = 0f;

    private List<GameObject> spawnedCars = new List<GameObject>();
    private float spawnTimer = 0f;
    private GameObject currentHouseModel;
    private ZoneBehaviour zoneBehaviour;
    private ResourceManagerStrat resourceManager;

    void Start()
    {
        spawnTimer = Random.Range(0f, spawnInterval);
        taxTimer = 60f;

        zoneBehaviour = GetComponent<ZoneBehaviour>();
        if (zoneBehaviour == null)
        {
            zoneBehaviour = gameObject.AddComponent<ZoneBehaviour>();
            zoneBehaviour.zoneType = ZoneBehaviour.BuildingType.Residential;
        }

        if (carSpawnPoint == null)
        {
            carSpawnPoint = transform;
        }

        resourceManager = ResourceManagerStrat.Instance;
        isBuilt = false;

        Debug.Log($"Дом {name} создан");
    }

    void Update()
    {
        spawnTimer -= Time.deltaTime;
        taxTimer -= Time.deltaTime;

        if (spawnTimer <= 0)
        {
            CheckConditions();
            UpdateHouseState();

            float multiplier = spawnMultiplier[Mathf.Clamp(level - 1, 0, spawnMultiplier.Length - 1)];
            spawnTimer = spawnInterval * multiplier;
        }

        if (taxTimer <= 0 && isActive && isBuilt && currentResidents > 0)
        {
            CollectTaxes();
            taxTimer = 60f;
        }

        // Потребление ресурсов
        if (isActive && isBuilt && resourceManager != null)
        {
            float deltaTime = Time.deltaTime / 60f;

            // Потребляем ресурсы
            resourceManager.ModifyResource(ResourceType.Electricity, -electricityConsumption * deltaTime);
            resourceManager.ModifyResource(ResourceType.Water, -waterConsumption * deltaTime);
            resourceManager.ModifyResource(ResourceType.Wood, -woodConsumption * deltaTime);
            resourceManager.ModifyResource(ResourceType.Fuel, -fuelConsumption * deltaTime);
        }
    }

    void CheckConditions()
    {
        CheckRoadAccess();
        CalculateNeighborHappiness();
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

    void CalculateNeighborHappiness()
    {
        Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, neighborCheckRadius);
        float score = 0f;
        bool hasBadNeighbor = false;

        foreach (Collider col in nearbyColliders)
        {
            if (col.gameObject == gameObject) continue;

            IndustrialBuildingBehaviour industrial = col.GetComponent<IndustrialBuildingBehaviour>();
            if (industrial != null && industrial.isBuilt)
            {
                if (industrial.industrialType == IndustrialBuildingBehaviour.IndustrialType.PowerPlant ||
                    industrial.industrialType == IndustrialBuildingBehaviour.IndustrialType.WoodMill ||
                    industrial.industrialType == IndustrialBuildingBehaviour.IndustrialType.OilRig)
                {
                    score += industrialHappinessPenalty;
                    hasBadNeighbor = true;
                }
            }

            CommercialBuildingBehaviour commercial = col.GetComponent<CommercialBuildingBehaviour>();
            if (commercial != null && commercial.isBuilt)
            {
                score += commercialHappinessBonus;
            }
        }

        if (!hasBadNeighbor)
        {
            score += noBadNeighborsBonus;
        }

        neighborHappinessScore = score;
    }

    void UpdateHouseState()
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

        // Строим дом при первой активации
        if (!isBuilt && isActive)
        {
            BuildHouse();
        }
        else if (isBuilt && wasActive != isActive)
        {
            Debug.Log($"Дом {name}: {(isActive ? "активирован" : "деактивирован")}");
        }

        // Управление жителями
        if (isBuilt)
        {
            if (isActive && currentResidents < maxResidents)
                GenerateResidents();
            else if (!isActive && currentResidents > 0)
                LoseResidents();

            // Потеря жителей при низком счастье
            if (isActive && currentResidents > 0 && resourceManager != null)
            {
                float satisfaction = resourceManager.GetResourceAmount(ResourceType.Satisfaction);
                if (satisfaction < happinessThreshold)
                {
                    happinessLossTimer -= Time.deltaTime;
                    if (happinessLossTimer <= 0f)
                    {
                        LoseResidents();
                        happinessLossTimer = happinessLossInterval;
                    }
                }
                else
                {
                    happinessLossTimer = happinessLossInterval;
                }
            }
        }
    }

    // Публичный метод для ручного сноса
    public void DemolishHouse()
    {
        if (!isBuilt) return;

        isBuilt = false;
        isActive = false;

        if (currentHouseModel != null)
        {
            Destroy(currentHouseModel);
            currentHouseModel = null;
        }

        while (currentResidents > 0)
            LoseResidents();

        Debug.Log($"Дом {name}: разрушен (ручной снос)");
    }

    void BuildHouse()
    {
        isBuilt = true;

        if (houseModelPrefab != null && currentHouseModel == null)
        {
            UpdateHouseModel();
        }

        Debug.Log($"Дом {name}: построен! Условия: дорога={hasRoadAccess}");
    }

    void UpdateHouseModel()
    {
        if (currentHouseModel != null)
        {
            Destroy(currentHouseModel);
        }

        GameObject modelToUse = houseModelPrefab;
        if (levelModels != null && levelModels.Length >= level && levelModels[level - 1] != null)
        {
            modelToUse = levelModels[level - 1];
        }

        if (modelToUse != null)
        {
            currentHouseModel = Instantiate(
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
        if (currentHouseModel == null) return;

        currentHouseModel.transform.localPosition = modelPositionOffset;
        currentHouseModel.transform.localRotation = Quaternion.Euler(modelRotationOffset);
        currentHouseModel.transform.localScale = modelScale;
    }

    

    void GenerateResidents()
    {
        if (!isActive || !isBuilt) return;

        int availableSpace = maxResidents - currentResidents;
        int newResidents = Mathf.Min(residentsPerSpawn, availableSpace);

        if (newResidents > 0)
        {
            currentResidents += newResidents;

            if (ResourceManagerStrat.Instance != null)
            {
                ResourceManagerStrat.Instance.AddCitizens(newResidents);
            }

            if (HasAvailableWorkplaces())
            {
                int carsNeeded = Mathf.CeilToInt(currentResidents / 4f) - spawnedCars.Count;
                for (int i = 0; i < carsNeeded; i++)
                {
                    SpawnCar();
                }
            }
            else
            {
                Debug.Log($"В доме {name} появились жители, но нет рабочих мест. Машины не созданы.");
            }
        }
    }

    bool HasAvailableWorkplaces()
    {
        ZoneBehaviour[] allZones = FindObjectsOfType<ZoneBehaviour>();
        int workZonesCount = 0;

        foreach (ZoneBehaviour zone in allZones)
        {
            if (zone.zoneType == ZoneBehaviour.BuildingType.Industrial ||
                zone.zoneType == ZoneBehaviour.BuildingType.Commercial)
            {
                workZonesCount++;
            }
        }

        return workZonesCount > 0;
    }

    void SpawnCar()
    {
        if (carPrefab == null) return;

        GameObject car = Instantiate(
            carPrefab,
            carSpawnPoint.position + new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f)),
            Quaternion.Euler(0, Random.Range(0, 360), 0)
        );

        car.tag = "Car";

        CitizenAI ai = car.GetComponent<CitizenAI>();
        if (ai == null)
        {
            ai = car.AddComponent<CitizenAI>();
        }

        ai.SetHome(this);

        spawnedCars.Add(car);
    }

    void LoseResidents()
    {
        if (currentResidents > 0)
        {
            currentResidents--;

            if (resourceManager != null)
            {
                resourceManager.RemoveCitizens(1);
            }

            int carsNeeded = Mathf.CeilToInt(currentResidents / 4f);
            while (spawnedCars.Count > carsNeeded && spawnedCars.Count > 0)
            {
                GameObject car = spawnedCars[spawnedCars.Count - 1];
                spawnedCars.RemoveAt(spawnedCars.Count - 1);
                Destroy(car);
            }
        }
    }

    void CollectTaxes()
    {
        if (!isActive || !isBuilt || currentResidents <= 0) return;

        float totalTax = currentResidents * taxPerResident;

        if (resourceManager != null)
        {
            resourceManager.ModifyResource(ResourceType.Money, totalTax);
            Debug.Log($"Дом {name}: собрано налогов ${totalTax:F0} от {currentResidents} жителей");
        }
    }

    public bool UpgradeHouse()
    {
        if (level >= maxLevel)
        {
            Debug.Log($"Дом {name} уже максимального уровня ({maxLevel})");
            return false;
        }

        if (upgradeCosts == null || upgradeCosts.Length == 0)
        {
            Debug.LogError($"Массив upgradeCosts не назначен для дома {name}");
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

        if (residentsPerLevel != null && residentsPerLevel.Length >= level)
        {
            int oldMax = maxResidents;
            maxResidents = residentsPerLevel[level - 1];
            Debug.Log($"Максимальное количество жителей увеличено: {oldMax} → {maxResidents}");
        }

        UpdateHouseModel();

        Debug.Log($"Дом {name} улучшен до уровня {level}. Стоимость улучшения: ${upgradeCost}");
        return true;
    }

    void OnDestroy()
    {
        if (resourceManager != null)
        {
            resourceManager.RemoveCitizens(currentResidents);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = hasRoadAccess ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, roadCheckRadius);

        Color stateColor = Color.gray;
        if (isBuilt)
            stateColor = isActive ? Color.green : Color.yellow;
        else if (hasRoadAccess)
            stateColor = new Color(1f, 0.5f, 0f);

        Gizmos.color = stateColor;
        Gizmos.DrawWireCube(transform.position + Vector3.up * 3f, Vector3.one);
    }
}