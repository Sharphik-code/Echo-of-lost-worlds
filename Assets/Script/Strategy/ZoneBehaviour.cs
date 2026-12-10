using UnityEngine;
using System.Collections.Generic;

public class ZoneBehaviour : MonoBehaviour
{
    public enum BuildingType { Residential, Commercial, Industrial, Road }
    public BuildingType zoneType = BuildingType.Residential;

    public enum Direction { North, East, South, West }

    [Header("Настройки")]
    public int maxWorkers = 5;
    public float taxIncome = 50f;

    [Header("Смещение модели")]
    public Vector3 modelOffset = Vector3.zero;
    public GameObject modelObject;

    [Header("Визуализация")]
    public GameObject highlightEffect;
    public Color highlightColor = Color.yellow;

    [Header("Для дорог: модели")]
    public GameObject straightModel;
    public GameObject cornerModel;
    public GameObject tIntersectionModel;
    public GameObject intersectionModel;
    public GameObject deadEndModel;

    [Header("Для дорог: настройки масштаба")]
    public bool useCustomScale = false;
    public Vector3 roadScale = new Vector3(1f, 1f, 1f);
    public Vector3 straightScale = new Vector3(1f, 1f, 1f);
    public Vector3 cornerScale = new Vector3(1f, 1f, 1f);
    public Vector3 tIntersectionScale = new Vector3(1f, 1f, 1f);
    public Vector3 intersectionScale = new Vector3(1f, 1f, 1f);
    public Vector3 deadEndScale = new Vector3(1f, 1f, 1f);

    [Header("Для дорог: настройки")]
    public float roadCheckRadius = 2f;
    public LayerMask roadLayer;

    // Для дорог
    private RoadType currentRoadType = RoadType.Straight;
    private int roadRotationY = 0;
    private bool[] roadConnections = new bool[4]; // N, E, S, W
    private GameObject currentRoadModel;
    private BuildingSystem buildingSystem;
    private Vector2Int gridPosition;

    private enum RoadType { Straight, Corner, TIntersection, Intersection, DeadEnd }

    private Renderer[] renderers;
    private Color[] originalColors;

    void Start()
    {
        ApplyModelOffset();
        CacheOriginalColors();

        if (zoneType == BuildingType.Road)
        {
            InitializeRoad();
        }

        if (zoneType == BuildingType.Road && RoadPathManager.Instance != null)
        {
            RoadPathManager.Instance.RefreshRoadNetwork();
        }
    }

    void InitializeRoad()
    {
        buildingSystem = BuildingSystem.Instance;
        if (buildingSystem == null)
        {
            buildingSystem = FindObjectOfType<BuildingSystem>();
            if (buildingSystem == null) return;
        }

        Vector3 worldPos = transform.position;
        gridPosition = new Vector2Int(
            Mathf.RoundToInt(worldPos.x / buildingSystem.gridSize),
            Mathf.RoundToInt(worldPos.z / buildingSystem.gridSize)
        );

        UpdateRoadType();

        if (RoadPathManager.Instance != null)
        {
            RoadPathManager.Instance.RegisterRoad(this, gridPosition);
        }
    }

    public void UpdateRoadType(bool updateNeighbors = false)
    {
        if (zoneType != BuildingType.Road || buildingSystem == null) return;

        // Проверяем соединения
        CheckRoadConnection(Direction.North, Vector3.forward);
        CheckRoadConnection(Direction.East, Vector3.right);
        CheckRoadConnection(Direction.South, Vector3.back);
        CheckRoadConnection(Direction.West, Vector3.left);

        // Определяем тип дороги
        int connectionCount = CountRoadConnections();

        switch (connectionCount)
        {
            case 1:
                currentRoadType = RoadType.DeadEnd;
                break;
            case 2:
                if ((roadConnections[0] && roadConnections[2]) || (roadConnections[1] && roadConnections[3]))
                {
                    currentRoadType = RoadType.Straight;
                }
                else
                {
                    currentRoadType = RoadType.Corner;
                }
                break;
            case 3:
                currentRoadType = RoadType.TIntersection;
                break;
            case 4:
                currentRoadType = RoadType.Intersection;
                break;
            default:
                currentRoadType = RoadType.Straight;
                break;
        }

        // Определяем поворот с учетом ориентации моделей по умолчанию
        DetermineRoadRotation();

        // Обновляем модель
        UpdateRoadModel();

        if (updateNeighbors)
        {
            UpdateNeighborRoads();
        }

        if (RoadPathManager.Instance != null)
        {
            RoadPathManager.Instance.UpdateRoadConnections(this, gridPosition);
        }

        // Дебаг - выводим детальную информацию
        string connections = $"N:{roadConnections[0]} E:{roadConnections[1]} S:{roadConnections[2]} W:{roadConnections[3]}";
        Debug.Log($"Дорога {name}: {currentRoadType}, Rot:{roadRotationY}°, {connections}");
    }

