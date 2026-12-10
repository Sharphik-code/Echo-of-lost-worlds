using UnityEngine;
using UnityEngine.UI;

public class StaminaSystem : MonoBehaviour
{
    [Header("Основные параметры")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaDepletion = 20f;
    public float staminaRegen = 10f;
    public float passiveRegenRate = 5f;

    [Header("Улучшения стамины")]
    public int staminaLevel = 0;
    public float maxStaminaUpgrade = 20f;
    public float depletionReduction = 0.9f;
    public float regenMultiplier = 1.2f;

    [Header("UI")]
    public Slider staminaSlider;
    public Button actionButton;
    public Button regenButton;

    void Start()
    {
        currentStamina = maxStamina;
        UpdateStaminaUI();
    }

    void Update()
    {
        if (currentStamina < maxStamina)
        {
            currentStamina += passiveRegenRate * Time.deltaTime;
            currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
            UpdateStaminaUI();
        }
    }

    // Оригинальные методы
    public void UseStaminaAction()
    {
        if (currentStamina >= staminaDepletion)
        {
            currentStamina -= staminaDepletion;
            Debug.Log("Действие выполнено! Стамина: " + currentStamina);
        }
        else
        {
            Debug.Log("Недостаточно стамины!");
        }
        UpdateStaminaUI();
    }

    public void RegenerateStamina()
    {
        currentStamina += staminaRegen;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        UpdateStaminaUI();
    }

    void UpdateStaminaUI()
    {
        if (staminaSlider != null)
        {
            staminaSlider.value = currentStamina / maxStamina;
            staminaSlider.fillRect.GetComponent<Image>().color =
                currentStamina < staminaDepletion ? Color.red : Color.green;
        }
    }

    // Новые методы улучшений
    public void UpgradeMaxStamina()
    {
        maxStamina += maxStaminaUpgrade;
        currentStamina = maxStamina;
        staminaLevel++;
        UpdateStaminaUI();
    }

    public void UpgradeEfficiency()
    {
        staminaDepletion *= depletionReduction;
        staminaLevel++;
        UpdateStaminaUI();
    }

    public void UpgradeRegeneration()
    {
        passiveRegenRate *= regenMultiplier;
        staminaLevel++;
        UpdateStaminaUI();
    }
}