using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class LocalizedUniqueBuildingStrings
{
    public string languageCode;
    public string costLabel = "Стоимость";
}

public class UniqueBuildingManager : MonoBehaviour
{
    public static UniqueBuildingManager Instance;

    [System.Serializable]
    public class UniqueBuildingData
    {
        public string buildingName;
        public GameObject buildingPrefab;
        public BuildingPreset buildingPreset;
        public Sprite buildingIcon;
        public Button uiButton; // ������ �� ������� ������ UI
    }

    [Header("���������� ������")]
    public List<UniqueBuildingData> uniqueBuildings = new List<UniqueBuildingData>();

    [Header("UI ��������")]
    public GameObject buildingSelectionPanel;
    public GameObject buildingInfoPanel;
    public Text buildingNameText;
    public Text buildingCostText;
    public Text buildingDescriptionText;
    public Image buildingIconImage;

    [Header("������� ���������")]
    public UniqueBuildingData selectedBuilding;
    private BuildingSystem buildingSystem;

    [Header("�����������")]
    public List<LocalizedUniqueBuildingStrings> localizedStrings = new List<LocalizedUniqueBuildingStrings>();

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
        buildingSystem = BuildingSystem.Instance;
        
        // ����������� ������ ��� ������� ������
        SetupBuildingButtons();
        
        // �������� ������
        if (buildingSelectionPanel != null)
            buildingSelectionPanel.SetActive(false);
            
        if (buildingInfoPanel != null)
            buildingInfoPanel.SetActive(false);

        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
        LanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    void OnLanguageChanged()
    {
        SetupBuildingButtons();

        if (buildingInfoPanel != null && buildingInfoPanel.activeSelf && selectedBuilding != null)
        {
            ShowBuildingInfo(selectedBuilding);
        }
    }

    LocalizedUniqueBuildingStrings GetLocalizedStrings()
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

