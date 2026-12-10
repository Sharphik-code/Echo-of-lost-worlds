using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class RandomBuildingPlacer : MonoBehaviour
{
    public static RandomBuildingPlacer Instance;

    [Header("Настройки генерации")]
    public bool generateOnStart = true;
    public bool clearExistingOnGenerate = true;

    [Header("Область генерации")]
    public Vector2 generationArea = new Vector2(500f, 500f); // Размер области генерации
    public Vector2 generationCenter = Vector2.zero; // Центр области генерации

    [Header("Пресеты зданий")]
    public List<BuildingPreset> buildingPresets = new List<BuildingPreset>();

    [Header("Отладка")]
    public bool showLogs = true;
    public bool showDebugGrid = true;
    public bool showGenerationArea = true;

    private BuildingSystem buildingSystem;
    private List<GameObject> spawnedBuildings = new List<GameObject>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        buildingSystem = BuildingSystem.Instance;
        if (buildingSystem == null)
        {
            Debug.LogError("BuildingSystem не найден!");
            enabled = false;
            return;
        }
    }

    void Start()
    {
        if (generateOnStart)
        {
            GenerateAllBuildings();
        }
    }

    [ContextMenu("Сгенерировать все здания")]
    public void GenerateAllBuildings()
    {
        if (clearExistingOnGenerate)
        {
            ClearAllBuildings();
        }

        if (showLogs) Debug.Log("=== Начало генерации зданий ===");

        // Генерируем дороги первыми
        GenerateRoads();

        // Генерируем остальные здания
        foreach (var preset in buildingPresets)
        {
            if (preset.buildingType == ZoneBehaviour.BuildingType.Road) continue;

            int buildingsToPlace = preset.useFixedCount ?
                Random.Range(preset.minCount, preset.maxCount + 1) :
                CalculateCountFromProbability(preset);

            if (showLogs) Debug.Log($"Генерация {preset.displayName}: {buildingsToPlace} зданий");

            int placedCount = 0;
            int maxAttempts = buildingsToPlace * 200; // Увеличиваем попытки

            while (placedCount < buildingsToPlace && maxAttempts > 0)
            {
                maxAttempts--;

                if (TryPlaceRandomBuilding(preset))
                {
                    placedCount++;
                }
            }

            if (showLogs) Debug.Log($"Размещено {placedCount}/{buildingsToPlace} {preset.displayName}");
        }

        if (showLogs) Debug.Log($"=== Генерация завершена. Всего зданий: {spawnedBuildings.Count} ===");

        // Обновляем дорожную сеть
        UpdateRoadNetwork();
    }

    void GenerateRoads()
    {
        var roadPreset = buildingPresets.FirstOrDefault(p => p.buildingType == ZoneBehaviour.BuildingType.Road);
        if (roadPreset == null) return;

        int roadsToPlace = Random.Range(roadPreset.minCount, roadPreset.maxCount + 1);

        if (showLogs) Debug.Log($"Генерация дорог: планируется {roadsToPlace} шт");

        // Создаем основную дорожную сеть на ВСЕЙ области генерации
        float gridSize = buildingSystem.gridSize;

        // Рассчитываем количество клеток по X и Z
        int cellsX = Mathf.FloorToInt(generationArea.x / gridSize);
        int cellsZ = Mathf.FloorToInt(generationArea.y / gridSize);

        // Создаем сетку дорог по всей области
        for (int x = -cellsX / 2; x <= cellsX / 2; x++)
        {
            for (int z = -cellsZ / 2; z <= cellsZ / 2; z++)
            {
                // Пропускаем некоторые клетки для разнообразия (чем дальше от центра, тем реже)
                float distanceFromCenter = Mathf.Sqrt(x * x + z * z);
                float skipChance = Mathf.Clamp01(distanceFromCenter / (Mathf.Max(cellsX, cellsZ) / 2f));

                if (Random.value < skipChance * 0.7f) continue;

                Vector3 position = new Vector3(
                    generationCenter.x + x * gridSize + gridSize / 2f,
                    0,
                    generationCenter.y + z * gridSize + gridSize / 2f
                );

                BuildingSystem.BuildMode buildMode = BuildingSystem.BuildMode.Road;

                if (CanPlaceAtGridPosition(position, buildMode))
                {
                    GameObject road = CreateBuildingAtPosition(position, buildMode);
                    if (road != null)
                    {
                        SetupRoad(road, roadPreset);
                        spawnedBuildings.Add(road);
                    }
                }
            }
        }

        if (showLogs) Debug.Log($"Сгенерировано дорог: {spawnedBuildings.Count(b => b.GetComponent<ZoneBehaviour>()?.zoneType == ZoneBehaviour.BuildingType.Road)}");
    }

    bool TryPlaceRandomBuilding(BuildingPreset preset)
    {
        // Получаем случайную позицию на сетке в пределах ВСЕЙ области
        Vector3 randomPosition = GetRandomPositionInArea();

        // Для декораций используем специальную проверку
        if (preset.isDecoration)
        {
            return TryPlaceDecoration(preset, randomPosition);
        }

        // Для обычных зданий конвертируем тип в BuildMode
        BuildingSystem.BuildMode buildMode = ConvertToBuildMode(preset.buildingType);

        // Проверяем доступ к дороге если требуется
        if (preset.requireRoadAccess && !HasRoadAccess(randomPosition, preset.minDistanceFromRoad))
            return false;

        // Проверяем расстояние до других зданий
        if (preset.minDistanceFromOtherBuildings > 0 &&
            IsTooCloseToOtherBuildings(randomPosition, preset.minDistanceFromOtherBuildings, buildMode))
            return false;

        // Проверяем, можно ли разместить
        if (CanPlaceAtGridPosition(randomPosition, buildMode))
        {
            GameObject building = CreateBuildingAtPosition(randomPosition, buildMode);
            if (building != null)
            {
                // Настраиваем здание
                SetupBuilding(building, preset);
                spawnedBuildings.Add(building);
                return true;
            }
        }

        return false;
    }

    Vector3 GetRandomPositionInArea()
    {
        if (buildingSystem == null) return Vector3.zero;

        float gridSize = buildingSystem.gridSize;

        // Случайная позиция в пределах ВСЕЙ области генерации
        Vector3 randomPos = new Vector3(
            Random.Range(generationCenter.x - generationArea.x / 2, generationCenter.x + generationArea.x / 2),
            0,
            Random.Range(generationCenter.y - generationArea.y / 2, generationCenter.y + generationArea.y / 2)
        );

        // Привязываем к сетке как в BuildingSystem
        float gridX = Mathf.Floor(randomPos.x / gridSize) * gridSize + gridSize / 2f;
        float gridZ = Mathf.Floor(randomPos.z / gridSize) * gridSize + gridSize / 2f;

        return new Vector3(gridX, 0, gridZ);
    }

    bool CanPlaceAtGridPosition(Vector3 gridPosition, BuildingSystem.BuildMode mode)
    {
        if (buildingSystem == null) return false;

        // Получаем размеры здания
        Vector2Int size = GetBuildingSize(mode);

        // Проверяем клетки
        List<Vector2Int> cells = GetCellsForBuilding(gridPosition, size);

        foreach (Vector2Int cell in cells)
        {
            // Проверяем физические коллизии
            Vector3 cellCenter = new Vector3(
                cell.x * buildingSystem.gridSize + buildingSystem.gridSize / 2f,
                0,
                cell.y * buildingSystem.gridSize + buildingSystem.gridSize / 2f
            );

            float checkSize = buildingSystem.gridSize * 0.8f / 2f;

            Collider[] colliders = Physics.OverlapBox(
                cellCenter + Vector3.up * 0.5f,
                new Vector3(checkSize, 5f, checkSize)
            );

            foreach (Collider col in colliders)
            {
                // Пропускаем землю и декорации
                if (col.CompareTag("Ground") || col.CompareTag("Decoration"))
                    continue;

                ZoneBehaviour zone = col.GetComponent<ZoneBehaviour>();
                HouseBehaviour house = col.GetComponent<HouseBehaviour>();
                DecorationBehaviour decoration = col.GetComponent<DecorationBehaviour>();

                if (zone != null || house != null || decoration != null)
                {
                    return false;
                }
            }
        }

        return true;
    }

    List<Vector2Int> GetCellsForBuilding(Vector3 position, Vector2Int size)
    {
        List<Vector2Int> cells = new List<Vector2Int>();

        int cellX = Mathf.FloorToInt(position.x / buildingSystem.gridSize);
        int cellZ = Mathf.FloorToInt(position.z / buildingSystem.gridSize);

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

    GameObject CreateBuildingAtPosition(Vector3 position, BuildingSystem.BuildMode buildMode)
    {
        if (buildingSystem == null) return null;

        // Получаем префаб из BuildingSystem
        GameObject prefab = GetPrefabForBuildMode(buildMode);
        if (prefab == null) return null;

        // Создаем здание
        GameObject building = Instantiate(prefab, position, Quaternion.identity);

        // Применяем настройки масштаба
        Vector3 scale = GetBuildingScale(buildMode);
        building.transform.localScale = scale;

        // Применяем высоту
        float heightOffset = GetBuildingHeightOffset(buildMode);
        bool raiseByHalfHeight = ShouldRaiseByHalfHeight(buildMode);

        if (raiseByHalfHeight)
        {
            building.transform.position += new Vector3(0, scale.y / 2f, 0);
        }
        building.transform.position += new Vector3(0, heightOffset, 0);

        return building;
    }

    GameObject GetPrefabForBuildMode(BuildingSystem.BuildMode mode)
    {
        switch (mode)
        {
            case BuildingSystem.BuildMode.Residential:
                return buildingSystem.residentialPrefab;
            case BuildingSystem.BuildMode.Commercial:
                return buildingSystem.commercialPrefab;
            case BuildingSystem.BuildMode.Industrial:
                return buildingSystem.industrialPrefab;
            case BuildingSystem.BuildMode.Road:
                return buildingSystem.roadPrefab;
            case BuildingSystem.BuildMode.Decoration:
                return buildingSystem.decorationPrefab;
            default:
                return null;
        }
    }

    Vector2Int GetBuildingSize(BuildingSystem.BuildMode mode)
    {
        switch (mode)
        {
            case BuildingSystem.BuildMode.Residential:
                return buildingSystem.residentialSettings.sizeInCells;
            case BuildingSystem.BuildMode.Commercial:
                return buildingSystem.commercialSettings.sizeInCells;
            case BuildingSystem.BuildMode.Industrial:
                return buildingSystem.industrialSettings.sizeInCells;
            case BuildingSystem.BuildMode.Road:
                return buildingSystem.roadSettings.sizeInCells;
            case BuildingSystem.BuildMode.Decoration:
                return buildingSystem.decorationSettings.sizeInCells;
            default:
                return Vector2Int.one;
        }
    }

    Vector3 GetBuildingScale(BuildingSystem.BuildMode mode)
    {
        switch (mode)
        {
            case BuildingSystem.BuildMode.Residential:
                return buildingSystem.residentialSettings.buildingScale;
            case BuildingSystem.BuildMode.Commercial:
                return buildingSystem.commercialSettings.buildingScale;
            case BuildingSystem.BuildMode.Industrial:
                return buildingSystem.industrialSettings.buildingScale;
            case BuildingSystem.BuildMode.Road:
                return buildingSystem.roadSettings.buildingScale;
            case BuildingSystem.BuildMode.Decoration:
                return buildingSystem.decorationSettings.buildingScale;
            default:
                return Vector3.one;
        }
    }

    float GetBuildingHeightOffset(BuildingSystem.BuildMode mode)
    {
        switch (mode)
        {
            case BuildingSystem.BuildMode.Residential:
                return buildingSystem.residentialSettings.heightOffset;
            case BuildingSystem.BuildMode.Commercial:
                return buildingSystem.commercialSettings.heightOffset;
            case BuildingSystem.BuildMode.Industrial:
                return buildingSystem.industrialSettings.heightOffset;
            case BuildingSystem.BuildMode.Road:
                return buildingSystem.roadSettings.heightOffset;
            case BuildingSystem.BuildMode.Decoration:
                return buildingSystem.decorationSettings.heightOffset;
            default:
                return 0f;
        }
    }

    bool ShouldRaiseByHalfHeight(BuildingSystem.BuildMode mode)
    {
        switch (mode)
        {
            case BuildingSystem.BuildMode.Residential:
                return buildingSystem.residentialSettings.raiseByHalfHeight;
            case BuildingSystem.BuildMode.Commercial:
                return buildingSystem.commercialSettings.raiseByHalfHeight;
            case BuildingSystem.BuildMode.Industrial:
                return buildingSystem.industrialSettings.raiseByHalfHeight;
            case BuildingSystem.BuildMode.Road:
                return buildingSystem.roadSettings.raiseByHalfHeight;
            case BuildingSystem.BuildMode.Decoration:
                return buildingSystem.decorationSettings.raiseByHalfHeight;
            default:
                return false;
        }
    }

    void SetupBuilding(GameObject building, BuildingPreset preset)
    {
        // Для обычных зданий добавляем ZoneBehaviour
        if (!preset.isDecoration)
        {
            ZoneBehaviour zone = building.GetComponent<ZoneBehaviour>();
            if (zone == null) zone = building.AddComponent<ZoneBehaviour>();

            zone.zoneType = preset.buildingType;

            // Настраиваем специфичные компоненты
            switch (preset.buildingType)
            {
                case ZoneBehaviour.BuildingType.Residential:
                    SetupHouse(building, preset);
                    break;

                case ZoneBehaviour.BuildingType.Commercial:
                    SetupCommercial(building, preset);
                    break;

                case ZoneBehaviour.BuildingType.Industrial:
                    SetupIndustrial(building, preset);
                    break;
            }
        }

        // Добавляем модель если указана
        if (preset.buildingModel != null)
        {
            AddBuildingModel(building, preset);
        }
    }

    void SetupHouse(GameObject building, BuildingPreset preset)
    {
        HouseBehaviour house = building.GetComponent<HouseBehaviour>();
        if (house == null) house = building.AddComponent<HouseBehaviour>();

        house.maxResidents = preset.maxResidents;
        house.spawnInterval = preset.residentSpawnInterval;

        if (preset.buildingModel != null)
        {
            house.houseModelPrefab = preset.buildingModel;
        }
    }

    void SetupCommercial(GameObject building, BuildingPreset preset)
    {
        CommercialBuildingBehaviour commercial = building.GetComponent<CommercialBuildingBehaviour>();
        if (commercial == null) commercial = building.AddComponent<CommercialBuildingBehaviour>();

        commercial.maxWorkers = preset.maxWorkers;
        commercial.incomePerWorker = preset.incomePerWorker;

        if (preset.buildingModel != null)
        {
            commercial.buildingModelPrefab = preset.buildingModel;
        }
    }

    void SetupIndustrial(GameObject building, BuildingPreset preset)
    {
        IndustrialBuildingBehaviour industrial = building.GetComponent<IndustrialBuildingBehaviour>();
        if (industrial == null) industrial = building.AddComponent<IndustrialBuildingBehaviour>();

        industrial.maxWorkers = preset.maxWorkers;
        industrial.incomePerWorker = preset.incomePerWorker;
        industrial.goodsProductionPerWorker = preset.goodsProduction;

        if (preset.buildingModel != null)
        {
            industrial.buildingModelPrefab = preset.buildingModel;
        }
    }

    void SetupRoad(GameObject road, BuildingPreset preset)
    {
        ZoneBehaviour zone = road.GetComponent<ZoneBehaviour>();
        if (zone == null) zone = road.AddComponent<ZoneBehaviour>();

        zone.zoneType = ZoneBehaviour.BuildingType.Road;

        // Обновляем тип дороги
        StartCoroutine(DelayedRoadUpdate(road));
    }

    System.Collections.IEnumerator DelayedRoadUpdate(GameObject road)
    {
        yield return new WaitForSeconds(0.1f);

        ZoneBehaviour zone = road.GetComponent<ZoneBehaviour>();
        if (zone != null)
        {
            zone.UpdateRoadType(true);
        }
    }

    bool TryPlaceDecoration(BuildingPreset preset, Vector3 position)
    {
        // Для декораций используем BuildingSystem.BuildMode.Decoration
        BuildingSystem.BuildMode buildMode = BuildingSystem.BuildMode.Decoration;

        // Декорации можно ставить ближе друг к другу
        if (preset.minDistanceFromOtherBuildings > 0)
        {
            // Проверяем только расстояние до НЕ-декораций
            foreach (GameObject building in spawnedBuildings)
            {
                if (building == null) continue;

                // Если это декорация - пропускаем (можно ставить ближе)
                if (building.GetComponent<DecorationBehaviour>() != null)
                    continue;

                float distance = Vector3.Distance(position, building.transform.position);
                if (distance < preset.minDistanceFromOtherBuildings)
                {
                    return false;
                }
            }
        }

        // Используем стандартную проверку
        if (CanPlaceAtGridPosition(position, buildMode))
        {
            GameObject decoration = CreateBuildingAtPosition(position, buildMode);
            if (decoration != null)
            {
                // Настраиваем декорацию
                SetupDecoration(decoration, preset);
                spawnedBuildings.Add(decoration);
                return true;
            }
        }

        return false;
    }

    void SetupDecoration(GameObject decoration, BuildingPreset preset)
    {
        DecorationBehaviour deco = decoration.GetComponent<DecorationBehaviour>();
        if (deco == null) deco = decoration.AddComponent<DecorationBehaviour>();

        deco.decorationName = preset.displayName;
        deco.decorationType = preset.decorationType;

        // Добавляем модель если указана
        if (preset.buildingModel != null)
        {
            AddDecorationModel(decoration, preset);
        }
    }

    void AddBuildingModel(GameObject building, BuildingPreset preset)
    {
        if (preset.buildingModel == null) return;

        // Ищем существующую модель для замены
        foreach (Transform child in building.transform)
        {
            if (child.GetComponent<MeshRenderer>() != null)
            {
                Destroy(child.gameObject);
            }
        }

        // Создаем новую модель
        GameObject model = Instantiate(
            preset.buildingModel,
            building.transform.position + preset.modelPositionOffset,
            Quaternion.Euler(preset.modelRotationOffset),
            building.transform
        );

        model.transform.localScale = preset.modelScale;
    }

    void AddDecorationModel(GameObject decoration, BuildingPreset preset)
    {
        if (preset.buildingModel == null) return;

        // Удаляем стандартную модель декорации если есть
        foreach (Transform child in decoration.transform)
        {
            if (child.GetComponent<MeshRenderer>() != null)
            {
                Destroy(child.gameObject);
            }
        }

        // Создаем новую модель
        GameObject model = Instantiate(
            preset.buildingModel,
            decoration.transform.position + preset.modelPositionOffset,
            Quaternion.Euler(preset.modelRotationOffset),
            decoration.transform
        );

        model.transform.localScale = preset.modelScale;
    }

    bool HasRoadAccess(Vector3 position, float maxDistance)
    {
        Collider[] colliders = Physics.OverlapSphere(position, maxDistance);

        foreach (Collider col in colliders)
        {
            ZoneBehaviour zone = col.GetComponent<ZoneBehaviour>();
            if (zone != null && zone.zoneType == ZoneBehaviour.BuildingType.Road)
            {
                return true;
            }
        }

        return false;
    }

    bool IsTooCloseToOtherBuildings(Vector3 position, float minDistance, BuildingSystem.BuildMode buildMode)
    {
        foreach (GameObject building in spawnedBuildings)
        {
            if (building == null) continue;

            float distance = Vector3.Distance(position, building.transform.position);
            if (distance < minDistance)
            {
                return true;
            }
        }

        return false;
    }

    BuildingSystem.BuildMode ConvertToBuildMode(ZoneBehaviour.BuildingType type)
    {
        switch (type)
        {
            case ZoneBehaviour.BuildingType.Residential:
                return BuildingSystem.BuildMode.Residential;
            case ZoneBehaviour.BuildingType.Commercial:
                return BuildingSystem.BuildMode.Commercial;
            case ZoneBehaviour.BuildingType.Industrial:
                return BuildingSystem.BuildMode.Industrial;
            case ZoneBehaviour.BuildingType.Road:
                return BuildingSystem.BuildMode.Road;
            default:
                return BuildingSystem.BuildMode.None;
        }
    }

    int CalculateCountFromProbability(BuildingPreset preset)
    {
        // Рассчитываем количество на основе вероятности и размера области
        float areaSize = generationArea.x * generationArea.y;
        float cellArea = buildingSystem.gridSize * buildingSystem.gridSize;
        int maxPossibleCells = Mathf.FloorToInt(areaSize / cellArea);

        int expectedCount = Mathf.RoundToInt(maxPossibleCells * preset.spawnProbability);
        return Mathf.Clamp(expectedCount, preset.minCount, preset.maxCount);
    }

    void UpdateRoadNetwork()
    {
        if (RoadPathManager.Instance != null)
        {
            StartCoroutine(DelayedRoadNetworkUpdate());
        }
    }

    System.Collections.IEnumerator DelayedRoadNetworkUpdate()
    {
        yield return new WaitForSeconds(0.5f);
        RoadPathManager.Instance.RefreshRoadNetwork();
    }

    [ContextMenu("Очистить все здания")]
    public void ClearAllBuildings()
    {
        foreach (GameObject building in spawnedBuildings)
        {
            if (building != null)
            {
                Destroy(building);
            }
        }

        spawnedBuildings.Clear();

        if (showLogs) Debug.Log("Все сгенерированные здания очищены");
    }

    void OnDrawGizmosSelected()
    {
        if (!showDebugGrid) return;

        // Рисуем область генерации
        if (showGenerationArea)
        {
            Gizmos.color = new Color(0, 1, 1, 0.3f); // Голубой с прозрачностью
            Vector3 center = new Vector3(generationCenter.x, 0, generationCenter.y);
            Vector3 size = new Vector3(generationArea.x, 0.1f, generationArea.y);
            Gizmos.DrawCube(center, size);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(center, size);
        }

        // Рисуем позиции зданий
        Gizmos.color = Color.green;
        foreach (GameObject building in spawnedBuildings)
        {
            if (building != null)
            {
                Gizmos.DrawWireSphere(building.transform.position, 1f);
            }
        }
    }
}