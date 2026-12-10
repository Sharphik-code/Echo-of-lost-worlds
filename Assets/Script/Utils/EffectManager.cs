using UnityEngine;
using System.Collections.Generic;
using System;

public class EffectManager : MonoBehaviour
{
    [System.Serializable]
    public class ActiveEffect
    {
        public Effect effect;
        public float remainingTime;
        public bool isPermanent;
        public GameObject target;

        public ActiveEffect(Effect effect, GameObject target)
        {
            this.effect = effect;
            this.target = target;
            this.remainingTime = effect.duration;
            this.isPermanent = effect.isPermanent;
        }
    }

    [Header("System References")]
    public HealthSystem healthSystem;
    public TopDownCharacterController movementSystem;
    public UndertaleStyleSwordAttack attackSystem;

    [Header("UI Reference")]
    public EffectUI effectUI;

    [Header("Настройки эффектов голода")]
    public float satietySpeedBonus = 0.5f;
    public float satietyDamageBonus = 5f;
    public float satietyFoodThreshold = 8f;
    public float hungerSpeedPenalty = 0.3f;
    public float hungerDamagePenalty = 3f;
    public float hungerFoodThreshold = 2f;

    private List<ActiveEffect> activeEffects = new List<ActiveEffect>();
    private float originalSpeed;
    private float originalDamage;
    private float hungerCheckTimer = 1f;

    public bool Hun = false;
    public bool Sat = false;
    public static EffectManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // Автопоиск систем
        if (healthSystem == null) healthSystem = GetComponent<HealthSystem>();
        if (movementSystem == null) movementSystem = GetComponent<TopDownCharacterController>();
        if (attackSystem == null) attackSystem = GetComponent<UndertaleStyleSwordAttack>();
        if (effectUI == null) effectUI = FindObjectOfType<EffectUI>();

