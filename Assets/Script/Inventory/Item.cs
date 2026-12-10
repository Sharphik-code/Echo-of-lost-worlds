using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class LocalizedItemString
{
    public string languageCode = "ru";
    public string localizedName;
    [TextArea(2, 4)]
    public string localizedDescription;
}

public class Item : MonoBehaviour
{
    [Header("Basic Settings")]
    public string itemName;                    // Русское название (запасное)
    public Sprite icon;
    public ItemType itemType;
    public bool isStackable;
    public int maxStack = 1;
    [TextArea(2, 4)]
    public string description;                 // Русское описание (запасное)

    // ================== ЛОКАЛИЗАЦИЯ ==================
    [Header("Localization")]
    public List<LocalizedItemString> localizedStrings = new List<LocalizedItemString>();
    // =================================================

    [Header("Consumable Effects")]
    public int healthRestore;
    public int foodRestore;

    [Header("Weapon Settings")]
    public bool isMeleeWeapon;
    public float meleeDamage = 10f;
    public float meleeRange = 1.2f;
    public float meleeCooldown = 0.4f;
    public string meleeAnimationTrigger = "Attack";

    public bool isRangedWeapon;
    public GameObject bulletPrefab;
    public float bulletSpeed = 15f;
    public float rangedCooldown = 0.5f;
    public string rangedAnimationTrigger = "RangedAttack";

    [Header("Armor Settings")]
    public bool isArmor;
    [Range(0, 100)]
    public float armorDefense;
    [TextArea(3, 5)]
    public string armorDescription;            // Русское описание брони (запасное)

    [Header("Weapon Critical")]
    public bool enableCritical = false;
    [Range(0, 100)]
    public float criticalChance = 0f;
    public float criticalDamageMultiplier = 2f;
    public float criticalDamageAdditive = 0f;

    [Header("Weapon On-Hit Effects")]
    public bool enableOnHitEffects = false;
    public int onHitHealthRestore = 0;
    public int onHitFoodRestore = 0;
    public bool applyPoisonOnHit = false;
    public float poisonDamagePerSecond = 0f;
    public float poisonDuration = 0f;
    public bool applyColdOnHit = false;
    public float coldDuration = 0f;

    [Header("Armor On-Hit Effects")]
    public bool enableArmorOnHitEffects = false;
    public int armorOnHitHealthRestore = 0;
    public int armorOnHitFoodRestore = 0;
    public bool armorApplyPoisonOnHit = false;
    public float armorPoisonDamage = 0f;
    public float armorPoisonDuration = 0f;
    public bool armorApplyColdOnHit = false;
    public float armorColdDuration = 0f;

    [Header("Effect Settings")]
    public bool applyEffects = false;
    public float regenerationHealPerSecond = 5f;
    public float regenerationDuration = 10f;
    public float strengthBonus = 5f;
    public float strengthDuration = 30f;
    public float speedMultiplier = 1.3f;
    public float speedDuration = 20f;
    public float damageMultiplier = 1.2f;
    public float damageDuration = 15f;

    // ================== МЕТОДЫ ЛОКАЛИЗАЦИИ ==================
    
    public string GetLocalizedName()
    {
        if (localizedStrings == null || localizedStrings.Count == 0)
            return itemName;

        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang && !string.IsNullOrEmpty(loc.localizedName))
                return loc.localizedName;
        }

        bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
        if (isDefault)
            return itemName;
        else
            return itemName;
    }

    public string GetLocalizedDescription()
    {
        string fallbackDesc = isArmor && !string.IsNullOrEmpty(armorDescription) ? armorDescription : description;

        if (localizedStrings == null || localizedStrings.Count == 0)
            return fallbackDesc;

        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang && !string.IsNullOrEmpty(loc.localizedDescription))
                return loc.localizedDescription;
        }

        bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
        if (isDefault)
            return fallbackDesc;
        else
            return fallbackDesc;
    }

    // ========================================================

    private void ApplyConsumableEffects(HealthSystem healthSystem, UndertaleStyleSwordAttack attackSystem, TopDownCharacterController movementSystem)
    {
        if (healthSystem == null)
        {
            Debug.LogWarning($"[{itemName}] HealthSystem не передан в Item.Use()! Эффекты не применены.");
            return;
        }

        if (healthRestore > 0)
        {
            healthSystem.AddHealth(healthRestore);
            Debug.Log($"[{itemName}] Восстановлено здоровья: {healthRestore}");
        }

        if (foodRestore > 0)
        {
            healthSystem.AddFood(foodRestore);
            Debug.Log($"[{itemName}] Восстановлено голода: {foodRestore}");
        }

        if (applyEffects)
        {
            if (EffectManager.Instance == null)
            {
                Debug.LogError($"[{itemName}] EffectManager.Instance == null! Эффекты не могут быть применены.");
                return;
            }

            if (regenerationHealPerSecond > 0)
            {
                EffectManager.Instance.ApplyRegeneration(regenerationHealPerSecond, regenerationDuration);
                Debug.Log($"[{itemName}] Регенерация: {regenerationHealPerSecond} HP/сек, {regenerationDuration}сек");
            }

            if (strengthBonus > 0)
            {
                EffectManager.Instance.ApplyStrength(strengthBonus, strengthDuration);
                Debug.Log($"[{itemName}] Сила: +{strengthBonus} урона, {strengthDuration}сек");
            }

            if (speedMultiplier > 1)
            {
                EffectManager.Instance.ApplySpeed(speedMultiplier, speedDuration);
                Debug.Log($"[{itemName}] Скорость: ×{speedMultiplier}, {speedDuration}сек");
            }

            if (damageMultiplier > 1)
            {
                EffectManager.Instance.ApplyDamageMultiplier(damageMultiplier, damageDuration);
                Debug.Log($"[{itemName}] Урон: ×{damageMultiplier}, {damageDuration}сек");
            }
        }
        else
        {
            Debug.Log($"[{itemName}] applyEffects = false, эффекты не активированы.");
        }
    }

    public string GetEffectDescription()
    {
        string desc = "";

        if (healthRestore > 0)
            desc += $"Здоровье: +{healthRestore}\n";

        if (foodRestore > 0)
            desc += $"Голод: +{foodRestore}\n";

        if (regenerationHealPerSecond > 0)
            desc += $"Регенерация: {regenerationHealPerSecond} HP/сек ({regenerationDuration}сек)\n";

        if (strengthBonus > 0)
            desc += $"Сила: +{strengthBonus} урона ({strengthDuration}сек)\n";

        if (speedMultiplier > 1)
            desc += $"Скорость: ×{speedMultiplier} ({speedDuration}сек)\n";

        if (damageMultiplier > 1)
            desc += $"Урон: ×{damageMultiplier} ({damageDuration}сек)\n";

        return desc.Trim();
    }

    public void Use(HealthSystem healthSystem, UndertaleStyleSwordAttack attackSystem, TopDownCharacterController movementSystem)
    {
        switch (itemType)
        {
            case ItemType.Consumable:
                ApplyConsumableEffects(healthSystem, attackSystem, movementSystem);
                break;

            case ItemType.Utility:
                ApplyUtilityEffects(healthSystem, attackSystem, movementSystem);
                break;
        }
    }

    private void ApplyUtilityEffects(HealthSystem healthSystem, UndertaleStyleSwordAttack attackSystem, TopDownCharacterController movementSystem)
    {
        if (applyEffects && EffectManager.Instance != null)
        {
            // Логика утилитарных предметов (при необходимости)
        }
    }
}