        return new LocalizedUniqueBuildingStrings();
    }

    void SetupBuildingButtons()
    {
        foreach (var buildingData in uniqueBuildings)
        {
            if (buildingData.uiButton != null)
            {
                // ��������� ��������� ����� ���������� ��� ���������
                UniqueBuildingData localData = buildingData;
                
                buildingData.uiButton.onClick.AddListener(() => 
                {
                    SelectBuilding(localData);
                });
                
                // ����������� ����� �� ������
                Text buttonText = buildingData.uiButton.GetComponentInChildren<Text>();
                if (buttonText != null && localData.buildingPreset != null)
                {
                    buttonText.text = localData.buildingPreset.GetLocalizedName();
                }
                
                Debug.Log($"������ ���������: {buildingData.buildingName}");
            }
        }
    }

    public void SelectBuilding(UniqueBuildingData buildingData)
    {
        if (buildingData == null || buildingData.buildingPrefab == null)
        {
            Debug.LogError("�� ������� ������� ������: ��� �������!");
            return;
        }

        selectedBuilding = buildingData;
        
        // ������������� ����� �������������
        SetBuildingMode(buildingData);
        
        Debug.Log($"������� ������: {buildingData.buildingName}");
    }

    void ShowBuildingInfo(UniqueBuildingData data)
    {
        if (buildingInfoPanel == null || data.buildingPreset == null) return;
        
        buildingInfoPanel.SetActive(true);

        LocalizedUniqueBuildingStrings loc = GetLocalizedStrings();
        
        if (buildingNameText != null)
            buildingNameText.text = data.buildingPreset.GetLocalizedName();
            
        if (buildingCostText != null)
            buildingCostText.text = $"{loc.costLabel}: ${data.buildingPreset.buildCost}";
            
        if (buildingDescriptionText != null)
            buildingDescriptionText.text = data.buildingPreset.GetLocalizedDescription();
            
        if (buildingIconImage != null && data.buildingIcon != null)
            buildingIconImage.sprite = data.buildingIcon;
    }

    void SetBuildingMode(UniqueBuildingData data)
    {
        if (buildingSystem == null)
        {
            Debug.LogError("BuildingSystem �� ������!");
            return;
        }

        // ������������� ��������� ������ ��� �������������
        buildingSystem.SetUniqueBuildingMode(data.buildingPrefab);
        
        // ��������� ������ ������
        if (buildingSelectionPanel != null)
        {
            buildingSelectionPanel.SetActive(false);
        }
    }

    public void ShowBuildingSelection()
    {
        if (buildingSelectionPanel != null)
        {
            buildingSelectionPanel.SetActive(true);
        }
        
        // �������� ������ ����������
        if (buildingInfoPanel != null)
        {
            buildingInfoPanel.SetActive(false);
        }
    }

    public void HideBuildingSelection()
    {
        if (buildingSelectionPanel != null)
        {
            buildingSelectionPanel.SetActive(false);
        }
        
        // �������� ������ ����������
        if (buildingInfoPanel != null)
        {
            buildingInfoPanel.SetActive(false);
        }
        
        // �������� ����� �������������
        if (buildingSystem != null)
        {
            buildingSystem.CancelBuildMode();
        }
    }

    public void BuildSelectedBuilding(Vector3 position)
    {
        if (selectedBuilding == null || selectedBuilding.buildingPrefab == null)
        {
            Debug.LogError("�� ������� ������ ��� �������������!");
            return;
        }

        // ��������� �������
        if (!HasResourcesForBuilding(selectedBuilding.buildingPreset))
        {
            Debug.Log("������������ �������� ��� �������������!");
            return;
        }

        // ������� ������
        GameObject building = Instantiate(
            selectedBuilding.buildingPrefab,
            position,
            Quaternion.identity
        );

        // ����������� ����������
        UniqueBuildingBehaviour uniqueBehaviour = building.GetComponent<UniqueBuildingBehaviour>();
        if (uniqueBehaviour != null && selectedBuilding.buildingPreset != null)
        {
            uniqueBehaviour.buildingPreset = selectedBuilding.buildingPreset;
        }

        // �������� �������
        SpendResourcesForBuilding(selectedBuilding.buildingPreset);

        Debug.Log($"��������� ������: {selectedBuilding.buildingName}");
        
        // ���������� �����
        selectedBuilding = null;
        HideBuildingSelection();
    }

    bool HasResourcesForBuilding(BuildingPreset preset)
    {
        if (preset == null || ResourceManagerStrat.Instance == null) return false;
        
        if (!ResourceManagerStrat.Instance.HasEnoughResource(ResourceType.Money, preset.buildCost))
        {
            Debug.Log($"�� ������� �����: {preset.buildCost}");
            return false;
        }
            
        if (!ResourceManagerStrat.Instance.HasEnoughResource(ResourceType.Wood, preset.woodCost))
        {
            Debug.Log($"�� ������� ������: {preset.woodCost}");
            return false;
        }
            
        if (!ResourceManagerStrat.Instance.HasEnoughResource(ResourceType.Fuel, preset.fuelCost))
        {
            Debug.Log($"�� ������� �������: {preset.fuelCost}");
            return false;
        }
            
        return true;
    }

    void SpendResourcesForBuilding(BuildingPreset preset)
    {
        if (preset == null || ResourceManagerStrat.Instance == null) return;
        
        ResourceManagerStrat.Instance.ModifyResource(ResourceType.Money, -preset.buildCost);
        ResourceManagerStrat.Instance.ModifyResource(ResourceType.Wood, -preset.woodCost);
        ResourceManagerStrat.Instance.ModifyResource(ResourceType.Fuel, -preset.fuelCost);
        
        Debug.Log($"������� ��������: ${preset.buildCost}, ������: {preset.woodCost}, �������: {preset.fuelCost}");
    }

    // ����� ��� ������ ������ �� �����
    public GameObject GetBuildingPrefabByName(string name)
    {
        foreach (var building in uniqueBuildings)
        {
            if (building.buildingName == name)
            {
                return building.buildingPrefab;
            }
        }
        return null;
    }
}