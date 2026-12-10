using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class ClickerLocalizedStrings
{
    public string languageCode = "ru";
    
    [Header("Основные ресурсы")]
    public string soulsLabel = "Душ";
    public string karmaLabel = "Карма";
    
    [Header("Кнопка улучшения клика")]
    public string buyClickTitle = "Купить души за клик";
    public string purchasedLabel = "Куплено";
    
    [Header("Кнопка РАЗЛОМ")]
    public string razlomTitle = "РАЗЛОМ";
    
    [Header("Автокликеры")]
    public string autoClickerLabel = "Кликеров";
    public string buyAutoClickerTitle = "Купить автокликер";
    public string buyAutoClickerTitleLvl2 = "Купить автокликер ур. 2";
    
    [Header("Улучшения стамины")]
    public string maxEnergyLabel = "Максимальная энергия";
    public string energySavingLabel = "Экономия энергии";
    public string energyRegenLabel = "Регенерация энергии";
}

public class ClickerCore : MonoBehaviour
{
    [Header("Основные")]
    public double souls = 0;
    public double karma = 0;
    public int soulsPerClick = 1;

    [Header("Дабл клик")]
    public Button buyButtonClick;
    public float cost = 100f;
    public Text buttonText;

    [Header("РАЗЛОМ")]
    public Button buyButtonRAZ;
    public float costRAZ = 100000f;
    public Text buttonTextRAZ;
    public GameObject GO;

    [Header("Автокликеры")]
    public double autoClickers = 0;
    public double autoClickerPower = 0.1;

    [Header("UI")]
    public Text soulsText;
    public Text karmaText;
    public Text autoClickerText;
    public StaminaSystem SS;

    [Header("Улучшения стамины")]
    public Button upgradeMaxStaminaBtn;
    public Button upgradeEfficiencyBtn;
    public Button upgradeRegenBtn;
    public Text maxStaminaText;
    public Text efficiencyText;
    public Text regenText;
    public double staminaUpgradeCost = 200;

    // ================== ЛОКАЛИЗАЦИЯ ==================
    [Header("Локализация")]
    public List<ClickerLocalizedStrings> localizedStrings = new List<ClickerLocalizedStrings>();
    // =================================================

    void Start()
    {
        UpdateUI();

        buyButtonClick.onClick.AddListener(UpSoulsPerClick);
        buyButtonRAZ.onClick.AddListener(BuyRAZLOM);
        upgradeMaxStaminaBtn.onClick.AddListener(UpgradeMaxStamina);
        upgradeEfficiencyBtn.onClick.AddListener(UpgradeEfficiency);
        upgradeRegenBtn.onClick.AddListener(UpgradeRegeneration);

        UpdateStaminaButtonsText();

        // Подписка на смену языка
        LanguageManager.OnLanguageChanged += UpdateUI;
    }

    void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= UpdateUI;
    }

    void Update()
    {
        buyButtonClick.interactable = (souls >= cost);
        buyButtonRAZ.interactable = (souls >= costRAZ);
        upgradeMaxStaminaBtn.interactable = (souls >= staminaUpgradeCost);
        upgradeEfficiencyBtn.interactable = (souls >= staminaUpgradeCost);
        upgradeRegenBtn.interactable = (souls >= staminaUpgradeCost);

        if (autoClickers > 0)
        {
            double autoSouls = autoClickers * autoClickerPower * Time.deltaTime;
            souls += autoSouls;
            UpdateUI();
        }
    }

    public void UpdateUI()
    {
        ClickerLocalizedStrings loc = GetLocalizedStrings();

        buttonText.text = $"{loc.buyClickTitle}\n({cost:F1} {loc.soulsLabel.ToLower()})\n{loc.purchasedLabel}: {soulsPerClick - 1}";
        buttonTextRAZ.text = $"{loc.razlomTitle}\n({costRAZ:F1} {loc.soulsLabel.ToLower()})";

        soulsText.text = $"{loc.soulsLabel}: {souls:F1}";
        karmaText.text = $"{loc.karmaLabel}: {karma}";
        autoClickerText.text = $"{loc.autoClickerLabel}: {autoClickers}";

        UpdateStaminaButtonsText();
    }

    void UpdateStaminaButtonsText()
    {
        ClickerLocalizedStrings loc = GetLocalizedStrings();

        maxStaminaText.text = $"{loc.maxEnergyLabel}\n+{SS.maxStaminaUpgrade}\n({staminaUpgradeCost:F1} {loc.soulsLabel.ToLower()})";
        efficiencyText.text = $"{loc.energySavingLabel}\n-{(1 - SS.depletionReduction) * 100:F0}%\n({staminaUpgradeCost:F1} {loc.soulsLabel.ToLower()})";
        regenText.text = $"{loc.energyRegenLabel}\n+{(SS.regenMultiplier - 1) * 100:F0}%\n({staminaUpgradeCost:F1} {loc.soulsLabel.ToLower()})";
    }

    public void OnHellButtonClick()
    {
        if (SS.currentStamina >= SS.staminaDepletion)
        {
            souls += soulsPerClick;

            if (Random.Range(0, 100) < 10)
            {
                souls += soulsPerClick * 3;
                StartCoroutine(ShowCritEffect());
            }

            SS.UseStaminaAction();
            UpdateUI();
        }
    }

    IEnumerator ShowCritEffect()
    {
        soulsText.color = Color.red;
        yield return new WaitForSeconds(0.3f);
        soulsText.color = Color.white;
    }

    public void UpSoulsPerClick()
    {
        if (souls >= cost)
        {
            soulsPerClick++;
            souls -= cost;
            cost *= 1.5f;
            UpdateUI();
        }
    }

    public void BuyRAZLOM()
    {
        if (souls >= costRAZ)
        {
            GO.SetActive(true);
            souls -= costRAZ;
            UpdateUI();
        }
    }

    public void UpgradeMaxStamina()
    {
        if (souls >= staminaUpgradeCost)
        {
            souls -= staminaUpgradeCost;
            SS.UpgradeMaxStamina();
            staminaUpgradeCost *= 1.5;
            UpdateUI();
        }
    }

    public void UpgradeEfficiency()
    {
        if (souls >= staminaUpgradeCost)
        {
            souls -= staminaUpgradeCost;
            SS.UpgradeEfficiency();
            staminaUpgradeCost *= 1.5;
            UpdateUI();
        }
    }

    public void UpgradeRegeneration()
    {
        if (souls >= staminaUpgradeCost)
        {
            souls -= staminaUpgradeCost;
            SS.UpgradeRegeneration();
            staminaUpgradeCost *= 1.5;
            UpdateUI();
        }
    }

    // ================== МЕТОД ЛОКАЛИЗАЦИИ ==================
    public ClickerLocalizedStrings GetLocalizedStrings()
    {
        string currentLang = LanguageManager.CurrentLanguage;

        // Ищем точный перевод
        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang)
                return loc;
        }

        // Ищем русский (язык по умолчанию)
        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == "ru" || loc.languageCode == LanguageManager.DefaultLanguage)
                return loc;
        }

        // Заглушка
        return new ClickerLocalizedStrings();
    }
    // ======================================================
}