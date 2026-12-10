using UnityEngine;
using System;
using System.Collections.Generic;

[System.Serializable]
public class LocalizedEffectStrings
{
    public string languageCode = "ru";
    public string localizedName;
    [TextArea(1, 3)]
    public string localizedDescription;
}

[System.Serializable]
public abstract class Effect
{
    public string effectName;                    // Русское название (запасное)
    public string description;                   // Русское описание (запасное)
    public Color displayColor = Color.white;
    public float duration;                       // -1 для бесконечных эффектов
    public float timeRemaining;
    public bool isPermanent = false;
    public Sprite icon;

    // ================== ЛОКАЛИЗАЦИЯ ==================
    public List<LocalizedEffectStrings> localizedStrings = new List<LocalizedEffectStrings>();
    // =================================================

    public virtual string IconKey => GetType().Name;

    public Effect(float duration = -1f)
    {
        this.duration = duration;
        this.timeRemaining = duration;
    }

    public virtual void ApplyEffect(GameObject target) { }

    public virtual void UpdateEffect(GameObject target, float deltaTime)
    {
        if (duration > 0 && !isPermanent)
        {
            timeRemaining -= deltaTime;
        }
    }

    public virtual void RemoveEffect(GameObject target) { }

    public virtual bool ShouldRemove()
    {
        return duration > 0 && timeRemaining <= 0 && !isPermanent;
    }

    // ================== МЕТОДЫ ЛОКАЛИЗАЦИИ ==================
    public string GetLocalizedName()
    {
        if (localizedStrings == null || localizedStrings.Count == 0)
            return effectName;

        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang && !string.IsNullOrEmpty(loc.localizedName))
                return loc.localizedName;
        }

        bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
        if (isDefault)
            return effectName;
        else
            return effectName;
    }

    public string GetLocalizedDescription()
    {
        if (localizedStrings == null || localizedStrings.Count == 0)
            return description;

        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in localizedStrings)
        {
            if (loc.languageCode == currentLang && !string.IsNullOrEmpty(loc.localizedDescription))
                return loc.localizedDescription;
        }

        bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
        if (isDefault)
            return description;
        else
            return description;
    }
    // ========================================================
}

// ---------- SpeedEffect ----------
public class SpeedEffect : Effect
{
    private float speedMultiplier;
    private TopDownCharacterController controller;
    private float originalSpeed;

    public SpeedEffect(float multiplier, float duration = -1f) : base(duration)
    {
        effectName = multiplier > 1 ? "Скорость" : "Скорость";
        displayColor = multiplier > 1 ? Color.green : Color.red;
        speedMultiplier = multiplier;
        description = $"Скорость {(multiplier > 1 ? "+" : "-")}{Mathf.Abs(multiplier - 1) * 100}%";
    }

    public override void ApplyEffect(GameObject target)
    {
        controller = target.GetComponent<TopDownCharacterController>();
        if (controller != null)
        {
            originalSpeed = controller.speed;
            controller.speed *= speedMultiplier;
            Debug.Log($"Speed effect applied: {originalSpeed} -> {controller.speed}");
        }
    }

    public override void RemoveEffect(GameObject target)
    {
        if (controller != null)
        {
            controller.speed = originalSpeed;
            Debug.Log($"Speed effect removed: {controller.speed} -> {originalSpeed}");
        }
    }
}

// ---------- RegenerationEffect ----------
public class RegenerationEffect : Effect
{
    private float healPerSecond;
    private HealthSystem healthSystem;
    private float timer;
    private float interval = 1f;

    public RegenerationEffect(float healPerSecond, float duration = 10f) : base(duration)
    {
        effectName = "Регенерация";
        displayColor = new Color(0.2f, 0.8f, 0.2f);
        this.healPerSecond = healPerSecond;
        description = $"Восстанавливает {healPerSecond} HP в секунду";
    }

    public override void ApplyEffect(GameObject target)
    {
        healthSystem = target.GetComponent<HealthSystem>();
        timer = interval;
        Debug.Log("Regeneration effect applied");
    }

