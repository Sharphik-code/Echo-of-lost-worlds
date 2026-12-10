using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using System.Linq;

public class UniqueBuildingBehaviour : MonoBehaviour
{
    [Header("������ ������")]
    public BuildingPreset buildingPreset;

    [Header("������� ���������")]
    public int currentWorkers = 0;
    public int currentResidents = 0;
    public bool hasRoadAccess = false;
    public bool isActive = false;
    public bool isBuilt = false;
    public int level = 1;

    [Header("��������� �� ������")]
    public bool allowCoinUpgrade = false;  // ��������� �� ��������� �� ������ (������������� � ����������)

    [Header("�������")]
    public float productionTimer = 0f;
    public float resourceTimer = 0f;
    public float happinessTimer = 0f;

    [Header("���������")]
    public float roadCheckRadius = 15f;
    public bool requireRoadAccess = true;

    [Header("������� ��� �������������")]
    public UnityEvent onBuildingBuilt;
    public UnityEvent onBuildingActivated;
    public UnityEvent onBuildingDeactivated;
    public UnityEvent onBuildingUpgraded;
    public UnityEvent onBuildingDestroyed;

    [Header("��������� �������� ����� ����")]
    [Tooltip("���� �������� ��� ��������� (����� �������)")]
    public string activateTags = "ActivatedByBuilding,Portal";

    [Tooltip("���� �������� ��� ����������� (����� �������)")]
    public string deactivateTags = "DeactivatedByBuilding";

    [Tooltip("���� �������� ��� ��������� (����� �������)")]
    public string enableScriptTags = "EnabledByBuilding";

    [Tooltip("���� �������� ��� ���������� (����� �������)")]
    public string disableScriptTags = "DisabledByBuilding";

    [Tooltip("����� �� ���� �������� ��������?")]
    public bool searchInChildren = false;

    [Tooltip("����� �� ���� �����?")]
    public bool searchInScene = true;

    [Tooltip("������ ������ � �������� �������?")]
    public bool useSearchRadius = false;

    [Tooltip("������ ������ ��������")]
    public float searchRadius = 50f;

    [Tooltip("������ ���������� �������? (����� ���� ��������)")]
    public bool searchInactiveObjects = true;

    [Header("��������� ���������")]
    public bool activateOnBuild = true;
    public bool deactivateOnDemolish = true;
    public bool applyToChildren = false;
    public float activationDelay = 0f;

    [Header("��������")]
    public Animator buildingAnimator;
    public string buildAnimationName = "Build";
    public string activateAnimationName = "Activate";
    public string deactivateAnimationName = "Deactivate";

    [Header("�������")]
    public ParticleSystem buildParticles;
    public ParticleSystem activationParticles;
    public AudioSource buildSound;
    public AudioSource activationSound;

    [Header("������")]
    private List<CitizenAI> workers = new List<CitizenAI>();
    private GameObject currentBuildingModel;
    private ZoneBehaviour zoneBehaviour;
    private ResourceManagerStrat resourceManager;
    private bool eventsInitialized = false;

    // ������������ ������� ��� �������� �������
    private List<GameObject> cachedActivateObjects = new List<GameObject>();
    private List<GameObject> cachedDeactivateObjects = new List<GameObject>();
    private List<MonoBehaviour> cachedEnableScripts = new List<MonoBehaviour>();
    private List<MonoBehaviour> cachedDisableScripts = new List<MonoBehaviour>();
    private bool objectsCached = false;

    void Start()
    {
        Initialize();
    }

