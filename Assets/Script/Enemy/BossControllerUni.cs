using UnityEngine;
using System.Collections.Generic;

public class BossControllerUni : MonoBehaviour
{
    [System.Serializable]
    public class MeleeAttack
    {
        public string attackName = "Melee";
        public float damage = 20f;
        public float range = 2f;
        //public float damage = 10.5f;
        public float cooldown = 3f;
        public float attackDuration = 0.5f;
        public Vector2 attackOffset = Vector2.zero;
        public LayerMask playerLayer;
        public GameObject attackEffect;
    }

    [System.Serializable]
    public class RangedAttack
    {
        public string attackName = "Ranged";
        public GameObject projectilePrefab;
        public float damage = 15f;
        public float speed = 15f;
        public float lifetime = 2f;
        public float cooldown = 4f;
        public int projectilesPerShot = 1;
        [Range(0f, 360f)] public float spreadAngle = 45f;
        public Vector2[] directions = { Vector2.left, Vector2.right, Vector2.up, Vector2.down };

        [Header("Homing Settings")]
        public bool homingEnabled = false;
        public float homingStartDistance = 5f;
        public float homingForce = 10f; // Edited here
        public float homingRotationSpeed = 200f;

        [Header("Visual Settings")]
        public bool rotateToDirection = true;
        public float rotationOffset = 0f;
        public GameObject hitEffect;
    }

    [System.Serializable]
    public class StageTransition
    {
        public enum TriggerType { HealthPercentage, TimeElapsed, Manual }
        public TriggerType triggerType = TriggerType.HealthPercentage;
        [Range(0f, 1f)] public float healthThreshold = 0.5f;
        public float timeThreshold = 30f;
    }

    [Header("Core Settings")]
    public float maxHealth = 500f;
    private float currentHealth;
    public Transform playerTarget;
    public bool facePlayer = true;

    [Header("Attacks")]
    public MeleeAttack meleeAttack;
    public RangedAttack rangedAttack;
    public List<string> attackSequence = new List<string>();
    private float attackTimer;
    private int currentAttackIndex = 0;
    private Dictionary<string, float> cooldownTimers = new Dictionary<string, float>();

    [Header("Stage System")]
    public StageTransition stageTransition;
    public bool hasSecondStage = true;
    public bool isSecondStage = false;
    public GameObject secondStageVFX;
    public float stageTransitionDuration = 2f;
    private float stageTransitionTimer;
    private float battleTimer;

    [Header("Behavior Modifiers")]
    public float secondStageSpeedMultiplier = 1.5f;
    public float secondStageDamageMultiplier = 1.5f;
    private float originalMoveSpeed;

    [Header("Movement")]
    public bool canMove = true;
    public float moveSpeed = 3f;
    public float minDistanceToPlayer = 4f;
    public float maxDistanceToPlayer = 8f;
    private Rigidbody2D rb;

    [Header("Debug")]
    public bool showGizmos = true;
    public Color meleeRangeColor = Color.red;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        originalMoveSpeed = moveSpeed;

        cooldownTimers.Add("Melee", 0f);
        cooldownTimers.Add("Ranged", 0f);