    void CheckRoadConnection(Direction dir, Vector3 direction)
    {
        int index = (int)dir;
        Vector3 checkPos = transform.position + direction * buildingSystem.gridSize;

        Collider[] colliders = Physics.OverlapSphere(checkPos, roadCheckRadius);
        foreach (Collider col in colliders)
        {
            ZoneBehaviour otherZone = col.GetComponent<ZoneBehaviour>();
            if (otherZone != null && otherZone != this && otherZone.zoneType == BuildingType.Road)
            {
                float distance = Vector3.Distance(transform.position, otherZone.transform.position);
                if (distance <= buildingSystem.gridSize * 1.5f)
                {
                    roadConnections[index] = true;
                    return;
                }
            }
        }

        roadConnections[index] = false;
    }

    int CountRoadConnections()
    {
        int count = 0;
        for (int i = 0; i < 4; i++)
        {
            if (roadConnections[i]) count++;
        }
        return count;
    }

    void DetermineRoadRotation()
    {
        // Сбрасываем поворот
        roadRotationY = 0;

        // Для тестирования: создадим строку с информацией о соединениях
        string connectionPattern = "";
        for (int i = 0; i < 4; i++)
        {
            connectionPattern += roadConnections[i] ? "1" : "0";
        }

        Debug.Log($"Определение поворота для {currentRoadType}. Паттерн: {connectionPattern}");

        switch (currentRoadType)
        {
            case RoadType.Straight:
                // Прямая дорога: модель по умолчанию - север-юг
                if (roadConnections[1] && roadConnections[3]) // Восток-Запад
                {
                    roadRotationY = 90;
                }
                // Север-Юг оставляем как есть (0°)
                break;

            case RoadType.Corner:
                // Угол: модель по умолчанию - Север и Восток
                // Нужно сопоставить фактические соединения с моделью
                if (roadConnections[0] && roadConnections[1]) // Север и Восток - как в модели
                {
                    roadRotationY = 0; // 0° - без поворота
                }
                else if (roadConnections[1] && roadConnections[2]) // Восток и Юг
                {
                    roadRotationY = 90; // Поворачиваем на 90°, чтобы Восток стал Севером
                }
                else if (roadConnections[2] && roadConnections[3]) // Юг и Запад
                {
                    roadRotationY = 180; // Поворачиваем на 180°, чтобы Юг стал Севером
                }
                else if (roadConnections[3] && roadConnections[0]) // Запад и Север
                {
                    roadRotationY = 270; // Поворачиваем на 270°, чтобы Запад стал Севером
                }
                else
                {
                    // Отладочная информация для нестандартных случаев
                    Debug.LogWarning($"Неизвестная комбинация угла: {connectionPattern}");

                    // Если только одно соединение (для отладки)
                    if (roadConnections[0]) roadRotationY = 0; // Север
                    else if (roadConnections[1]) roadRotationY = 90; // Восток
                    else if (roadConnections[2]) roadRotationY = 180; // Юг
                    else if (roadConnections[3]) roadRotationY = 270; // Запад
                }
                break;

            case RoadType.TIntersection:
                // Т-перекресток: модель по умолчанию - Север, Восток, Юг (без Запада)
                // Определяем, какая сторона отсутствует
                if (!roadConnections[0]) // Отсутствует Север
                {
                    // Есть: Восток, Юг, Запад
                    // Поворачиваем на 180°, чтобы Запад стал Севером
                    roadRotationY = 0;
                }
                else if (!roadConnections[1]) // Отсутствует Восток
                {
                    // Есть: Север, Юг, Запад
                    // Поворачиваем на 90°, чтобы Запад стал Востоком
                    roadRotationY = 90;
                }
                else if (!roadConnections[2]) // Отсутствует Юг
                {
                    // Есть: Север, Восток, Запад
                    // Поворачиваем на 270°, чтобы Запад стал Югом
                    roadRotationY = 180;
                }
                else if (!roadConnections[3]) // Отсутствует Юг
                {
                    // Есть: Север, Восток, Запад
                    // Поворачиваем на 270°, чтобы Запад стал Югом
                    roadRotationY = 270;
                }
                
                break;

            case RoadType.Intersection:
                // Перекресток - не требует поворота
                roadRotationY = 0;
                break;

            case RoadType.DeadEnd:
                // Тупик: модель по умолчанию - выход на Север
                if (roadConnections[0]) // Север
                {
                    roadRotationY = 0;
                }
                else if (roadConnections[1]) // Восток
                {
                    roadRotationY = 90;
                }
                else if (roadConnections[2]) // Юг
                {
                    roadRotationY = 180;
                }
                else if (roadConnections[3]) // Запад
                {
                    roadRotationY = 270;
                }
                break;
        }

        Debug.Log($"Установлен поворот: {roadRotationY}° для типа {currentRoadType}");
    }