        // Сохраняем исходные значения
        if (movementSystem != null) originalSpeed = movementSystem.speed;
    }

    private void Start()
    {
        // Первая проверка голода
        CheckHungerStatus();
    }

    private void Update()
    {
        UpdateEffects(Time.deltaTime);

        // Проверка статуса голода
        hungerCheckTimer -= Time.deltaTime;
        if (hungerCheckTimer <= 0)
        {
            CheckHungerStatus();
            hungerCheckTimer = 1f;
        }
    }

    private void CheckHungerStatus()
    {
        if (healthSystem == null) return;

        float currentFood = HealthSystem.CurrentFoodPub;

        // НАСЫЩЕНИЕ
        if (currentFood >= satietyFoodThreshold)
        {
            if (!HasEffect(typeof(SatietyEffect)))
            {
                RemoveEffect(typeof(HungerEffect));
                AddEffect(new SatietyEffect(satietySpeedBonus, satietyDamageBonus), gameObject);
                movementSystem.Up += satietySpeedBonus;
                Sat = true;
                if (Hun)
                {
                    movementSystem.Up += hungerSpeedPenalty;
                    Hun = false;
                }
            }
        }
        // ГОЛОД
        else if (currentFood <= hungerFoodThreshold)
        {
            if (!HasEffect(typeof(HungerEffect)))
            {
                RemoveEffect(typeof(SatietyEffect));
                AddEffect(new HungerEffect(hungerSpeedPenalty, hungerDamagePenalty), gameObject);
                Hun = true;
                movementSystem.Up -= hungerSpeedPenalty;
                if (Sat)
                {
                    movementSystem.Up -= satietySpeedBonus;
                    Sat = false;
                }
            }
        }
        // НОРМА
        else
        {
            RemoveEffect(typeof(SatietyEffect));
            RemoveEffect(typeof(HungerEffect));
            if (Hun)
            {
                movementSystem.Up += hungerSpeedPenalty;
                Hun = false;
            }
            if (Sat)
            {
                movementSystem.Up -= satietySpeedBonus;
                Sat = false;
            }
        }
    }

    public void AddEffect(Effect effect, GameObject target)
    {
        if (effect == null || target == null) return;

        // Проверяем, есть ли уже такой эффект
        foreach (var activeEffect in activeEffects)
        {
            if (activeEffect.effect.GetType() == effect.GetType())
            {
                // Обновляем время существования эффекта
                activeEffect.remainingTime = effect.duration;
                activeEffect.effect.timeRemaining = effect.duration;
                effectUI?.UpdateEffectDisplay();
                return;
            }
        }

        // Создаем новый активный эффект
        ActiveEffect newActiveEffect = new ActiveEffect(effect, target);
        activeEffects.Add(newActiveEffect);

        // Применяем эффект
        effect.ApplyEffect(target);
        effectUI?.AddEffect(effect);

        Debug.Log($"✅ Эффект добавлен: {effect.effectName}");
    }

    public void RemoveEffect(Type effectType)
    {
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            if (activeEffects[i].effect.GetType() == effectType)
            {
                activeEffects[i].effect.RemoveEffect(activeEffects[i].target);
                effectUI?.RemoveEffect(activeEffects[i].effect);
                activeEffects.RemoveAt(i);

                Debug.Log($"❌ Эффект удален: {effectType.Name}");
            }
        }
    }

    public bool HasEffect(Type effectType)
    {
        foreach (var activeEffect in activeEffects)
        {
            if (activeEffect.effect.GetType() == effectType)
            {
                return true;
            }
        }
        return false;
    }

    private void UpdateEffects(float deltaTime)
    {
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            var activeEffect = activeEffects[i];

            if (!activeEffect.isPermanent)
            {
                activeEffect.remainingTime -= deltaTime;
                activeEffect.effect.timeRemaining = activeEffect.remainingTime;

                if (activeEffect.remainingTime <= 0)
                {
                    activeEffect.effect.RemoveEffect(activeEffect.target);
                    effectUI?.RemoveEffect(activeEffect.effect);
                    activeEffects.RemoveAt(i);
                    continue;
                }
            }

            // Обновляем эффект каждый кадр
            activeEffect.effect.UpdateEffect(activeEffect.target, deltaTime);
        }
    }

    // Методы для применения эффектов из предметов (к игроку - к самому объекту менеджера)
    public void ApplyRegeneration(float healPerSecond, float duration)
    {
        AddEffect(new RegenerationEffect(healPerSecond, duration), gameObject);
        StartCoroutine(Regen(healPerSecond, duration));
    }
    public System.Collections.IEnumerator Regen(float healPerSecond, float duration)
    {
        for (int i = 0; i < duration; i++)
        {
            yield return new WaitForSeconds(1);
            healthSystem.AddHealth((int)healPerSecond);
        }
    }

    public void ApplyStrength(float damageBonus, float duration)
    {
        AddEffect(new StrengthEffect(damageBonus, duration), gameObject);
        StartCoroutine(Strength(damageBonus, duration));
    }
    public System.Collections.IEnumerator Strength(float damageBonus, float duration)
    {
        UndertaleStyleSwordAttack.Up += damageBonus;
        yield return new WaitForSeconds(duration);
        UndertaleStyleSwordAttack.Up -= damageBonus;
    }

    public void ApplySpeed(float speedBonus, float duration)
    {
        AddEffect(new SpeedEffect(speedBonus, duration), gameObject);
        StartCoroutine(Speed(speedBonus, duration));
    }
    public System.Collections.IEnumerator Speed(float speedBonus, float duration)
    {
        movementSystem.Up += speedBonus;
        yield return new WaitForSeconds(duration);
        movementSystem.Up -= speedBonus;
    }

    public void ApplyDamageMultiplier(float multiplier, float duration)
    {
        AddEffect(new DamageMultiplierEffect(multiplier, duration), gameObject);
    }

    // ---------- НОВЫЕ МЕТОДЫ ДЛЯ ЭФФЕКТОВ С ВОЗМОЖНОСТЬЮ УКАЗАНИЯ ЦЕЛИ ----------
    public void ApplyPoison(float damagePerSecond, float duration, GameObject target)
    {
        AddEffect(new PoisonEffect(damagePerSecond, duration), target);
    }

    // Перегрузка без указания цели (применяется к самому объекту менеджера)
    public void ApplyPoison(float damagePerSecond, float duration)
    {
        ApplyPoison(damagePerSecond, duration, gameObject);
    }

    public void ApplyCold(float duration, GameObject target)
    {
        AddEffect(new ColdEffect(duration), target);
    }

    public void ApplyCold(float duration)
    {
        ApplyCold(duration, gameObject);
    }

    public void ClearAllEffects()
    {
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            activeEffects[i].effect.RemoveEffect(activeEffects[i].target);
            effectUI?.RemoveEffect(activeEffects[i].effect);
            activeEffects.RemoveAt(i);
        }

        // Восстанавливаем базовые значения
        if (movementSystem != null) movementSystem.speed = originalSpeed;
        UndertaleStyleSwordAttack.Up = 0f;
        UndertaleStyleSwordAttack.damageMultiplier = 1f;
    }

    public void PrintActiveEffects()
    {
        Debug.Log("=== АКТИВНЫЕ ЭФФЕКТЫ ===");
        foreach (var activeEffect in activeEffects)
        {
            string time = activeEffect.isPermanent ? "∞" : activeEffect.remainingTime.ToString("F1");
            Debug.Log($"{activeEffect.effect.effectName} ({time}s)");
        }
        Debug.Log("========================");
    }

    // Тестовые методы
    public void TestAddRandomEffect()
    {
        System.Random random = new System.Random();
        int effectType = random.Next(0, 6);

        switch (effectType)
        {
            case 0:
                ApplyStrength(5f, 10f);
                break;
            case 1:
                ApplySpeed(1.5f, 8f);
                break;
            case 2:
                ApplyRegeneration(2f, 12f);
                break;
            case 3:
                ApplyDamageMultiplier(1.3f, 6f);
                break;
            case 4:
                ApplyPoison(5f, 10f); // используется перегрузка без target
                break;
            case 5:
                ApplyCold(15f); // используется перегрузка без target
                break;
        }
    }
}