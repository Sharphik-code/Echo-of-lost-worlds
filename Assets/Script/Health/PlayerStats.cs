using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[Serializable]
public class PlayerStats : MonoBehaviour
{
    public event Action OnStatsChanged;
    public event Action OnParticlesChanged;

    [Header("Уровни (0-5)")]
    [Range(0, 5)] public int regenerationLevel = 0;
    [Range(0, 5)] public int strengthLevel = 0;
    [Range(0, 5)] public int agilityLevel = 0;
    [Range(0, 5)] public int enduranceLevel = 0;

    [Header("Валюта")]
    [SerializeField] private float particles = 0f;
    [SerializeField] private int upgradeCost = 1;
    private const string PARTICLES_SAVE_KEY = "PlayerParticles"; // будет дополнено номером слота

    [Header("UI")]
    [SerializeField] private Text particlesText;

    [Header("Сброс валюты")]
    [SerializeField] private int resetSceneBuildIndex = 2;

    [Header("Бонусы за прокачку (за уровень, начиная со 2-го)")]
    [SerializeField] private float speedPerLevel = 0.5f;
    [SerializeField] private float healthPerLevel = 20f;
    [SerializeField] private float strengthDamagePerLevel = 2f;
    [SerializeField] private float foodPerRegenLevel = 5f;

    private HealthSystem healthSystem;
    private TopDownCharacterController controller;
    private UndertaleStyleSwordAttack attackController;

    public float Particles => particles;
    public int UpgradeCost => upgradeCost;

    public bool CanUpgradeRegeneration => regenerationLevel < 5 && particles >= upgradeCost;
    public bool CanUpgradeStrength => strengthLevel < 5 && particles >= upgradeCost;
    public bool CanUpgradeAgility => agilityLevel < 5 && particles >= upgradeCost;
    public bool CanUpgradeEndurance => enduranceLevel < 5 && particles >= upgradeCost;

    private void Awake()
    {
        LoadStats(); // загружаем и частицы, и уровни
        if (SceneManager.GetActiveScene().buildIndex == resetSceneBuildIndex)
        {
            particles = 0f;
            SaveStats();
        }
        UpdateParticlesUI();
    }

    private void Start()
    {
        healthSystem = FindObjectOfType<HealthSystem>();
        controller = FindObjectOfType<TopDownCharacterController>();
        attackController = FindObjectOfType<UndertaleStyleSwordAttack>();

        ApplyUpgrades();
        OnStatsChanged += ApplyUpgrades;
    }

    private void OnDestroy()
    {
        OnStatsChanged -= ApplyUpgrades;
    }

    // ===== УПРАВЛЕНИЕ ЧАСТИЧКАМИ =====
    public void AddParticles(float amount)
    {
        if (amount > 0f)
        {
            particles += amount;
            SaveStats();
            UpdateParticlesUI();
            OnParticlesChanged?.Invoke();
            OnStatsChanged?.Invoke();
        }
    }

    public bool SpendParticles(float amount)
    {
        if (amount <= 0f || particles < amount) return false;
        particles -= amount;
        SaveStats();
        UpdateParticlesUI();
        OnParticlesChanged?.Invoke();
        OnStatsChanged?.Invoke();
        return true;
    }

    // Сохраняем частицы и уровни в PlayerPrefs с учётом слота
    public void SaveStats()
    {
        string slotSuffix = $"_{SaveManager.CurrentSlot}";
        PlayerPrefs.SetFloat(PARTICLES_SAVE_KEY + slotSuffix, particles);
        PlayerPrefs.SetInt("RegenLevel" + slotSuffix, regenerationLevel);
        PlayerPrefs.SetInt("StrengthLevel" + slotSuffix, strengthLevel);
        PlayerPrefs.SetInt("AgilityLevel" + slotSuffix, agilityLevel);
        PlayerPrefs.SetInt("EnduranceLevel" + slotSuffix, enduranceLevel);
        PlayerPrefs.Save();
    }

    public void LoadStats()
    {
        string slotSuffix = $"_{SaveManager.CurrentSlot}";
        if (PlayerPrefs.HasKey(PARTICLES_SAVE_KEY + slotSuffix))
            particles = PlayerPrefs.GetFloat(PARTICLES_SAVE_KEY + slotSuffix);
        else
            particles = 0f;

        regenerationLevel = PlayerPrefs.GetInt("RegenLevel" + slotSuffix, 0);
        strengthLevel = PlayerPrefs.GetInt("StrengthLevel" + slotSuffix, 0);
        agilityLevel = PlayerPrefs.GetInt("AgilityLevel" + slotSuffix, 0);
        enduranceLevel = PlayerPrefs.GetInt("EnduranceLevel" + slotSuffix, 0);
    }

    private void UpdateParticlesUI()
    {
        if (particlesText != null)
            particlesText.text = particles.ToString("F0");
    }

    // ===== МЕТОДЫ ПРОКАЧКИ =====
    public void UpgradeRegeneration()
    {
        if (!CanUpgradeRegeneration) return;
        if (!SpendParticles(upgradeCost)) return;
        regenerationLevel++;
        SaveStats(); // сразу сохраняем
        OnStatsChanged?.Invoke();
    }

    public void UpgradeStrength()
    {
        if (!CanUpgradeStrength) return;
        if (!SpendParticles(upgradeCost)) return;
        strengthLevel++;
        SaveStats();
        OnStatsChanged?.Invoke();
    }

    public void UpgradeAgility()
    {
        if (!CanUpgradeAgility) return;
        if (!SpendParticles(upgradeCost)) return;
        agilityLevel++;
        SaveStats();
        OnStatsChanged?.Invoke();
    }

    public void UpgradeEndurance()
    {
        if (!CanUpgradeEndurance) return;
        if (!SpendParticles(upgradeCost)) return;
        enduranceLevel++;
        SaveStats();
        OnStatsChanged?.Invoke();
    }

    // ===== ПРИМЕНЕНИЕ БОНУСОВ =====
    private void ApplyUpgrades()
    {
        // Agility → скорость
        if (controller != null)
        {
            float speedBonus = Mathf.Max(0, agilityLevel - 1) * speedPerLevel;
            controller.SetUpgradeSpeedBonus(speedBonus);
        }

        // Endurance → макс. здоровье
        if (healthSystem != null)
        {
            float targetHealthBonus = Mathf.Max(0, enduranceLevel - 1) * healthPerLevel;
            float currentHealthBonus = healthSystem.maxHealth - healthSystem.BaseMaxHealth;
            float deltaHealth = targetHealthBonus - currentHealthBonus;
            if (Mathf.Abs(deltaHealth) > 0.01f)
            {
                healthSystem.IncreaseMaxHealth(deltaHealth);
            }
        }

        // Strength → урон
        if (attackController != null)
        {
            float targetDamageBonus = Mathf.Max(0, strengthLevel - 1) * strengthDamagePerLevel;
            attackController.SetPermanentDamageBonus(targetDamageBonus);
        }

        // Regeneration → макс. еда
        if (healthSystem != null)
        {
            float targetFoodBonus = Mathf.Max(0, regenerationLevel - 1) * foodPerRegenLevel;
            healthSystem.SetMaxFood(10f + targetFoodBonus);
        }
    }
}