    void Initialize()
    {
        if (buildingPreset == null)
        {
            Debug.LogError($"���������� ������ {name} �� ����� �������!");
            return;
        }

        resourceManager = ResourceManagerStrat.Instance;

        // ������� ZoneBehaviour ���� ���
        zoneBehaviour = GetComponent<ZoneBehaviour>();
        if (zoneBehaviour == null)
        {
            zoneBehaviour = gameObject.AddComponent<ZoneBehaviour>();
            zoneBehaviour.zoneType = buildingPreset.buildingType;
        }

        // ������������� �������
        productionTimer = Random.Range(0f, 60f);
        resourceTimer = 5f;
        happinessTimer = 10f;

        // �������������� �������
        InitializeEvents();

        // �������� ������� �� �����
        CacheObjectsByTags();

        // ����� ������ ������
        BuildBuilding();

        Debug.Log($"���������� ������ '{buildingPreset.buildingName}' �������");
    }

    void InitializeEvents()
    {
        if (eventsInitialized) return;

        // ������������� ��������� ��������� ��������
        if (activateOnBuild)
        {
            onBuildingBuilt.AddListener(ActivateAssociatedObjects);
            onBuildingDeactivated.AddListener(DeactivateAssociatedObjects);
        }

        eventsInitialized = true;
    }

    void CacheObjectsByTags()
    {
        if (objectsCached) return;

        ClearCachedObjects();

        // ����������� ������ ����� � �������
        string[] activateTagArray = SplitTags(activateTags);
        string[] deactivateTagArray = SplitTags(deactivateTags);
        string[] enableScriptTagArray = SplitTags(enableScriptTags);
        string[] disableScriptTagArray = SplitTags(disableScriptTags);

        Debug.Log($"�������� ����� �������� �� �����...");

        // �������� ������� ��� ���������
        foreach (string tag in activateTagArray)
        {
            if (!string.IsNullOrEmpty(tag))
            {
                FindAndCacheObjectsByTag(tag, cachedActivateObjects);
                Debug.Log($"������� {cachedActivateObjects.Count} �������� � ����� '{tag}' ��� ���������");
            }
        }

        // �������� ������� ��� �����������
        foreach (string tag in deactivateTagArray)
        {
            if (!string.IsNullOrEmpty(tag))
            {
                FindAndCacheObjectsByTag(tag, cachedDeactivateObjects);
                Debug.Log($"������� {cachedDeactivateObjects.Count} �������� � ����� '{tag}' ��� �����������");
            }
        }

        // �������� ������� ��� ���������
        foreach (string tag in enableScriptTagArray)
        {
            if (!string.IsNullOrEmpty(tag))
            {
                FindAndCacheScriptsByTag(tag, cachedEnableScripts);
                Debug.Log($"������� {cachedEnableScripts.Count} �������� � ����� '{tag}' ��� ���������");
            }
        }

        // �������� ������� ��� ����������
        foreach (string tag in disableScriptTagArray)
        {
            if (!string.IsNullOrEmpty(tag))
            {
                FindAndCacheScriptsByTag(tag, cachedDisableScripts);
                Debug.Log($"������� {cachedDisableScripts.Count} �������� � ����� '{tag}' ��� ����������");
            }
        }

        objectsCached = true;
        Debug.Log($"����������� ���������. �����: {cachedActivateObjects.Count} ������������, {cachedDeactivateObjects.Count} ��������������");
    }

    string[] SplitTags(string tagString)
    {
        if (string.IsNullOrEmpty(tagString))
            return new string[0];

        // ������� ������� � ��������� �� �������
        return tagString.Replace(" ", "").Split(',');
    }

