using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

[System.Serializable]
public class HealthLocalizedStrings
{
    public string languageCode = "ru";
    public string armorFormat = "Броня: {0}%";   // {0} заменяется на процент брони
}

public class HealthSystem : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] public float maxHealth = 100f;
    [SerializeField] private float healthRegenPerSecond = 5f;
    [SerializeField] private float foodConsumptionRate = 10f;
    [SerializeField] private float maxFood = 10f;

    [Header("UI References")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider foodSlider;
    public Text textHealth;
    public Text textFood;
    public Text textArmor; // новый текст для брони

    [Header("Локализация")]
    public List<HealthLocalizedStrings> localizedStrings = new List<HealthLocalizedStrings>();

    [Header("Trigger Settings")]
    [SerializeField] private bool enableTriggerCheck = false;
    [SerializeField] private Collider2D targetCollider;
    [SerializeField] private bool enableDialogue = false;

    [Header("Death Settings")]
    [SerializeField] private GameObject objectToActivateOnDeath;
    [SerializeField] private GameObject objectToActivateAfterDelay;

    [Header("Death Animation")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private string deathTriggerName = "Death";
    [SerializeField] private TopDownCharacterController playerMovement;

    [Header("Mutation Effects")]
    [SerializeField] private float damageReflection = 0f;

    [Header("Effects Reference")]
    [SerializeField] private CameraEffects cameraEffects;
    public EdgeFogEffect EFE;
    [SerializeField] private GameObject damageTextPrefab;
    [SerializeField] private GameObject healthTextPrefab;
    [SerializeField] private GameObject foodTextPrefab;

    private const string FOOD_SAVE_KEY = "PlayerFood_slot{0}";

    private float currentHealth;
    public float currentHealthPub;
    private float currentFood = 0;
    private bool isRegenerating = false;
    public GameObject Dialogue;
    public static float CurrentFoodPub;
    public float CurrentFoodPubPub;
    public GameObject ExitButton;

    public static event Action<float> OnHealthChanged;
    public static event Action<HealthSystem> OnPlayerRegistered;

    private float baseMaxHealth;
    private float baseMaxFood;

    private float armor = 0f; // процент снижения урона

    public float BaseMaxHealth => baseMaxHealth;
    public float MaxFood => maxFood;

    private void Awake()
    {
        baseMaxHealth = maxHealth;
        baseMaxFood = maxFood;
        currentHealth = maxHealth;
        LoadFood();
        UpdateUI();

        OnPlayerRegistered?.Invoke(this);

        if (cameraEffects == null)
        {
            cameraEffects = Camera.main.GetComponent<CameraEffects>();
            if (cameraEffects == null)
            {
                Debug.LogWarning("CameraEffects not found! Please assign it manually.");
            }
        }
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(GetHealthPercent());

        // Подписка на смену языка
        LanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        SaveFood();
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnApplicationQuit()
    {
        SaveFood();
    }

    private void Update()
    {
        currentHealthPub = currentHealth;
        CurrentFoodPub = currentFood;
        CurrentFoodPubPub = CurrentFoodPub;

        if (currentFood >= maxFood && ExitButton == null)
        {
            UpdateUITexts();
        }

        if (currentHealth < maxHealth && currentFood > 0 && !isRegenerating)
        {
            StartCoroutine(RegenerateHealth());
        }

        if (enableTriggerCheck && currentFood >= maxFood && targetCollider != null)
        {
            targetCollider.isTrigger = true;
            Dialogue.SetActive(false);
        }

        if (currentHealth <= 0)
        {
            OnDeath();
        }

        if (currentFood >= maxFood && ExitButton != null)
        {
            ExitButton.SetActive(true);
        }

        UpdateUITexts();
    }

    private void UpdateUITexts()
    {
        float Health = (float)Math.Round(currentHealth, 1);
        float Food = (float)Math.Round(currentFood, 1);
        textHealth.text = Health.ToString() + "/" + maxHealth.ToString();
        textFood.text = Food.ToString() + "/" + maxFood.ToString();
        if (textArmor != null)
        {
            HealthLocalizedStrings loc = GetLocalization();
            textArmor.text = string.Format(loc.armorFormat, armor);
        }
    }

    private void OnLanguageChanged()
    {
        UpdateUITexts();
    }

    private HealthLocalizedStrings GetLocalization()
    {
        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang)
                return loc;
        }

        // Русский как запасной
        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == "ru" || loc.languageCode == LanguageManager.DefaultLanguage)
                return loc;
        }

        // Если список пуст – возвращаем русский вариант по умолчанию
        return new HealthLocalizedStrings();
    }

    public float GetHealthPercent()
    {
        return currentHealth / maxHealth;
    }

    public void SaveFood()
    {
        string key = string.Format(FOOD_SAVE_KEY, SaveManager.CurrentSlot);
        PlayerPrefs.SetFloat(key, currentFood);
        PlayerPrefs.Save();
    }

    private void LoadFood()
    {
        string key = string.Format(FOOD_SAVE_KEY, SaveManager.CurrentSlot);
        if (PlayerPrefs.HasKey(key))
        {
            currentFood = PlayerPrefs.GetFloat(key);
        }
        else
        {
            currentFood = 0;
        }
    }

    public static void ReloadFromSlot()
    {
        HealthSystem hs = FindObjectOfType<HealthSystem>();
        if (hs != null)
        {
            hs.LoadFood();
            hs.UpdateUI();
        }
    }

    private IEnumerator RegenerateHealth()
    {
        isRegenerating = true;

        while (currentHealth < maxHealth && currentFood > 0)
        {
            float previousHealth = currentHealth;
            currentHealth = Mathf.Min(maxHealth, currentHealth + healthRegenPerSecond * Time.deltaTime);
            currentFood = Mathf.Max(0, currentFood - foodConsumptionRate * Time.deltaTime);

            if (Mathf.Abs(currentHealth - previousHealth) > 0.01f)
            {
                OnHealthChanged?.Invoke(GetHealthPercent());
            }

            UpdateUI();
            yield return null;
        }

        isRegenerating = false;
    }

    public void TakeDamage(float damage, GameObject damageSource = null)
    {
        float mitigatedDamage = damage * (1f - armor / 100f);
        float previousHealth = currentHealth;
        currentHealth = Mathf.Max(0, currentHealth - mitigatedDamage);
        Debug.LogWarning("УРОН НАНЕСЕН" + mitigatedDamage);

        OnHealthChanged?.Invoke(GetHealthPercent());

        if (cameraEffects != null)
        {
            //cameraEffects.TriggerDamageEffects();
            EFE.TriggerDamageFog();
        }

        if (damageReflection > 0 && damageSource != null)
        {
            NPCHealthDisplay npcHealth = damageSource.GetComponent<NPCHealthDisplay>();
            if (npcHealth != null)
            {
                npcHealth.TakeDamage(damage * damageReflection);

            }
        }

        UpdateUI();
        if (currentHealth <= 0)
        {
            OnDeath();
        }
        ShowDamageEffects(damage);
    }

    public void AddFood(int amount)
    {
        currentFood = Mathf.Min(maxFood, currentFood + amount);
        SaveFood();
        UpdateUI();
        ShowFoodText(amount);
    }

    public bool UseFood(int amount)
    {
        if (currentFood >= amount)
        {
            currentFood -= amount;
            SaveFood();
            UpdateUI();
            return true;
        }
        return false;
    }

    private void UpdateUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (foodSlider != null)
        {
            foodSlider.maxValue = maxFood;
            foodSlider.value = currentFood;
        }

        UpdateUITexts();
    }

    public void CostFood1(int amount)
    {
        if (MoneyText.Coins >= 1 && currentFood < maxFood)
        {
            currentFood += amount;
            MoneyText.Coins -= 1;
            SaveFood();
        }
        UpdateUI();
    }

    public void CostFood2(int amount)
    {
        if (MoneyText.Coins >= 2 && currentFood < maxFood)
        {
            currentFood += amount;
            MoneyText.Coins -= 2;
            SaveFood();
        }
        UpdateUI();
    }

    public void DelFood()
    {
        currentFood = 0;
        UpdateUI();
    }

    private void OnDeath()
    {
        // Блокируем движение игрока
        if (playerMovement != null)
        {
            playerMovement.LockMovement(true);
        }

        // Запускаем анимацию смерти через Animator
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger(deathTriggerName);
        }

        if (objectToActivateOnDeath != null)
        {
            objectToActivateOnDeath.SetActive(true);
        }

        StartCoroutine(ActivateSecondObjectAfterDelay());
    }

    private IEnumerator ActivateSecondObjectAfterDelay()
    {
        yield return new WaitForSecondsRealtime(2f);
        SceneManager.LoadScene("Смерть");
    }

    public void enableDialogueTrue()
    {
        enableDialogue = true;
    }

    public void AddDamageReflection(float amount)
    {
        damageReflection += amount;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Vrag"))
        {
            TakeDamage(5f, other.gameObject);
        }
    }

    public void TakeDamageOp(int a)
    {
        GameObject damageSource = this.gameObject;
        TakeDamage(a, damageSource);
    }

    public void AddHealth(float amount)
    {
        float previousHealth = currentHealth;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        if (Mathf.Abs(currentHealth - previousHealth) > 0.01f)
        {
            OnHealthChanged?.Invoke(GetHealthPercent());
        }

        UpdateUI();
        ShowHealthText(amount);
    }

    public void IncreaseMaxHealth(float amount)
    {
        if (amount == 0) return;
        maxHealth += amount;
        currentHealth += amount;
        UpdateUI();
        OnHealthChanged?.Invoke(GetHealthPercent());
    }

    public void SetMaxFood(float newMax)
    {
        if (newMax < 0) newMax = 0;
        maxFood = newMax;
        if (currentFood > maxFood) currentFood = maxFood;
        UpdateUI();
    }

    public void IncreaseMaxFood(float amount)
    {
        if (amount == 0) return;
        maxFood += amount;
        if (currentFood > maxFood) currentFood = maxFood;
        UpdateUI();
    }

    // Новые методы для брони
    public void SetArmor(float armorValue)
    {
        armor = Mathf.Clamp(armorValue, 0, 100);
        UpdateUI();
    }

    public float GetArmor()
    {
        return armor;
    }

    private void ShowDamageEffects(float damage)
    {
        ShowDamageText(damage);
        SpawnBoneEffect();
    }

    private void ShowDamageText(float damage)
    {
        if (damageTextPrefab != null)
        {
            Vector3 spawnPosition = transform.position + Vector3.up * 1.5f;
            GameObject damageText = Instantiate(damageTextPrefab, spawnPosition, Quaternion.identity);
            DamageText damageTextScript = damageText.GetComponent<DamageText>();
            if (damageTextScript != null)
            {
                damageTextScript.SetDamage(damage * (1f - armor / 100f));
            }
        }
    }

    private void ShowHealthText(float amount)
    {
        if (healthTextPrefab != null)
        {
            Vector3 spawnPosition = transform.position + Vector3.up * 1.5f;
            GameObject healthText = Instantiate(healthTextPrefab, spawnPosition, Quaternion.identity);
            DamageText healthTextScript = healthText.GetComponent<DamageText>();
            if (healthTextScript != null)
            {
                healthTextScript.SetDamage(amount);
            }
        }
    }

    private void ShowFoodText(float amount)
    {
        if (foodTextPrefab != null)
        {
            Vector3 spawnPosition = transform.position + Vector3.up * 1.5f;
            GameObject foodText = Instantiate(foodTextPrefab, spawnPosition, Quaternion.identity);
            DamageText foodTextScript = foodText.GetComponent<DamageText>();
            if (foodTextScript != null)
            {
                foodTextScript.SetDamage(amount);
            }
        }
    }

    private void SpawnBoneEffect()
    {
        // Реализация эффекта костей (можно оставить пустым)
    }
}