using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class BuildingSettings
{
    public string name;
    public Vector2Int sizeInCells = Vector2Int.one;
    public Vector3 buildingScale = Vector3.one;
    public Vector3 previewScale = new Vector3(1f, 0.1f, 1f);

    [Header("��������� �������")]
    [Tooltip("�������� �� ��� X (�����/����)")]
    public float positionOffsetX = 0f;

    [Tooltip("�������� �� ��� Z (������/�����)")]
    public float positionOffsetZ = 0f;

    [Tooltip("������ ��� ������")]
    public float heightOffset = 0f;

    [Tooltip("������ ������ �� �������� ������?")]
    public bool raiseByHalfHeight = true;
}

public class BuildingSystem : MonoBehaviour
{
    public enum BuildMode { None, Residential, Commercial, Industrial, Road, Decoration }

    [Header("������� �����")]
    public BuildMode currentMode = BuildMode.None;

    [Header("�������")]
    public GameObject residentialPrefab;
    public GameObject commercialPrefab;
    public GameObject industrialPrefab;
    public GameObject roadPrefab;
    public GameObject decorationPrefab;

    [Header("����� ���������")]
    public float gridSize = 10f;
    public LayerMask groundLayer;
    public int residentialCost = 1000;
    public int commercialCost = 1500;
    public int industrialCost = 2000;
    public int roadCost = 200;
    public int decorationCost = 100;


    public GameObject prefabToBuildZvezda;

    [Header("��������� ��������")]
    public BuildingSettings residentialSettings = new BuildingSettings
    {
        name = "�����",
        sizeInCells = new Vector2Int(2, 2),
        buildingScale = new Vector3(8f, 2f, 8f),
        previewScale = new Vector3(8f, 0.1f, 8f),
        positionOffsetX = 0f,
        positionOffsetZ = 0f,
        heightOffset = 0f,
        raiseByHalfHeight = true
    };

    public BuildingSettings commercialSettings = new BuildingSettings
    {
        name = "������������",
        sizeInCells = new Vector2Int(3, 3),
        buildingScale = new Vector3(10f, 3f, 10f),
        previewScale = new Vector3(10f, 0.1f, 10f),
        positionOffsetX = 0f,
        positionOffsetZ = 0f,
        heightOffset = 0f,
        raiseByHalfHeight = true
    };

    public BuildingSettings industrialSettings = new BuildingSettings
    {
        name = "������������",
        sizeInCells = new Vector2Int(4, 4),
        buildingScale = new Vector3(12f, 4f, 12f),
        previewScale = new Vector3(12f, 0.1f, 12f),
        positionOffsetX = 0f,
        positionOffsetZ = 0f,
        heightOffset = 0f,
        raiseByHalfHeight = true
    };

    public BuildingSettings roadSettings = new BuildingSettings
    {
        name = "������",
        sizeInCells = new Vector2Int(1, 1),
        buildingScale = new Vector3(1f, 0.2f, 1f),
        previewScale = new Vector3(1f, 0.1f, 1f),
        positionOffsetX = 0f,
        positionOffsetZ = 0f,
        heightOffset = 0.1f,
        raiseByHalfHeight = false
    };

    public BuildingSettings decorationSettings = new BuildingSettings
    {
        name = "���������",
        sizeInCells = new Vector2Int(1, 1),
        buildingScale = Vector3.one,
        previewScale = new Vector3(1f, 0.1f, 1f),
        positionOffsetX = 0f,
        positionOffsetZ = 0f,
        heightOffset = 0f,
        raiseByHalfHeight = false
    };

    [Header("��������� ����")]
    public float mouseOffsetX = 0f;
    public float mouseOffsetZ = 0f;

    [Header("������������")]
    public GameObject previewObject;
    public Material canBuildMaterial;
    public Material cannotBuildMaterial;

    [Header("UI ������")]
    public Button residentialButton;
    public Button commercialButton;
    public Button industrialButton;
    public Button roadButton;
    public Button decorationButton;
    public Color activeButtonColor = Color.green;
    public Color normalButtonColor = Color.white;