    public override void UpdateEffect(GameObject target, float deltaTime)
    {
        base.UpdateEffect(target, deltaTime);

        if (healthSystem != null)
        {
            timer -= deltaTime;
            if (timer <= 0)
            {
                healthSystem.AddHealth((int)healPerSecond);
                timer = interval;
                Debug.Log($"Regeneration: +{healPerSecond} HP");
            }
        }
    }
}

// ---------- SatietyEffect ----------
public class SatietyEffect : Effect
{
    private float speedBonus;
    private float damageBonus;
    private TopDownCharacterController controller;
    private UndertaleStyleSwordAttack attackSystem;
    private float originalSpeed;

    public SatietyEffect(float speedBonus = 0.5f, float damageBonus = 5f) : base(-1f)
    {
        effectName = "Насыщение";
        displayColor = new Color(1f, 0.8f, 0f);
        this.speedBonus = speedBonus;
        this.damageBonus = damageBonus;
        isPermanent = true;
        description = $"Скорость +{speedBonus}, Урон +{damageBonus}";
    }

    public override void ApplyEffect(GameObject target)
    {
        controller = target.GetComponent<TopDownCharacterController>();
        attackSystem = target.GetComponent<UndertaleStyleSwordAttack>();

        if (controller != null)
        {
            originalSpeed = controller.speed;
            controller.speed += speedBonus;
            Debug.Log($"Satiety speed: {originalSpeed} -> {controller.speed}");
        }

        if (attackSystem != null)
        {
            UndertaleStyleSwordAttack.Up += damageBonus;
            Debug.Log($"Satiety damage bonus: +{damageBonus}");
        }
    }

    public override void RemoveEffect(GameObject target)
    {
        if (controller != null)
        {
            controller.speed = originalSpeed;
            Debug.Log($"Satiety speed removed: {controller.speed} -> {originalSpeed}");
        }

        if (attackSystem != null)
        {
            UndertaleStyleSwordAttack.Up -= damageBonus;
            Debug.Log($"Satiety damage bonus removed: -{damageBonus}");
        }
    }
}

// ---------- HungerEffect ----------
public class HungerEffect : Effect
{
    private float speedPenalty;
    private float damagePenalty;
    private TopDownCharacterController controller;
    private UndertaleStyleSwordAttack attackSystem;
    private float originalSpeed;

    public HungerEffect(float speedPenalty = 0.3f, float damagePenalty = 3f) : base(-1f)
    {
        effectName = "Голод";
        displayColor = new Color(0.6f, 0.3f, 0f);
        this.speedPenalty = speedPenalty;
        this.damagePenalty = damagePenalty;
        isPermanent = true;
        description = $"Скорость -{speedPenalty}, Урон -{damagePenalty}";
    }

    public override void ApplyEffect(GameObject target)
    {
        controller = target.GetComponent<TopDownCharacterController>();
        attackSystem = target.GetComponent<UndertaleStyleSwordAttack>();

        if (controller != null)
        {
            originalSpeed = controller.speed;
            controller.speed = Mathf.Max(0.5f, controller.speed - speedPenalty);
            Debug.Log($"Hunger speed: {originalSpeed} -> {controller.speed}");
        }

        if (attackSystem != null)
        {
            UndertaleStyleSwordAttack.Up -= damagePenalty;
            Debug.Log($"Hunger damage penalty: -{damagePenalty}");
        }
    }

    public override void RemoveEffect(GameObject target)
    {
        if (controller != null)
        {
            controller.speed = originalSpeed;
            Debug.Log($"Hunger speed removed: {controller.speed} -> {originalSpeed}");
        }

        if (attackSystem != null)
        {
            UndertaleStyleSwordAttack.Up += damagePenalty;
            Debug.Log($"Hunger damage penalty removed: +{damagePenalty}");
        }
    }
}

// ---------- StrengthEffect ----------
public class StrengthEffect : Effect
{
    private float damageBonus;
    private UndertaleStyleSwordAttack attackSystem;