    void FindAndCacheObjectsByTag(string tag, List<GameObject> cacheList)
    {
        List<GameObject> foundObjects = new List<GameObject>();

        // ���� ����� �� ����� �������
        if (searchInScene)
        {
            if (searchInactiveObjects)
            {
                // ���������� �������������� ����� ��� ������ ���������� ��������
                foundObjects.AddRange(FindObjectsByTagIncludingInactive(tag));
            }
            else
            {
                // ���������� ����������� ����� (������ �������� �������)
                GameObject[] sceneObjects = GameObject.FindGameObjectsWithTag(tag);
                foundObjects.AddRange(sceneObjects);
            }

            // ��������� �� ������� ���� �����
            if (useSearchRadius)
            {
                foundObjects = foundObjects.Where(obj =>
                    Vector3.Distance(transform.position, obj.transform.position) <= searchRadius).ToList();
            }
        }

        // ����� � �������� �������� (���� �������)
        if (searchInChildren)
        {
            FindObjectsWithTagInChildren(tag, transform, foundObjects);
        }

        // ��������� � ���
        foreach (GameObject obj in foundObjects)
        {
            if (obj != null && !cacheList.Contains(obj))
            {
                cacheList.Add(obj);
            }
        }
    }

    /// <summary>
    /// ������� ������� �� ����, ������� ����������
    /// </summary>
    List<GameObject> FindObjectsByTagIncludingInactive(string tag)
    {
        List<GameObject> results = new List<GameObject>();

        // ����� 1: ���� ��� ������� �� ����� ����� Resources
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            // ��������� ��� ������ ����� ������ ��� � ��������� �� ����� (�� ������)
            if (obj.CompareTag(tag) && obj.scene.IsValid() && !obj.CompareTag("EditorOnly"))
            {
                results.Add(obj);
            }
        }

        // ����� 2: ���� ����� ����� �� ���� �������� �����
        // (����� ���������, �� ��������)
        if (results.Count == 0)
        {
            results.AddRange(FindObjectsInSceneByTag(tag));
        }

