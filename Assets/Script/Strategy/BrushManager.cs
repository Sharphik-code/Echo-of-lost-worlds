using UnityEngine;
using UnityEngine.EventSystems;

public class BrushManager : MonoBehaviour
{
    public enum BuildingType { None, Residential, Commercial, Industrial, Road }

    public static BrushManager Instance { get; private set; }

    [Header("Текущий режим")]
    public BuildingType currentType = BuildingType.None;

    [Header("Префабы зданий")]
    public GameObject residentialPrefab;
    public GameObject commercialPrefab;
    public GameObject industrialPrefab;
    public GameObject roadPrefab;

    [Header("Стоимость")]
    public int residentialCost = 500;
    public int commercialCost = 800;
    public int industrialCost = 1000;
    public int roadCost = 100;

    [Header("Настройки сетки")]
    public float gridSize = 10f;
    public LayerMask groundLayer;

    [Header("Визуализация")]
    public GameObject previewPrefab;
    public Material validMaterial;
    public Material invalidMaterial;

    [Header("Размеры построек")]
    public Vector3 residentialSize = new Vector3(8f, 2f, 8f);
    public Vector3 commercialSize = new Vector3(10f, 3f, 10f);
    public Vector3 industrialSize = new Vector3(12f, 4f, 12f);
    // Для дороги НЕ меняем размер - оставляем как в модели

    private Camera mainCamera;
    private GameObject currentPreview;
    private bool canBuild = true;
    private Vector3 lastValidPosition;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        mainCamera = Camera.main;