    [Header("��������� �����")]
    public bool enableBrushMode = true;
    public float brushPlacementDelay = 0.1f;
    public bool autoConnectRoads = true;

    [Header("������� ������� ������")]
    private Dictionary<Vector2Int, GameObject> occupiedCells = new Dictionary<Vector2Int, GameObject>();

    [Header("���������� ������")]
    public List<BuildingPreset> uniqueBuildingPresets = new List<BuildingPreset>();
    public GameObject uniqueBuildingPrefab;
    public UniqueBuildingManager uniqueBuildingManager;
    public GameObject uniqueBuildingPreview;

    private Camera mainCamera;
    private GameObject currentPreview;
    private bool canPlace = false;
    private Vector3 buildPosition;
    private DemolitionSystem demolitionSystem;
    private float brushTimer = 0f;
    private Vector2Int lastPlacedCell = new Vector2Int(-1, -1);
    private bool isBrushActive = false;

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
        Initialize();
    }

    

    public void Initialize()
    {
        mainCamera = Camera.main;
        demolitionSystem = FindObjectOfType<DemolitionSystem>();

        if (previewObject)
        {
            if (currentPreview != null)
            {
                Destroy(currentPreview);
            }
            currentPreview = Instantiate(previewObject);
            currentPreview.SetActive(false);
        }

        RegisterExistingBuildings();
        UpdateButtonColors();

        // ��������� ����������� ������
        SetupButtonListeners();

        Debug.Log("BuildingSystem ���������������");
    }

    void SetupButtonListeners()
    {
        if (residentialButton)
        {
            residentialButton.onClick.RemoveAllListeners();
            residentialButton.onClick.AddListener(() => {
                Debug.Log("������ ������ ����� ������");
                ToggleBuildMode(BuildMode.Residential);
            });
        }

        if (commercialButton)
        {
            commercialButton.onClick.RemoveAllListeners();
            commercialButton.onClick.AddListener(() => {
                Debug.Log("������ ������ ������������ ������");
                ToggleBuildMode(BuildMode.Commercial);
            });
        }

        if (industrialButton)
        {
            industrialButton.onClick.RemoveAllListeners();
            industrialButton.onClick.AddListener(() => {
                Debug.Log("������ ������ ������������ ������");
                ToggleBuildMode(BuildMode.Industrial);
            });
        }

        if (roadButton)
        {
            roadButton.onClick.RemoveAllListeners();
            roadButton.onClick.AddListener(() => {
                Debug.Log("������ ������ �����");
                ToggleBuildMode(BuildMode.Road);
            });
        }

        if (decorationButton)
        {
            decorationButton.onClick.RemoveAllListeners();
            decorationButton.onClick.AddListener(() => {
                Debug.Log("������ ������ ���������");
                ToggleBuildMode(BuildMode.Decoration);
            });
        }
    }
    void SetupUniqueBuilding(GameObject building, BuildingPreset preset)
    {
        // ��������� UniqueBuildingBehaviour
        UniqueBuildingBehaviour uniqueBuilding = building.GetComponent<UniqueBuildingBehaviour>();
        if (uniqueBuilding == null)
        {
            uniqueBuilding = building.AddComponent<UniqueBuildingBehaviour>();
        }

        uniqueBuilding.buildingPreset = preset;

        // ��������� ZoneBehaviour
        ZoneBehaviour zone = building.GetComponent<ZoneBehaviour>();
        if (zone == null)
        {
            zone = building.AddComponent<ZoneBehaviour>();
        }
        zone.zoneType = preset.buildingType;
    }
    public void BuildUniqueBuilding(GameObject buildingPrefab, BuildingPreset preset)
    {
        if (buildingPrefab == null || preset == null) return;

        // ��������� �������
        if (!HasResourcesForBuilding(preset))
        {
            Debug.Log("������������ �������� ��� �������������!");
            return;
        }

        // ������ ������
        GameObject building = Instantiate(buildingPrefab, buildPosition, Quaternion.identity);

        // ����������� �� �������
        UniqueBuildingBehaviour uniqueBuilding = building.GetComponent<UniqueBuildingBehaviour>();
        if (uniqueBuilding != null)
        {
            uniqueBuilding.buildingPreset = preset;
        }

        // �������� �������
        SpendResourcesForBuilding(preset);
    }

    bool HasResourcesForBuilding(BuildingPreset preset)
    {
        if (ResourceManagerStrat.Instance == null) return false;

        if (!ResourceManagerStrat.Instance.HasEnoughResource(ResourceType.Money, preset.buildCost))
            return false;
        if (!ResourceManagerStrat.Instance.HasEnoughResource(ResourceType.Wood, preset.woodCost))
            return false;
        if (!ResourceManagerStrat.Instance.HasEnoughResource(ResourceType.Fuel, preset.fuelCost))
            return false;

        return true;
    }

    void SpendResourcesForBuilding(BuildingPreset preset)
    {
        if (ResourceManagerStrat.Instance == null) return;

        ResourceManagerStrat.Instance.ModifyResource(ResourceType.Money, -preset.buildCost);
        ResourceManagerStrat.Instance.ModifyResource(ResourceType.Wood, -preset.woodCost);
        ResourceManagerStrat.Instance.ModifyResource(ResourceType.Fuel, -preset.fuelCost);
    }

    void ToggleBuildMode(BuildMode mode)
    {
        if (currentMode == mode)
        {
            CancelBuildMode();
            Debug.Log($"����� {mode} �������");
        }
        else
        {
            SetBuildMode(mode);
            Debug.Log($"���������� ����� {mode}");
        }
    }

    // ��������� ������ ��� UIManager
    public void SetResidentialMode()
    {
        ToggleBuildMode(BuildMode.Residential);
    }

    public void SetCommercialMode()
    {
        ToggleBuildMode(BuildMode.Commercial);
    }

    public void SetIndustrialMode()
    {
        ToggleBuildMode(BuildMode.Industrial);
    }

    public void SetRoadMode()
    {
        ToggleBuildMode(BuildMode.Road);
    }

    public void SetDecorationMode()
    {
        ToggleBuildMode(BuildMode.Decoration);
    }

    // �������� ���� ����� � ����� BuildingSystem
    public void SetUniqueBuildingMode(GameObject buildingPrefab)
    {
        // �������� ������� �����
        CancelBuildMode();

        // ������������� ����� ��������� � ���������� ��������
        currentMode = BuildMode.Decoration;
        decorationPrefab = buildingPrefab;

        // ��������� ������ UI
        UpdateButtonColors();

        Debug.Log($"����� ����������� ������: {buildingPrefab.name}");
    }

    void Update()
    {
        if (currentMode == BuildMode.Decoration && uniqueBuildingManager != null &&
    uniqueBuildingManager.selectedBuilding != null)
        {
            // ���������� ���������� ������ ������ ������� ���������
        }

        /*case BuildMode.Decoration:

            if (uniqueBuildingPresets.Count > 0)
            {

            }
            else
            {
                DecorationBehaviour decoration = building.GetComponent<DecorationBehaviour>();
                if (decoration == null)
                {
                    decoration = building.AddComponent<DecorationBehaviour>();
                    decoration.decorationName = "���������";
                    decoration.decorationType = DecorationBehaviour.DecorationType.Other;
                }
            }
        break;*/
        if (currentMode != BuildMode.None)
        {
            // ������������� ������, ���� ��� ��������
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                if (mainCamera == null)
                {
                    Debug.LogWarning("������ �� �������!");
                    return;
                }
            }

            UpdateBuildingPreview();

            // ���������, ������ �� ����� ������ ����
            if (Input.GetMouseButton(0) && canPlace && !IsPointerOverUI())
            {
                if (enableBrushMode)
                {
                    // ����� �����: ��������� � ���������
                    if (brushTimer <= 0)
                    {
                        Vector2Int currentCell = GetCellFromPosition(buildPosition);

                        // ���������, ����� �� ��������� ������ � ����� ������
                        if (currentCell != lastPlacedCell)
                        {
                            PlaceBuilding();
                            lastPlacedCell = currentCell;
                            brushTimer = brushPlacementDelay;
                        }
                    }
                    else
                    {
                        brushTimer -= Time.deltaTime;
                    }

                    isBrushActive = true;
                }
                else
                {
                    // ������ �����: ��������� �� �����
                    if (Input.GetMouseButtonDown(0))
                    {
                        PlaceBuilding();
                    }
                }
            }
            else if (Input.GetMouseButtonUp(0))
            {
                // ���������� ��� ���������� ������
                isBrushActive = false;
                lastPlacedCell = new Vector2Int(-1, -1);
                brushTimer = 0f;
            }

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                CancelBuildMode();
            }
        }
    }

    Vector2Int GetCellFromPosition(Vector3 position)
    {
        int cellX = Mathf.FloorToInt(position.x / gridSize);
        int cellZ = Mathf.FloorToInt(position.z / gridSize);
        return new Vector2Int(cellX, cellZ);
    }

    void UpdateBuildingPreview()
    {
        if (!currentPreview || !mainCamera)
        {
            if (currentPreview == null && previewObject != null)
            {
                currentPreview = Instantiate(previewObject);
                currentPreview.SetActive(false);
            }
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000f, groundLayer))
        {
            buildPosition = GetGridPosition(hit.point);
            BuildingSettings settings = GetBuildingSettings(currentMode);
            Vector3 previewPosition = buildPosition;
            previewPosition.y = 0.1f;

            currentPreview.SetActive(true);
            currentPreview.transform.position = previewPosition;
            currentPreview.transform.localScale = GetPreviewSize(currentMode);

            canPlace = CanPlaceBuilding(buildPosition, currentMode);

            Renderer renderer = currentPreview.GetComponent<Renderer>();
            if (renderer)
            {
                renderer.material = canPlace ? canBuildMaterial : cannotBuildMaterial;
            }
        }
        else
        {
            currentPreview.SetActive(false);
        }
    }

    Vector3 GetGridPosition(Vector3 position)
    {
        position.x += mouseOffsetX;
        position.z += mouseOffsetZ;

        float gridX = Mathf.Floor(position.x / gridSize) * gridSize + gridSize / 2f;
        float gridZ = Mathf.Floor(position.z / gridSize) * gridSize + gridSize / 2f;

        return new Vector3(gridX, 0, gridZ);
    }

    bool CanPlaceBuilding(Vector3 position, BuildMode mode)
    {
        List<Vector2Int> cellsToCheck = GetCellsForBuilding(position, mode);

        foreach (Vector2Int cell in cellsToCheck)
        {
            if (occupiedCells.ContainsKey(cell))
            {
                GameObject occupyingBuilding = occupiedCells[cell];
                if (occupyingBuilding != null && occupyingBuilding.activeSelf)
                {
                    return false;
                }
            }
        }

        BuildingSettings settings = GetBuildingSettings(mode);
        Vector3 halfSize = new Vector3(
            settings.buildingScale.x / 2f * 0.9f,
            0.5f,
            settings.buildingScale.z / 2f * 0.9f
        );

        Collider[] colliders = Physics.OverlapBox(
            position + Vector3.up * 0.5f,
            halfSize
        );

        foreach (Collider col in colliders)
        {
            if (col.CompareTag("Ground") ||
                col.gameObject == currentPreview ||
                col.transform.IsChildOf(currentPreview.transform) ||
                col.gameObject.layer == LayerMask.NameToLayer("Ignore Raycast"))
            {
                continue;
            }

            DecorationBehaviour decoration = col.GetComponent<DecorationBehaviour>();
            if (decoration != null)
            {
                if (mode != BuildMode.Decoration)
                {
                    return false;
                }
            }

            ZoneBehaviour zone = col.GetComponent<ZoneBehaviour>();
            if (zone != null)
            {
                return false;
            }

            HouseBehaviour house = col.GetComponent<HouseBehaviour>();
            if (house != null)
            {
                return false;
            }
        }

        return true;
    }

    List<Vector2Int> GetCellsForBuilding(Vector3 position, BuildMode mode)
    {
        List<Vector2Int> cells = new List<Vector2Int>();

        BuildingSettings settings = GetBuildingSettings(mode);
        Vector2Int size = settings.sizeInCells;

        int cellX = Mathf.FloorToInt(position.x / gridSize);
        int cellZ = Mathf.FloorToInt(position.z / gridSize);

        int startX = cellX - size.x / 2;
        int startZ = cellZ - size.y / 2;

        if (size.x % 2 == 0) startX += 1;
        if (size.y % 2 == 0) startZ += 1;

        for (int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.y; z++)
            {
                cells.Add(new Vector2Int(startX + x, startZ + z));
            }
        }

        return cells;
    }

    void OccupyCells(List<Vector2Int> cells, GameObject building)
    {
        foreach (Vector2Int cell in cells)
        {
            if (!occupiedCells.ContainsKey(cell))
            {
                occupiedCells.Add(cell, building);
            }
            else
            {
                occupiedCells[cell] = building;
            }
        }
    }

    public void FreeCells(GameObject building)
    {
        List<Vector2Int> cellsToRemove = new List<Vector2Int>();

        foreach (var kvp in occupiedCells)
        {
            if (kvp.Value == building)
            {
                cellsToRemove.Add(kvp.Key);
            }
        }

        foreach (Vector2Int cell in cellsToRemove)
        {
            occupiedCells.Remove(cell);
        }
    }

    void PlaceBuilding()
    {
        int cost = GetCost(currentMode);
        GameObject prefabToBuild = GetPrefab(currentMode);
        if (!prefabToBuild)
        {
            Debug.LogError("�� �������� ������!");
            return;
        }
        if (prefabToBuild == prefabToBuildZvezda)
        {
            cost = 50000;
        }

        
        Debug.Log($"������� ������������� {currentMode}. ���������: {cost}");

        if (ResourceManagerStrat.Instance == null)
        {
            Debug.LogError("ResourceManagerStrat.Instance = null");
            return;
        }

        if (ResourceManagerStrat.Instance &&
            !ResourceManagerStrat.Instance.HasEnoughResource(ResourceType.Money, cost))
        {
            Debug.Log("������������ �����!");
            return;
        }

        GameObject newBuilding = Instantiate(prefabToBuild, buildPosition, Quaternion.identity);

        BuildingSettings settings = GetBuildingSettings(currentMode);
        newBuilding.transform.localScale = settings.buildingScale;

        if (settings.raiseByHalfHeight)
        {
            newBuilding.transform.position += new Vector3(0, settings.buildingScale.y / 2f, 0);
        }
        newBuilding.transform.position += new Vector3(0, settings.heightOffset, 0);

        List<Vector2Int> occupiedCellsList = GetCellsForBuilding(buildPosition, currentMode);
        OccupyCells(occupiedCellsList, newBuilding);

        SetupBuildingComponents(newBuilding);

        if (ResourceManagerStrat.Instance)
        {
            ResourceManagerStrat.Instance.ModifyResource(ResourceType.Money, -cost);
        }

        // �������������� ���������� �����
        if (currentMode == BuildMode.Road && autoConnectRoads)
        {
            StartCoroutine(DelayedRoadConnection(newBuilding));
        }

        Debug.Log($"���������: {currentMode} � ������� {buildPosition}");
    }

    System.Collections.IEnumerator DelayedRoadConnection(GameObject newBuilding)
    {
        yield return new WaitForSeconds(0.1f);
        ZoneBehaviour roadZone = newBuilding.GetComponent<ZoneBehaviour>();
        if (roadZone != null)
        {
            roadZone.UpdateRoadType(true);
        }

        if (RoadPathManager.Instance != null)
        {
            RoadPathManager.Instance.RefreshRoadNetwork();
        }
    }

    void SetupBuildingComponents(GameObject building)
    {
        switch (currentMode)
        {
            case BuildMode.Residential:
                ZoneBehaviour residentialZone = building.GetComponent<ZoneBehaviour>();
                if (residentialZone == null) residentialZone = building.AddComponent<ZoneBehaviour>();
                residentialZone.zoneType = ZoneBehaviour.BuildingType.Residential;

                if (building.GetComponent<HouseBehaviour>() == null)
                {
                    HouseBehaviour house = building.AddComponent<HouseBehaviour>();
                    house.maxResidents = 10;
                    house.spawnInterval = 30f;
                }
                break;

            case BuildMode.Commercial:
                ZoneBehaviour commercialZone = building.GetComponent<ZoneBehaviour>();
                if (commercialZone == null) commercialZone = building.AddComponent<ZoneBehaviour>();
                commercialZone.zoneType = ZoneBehaviour.BuildingType.Commercial;

                if (building.GetComponent<CommercialBuildingBehaviour>() == null)
                {
                    CommercialBuildingBehaviour commercial = building.AddComponent<CommercialBuildingBehaviour>();
                    commercial.maxWorkers = 8;
                    commercial.incomePerWorker = 10f;
                }
                break;

            case BuildMode.Industrial:
                ZoneBehaviour industrialZone = building.GetComponent<ZoneBehaviour>();
                if (industrialZone == null) industrialZone = building.AddComponent<ZoneBehaviour>();
                industrialZone.zoneType = ZoneBehaviour.BuildingType.Industrial;

                if (building.GetComponent<IndustrialBuildingBehaviour>() == null)
                {
                    IndustrialBuildingBehaviour industrial = building.AddComponent<IndustrialBuildingBehaviour>();
                    industrial.maxWorkers = 12;
                    industrial.incomePerWorker = 15f;
                }
                break;

            case BuildMode.Road:
                ZoneBehaviour roadZone = building.GetComponent<ZoneBehaviour>();
                if (roadZone == null) roadZone = building.AddComponent<ZoneBehaviour>();
                roadZone.zoneType = ZoneBehaviour.BuildingType.Road;

                StartCoroutine(DelayedRoadSetup(building, roadZone));
                break;

            case BuildMode.Decoration:
                DecorationBehaviour decoration = building.GetComponent<DecorationBehaviour>();
                if (decoration == null)
                {
                    decoration = building.AddComponent<DecorationBehaviour>();
                    decoration.decorationName = "���������";
                    decoration.decorationType = DecorationBehaviour.DecorationType.Other;
                }
                break;
        }
    }

    System.Collections.IEnumerator DelayedRoadSetup(GameObject building, ZoneBehaviour zone)
    {
        yield return null;
        zone.UpdateRoadType(true);

        if (RoadPathManager.Instance != null)
        {
            RoadPathManager.Instance.RefreshRoadNetwork();
        }
    }

    GameObject GetPrefab(BuildMode mode)
    {
        switch (mode)
        {
            case BuildMode.Residential: return residentialPrefab;
            case BuildMode.Commercial: return commercialPrefab;
            case BuildMode.Industrial: return industrialPrefab;
            case BuildMode.Road: return roadPrefab;
            case BuildMode.Decoration: return decorationPrefab;
            default: return null;
        }
    }

    int GetCost(BuildMode mode)
    {
        switch (mode)
        {
            case BuildMode.Residential: return residentialCost;
            case BuildMode.Commercial: return commercialCost;
            case BuildMode.Industrial: return industrialCost;
            case BuildMode.Road: return roadCost;
            case BuildMode.Decoration: return decorationCost;
            default: return 0;
        }
    }


    Vector3 GetPreviewSize(BuildMode mode)
    {
        return GetBuildingSettings(mode).previewScale;
    }

    BuildingSettings GetBuildingSettings(BuildMode mode)
    {
        switch (mode)
        {
            case BuildMode.Residential: return residentialSettings;
            case BuildMode.Commercial: return commercialSettings;
            case BuildMode.Industrial: return industrialSettings;
            case BuildMode.Road: return roadSettings;
            case BuildMode.Decoration: return decorationSettings;
            default: return new BuildingSettings();
        }
    }

    bool IsPointerOverUI()
    {
        return EventSystem.current && EventSystem.current.IsPointerOverGameObject();
    }

    public void CancelBuildMode()
    {
        currentMode = BuildMode.None;
        isBrushActive = false;
        lastPlacedCell = new Vector2Int(-1, -1);
        if (currentPreview) currentPreview.SetActive(false);
        UpdateButtonColors();
    }

    public void SetBuildMode(BuildMode mode)
    {
        // ��������� ����� ����� ���� �������� �������������
        if (demolitionSystem != null)
        {
            demolitionSystem.SetDemolitionMode(false);
        }

        currentMode = mode;

        if (currentPreview)
        {
            currentPreview.transform.localScale = GetPreviewSize(currentMode);
        }

        UpdateButtonColors();
    }

    void UpdateButtonColors()
    {
        UpdateButtonColor(residentialButton, BuildMode.Residential);
        UpdateButtonColor(commercialButton, BuildMode.Commercial);
        UpdateButtonColor(industrialButton, BuildMode.Industrial);
        UpdateButtonColor(roadButton, BuildMode.Road);
        UpdateButtonColor(decorationButton, BuildMode.Decoration);
    }

    void UpdateButtonColor(Button button, BuildMode mode)
    {
        if (button == null) return;

        Image img = button.GetComponent<Image>();
        if (img)
        {
            img.color = (currentMode == mode) ? activeButtonColor : normalButtonColor;
        }
    }

    void RegisterExistingBuildings()
    {
        ZoneBehaviour[] existingZones = FindObjectsOfType<ZoneBehaviour>();
        Debug.Log($"������� {existingZones.Length} ������������ ������ ��� �����������");

        foreach (ZoneBehaviour zone in existingZones)
        {
            BuildMode buildMode = ZoneTypeToBuildMode(zone.zoneType);
            if (buildMode == BuildMode.None) continue;

            List<Vector2Int> cells = GetCellsForBuilding(zone.transform.position, buildMode);
            OccupyCells(cells, zone.gameObject);

            if (buildMode == BuildMode.Road)
            {
                StartCoroutine(DelayedRoadSetup(zone.gameObject, zone));
            }
        }

        DecorationBehaviour[] decorations = FindObjectsOfType<DecorationBehaviour>();
        foreach (DecorationBehaviour decoration in decorations)
        {
            BuildMode buildMode = BuildMode.Decoration;
            List<Vector2Int> cells = GetCellsForBuilding(decoration.transform.position, buildMode);
            OccupyCells(cells, decoration.gameObject);
        }
    }

    BuildMode ZoneTypeToBuildMode(ZoneBehaviour.BuildingType zoneType)
    {
        switch (zoneType)
        {
            case ZoneBehaviour.BuildingType.Residential: return BuildMode.Residential;
            case ZoneBehaviour.BuildingType.Commercial: return BuildMode.Commercial;
            case ZoneBehaviour.BuildingType.Industrial: return BuildMode.Industrial;
            case ZoneBehaviour.BuildingType.Road: return BuildMode.Road;
            default: return BuildMode.None;
        }
    }

    public static BuildingSystem Instance { get; private set; }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = new Color(1, 0, 0, 0.3f);
        foreach (var kvp in occupiedCells)
        {
            if (kvp.Value == null) continue;

            Vector3 pos = new Vector3(kvp.Key.x * gridSize + gridSize / 2f, 0, kvp.Key.y * gridSize + gridSize / 2f);
            Gizmos.DrawCube(pos, new Vector3(gridSize * 0.9f, 0.1f, gridSize * 0.9f));
        }

        if (currentMode != BuildMode.None)
        {
            Gizmos.color = canPlace ? Color.green : Color.red;
            Gizmos.DrawWireSphere(buildPosition, 1f);

            List<Vector2Int> cells = GetCellsForBuilding(buildPosition, currentMode);
            Gizmos.color = new Color(0, 1, 0, 0.2f);
            foreach (Vector2Int cell in cells)
            {
                Vector3 pos = new Vector3(cell.x * gridSize + gridSize / 2f, 0.1f, cell.y * gridSize + gridSize / 2f);
                Gizmos.DrawCube(pos, new Vector3(gridSize * 0.8f, 0.1f, gridSize * 0.8f));
            }
        }
    }
}