    public StrengthEffect(float damageBonus, float duration = 30f) : base(duration)
    {
        effectName = "Сила";
        displayColor = new Color(1f, 0.5f, 0f);
        this.damageBonus = damageBonus;
        description = $"Урон +{damageBonus}";
    }

    public override void ApplyEffect(GameObject target)
    {
        attackSystem = target.GetComponent<UndertaleStyleSwordAttack>();
        if (attackSystem != null)
        {
            UndertaleStyleSwordAttack.Up += damageBonus;
            Debug.Log($"Strength effect applied: +{damageBonus} damage");
        }
    }

    public override void RemoveEffect(GameObject target)
    {
        if (attackSystem != null)
        {
            UndertaleStyleSwordAttack.Up -= damageBonus;
            Debug.Log($"Strength effect removed: -{damageBonus} damage");
        }
    }
}

// ---------- DamageMultiplierEffect ----------
public class DamageMultiplierEffect : Effect
{
    private float damageMultiplier;
    private UndertaleStyleSwordAttack attackSystem;
    private float originalMultiplier;

    public DamageMultiplierEffect(float multiplier, float duration = -1f) : base(duration)
    {
        effectName = multiplier > 1 ? "Сила+" : "Сила+";
        displayColor = multiplier > 1 ? Color.yellow : Color.blue;
        damageMultiplier = multiplier;
        description = $"Урон {(multiplier > 1 ? "×" : "÷")}{Mathf.Abs(multiplier)}";
    }

    public override void ApplyEffect(GameObject target)
    {
        attackSystem = target.GetComponent<UndertaleStyleSwordAttack>();
        if (attackSystem != null)
        {
            originalMultiplier = UndertaleStyleSwordAttack.damageMultiplier;
            UndertaleStyleSwordAttack.damageMultiplier = damageMultiplier;
            Debug.Log($"Damage multiplier applied: {originalMultiplier} -> {damageMultiplier}");
        }
    }

    public override void RemoveEffect(GameObject target)
    {
        if (attackSystem != null)
        {
            UndertaleStyleSwordAttack.damageMultiplier = originalMultiplier;
            Debug.Log($"Damage multiplier removed: {damageMultiplier} -> {originalMultiplier}");
        }
    }
}

// ---------- PoisonEffect ----------
public class PoisonEffect : Effect
{
    private float damagePerSecond;
    private float timer;

    public PoisonEffect(float damagePerSecond, float duration) : base(duration)
    {
        this.damagePerSecond = damagePerSecond;
        effectName = "Отравление";
        displayColor = new Color(0.5f, 0f, 0.5f);
        description = $"Теряет {damagePerSecond} здоровья в секунду";
    }

    public override void ApplyEffect(GameObject target)
    {
        timer = 1f;
        Debug.Log("[Poison] Applied");
    }

    public override void UpdateEffect(GameObject target, float deltaTime)
    {
        base.UpdateEffect(target, deltaTime);

        if (EffectManager.Instance != null && EffectManager.Instance.healthSystem != null)
        {
            timer -= deltaTime;
            while (timer <= 0f)
            {
                EffectManager.Instance.healthSystem.TakeDamage(damagePerSecond);
                Debug.Log($"[Poison] Damage dealt: {damagePerSecond}");
                timer += 1f;
            }
        }
    }

    public override void RemoveEffect(GameObject target)
    {
        Debug.Log("[Poison] Removed");
    }
}

// ---------- ColdEffect ----------
public class ColdEffect : Effect
{
    public ColdEffect(float duration = -1f) : base(duration)
    {
        effectName = "Холод";
        displayColor = Color.cyan;
        description = "Косметический эффект: чувствуется холод";
    }

    public override void ApplyEffect(GameObject target)
    {
        Debug.Log("Cold effect applied (cosmetic)");
    }

    public override void RemoveEffect(GameObject target)
    {
        Debug.Log("Cold effect removed");
    }
}