        return results;
    }

    /// <summary>
    /// ������� ��� ������� �� ����� �� ���� (������� ����������)
    /// </summary>
    List<GameObject> FindObjectsInSceneByTag(string tag)
    {
        List<GameObject> results = new List<GameObject>();

        // �������� �������� ������� �����
        GameObject[] rootObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();

        foreach (GameObject root in rootObjects)
        {
            // ���� ���������� �� ���� �������� ��������
            FindObjectsWithTagRecursive(root.transform, tag, results);
        }

        return results;
    }

    /// <summary>
    /// ���������� ���� ������� � ����� � ��������
    /// </summary>
    void FindObjectsWithTagRecursive(Transform parent, string tag, List<GameObject> results)
    {
        // ��������� ������� ������
        if (parent.CompareTag(tag))
        {
            results.Add(parent.gameObject);
        }

        // ���������� ��������� ���� �����
        for (int i = 0; i < parent.childCount; i++)
        {
            FindObjectsWithTagRecursive(parent.GetChild(i), tag, results);
        }
    }

    void FindObjectsWithTagInChildren(string tag, Transform parent, List<GameObject> results)
    {
        foreach (Transform child in parent)
        {
            if (child.CompareTag(tag))
            {
                if (!results.Contains(child.gameObject))
                {
                    results.Add(child.gameObject);
                }
            }

            // ����������� ����� �� ���� �������� ��������
            FindObjectsWithTagInChildren(tag, child, results);
        }
    }

    void FindAndCacheScriptsByTag(string tag, List<MonoBehaviour> cacheList)
    {
        List<GameObject> taggedObjects = new List<GameObject>();

        if (searchInactiveObjects)
        {
            // ���������� ����� ���������� ��������
            taggedObjects = FindObjectsByTagIncludingInactive(tag);
        }
        else
        {
            // ���������� ����������� �����
            GameObject[] objects = GameObject.FindGameObjectsWithTag(tag);
            taggedObjects.AddRange(objects);
        }

        foreach (GameObject obj in taggedObjects)
        {
            // �������� ��� ������� �� �������
            MonoBehaviour[] scripts = obj.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour script in scripts)
            {
                // �� ��������� ��� UniqueBuildingBehaviour
                if (script != null && script != this && !cacheList.Contains(script))
                {
                    cacheList.Add(script);
                }
            }

            // ����� ��������� �������� ������� �� ������� ��������
            if (applyToChildren)
            {
                MonoBehaviour[] childScripts = obj.GetComponentsInChildren<MonoBehaviour>(true);
                foreach (MonoBehaviour script in childScripts)
                {
                    if (script != null && script != this && !cacheList.Contains(script))
                    {
                        cacheList.Add(script);
                    }
                }
            }
        }
    }

    void ClearCachedObjects()
    {
        cachedActivateObjects.Clear();
        cachedDeactivateObjects.Clear();
        cachedEnableScripts.Clear();
        cachedDisableScripts.Clear();
        objectsCached = false;
    }

    void Update()
    {
        if (!isBuilt) return;

        productionTimer -= Time.deltaTime;
        resourceTimer -= Time.deltaTime;
        happinessTimer -= Time.deltaTime;

        // ��������� ������ � ������ � ��������
        if (resourceTimer <= 0)
        {
            CheckConditions();
            UpdateBuildingState();
            TryHireWorkers();
            resourceTimer = 5f;
        }

        // ������������ ��������
        if (productionTimer <= 0 && isActive && currentWorkers > 0)
        {
            ProduceResources();
            productionTimer = 60f;
        }

        // ������� �� �������
        if (happinessTimer <= 0 && isActive && buildingPreset.affectsHappiness)
        {
            AffectHappiness();
            happinessTimer = 10f;
        }

        // ����������� �������� � �������� �������
        if (isActive && isBuilt && resourceManager != null)
        {
            float deltaTime = Time.deltaTime / 60f;

            if (buildingPreset.electricityConsumption > 0)
                resourceManager.ModifyResource(ResourceType.Electricity, -buildingPreset.electricityConsumption * deltaTime);
            if (buildingPreset.waterConsumption > 0)
                resourceManager.ModifyResource(ResourceType.Water, -buildingPreset.waterConsumption * deltaTime);
            if (buildingPreset.woodConsumption > 0)
                resourceManager.ModifyResource(ResourceType.Wood, -buildingPreset.woodConsumption * deltaTime);
            if (buildingPreset.fuelConsumption > 0)
                resourceManager.ModifyResource(ResourceType.Fuel, -buildingPreset.fuelConsumption * deltaTime);
        }
    }

    void CheckConditions()
    {
        if (requireRoadAccess)
        {
            CheckRoadAccess();
        }
        else
        {
            hasRoadAccess = true;
        }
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

        if (!hasRoadAccess && RoadPathManager.Instance != null)
        {
            ZoneBehaviour nearestRoad = RoadPathManager.Instance.GetNearestRoad(transform.position);
            if (nearestRoad != null && Vector3.Distance(transform.position, nearestRoad.transform.position) < roadCheckRadius)
            {
                hasRoadAccess = true;
            }
        }
    }

    void UpdateBuildingState()
    {
        bool wasActive = isActive;
        bool wasBuilt = isBuilt;

        if (isBuilt && !isActive)
        {
            isActive = true;
            Debug.Log($"������ '{buildingPreset.buildingName}' ������������");
        }

        if (wasActive != isActive)
        {
            if (isActive)
            {
                OnBuildingActivated();
            }
            else
            {
                OnBuildingDeactivated();
            }

            Debug.Log($"���������� ������ '{buildingPreset.buildingName}': {(isActive ? "�������" : "���������")}");
        }
    }

    void BuildBuilding()
    {
        if (isBuilt) return;

        isBuilt = true;
        isActive = true;

        // �������� ��������� ������������� �� ��������
        if (resourceManager != null)
        {
            if (buildingPreset.buildCost > 0)
                resourceManager.ModifyResource(ResourceType.Money, -buildingPreset.buildCost);
            if (buildingPreset.woodCost > 0)
                resourceManager.ModifyResource(ResourceType.Wood, -buildingPreset.woodCost);
            if (buildingPreset.fuelCost > 0)
                resourceManager.ModifyResource(ResourceType.Fuel, -buildingPreset.fuelCost);
            if (buildingPreset.electricityCost > 0)
                resourceManager.ModifyResource(ResourceType.Electricity, -buildingPreset.electricityCost);

            Debug.Log($"��������� ������: {buildingPreset.buildingName}. �������: ${buildingPreset.buildCost}");
        }

        // ������ ������
        BuildBuildingModel();

        // �������� ������� ���������
        OnBuildingBuilt();

        Debug.Log($"���������� ������ '{buildingPreset.buildingName}' ���������! ������: {hasRoadAccess}");
    }

    void BuildBuildingModel()
    {
        if (currentBuildingModel != null)
        {
            Destroy(currentBuildingModel);
        }

        GameObject modelToUse = buildingPreset.buildingModel;
        if (buildingPreset.levelModels != null && buildingPreset.levelModels.Length >= level &&
            buildingPreset.levelModels[level - 1] != null)
        {
            modelToUse = buildingPreset.levelModels[level - 1];
        }

        if (modelToUse != null)
        {
            currentBuildingModel = Instantiate(
                modelToUse,
                transform.position + buildingPreset.modelPositionOffset,
                Quaternion.Euler(buildingPreset.modelRotationOffset),
                transform
            );

            currentBuildingModel.transform.localScale = buildingPreset.modelScale;
        }

        BuildingHighlight highlight = GetComponent<BuildingHighlight>();
        if (highlight != null)
        {
            highlight.RefreshRenderers();
        }
    }

    void DemolishBuilding()
    {
        // �������� ������� �����
        OnBuildingDestroyed();

        isBuilt = false;
        isActive = false;

        if (currentBuildingModel != null)
        {
            Destroy(currentBuildingModel);
            currentBuildingModel = null;
        }

        FireWorkers();

        Debug.Log($"���������� ������ '{buildingPreset.buildingName}': �������");
    }

    // ========== ������� ==========

    void OnBuildingBuilt()
    {
        // �������� �������������
        if (buildingAnimator != null && !string.IsNullOrEmpty(buildAnimationName))
        {
            buildingAnimator.Play(buildAnimationName);
        }

        // �������
        if (buildParticles != null) buildParticles.Play();
        if (buildSound != null) buildSound.Play();

        // �������� ������� UnityEvent
        onBuildingBuilt?.Invoke();

        // ���� ����� ������������ � ���������
        if (activationDelay > 0)
        {
            Invoke("DelayedActivation", activationDelay);
        }
        else
        {
            ActivateAssociatedObjects();
        }
    }

    void OnBuildingActivated()
    {
        // �������� ���������
        if (buildingAnimator != null && !string.IsNullOrEmpty(activateAnimationName))
        {
            buildingAnimator.Play(activateAnimationName);
        }

        // �������
        if (activationParticles != null) activationParticles.Play();
        if (activationSound != null) activationSound.Play();

        onBuildingActivated?.Invoke();
    }

    void OnBuildingDeactivated()
    {
        // �������� �����������
        if (buildingAnimator != null && !string.IsNullOrEmpty(deactivateAnimationName))
        {
            buildingAnimator.Play(deactivateAnimationName);
        }

        onBuildingDeactivated?.Invoke();
    }

    void OnBuildingUpgraded()
    {
        onBuildingUpgraded?.Invoke();
    }

    void OnBuildingDestroyed()
    {
        onBuildingDestroyed?.Invoke();
    }

    // ========== ������� ��������� ����� ���� ==========

    void DelayedActivation()
    {
        ActivateAssociatedObjects();
    }

    void ActivateAssociatedObjects()
    {
        // ��������, ��� ������� ����������
        if (!objectsCached) CacheObjectsByTags();

        // ���������� �������
        foreach (GameObject obj in cachedActivateObjects)
        {
            if (obj != null)
            {
                if (applyToChildren)
                {
                    SetActiveRecursive(obj, true);
                }
                else
                {
                    obj.SetActive(true);
                }
                Debug.Log($"����������� ������: {obj.name} (���: {obj.tag})");
            }
        }

        // ������������ �������
        foreach (GameObject obj in cachedDeactivateObjects)
        {
            if (obj != null)
            {
                if (applyToChildren)
                {
                    SetActiveRecursive(obj, false);
                }
                else
                {
                    obj.SetActive(false);
                }
                Debug.Log($"������������� ������: {obj.name} (���: {obj.tag})");
            }
        }

        // �������� �������
        foreach (MonoBehaviour script in cachedEnableScripts)
        {
            if (script != null)
            {
                script.enabled = true;
                Debug.Log($"������� ������: {script.GetType().Name} �� ������� {script.gameObject.name}");
            }
        }

        // ��������� �������
        foreach (MonoBehaviour script in cachedDisableScripts)
        {
            if (script != null)
            {
                script.enabled = false;
                Debug.Log($"�������� ������: {script.GetType().Name} �� ������� {script.gameObject.name}");
            }
        }

        Debug.Log($"������������ {cachedActivateObjects.Count} �������� ��� ������ '{buildingPreset.buildingName}'");
    }

    void DeactivateAssociatedObjects()
    {
        if (!deactivateOnDemolish) return;

        // ��������, ��� ������� ����������
        if (!objectsCached) CacheObjectsByTags();

        // ������������ �������, ������� ���� ������������
        foreach (GameObject obj in cachedActivateObjects)
        {
            if (obj != null)
            {
                if (applyToChildren)
                {
                    SetActiveRecursive(obj, false);
                }
                else
                {
                    obj.SetActive(false);
                }
            }
        }

        // ���������� �������, ������� ���� ��������������
        foreach (GameObject obj in cachedDeactivateObjects)
        {
            if (obj != null)
            {
                if (applyToChildren)
                {
                    SetActiveRecursive(obj, true);
                }
                else
                {
                    obj.SetActive(true);
                }
            }
        }

        Debug.Log($"�������������� ��������� ������� ��� ������ '{buildingPreset.buildingName}'");
    }

    void SetActiveRecursive(GameObject obj, bool active)
    {
        obj.SetActive(active);
        foreach (Transform child in obj.transform)
        {
            SetActiveRecursive(child.gameObject, active);
        }
    }

    // ========== ����������� ������ ==========

    void TryHireWorkers()
    {
        if (!isActive || !isBuilt || currentWorkers >= buildingPreset.maxWorkers)
            return;

        GameObject[] allCars = GameObject.FindGameObjectsWithTag("Car");
        List<CitizenAI> availableCitizens = new List<CitizenAI>();

        foreach (GameObject car in allCars)
        {
            CitizenAI citizen = car.GetComponent<CitizenAI>();
            if (citizen != null && (citizen.workplace == null || citizen.workplace == zoneBehaviour))
            {
                if (citizen.home != null && citizen.home.isActive && citizen.home.isBuilt)
                {
                    if (citizen.workplace != null && citizen.workplace != zoneBehaviour)
                        continue;

                    availableCitizens.Add(citizen);
                }
            }
        }

        if (availableCitizens.Count == 0)
            return;

        int workersNeeded = buildingPreset.maxWorkers - currentWorkers;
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

    void ProduceResources()
    {
        if (!isActive || !isBuilt || currentWorkers <= 0)
            return;

        float multiplier = 1f;
        if (buildingPreset.productionMultiplier != null && buildingPreset.productionMultiplier.Length >= level)
        {
            multiplier = buildingPreset.productionMultiplier[level - 1];
        }

        if (resourceManager != null)
        {
            if (buildingPreset.woodProduction > 0)
            {
                float woodProduced = buildingPreset.woodProduction * multiplier;
                resourceManager.ModifyResource(ResourceType.Wood, woodProduced);
                Debug.Log($"��������� '{buildingPreset.buildingName}': +{woodProduced:F1} ������ (x{multiplier:F1})");
            }

            if (buildingPreset.fuelProduction > 0)
            {
                float fuelProduced = buildingPreset.fuelProduction * multiplier;
                resourceManager.ModifyResource(ResourceType.Fuel, fuelProduced);
                Debug.Log($"�������� ����� '{buildingPreset.buildingName}': +{fuelProduced:F1} �������");
            }

            if (buildingPreset.electricityProduction > 0)
            {
                float electricityProduced = buildingPreset.electricityProduction * multiplier;
                resourceManager.ModifyResource(ResourceType.Electricity, electricityProduced);
                Debug.Log($"Электростанция '{buildingPreset.buildingName}': +{electricityProduced:F1} электричества");
            }

            if (buildingPreset.waterProduction > 0)
            {
                float waterProduced = buildingPreset.waterProduction * multiplier;
                resourceManager.ModifyResource(ResourceType.Water, waterProduced);
                Debug.Log($"Водоснабжение '{buildingPreset.buildingName}': +{waterProduced:F1} воды");
            }

            if (buildingPreset.goodsProduction > 0)
            {
                float goodsProduced = buildingPreset.goodsProduction * multiplier;
                resourceManager.ModifyResource(ResourceType.Goods, goodsProduced);
                Debug.Log($"������� '{buildingPreset.buildingName}': +{goodsProduced:F1} �������");
            }

            if (buildingPreset.moneyProduction > 0)
            {
                float moneyProduced = buildingPreset.moneyProduction * multiplier;
                resourceManager.ModifyResource(ResourceType.Money, moneyProduced);
            }
        }
    }

    void AffectHappiness()
    {
        if (!isActive || !isBuilt || !buildingPreset.affectsHappiness)
            return;

        float happinessEffect = buildingPreset.happinessEffect;

        if (resourceManager != null)
        {
            resourceManager.ModifyResource(ResourceType.Satisfaction, happinessEffect);
        }
    }

    public bool UpgradeBuilding()
    {
        if (level >= buildingPreset.maxLevel || !buildingPreset.canBeUpgraded)
        {
            Debug.Log($"���������� ������ '{buildingPreset.buildingName}' ������ ��������");
            return false;
        }

        int upgradeCost = 0;
        if (buildingPreset.upgradeCosts != null && buildingPreset.upgradeCosts.Length >= level)
        {
            upgradeCost = buildingPreset.upgradeCosts[level - 1];
        }
        else
        {
            upgradeCost = 1000 * level;
        }

        if (resourceManager == null || !resourceManager.HasEnoughResource(ResourceType.Money, upgradeCost))
        {
            Debug.Log($"������������ ����� ��� ���������. �����: ${upgradeCost}");
            return false;
        }

        resourceManager.ModifyResource(ResourceType.Money, -upgradeCost);
        level++;

        if (buildingPreset.workersPerLevel != null && buildingPreset.workersPerLevel.Length >= level)
        {
            buildingPreset.maxWorkers = buildingPreset.workersPerLevel[level - 1];
        }

        BuildBuildingModel();

        OnBuildingUpgraded();

        return true;
    }

    void OnDestroy()
    {
        FireWorkers();

        if (isBuilt)
        {
            OnBuildingDestroyed();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = hasRoadAccess ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, roadCheckRadius);

        if (useSearchRadius)
        {
            Gizmos.color = new Color(0, 1, 1, 0.1f);
            Gizmos.DrawSphere(transform.position, searchRadius);
            Gizmos.color = new Color(0, 1, 1, 0.3f);
            Gizmos.DrawWireSphere(transform.position, searchRadius);
        }

        if (buildingPreset != null && buildingPreset.affectsHappiness)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, buildingPreset.happinessRadius);
        }

        Color stateColor = Color.gray;
        if (isBuilt)
            stateColor = isActive ? Color.cyan : Color.yellow;
        else if (hasRoadAccess)
            stateColor = new Color(0.5f, 0.5f, 1f);

        Gizmos.color = stateColor;
        Gizmos.DrawWireCube(transform.position + Vector3.up * 3f, Vector3.one);

        // ������������ ��������� ��������
        if (Application.isPlaying && objectsCached)
        {
            // ������� ��� ��������� - �������
            Gizmos.color = Color.green;
            foreach (GameObject obj in cachedActivateObjects)
            {
                if (obj != null)
                {
                    Gizmos.DrawLine(transform.position, obj.transform.position);
                    Gizmos.DrawWireSphere(obj.transform.position, 0.5f);
                }
            }

            // ������� ��� ����������� - �������
            Gizmos.color = Color.red;
            foreach (GameObject obj in cachedDeactivateObjects)
            {
                if (obj != null)
                {
                    Gizmos.DrawLine(transform.position, obj.transform.position);
                    Gizmos.DrawWireCube(obj.transform.position, Vector3.one);
                }
            }
        }
    }

    // ========== ��������� ������ ==========

    /// <summary>
    /// ������������� ������������ ������
    /// </summary>
    public void ForceActivate()
    {
        if (!isBuilt) return;

        isActive = true;
        OnBuildingActivated();
    }

    /// <summary>
    /// ������������� �������������� ������
    /// </summary>
    public void ForceDeactivate()
    {
        if (!isBuilt) return;

        isActive = false;
        OnBuildingDeactivated();
    }

    /// <summary>
    /// �������� ��� �������� �� �����
    /// </summary>
    public void RefreshObjectCache()
    {
        objectsCached = false;
        CacheObjectsByTags();
    }

    /// <summary>
    /// �������� ���� ��� ���������
    /// </summary>
    public void AddActivateTags(string newTags)
    {
        if (string.IsNullOrEmpty(activateTags))
        {
            activateTags = newTags;
        }
        else
        {
            activateTags += "," + newTags;
        }
        RefreshObjectCache();
    }

    /// <summary>
    /// ������� ��� ������������ �������
    /// </summary>
    public void ClearCache()
    {
        ClearCachedObjects();
    }

    /// <summary>
    /// �������� ������ ���� �������� ��� ���������
    /// </summary>
    public List<GameObject> GetActivateObjects()
    {
        if (!objectsCached) CacheObjectsByTags();
        return new List<GameObject>(cachedActivateObjects);
    }

    /// <summary>
    /// �������� ������ ���� �������� ��� �����������
    /// </summary>
    public List<GameObject> GetDeactivateObjects()
    {
        if (!objectsCached) CacheObjectsByTags();
        return new List<GameObject>(cachedDeactivateObjects);
    }
    /// <summary>
    /// ������� �������� ������ �� ������ (��� ������������� ������� �����)
    /// </summary>
    public bool TryUpgradeWithCoins(int coinCost)
    {
        if (!allowCoinUpgrade)
        {
            Debug.Log($"������ '{buildingPreset.buildingName}' �� ������������ ��������� �� ������");
            return false;
        }

        if (!isBuilt)
        {
            Debug.Log("������ ��� �� ���������");
            return false;
        }

        if (level >= buildingPreset.maxLevel || !buildingPreset.canBeUpgraded)
        {
            Debug.Log($"���������� ������ '{buildingPreset.buildingName}' ������ ��������");
            return false;
        }

        level++;

        if (buildingPreset.workersPerLevel != null && buildingPreset.workersPerLevel.Length >= level)
            buildingPreset.maxWorkers = buildingPreset.workersPerLevel[level - 1];

        BuildBuildingModel();
        OnBuildingUpgraded();

        Debug.Log($"���������� ������ '{buildingPreset.buildingName}' �������� �� ������ �� ������ {level}");
        return true;
    }
}