    void UpdateRoadModel()
    {
        if (currentRoadModel != null)
        {
            Destroy(currentRoadModel);
        }

        GameObject prefabToUse = null;
        Vector3 scaleToUse = Vector3.one;

        switch (currentRoadType)
        {
            case RoadType.Straight:
                prefabToUse = straightModel;
                scaleToUse = useCustomScale ? straightScale : (buildingSystem != null ? buildingSystem.roadSettings.buildingScale : roadScale);
                break;
            case RoadType.Corner:
                prefabToUse = cornerModel;
                scaleToUse = useCustomScale ? cornerScale : (buildingSystem != null ? buildingSystem.roadSettings.buildingScale : roadScale);
                break;
            case RoadType.TIntersection:
                prefabToUse = tIntersectionModel;
                scaleToUse = useCustomScale ? tIntersectionScale : (buildingSystem != null ? buildingSystem.roadSettings.buildingScale : roadScale);
                break;
            case RoadType.Intersection:
                prefabToUse = intersectionModel;
                scaleToUse = useCustomScale ? intersectionScale : (buildingSystem != null ? buildingSystem.roadSettings.buildingScale : roadScale);
                break;
            case RoadType.DeadEnd:
                prefabToUse = deadEndModel;
                scaleToUse = useCustomScale ? deadEndScale : (buildingSystem != null ? buildingSystem.roadSettings.buildingScale : roadScale);
                break;
        }

        if (prefabToUse != null)
        {
            currentRoadModel = Instantiate(prefabToUse, transform.position,
                Quaternion.Euler(0, roadRotationY, 0), transform);

            currentRoadModel.transform.localScale = scaleToUse;

            if (buildingSystem != null && buildingSystem.roadSettings != null)
            {
                currentRoadModel.transform.position += new Vector3(
                    buildingSystem.roadSettings.positionOffsetX,
                    buildingSystem.roadSettings.heightOffset,
                    buildingSystem.roadSettings.positionOffsetZ
                );
            }
        }
        else
        {
            Debug.LogWarning($"Не назначена модель для типа дороги: {currentRoadType}");
        }
    }

    // Публичный метод для обновления соседних дорог
    public void UpdateNeighborRoads()
    {
        if (buildingSystem == null) return;

        Vector3[] directions = {
            Vector3.forward * buildingSystem.gridSize,
            Vector3.right * buildingSystem.gridSize,
            Vector3.back * buildingSystem.gridSize,
            Vector3.left * buildingSystem.gridSize
        };

        for (int i = 0; i < directions.Length; i++)
        {
            Vector3 checkPos = transform.position + directions[i];
            Collider[] colliders = Physics.OverlapSphere(checkPos, roadCheckRadius);

            foreach (Collider col in colliders)
            {
                ZoneBehaviour neighbor = col.GetComponent<ZoneBehaviour>();
                if (neighbor != null && neighbor != this && neighbor.zoneType == BuildingType.Road)
                {
                    neighbor.UpdateRoadType(false);
                }
            }
        }
    }