        if (playerTarget == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTarget = player.transform;
        }
    }

    void Update()
    {
        if (playerTarget == null) return;

        battleTimer += Time.deltaTime;
        UpdateCooldowns();

        if (stageTransitionTimer > 0)
        {
            stageTransitionTimer -= Time.deltaTime;
            return;
        }

        if (canMove)
        {
            MoveTowardsPlayer();
        }

        if (!isSecondStage && hasSecondStage)
        {
            CheckStageTransition();
        }

        HandleAttackSequence();
    }

    private void MoveTowardsPlayer()
    {
        if (rb == null) return;

        Vector2 direction = (playerTarget.position - transform.position).normalized;
        float distance = Vector2.Distance(transform.position, playerTarget.position);

        if (distance > maxDistanceToPlayer)
        {
            rb.linearVelocity = direction * moveSpeed;
        }
        else if (distance < minDistanceToPlayer)
        {
            rb.linearVelocity = -direction * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (facePlayer)
        {
            FaceTowardsPlayer(direction);
        }
    }

    private void FaceTowardsPlayer(Vector2 direction)
    {
        if (direction.x > 0.1f)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (direction.x < -0.1f)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    private void UpdateCooldowns()
    {
        List<string> keys = new List<string>(cooldownTimers.Keys);
        foreach (string key in keys)
        {
            if (cooldownTimers[key] > 0)
            {
                cooldownTimers[key] -= Time.deltaTime;
            }
        }
    }

    private void HandleAttackSequence()
    {
        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0 && attackSequence.Count > 0)
        {
            string attackName = attackSequence[currentAttackIndex];
            ExecuteAttack(attackName);

            currentAttackIndex = (currentAttackIndex + 1) % attackSequence.Count;
            attackTimer = GetCooldownForAttack(attackName);
        }
    }

    private float GetCooldownForAttack(string attackName)
    {
        switch (attackName)
        {
            case "Melee": return meleeAttack.cooldown;
            case "Ranged": return rangedAttack.cooldown;
            default: return 3f;
        }
    }

    public void ExecuteAttack(string attackName)
    {
        if (cooldownTimers.ContainsKey(attackName))
        {
            if (cooldownTimers[attackName] > 0) return;
            cooldownTimers[attackName] = GetCooldownForAttack(attackName);
        }

        switch (attackName)
        {
            case "Melee":
                PerformMeleeAttack();
                break;

            case "Ranged":
                PerformRangedAttack();
                break;
        }
    }

    private void PerformMeleeAttack()
    {
        Vector2 attackPosition = (Vector2)transform.position + meleeAttack.attackOffset;

        if (meleeAttack.attackEffect != null)
        {
            Instantiate(meleeAttack.attackEffect, attackPosition, Quaternion.identity);
        }

        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(
            attackPosition,
            meleeAttack.range,
            meleeAttack.playerLayer
        );

        foreach (Collider2D player in hitPlayers)
        {
            HealthSystem health = player.GetComponent<HealthSystem>();
            if (health != null)
            {
                float finalDamage = meleeAttack.damage * (isSecondStage ? secondStageDamageMultiplier : 1f);
                health.TakeDamage(finalDamage);
            }
        }
    }

    private void PerformRangedAttack()
    {
        float damage = rangedAttack.damage * (isSecondStage ? secondStageDamageMultiplier : 1f);
        float speed = rangedAttack.speed * (isSecondStage ? secondStageSpeedMultiplier : 1f);

        foreach (Vector2 baseDirection in rangedAttack.directions)
        {
            for (int i = 0; i < rangedAttack.projectilesPerShot; i++)
            {
                Vector2 direction = GetSpreadDirection(baseDirection, rangedAttack.spreadAngle);
                GameObject projectile = Instantiate(
                    rangedAttack.projectilePrefab,
                    transform.position,
                    Quaternion.identity
                );

                BulletController bullet = projectile.GetComponent<BulletController>();
                if (bullet != null)
                {
                    bullet.damage = damage;
                    bullet.speed = speed;
                    bullet.lifetime = rangedAttack.lifetime;
                    bullet.direction = direction;
                    bullet.rotateToDirection = rangedAttack.rotateToDirection;
                    bullet.rotationOffset = rangedAttack.rotationOffset;
                    bullet.hitEffect = rangedAttack.hitEffect;
                    bullet.homingEnabled = rangedAttack.homingEnabled;
                    bullet.homingStartDistance = rangedAttack.homingStartDistance;
                    bullet.homingForce = rangedAttack.homingForce;
                    bullet.homingRotationSpeed = rangedAttack.homingRotationSpeed;
                }
            }
        }
    }

    private Vector2 GetSpreadDirection(Vector2 baseDirection, float spread)
    {
        if (spread <= 0 || rangedAttack.projectilesPerShot <= 1)
            return baseDirection.normalized;

        float randomAngle = Random.Range(-spread / 2f, spread / 2f);
        return Quaternion.Euler(0, 0, randomAngle) * baseDirection.normalized;
    }

    private void CheckStageTransition()
    {
        switch (stageTransition.triggerType)
        {
            case StageTransition.TriggerType.HealthPercentage:
                if (currentHealth <= maxHealth * stageTransition.healthThreshold)
                {
                    EnterSecondStage();
                }
                break;

            case StageTransition.TriggerType.TimeElapsed:
                if (battleTimer >= stageTransition.timeThreshold)
                {
                    EnterSecondStage();
                }
                break;
        }
    }

    public void EnterSecondStage()
    {
        if (isSecondStage || !hasSecondStage) return;

        isSecondStage = true;
        stageTransitionTimer = stageTransitionDuration;
        moveSpeed *= secondStageSpeedMultiplier;

        if (secondStageVFX != null)
        {
            Instantiate(secondStageVFX, transform.position, Quaternion.identity);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        if (!showGizmos) return;

        Gizmos.color = meleeRangeColor;
        Gizmos.DrawWireSphere((Vector2)transform.position + meleeAttack.attackOffset, meleeAttack.range);
    }

    public void StartAttackSequence()
    {
        attackTimer = 0;
        currentAttackIndex = 0;
    }

    public void SetAttackSequence(List<string> newSequence)
    {
        attackSequence = newSequence;
        currentAttackIndex = 0;
    }

    public void TriggerSecondStage()
    {
        EnterSecondStage();
    }

    public void SetMovement(bool enabled)
    {
        canMove = enabled;
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    public void SetTarget(Transform target)
    {
        playerTarget = target;
    }
}