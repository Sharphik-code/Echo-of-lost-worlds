using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Кнопки строительства")]
    public Button residentialButton;
    public Button commercialButton;
    public Button industrialButton;
    public Button roadButton;
    public Button decorationButton;

    [Header("Кнопки управления")]
    public Button exchangeButton; // Новая кнопка для обмена ресурсов
    public Button uniqueBuildingsButton;

    [Header("Панель ресурсов")]
    public Text moneyText;
    public Text electricityText;
    public Text waterText;
    public Text goodsText;
    public Text satisfactionText;
    public Text woodText;
    public Text fuelText;
    public Text citizensText;

    [Header("Ссылки на системы")]
    public ResourceExchangeUI resourceExchangeUI;

    private void Start()
    {
        // Назначаем обработчики кнопок строительства
        if (residentialButton)
            residentialButton.onClick.AddListener(() => {
                if (BuildingSystem.Instance != null)
                    BuildingSystem.Instance.SetResidentialMode();
            });

        if (commercialButton)
            commercialButton.onClick.AddListener(() => {
                if (BuildingSystem.Instance != null)
                    BuildingSystem.Instance.SetCommercialMode();
            });

        if (industrialButton)
            industrialButton.onClick.AddListener(() => {
                if (BuildingSystem.Instance != null)
                    BuildingSystem.Instance.SetIndustrialMode();
            });

        if (roadButton)
            roadButton.onClick.AddListener(() => {
                if (BuildingSystem.Instance != null)
                    BuildingSystem.Instance.SetRoadMode();
            });

        if (decorationButton)
            decorationButton.onClick.AddListener(() => {
                if (BuildingSystem.Instance != null)
                    BuildingSystem.Instance.SetDecorationMode();
            });

        // Кнопка обмена ресурсов
        if (exchangeButton && resourceExchangeUI != null)
        {
            exchangeButton.onClick.AddListener(() => {
                resourceExchangeUI.TogglePanel();
            });
        }

        // Кнопка уникальных зданий
        if (uniqueBuildingsButton && UniqueBuildingManager.Instance)
        {
            uniqueBuildingsButton.onClick.AddListener(() => {
                UniqueBuildingManager.Instance.ShowBuildingSelection();
            });
        }

        // Связываем тексты с ResourceManagerStrat
        if (ResourceManagerStrat.Instance)
        {
            ResourceManagerStrat.Instance.moneyText = moneyText;
            ResourceManagerStrat.Instance.electricityText = electricityText;
            ResourceManagerStrat.Instance.waterText = waterText;
            ResourceManagerStrat.Instance.goodsText = goodsText;
            ResourceManagerStrat.Instance.satisfactionText = satisfactionText;
            ResourceManagerStrat.Instance.woodText = woodText;
            ResourceManagerStrat.Instance.fuelText = fuelText;
            ResourceManagerStrat.Instance.citizensText = citizensText;
        }
    }
}