    // Остальные методы без изменений...
    public Vector3 GetRoadConnectionPoint(Direction dir)
    {
        if (buildingSystem == null) return transform.position;

        float offset = buildingSystem.gridSize * 0.4f;
        Vector3 basePos = transform.position;
        basePos.y = 0.1f;

        switch (dir)
        {
            case Direction.North: return basePos + Vector3.forward * offset;
            case Direction.East: return basePos + Vector3.right * offset;
            case Direction.South: return basePos + Vector3.back * offset;
            case Direction.West: return basePos + Vector3.left * offset;
            default: return basePos;
        }
    }

    public bool HasRoadConnection(Direction dir)
    {
        return roadConnections[(int)dir];
    }

    public List<ZoneBehaviour> GetConnectedRoads()
    {
        List<ZoneBehaviour> connectedRoads = new List<ZoneBehaviour>();
        if (buildingSystem == null) return connectedRoads;

        for (int i = 0; i < 4; i++)
        {
            if (roadConnections[i])
            {
                Vector3 direction = GetDirectionVector((Direction)i);
                Vector3 checkPos = transform.position + direction * buildingSystem.gridSize;

                Collider[] colliders = Physics.OverlapSphere(checkPos, roadCheckRadius);
                foreach (Collider col in colliders)
                {
                    ZoneBehaviour road = col.GetComponent<ZoneBehaviour>();
                    if (road != null && road != this && road.zoneType == BuildingType.Road)
                    {
                        connectedRoads.Add(road);
                    }
                }
            }
        }

        return connectedRoads;
    }

    public Vector3 GetDirectionVector(Direction dir)
    {
        switch (dir)
        {
            case Direction.North: return Vector3.forward;
            case Direction.East: return Vector3.right;
            case Direction.South: return Vector3.back;
            case Direction.West: return Vector3.left;
            default: return Vector3.forward;
        }
    }

    void ApplyModelOffset()
    {
        if (modelOffset == Vector3.zero) return;

        GameObject modelToOffset = modelObject;

        if (modelToOffset == null)
        {
            foreach (Transform child in transform)
            {
                if (child.GetComponent<Renderer>() != null)
                {
                    modelToOffset = child.gameObject;
                    break;
                }
            }
        }

        if (modelToOffset != null)
        {
            modelToOffset.transform.localPosition += modelOffset;
        }
        else
        {
            transform.position += modelOffset;
        }
    }

    void CacheOriginalColors()
    {
        renderers = GetComponentsInChildren<Renderer>();
        originalColors = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalColors[i] = renderers[i].material.color;
        }
    }

    public void Highlight(bool highlight)
    {
        if (renderers == null) return;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].material.color = highlight ? highlightColor : originalColors[i];
            }
        }

        if (highlightEffect)
        {
            highlightEffect.SetActive(highlight);
        }
    }

    void OnDestroy()
    {
        if (BuildingSystem.Instance != null)
        {
            BuildingSystem.Instance.FreeCells(gameObject);
        }

        if (zoneType == BuildingType.Road)
        {
            if (RoadPathManager.Instance != null)
            {
                RoadPathManager.Instance.UnregisterRoad(gridPosition);
            }

            UpdateNeighborRoads();
        }

        Debug.Log($"Здание {zoneType} уничтожено");
    }

    void OnDrawGizmosSelected()
    {
        Color zoneColor = GetZoneColor();
        Gizmos.color = zoneColor;
        Gizmos.DrawWireCube(transform.position, transform.localScale);

        if (zoneType == BuildingType.Road && Application.isPlaying)
        {
            float arrowLength = 2f;

            Gizmos.color = roadConnections[0] ? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.forward * arrowLength);

            Gizmos.color = roadConnections[1] ? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.right * arrowLength);

            Gizmos.color = roadConnections[2] ? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.back * arrowLength);

            Gizmos.color = roadConnections[3] ? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.left * arrowLength);
        }
    }

    Color GetZoneColor()
    {
        switch (zoneType)
        {
            case BuildingType.Residential: return Color.green;
            case BuildingType.Commercial: return Color.blue;
            case BuildingType.Industrial: return Color.red;
            case BuildingType.Road: return Color.gray;
            default: return Color.white;
        }
    }
}