        // Создаем объект превью
        if (previewPrefab)
        {
            currentPreview = Instantiate(previewPrefab);
            currentPreview.SetActive(false);
        }
        else
        {
            Debug.LogError("Не назначен previewPrefab в BrushManager!");
        }
    }

    void Update()
    {
        if (currentPreview == null) return;

        if (currentType != BuildingType.None)
        {
            UpdatePreview();

            if (Input.GetMouseButtonDown(0) && canBuild && !IsPointerOverUI())
            {
                // Строим именно там, где сейчас превью
                if (currentPreview.activeSelf)
                {
                    BuildAtPosition(lastValidPosition);
                }
            }

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                CancelBuilding();
            }
        }
    }

    void UpdatePreview()
    {
        if (currentPreview == null || mainCamera == null) return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000f, groundLayer))
        {
            // Привязываем к сетке
            Vector3 gridPosition = SnapToGrid(hit.point);
            lastValidPosition = gridPosition;

            if (!currentPreview.activeSelf)
                currentPreview.SetActive(true);

            // Обновляем позицию превью
            currentPreview.transform.position = gridPosition;

            // Обновляем размер превью
            Vector3 previewSize = GetPreviewSize(currentType);
            currentPreview.transform.localScale = previewSize;

            // Проверяем, можно ли строить
            canBuild = CheckBuildPosition(gridPosition, previewSize);

            // Обновляем материал
            Renderer renderer = currentPreview.GetComponent<Renderer>();
            if (renderer)
            {
                renderer.material = canBuild ? validMaterial : invalidMaterial;
            }

            // Отладочная информация
            Debug.DrawLine(mainCamera.transform.position, gridPosition, canBuild ? Color.green : Color.red);
        }
        else
        {
            currentPreview.SetActive(false);
        }
    }

    Vector3 SnapToGrid(Vector3 position)
    {
        // Округляем до ближайшей сетки
        float x = Mathf.Round(position.x / gridSize) * gridSize;
        float z = Mathf.Round(position.z / gridSize) * gridSize;
        return new Vector3(x, 0, z);
    }

    bool CheckBuildPosition(Vector3 position, Vector3 size)
    {
        // Проверяем коллизии
        Collider[] colliders = Physics.OverlapBox(
            position,
            size / 2f * 0.9f
        );

        foreach (Collider col in colliders)
        {
            if (col.gameObject != currentPreview && !col.CompareTag("Ground"))
            {
                return false;
            }
        }

        return true;
    }

    void BuildAtPosition(Vector3 position)
    {
        if (!canBuild) return;

        // Проверяем ресурсы
        ResourceManagerStrat rm = ResourceManagerStrat.Instance;
        if (rm == null || !rm.HasEnoughResource(ResourceType.Money, GetCurrentCost()))
        {
            Debug.Log("Недостаточно денег!");
            return;
        }

        // Получаем префаб
        GameObject prefab = GetCurrentPrefab();
        if (prefab == null)
        {
            Debug.LogError($"Не назначен префаб для типа {currentType}");
            return;
        }

        // СОЗДАЕМ ЗДАНИЕ НА ТОЧНОЙ ПОЗИЦИИ ПРЕВЬЮ
        GameObject newBuilding = Instantiate(prefab, position, Quaternion.identity);

        // Для дорог НЕ меняем масштаб - оставляем как в модели
        if (currentType != BuildingType.Road)
        {
            // Масштабируем только жилые, коммерческие и промышленные здания
            Vector3 buildingScale = GetBuildingSize(currentType);
            newBuilding.transform.localScale = buildingScale;

            // Поднимаем здание на половину его высоты
            float halfHeight = buildingScale.y / 2f;
            newBuilding.transform.position += new Vector3(0, halfHeight, 0);
        }
        else
        {
            // Для дорог только поднимаем немного над землей
            newBuilding.transform.position += new Vector3(0, 0.1f, 0);
        }

        // Добавляем компонент зоны
        ZoneBehaviour zone = newBuilding.GetComponent<ZoneBehaviour>();
        if (zone == null)
        {
            zone = newBuilding.AddComponent<ZoneBehaviour>();
        }

        // Устанавливаем тип здания
        zone.zoneType = (ZoneBehaviour.BuildingType)currentType;

        // Вычитаем стоимость
        rm.ModifyResource(ResourceType.Money, -GetCurrentCost());

        Debug.Log($"Построено: {currentType} на позиции {position}, позиция камеры: {mainCamera.transform.position}");
    }

    GameObject GetCurrentPrefab()
    {
        switch (currentType)
        {
            case BuildingType.Residential: return residentialPrefab;
            case BuildingType.Commercial: return commercialPrefab;
            case BuildingType.Industrial: return industrialPrefab;
            case BuildingType.Road: return roadPrefab;
            default: return null;
        }
    }

    int GetCurrentCost()
    {
        switch (currentType)
        {
            case BuildingType.Residential: return residentialCost;
            case BuildingType.Commercial: return commercialCost;
            case BuildingType.Industrial: return industrialCost;
            case BuildingType.Road: return roadCost;
            default: return 0;
        }
    }

    Vector3 GetPreviewSize(BuildingType type)
    {
        switch (type)
        {
            case BuildingType.Residential: return new Vector3(8f, 0.1f, 8f);
            case BuildingType.Commercial: return new Vector3(10f, 0.1f, 10f);
            case BuildingType.Industrial: return new Vector3(12f, 0.1f, 12f);
            case BuildingType.Road: return new Vector3(8f, 0.1f, 2f); // Превью для дороги
            default: return Vector3.one;
        }
    }

    Vector3 GetBuildingSize(BuildingType type)
    {
        switch (type)
        {
            case BuildingType.Residential: return residentialSize;
            case BuildingType.Commercial: return commercialSize;
            case BuildingType.Industrial: return industrialSize;
            case BuildingType.Road: return Vector3.one; // Для дорог не масштабируем
            default: return new Vector3(5f, 1f, 5f);
        }
    }

    bool IsPointerOverUI()
    {
        return EventSystem.current.IsPointerOverGameObject();
    }

    void CancelBuilding()
    {
        currentType = BuildingType.None;
        if (currentPreview != null)
            currentPreview.SetActive(false);
    }

    // Публичные методы для UI кнопок
    public void SelectResidential()
    {
        currentType = BuildingType.Residential;
    }

    public void SelectCommercial()
    {
        currentType = BuildingType.Commercial;
    }

    public void SelectIndustrial()
    {
        currentType = BuildingType.Industrial;
    }

    public void SelectRoad()
    {
        currentType = BuildingType.Road;
    }
}