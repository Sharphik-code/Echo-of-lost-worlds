using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("Настройки")]
    public float damage = 10f;
    public float speed = 15f;
    public float lifetime = 2f;
    public Vector2 direction = Vector2.right;

    [Header("Эффекты")]
    public GameObject hitEffect;

    [Header("Визуальные настройки")]
    public bool rotateToDirection = true;
    public float rotationOffset = -90f;

    [Header("Самонаведение")]
    public bool homingEnabled = false;
    public float homingStartDistance = 5f;
    public float homingForce = 5f;
    public float homingRotationSpeed = 200f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Transform target;
    private bool isHoming = false;

    // Параметры оружия и брони
    private float baseDamage;
    private float damageMultiplier = 1f;
    private bool weaponEnableCrit;
    private float weaponCritChance;
    private float weaponCritMultiplier;
    private float weaponCritAdditive;
    private bool weaponEnableOnHitEffects;
    private int weaponOnHitHealthRestore;
    private int weaponOnHitFoodRestore;
    private bool weaponApplyPoisonOnHit;
    private float weaponPoisonDamage;
    private float weaponPoisonDuration;
    private bool weaponApplyColdOnHit;
    private float weaponColdDuration;
    private bool armorEnableOnHitEffects;
    private int armorOnHitHealthRestore;
    private int armorOnHitFoodRestore;
    private bool armorApplyPoisonOnHit;
    private float armorPoisonDamage;
    private float armorPoisonDuration;
    private bool armorApplyColdOnHit;
    private float armorColdDuration;
    private HealthSystem playerHealth;

    void Start()
    {
        baseDamage = damage;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb != null)
        {
            rb.linearVelocity = direction * speed;
        }

        RotateToMovementDirection();
        FlipSpriteIfNeeded();
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (homingEnabled)
        {
            if (!isHoming)
                FindTarget();
            else if (target == null || !target.gameObject.activeInHierarchy)
            {
                isHoming = false;
                FindTarget();
            }
        }
    }

    void FixedUpdate()
    {
        if (isHoming && target != null && rb != null)
            HomingMovement();
        else if (rotateToDirection && rb != null && rb.linearVelocity != Vector2.zero)
            RotateToMovementDirection();
    }

    public void SetWeaponParameters(
        float baseDmg,
        float dmgMultiplier,
        bool critEnable, float critCh, float critMult, float critAdd,
        bool weaponEffectsEnable,
        int weaponHealthRestore, int weaponFoodRestore,
        bool weaponPoison, float weaponPoisonDmg, float weaponPoisonDur,
        bool weaponCold, float weaponColdDur,
        bool armorEffectsEnable,
        int armorHealthRestore, int armorFoodRestore,
        bool armorPoison, float armorPoisonDmg, float armorPoisonDur,
        bool armorCold, float armorColdDur,
        HealthSystem health)
    {
        baseDamage = baseDmg;
        damageMultiplier = dmgMultiplier;
        weaponEnableCrit = critEnable;
        weaponCritChance = critCh;
        weaponCritMultiplier = critMult;
        weaponCritAdditive = critAdd;
        weaponEnableOnHitEffects = weaponEffectsEnable;
        weaponOnHitHealthRestore = weaponHealthRestore;
        weaponOnHitFoodRestore = weaponFoodRestore;
        weaponApplyPoisonOnHit = weaponPoison;
        weaponPoisonDamage = weaponPoisonDmg;
        weaponPoisonDuration = weaponPoisonDur;
        weaponApplyColdOnHit = weaponCold;
        weaponColdDuration = weaponColdDur;
        armorEnableOnHitEffects = armorEffectsEnable;
        armorOnHitHealthRestore = armorHealthRestore;
        armorOnHitFoodRestore = armorFoodRestore;
        armorApplyPoisonOnHit = armorPoison;
        armorPoisonDamage = armorPoisonDmg;
        armorPoisonDuration = armorPoisonDur;
        armorApplyColdOnHit = armorCold;
        armorColdDuration = armorColdDur;
        playerHealth = health;
    }

    void FindTarget()
    {
        GameObject[] targets = GameObject.FindGameObjectsWithTag("HI");
        float closestDistance = float.MaxValue;
        Transform closestTarget = null;

        foreach (GameObject potentialTarget in targets)
        {
            float distance = Vector2.Distance(transform.position, potentialTarget.transform.position);
            if (distance < homingStartDistance && distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = potentialTarget.transform;
            }
        }

        if (closestTarget != null)
        {
            target = closestTarget;
            isHoming = true;
        }
    }

    void HomingMovement()
    {
        if (target == null)
        {
            isHoming = false;
            return;
        }

        Vector2 directionToTarget = (target.position - transform.position).normalized;
        rb.AddForce(directionToTarget * homingForce * Time.fixedDeltaTime, ForceMode2D.Force);
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, speed);

        if (rb.linearVelocity != Vector2.zero)
        {
            float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle + rotationOffset));
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, homingRotationSpeed * Time.fixedDeltaTime);
        }
    }

    void RotateToMovementDirection()
    {
        if (rb != null && rb.linearVelocity != Vector2.zero)
        {
            float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle + rotationOffset));
        }
        else if (direction != Vector2.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle + rotationOffset));
        }
    }

    void FlipSpriteIfNeeded()
    {
        if (spriteRenderer != null && direction.x < 0)
            spriteRenderer.flipY = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("HI"))
        {
            float finalDamage = baseDamage * damageMultiplier;
            if (weaponEnableCrit && Random.value * 100f < weaponCritChance)
            {
                finalDamage = baseDamage * weaponCritMultiplier + weaponCritAdditive;
            }
            other.GetComponent<NPCHealthDisplay>().TakeDamage(finalDamage);

            // Эффекты от оружия
            if (weaponEnableOnHitEffects)
            {
                ApplyOnHitEffects(weaponOnHitHealthRestore, weaponOnHitFoodRestore,
                                  weaponApplyPoisonOnHit, weaponPoisonDamage, weaponPoisonDuration,
                                  weaponApplyColdOnHit, weaponColdDuration, other.gameObject);
            }

            // Эффекты от брони
            if (armorEnableOnHitEffects)
            {
                ApplyOnHitEffects(armorOnHitHealthRestore, armorOnHitFoodRestore,
                                  armorApplyPoisonOnHit, armorPoisonDamage, armorPoisonDuration,
                                  armorApplyColdOnHit, armorColdDuration, other.gameObject);
            }

            if (hitEffect != null)
                Instantiate(hitEffect, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }
        else if (!other.CompareTag("Player") && !other.isTrigger)
        {
            // Не уничтожаем при столкновении с препятствиями, если нужно – раскомментируйте
            // Destroy(gameObject);
        }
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

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, homingStartDistance);
        if (Application.isPlaying && isHoming && target != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, target.position);
        }
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, transform.right * 2f);
    }
}