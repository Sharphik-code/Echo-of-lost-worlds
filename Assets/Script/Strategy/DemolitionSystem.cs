using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class DemolitionSystem : MonoBehaviour
{
    public static DemolitionSystem Instance;

    [Header("Настройки сноса")]
    public float demolitionRefundRatio = 0.5f;

    [Header("UI")]
    public Button demolitionButton;
    public Color activeColor = Color.red;
    public Color normalColor = Color.white;

    private Camera mainCamera;
    public bool isDemolitionMode = false;
    private BuildingSystem buildingSystem;
    private Image buttonImage;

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
        mainCamera = Camera.main;
        buildingSystem = FindObjectOfType<BuildingSystem>();

        if (demolitionButton)
        {
            buttonImage = demolitionButton.GetComponent<Image>();
            demolitionButton.onClick.AddListener(ToggleDemolitionMode);
            UpdateButtonAppearance();
        }
    }

    void Update()
    {
        if (isDemolitionMode)
        {
            if (Input.GetMouseButtonDown(0) && !IsPointerOverUI())
            {
                DemolishBuilding();
            }

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                SetDemolitionMode(false);
            }
        }
    }

    void DemolishBuilding()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000f))
        {
            GameObject hitObject = hit.collider.gameObject;
            DemolishSpecificBuilding(hitObject);
        }
    }

    public void DemolishSpecificBuilding(GameObject building)
    {
        DecorationBehaviour decoration = building.GetComponent<DecorationBehaviour>();
        if (decoration == null)
            decoration = building.GetComponentInParent<DecorationBehaviour>();

        if (decoration != null)
        {
            DemolishDecoration(decoration);
            return;
        }

        ZoneBehaviour zone = building.GetComponent<ZoneBehaviour>();
        if (zone == null)
            zone = building.GetComponentInParent<ZoneBehaviour>();

        HouseBehaviour house = building.GetComponent<HouseBehaviour>();
        if (house == null)
            house = building.GetComponentInParent<HouseBehaviour>();

        if (zone != null)
        {
            DemolishZone(zone);
        }
        else if (house != null)
        {
            DemolishHouse(house);
        }
    }

    public void DemolishZone(ZoneBehaviour zone)
    {
        int refundAmount = GetRefundAmount(zone.zoneType);

        if (ResourceManagerStrat.Instance)
        {
            ResourceManagerStrat.Instance.ModifyResource(ResourceType.Money, refundAmount);
        }

        if (zone.zoneType == ZoneBehaviour.BuildingType.Road)
        {
            zone.UpdateNeighborRoads();
            StartCoroutine(RefreshRoadNetworkDelayed());
        }

        if (buildingSystem)
        {
            buildingSystem.FreeCells(zone.gameObject);
        }

        HouseBehaviour house = zone.GetComponent<HouseBehaviour>();
        if (house != null && ResourceManagerStrat.Instance)
        {
            ResourceManagerStrat.Instance.RemoveCitizens(house.currentResidents);
        }

        Destroy(zone.gameObject);
    }

    System.Collections.IEnumerator RefreshRoadNetworkDelayed()
    {
        yield return new WaitForSeconds(0.1f);
        if (RoadPathManager.Instance != null)
        {
            RoadPathManager.Instance.RefreshRoadNetwork();
        }
    }

    public void DemolishHouse(HouseBehaviour house)
    {
        ZoneBehaviour zone = house.GetComponent<ZoneBehaviour>();
        if (zone == null) return;

        int refundAmount = buildingSystem ?
            Mathf.RoundToInt(buildingSystem.residentialCost * demolitionRefundRatio) : 500;

        if (ResourceManagerStrat.Instance)
        {
            ResourceManagerStrat.Instance.ModifyResource(ResourceType.Money, refundAmount);
        }

        if (ResourceManagerStrat.Instance)
        {
            ResourceManagerStrat.Instance.RemoveCitizens(house.currentResidents);
        }

        if (buildingSystem)
        {
            buildingSystem.FreeCells(house.gameObject);
        }

        Destroy(house.gameObject);
    }

    public void DemolishDecoration(DecorationBehaviour decoration)
    {
        int refundAmount = buildingSystem ?
            Mathf.RoundToInt(buildingSystem.decorationCost * demolitionRefundRatio) : 50;

        if (ResourceManagerStrat.Instance)
        {
            ResourceManagerStrat.Instance.ModifyResource(ResourceType.Money, refundAmount);
            Debug.Log($"Снос декорации. Возврат: ${refundAmount}");
        }

        if (buildingSystem)
        {
            buildingSystem.FreeCells(decoration.gameObject);
        }

        Destroy(decoration.gameObject);
    }

    int GetRefundAmount(ZoneBehaviour.BuildingType type)
    {
        if (!buildingSystem) return 0;

        int originalCost = 0;
        switch (type)
        {
            case ZoneBehaviour.BuildingType.Residential:
                originalCost = buildingSystem.residentialCost;
                break;
            case ZoneBehaviour.BuildingType.Commercial:
                originalCost = buildingSystem.commercialCost;
                break;
            case ZoneBehaviour.BuildingType.Industrial:
                originalCost = buildingSystem.industrialCost;
                break;
            case ZoneBehaviour.BuildingType.Road:
                originalCost = buildingSystem.roadCost;
                break;
            default:
                originalCost = 0;
                break;
        }

        return Mathf.RoundToInt(originalCost * demolitionRefundRatio);
    }

    bool IsPointerOverUI()
    {
        return EventSystem.current && EventSystem.current.IsPointerOverGameObject();
    }

    public void SetDemolitionMode(bool active)
    {
        isDemolitionMode = active;

        if (active && buildingSystem)
        {
            buildingSystem.CancelBuildMode();
        }

        UpdateButtonAppearance();
    }

    public void ToggleDemolitionMode()
    {
        SetDemolitionMode(!isDemolitionMode);
    }

    void UpdateButtonAppearance()
    {
        if (buttonImage)
        {
            buttonImage.color = isDemolitionMode ? activeColor : normalColor;
        }
    }
}