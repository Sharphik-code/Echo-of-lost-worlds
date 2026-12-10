using UnityEngine;

public class UndertaleStyleSwordAttack : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform attackPoint;
    public Transform bulletSpawnPoint;
    public Animator animator;
    public Animator animatorPLAYER;
    public LayerMask enemyLayer;
    public Camera mainCamera;
    public HealthSystem playerHealth;

    [Header("Настройки")]
    public bool attacksEnabled = false;
    private Vector3 originalCameraPosition;

    [Header("Оружие")]
    public Item meleeWeapon;
    public Item rangedWeapon;

    [Header("Звуки")]
    public AudioClip[] meleeHitSounds;
    public AudioClip[] meleeMissSounds;
    public AudioClip[] rangedShotSounds;
    public AudioSource audioSource;

    [Header("Ближний бой")]
    public float meleeSectorAngle = 90f;
    public Transform meleeSwordVisual;

    private float lastAttackTime;
    private bool isAttacking;
    private float damageBuffTimer;
    private float damageBuffAmount;

    private bool isCharging = false;
    private float chargeStartTime = 0f;
    private float requiredChargeTime = 0.5f;

    private ICharacterController characterController;

    // Статические поля для мутаций (не сохраняются)
    public static float Up = 0;
    public static float Buff = 0;
    public static float damageMultiplier = 1;

    // Постоянный бонус от прокачки силы
    private float permanentDamageBonus = 0f;

    // Параметры оружия
    private bool weaponEnableCrit = false;
    private float weaponCritChance = 0f;
    private float weaponCritMultiplier = 2f;
    private float weaponCritAdditive = 0f;
    private bool weaponEnableOnHitEffects = false;
    private int weaponOnHitHealthRestore = 0;
    private int weaponOnHitFoodRestore = 0;
    private bool weaponApplyPoisonOnHit = false;
    private float weaponPoisonDamage = 0f;
    private float weaponPoisonDuration = 0f;
    private bool weaponApplyColdOnHit = false;
    private float weaponColdDuration = 0f;

    // Параметры брони (при нанесении урона)
    private bool armorEnableOnHitEffects = false;
    private int armorOnHitHealthRestore = 0;
    private int armorOnHitFoodRestore = 0;
    private bool armorApplyPoisonOnHit = false;
    private float armorPoisonDamage = 0f;
    private float armorPoisonDuration = 0f;
    private bool armorApplyColdOnHit = false;
    private float armorColdDuration = 0f;

    public bool IsLobby = false;
    public bool IsChess = false;

    void Start()
    {
        if (IsLobby)
            Invoke("OffWear", 0.1f);
        if (mainCamera == null) mainCamera = Camera.main;
        originalCameraPosition = mainCamera.transform.localPosition;

        if (bulletSpawnPoint == null)
            bulletSpawnPoint = attackPoint;

        characterController = GetComponent<ICharacterController>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (playerHealth == null)
            playerHealth = FindObjectOfType<HealthSystem>();
    }

    void Update()
    {
        UpdateDamageBuff();

        if (!attacksEnabled || isAttacking) return;

        if (isCharging)
        {
            UpdateAimingDirection();

            if (Input.GetMouseButton(0))
            {
                if (Time.time - chargeStartTime >= requiredChargeTime)
                {
                    TryRangedAttack();
                    if (characterController != null)
                    {
                        characterController.ClearForcedFacing();
                        characterController.LockMovement(false);
                    }
                    isCharging = false;
                }
            }
            else if (Input.GetMouseButtonUp(0))
            {
                if (characterController != null)
                {
                    characterController.ClearForcedFacing();
                    characterController.LockMovement(false);
                }
                isCharging = false;
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (meleeWeapon != null && attacksEnabled)
                    TryMeleeAttack();
                else if (rangedWeapon != null && attacksEnabled)
                {
                    if (Time.time - lastAttackTime >= rangedWeapon.rangedCooldown)
                    {
                        animatorPLAYER.SetTrigger(rangedWeapon.rangedAnimationTrigger);
                        isCharging = true;
                        chargeStartTime = Time.time;
                        if (characterController != null)
                            characterController.LockMovement(true);
                    }
                }
            }
        }
    }

    public void SetMeleeWeapon(Item weapon)
    {
        if (IsChess)
        {
            attacksEnabled = false;
            return;
        }
        meleeWeapon = weapon;
        rangedWeapon = null;
    }

    public void SetRangedWeapon(Item weapon)
    {
        rangedWeapon = weapon;
        meleeWeapon = null;
    }

    public void SetWeaponCrit(bool enable, float chance, float multiplier, float additive)
    {
        weaponEnableCrit = enable;
        weaponCritChance = chance;
        weaponCritMultiplier = multiplier;
        weaponCritAdditive = additive;
    }

    public void SetWeaponOnHitEffects(bool enable, int healthRestore, int foodRestore,
                                      bool poison, float poisonDamage, float poisonDuration,
                                      bool cold, float coldDuration)
    {
        weaponEnableOnHitEffects = enable;
        weaponOnHitHealthRestore = healthRestore;
        weaponOnHitFoodRestore = foodRestore;
        weaponApplyPoisonOnHit = poison;
        weaponPoisonDamage = poisonDamage;
        weaponPoisonDuration = poisonDuration;
        weaponApplyColdOnHit = cold;
        weaponColdDuration = coldDuration;
    }

    public void SetArmorOnHitEffects(bool enable, int healthRestore, int foodRestore,
                                     bool poison, float poisonDamage, float poisonDuration,
                                     bool cold, float coldDuration)
    {
        armorEnableOnHitEffects = enable;
        armorOnHitHealthRestore = healthRestore;
        armorOnHitFoodRestore = foodRestore;
        armorApplyPoisonOnHit = poison;
        armorPoisonDamage = poisonDamage;
        armorPoisonDuration = poisonDuration;
        armorApplyColdOnHit = cold;
        armorColdDuration = coldDuration;
    }

    void TryMeleeAttack()
    {
        if (meleeWeapon == null) return;
        if (Time.time - lastAttackTime < meleeWeapon.meleeCooldown) return;

        lastAttackTime = Time.time;
        isAttacking = true;

        if (meleeSwordVisual != null)
        {
            Vector2 dir = GetMouseDirection();
            meleeSwordVisual.up = dir;
        }

        if (!string.IsNullOrEmpty(meleeWeapon.meleeAnimationTrigger))
            animator.SetTrigger(meleeWeapon.meleeAnimationTrigger);

        Collider2D[] allInRange = Physics2D.OverlapCircleAll(
            attackPoint.position,
            meleeWeapon.meleeRange,
            enemyLayer
        );

        Vector2 attackOrigin = attackPoint.position;
        Vector2 aimDirection = GetMouseDirection();
        float halfAngle = meleeSectorAngle * 0.5f;

        bool hit = false;
        bool anyParried = false;

        foreach (Collider2D enemy in allInRange)
        {
            if (!enemy.CompareTag("HI") && !enemy.CompareTag("HI2"))
                continue;

            Vector2 dirToEnemy = ((Vector2)enemy.transform.position - attackOrigin).normalized;
            float angle = Vector2.Angle(aimDirection, dirToEnemy);
            if (angle > halfAngle) continue;

            // Проверка парирования
            UndertaleEnemy enemyAI = enemy.GetComponent<UndertaleEnemy>();
            if (enemyAI != null && enemyAI.IsParryable())
            {
                enemyAI.Parry();
                anyParried = true;
                continue;
            }

            float baseDamage = meleeWeapon.meleeDamage + Up + permanentDamageBonus;
            float finalDamage = baseDamage * damageMultiplier;

            if (weaponEnableCrit && Random.value * 100f < weaponCritChance)
            {
                finalDamage = baseDamage * weaponCritMultiplier + weaponCritAdditive;
                Debug.Log($"КРИТ! Урон: {finalDamage}");
            }

            enemy.GetComponent<NPCHealthDisplay>().TakeDamage(finalDamage);
            hit = true;

            if (weaponEnableOnHitEffects)
            {
                ApplyOnHitEffects(weaponOnHitHealthRestore, weaponOnHitFoodRestore,
                                  weaponApplyPoisonOnHit, weaponPoisonDamage, weaponPoisonDuration,
                                  weaponApplyColdOnHit, weaponColdDuration, enemy.gameObject);
            }

            if (armorEnableOnHitEffects)
            {
                ApplyOnHitEffects(armorOnHitHealthRestore, armorOnHitFoodRestore,
                                  armorApplyPoisonOnHit, armorPoisonDamage, armorPoisonDuration,
                                  armorApplyColdOnHit, armorColdDuration, enemy.gameObject);
            }
        }

        if (anyParried)
        {
            Debug.Log("Удар парировал атаку!");
        }
        else if (hit)
        {
            PlayRandomSound(meleeHitSounds);
            ShakeCamera();
        }
        else
        {
            PlayRandomSound(meleeMissSounds);
        }

        Invoke("ResetAttack", 0.2f);
    }

    private Vector2 GetMouseDirection()
    {
        if (mainCamera == null) return transform.right;
        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mouseWorld - attackPoint.position).normalized;
        return direction;
    }

    void TryRangedAttack()
    {
        if (rangedWeapon == null) return;
        if (Time.time - lastAttackTime < rangedWeapon.rangedCooldown) return;

        lastAttackTime = Time.time;
        isAttacking = true;

        PlayRandomSound(rangedShotSounds);

        if (rangedWeapon.bulletPrefab != null)
        {
            GameObject bullet = Instantiate(
                rangedWeapon.bulletPrefab,
                bulletSpawnPoint.position,
                Quaternion.identity
            );

            Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = (mousePosition - (Vector2)bulletSpawnPoint.position).normalized;

            BulletController bulletController = bullet.GetComponent<BulletController>();
            if (bulletController != null)
            {
                bulletController.SetWeaponParameters(
                    rangedWeapon.meleeDamage + Up + permanentDamageBonus,
                    damageMultiplier,
                    weaponEnableCrit,
                    weaponCritChance,
                    weaponCritMultiplier,
                    weaponCritAdditive,
                    weaponEnableOnHitEffects,
                    weaponOnHitHealthRestore,
                    weaponOnHitFoodRestore,
                    weaponApplyPoisonOnHit,
                    weaponPoisonDamage,
                    weaponPoisonDuration,
                    weaponApplyColdOnHit,
                    weaponColdDuration,
                    armorEnableOnHitEffects,
                    armorOnHitHealthRestore,
                    armorOnHitFoodRestore,
                    armorApplyPoisonOnHit,
                    armorPoisonDamage,
                    armorPoisonDuration,
                    armorApplyColdOnHit,
                    armorColdDuration,
                    playerHealth
                );
                bulletController.speed = rangedWeapon.bulletSpeed;
                bulletController.direction = direction;
            }
            else
            {
                Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
                if (rb != null)
                    rb.linearVelocity = direction * rangedWeapon.bulletSpeed;
            }
        }

        Invoke("ResetAttack", 0.1f);
    }

    private void ApplyOnHitEffects(int healthRestore, int foodRestore,
                                   bool poison, float poisonDamage, float poisonDuration,
                                   bool cold, float coldDuration, GameObject target)
    {
        if (playerHealth != null)
        {
            if (healthRestore > 0)
                playerHealth.AddHealth(healthRestore);
            if (foodRestore > 0)
                playerHealth.AddFood(foodRestore);
        }

        if (poison && EffectManager.Instance != null)
            EffectManager.Instance.ApplyPoison(poisonDamage, poisonDuration, target);
        if (cold && EffectManager.Instance != null)
            EffectManager.Instance.ApplyCold(coldDuration, target);
    }

    private void UpdateAimingDirection()
    {
        if (characterController == null || mainCamera == null) return;
        Vector2 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mousePos - (Vector2)transform.position).normalized;
        characterController.SetForcedFacingDirection(direction);
    }

    void PlayRandomSound(AudioClip[] clips)
    {
        if (clips != null && clips.Length > 0 && audioSource != null)
        {
            int randomIndex = Random.Range(0, clips.Length);
            audioSource.PlayOneShot(clips[randomIndex]);
        }
    }

    void UpdateDamageBuff()
    {
        if (damageBuffTimer > 0)
        {
            damageBuffTimer -= Time.deltaTime;
            if (damageBuffTimer <= 0)
            {
                Up -= damageBuffAmount;
                damageBuffAmount = 0f;
            }
        }
    }

    public void ApplyDamageBuff(float amount, float duration)
    {
        Up += amount;
        damageBuffAmount = amount;
        damageBuffTimer = duration;
    }

    public void SetPermanentDamageBonus(float bonus)
    {
        permanentDamageBonus = bonus;
    }

    public static void ResetMutationStats()
    {
        Up = 0;
        Buff = 0;
        damageMultiplier = 1;
    }

    void ShakeCamera() { /* реализация */ }

    void ResetAttack() => isAttacking = false;
    void OffWear() => attacksEnabled = false;
    public void EnableAttacks() => attacksEnabled = true;
    public void DisableAttacks() => attacksEnabled = false;

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        float range = meleeWeapon != null ? meleeWeapon.meleeRange : 1.2f;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, range);
    }

    public void UpArms() { Up += 1; }
    public void DownArms() { Up -= 0.5f; }
    public void AddDamageBonus(float bonus) { Up += Buff; }
    public void RemoveDamageBonus(float bonus) { Up -= Buff; }
    public void SetDamageMultiplier(float multiplier) { damageMultiplier = multiplier; }
    public void ResetDamageMultiplier() { damageMultiplier = 1f; }
    public void ResetAllDamageBonuses() { Buff = 0f; damageMultiplier = 1f; }
}