using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossControllerSke : MonoBehaviour
{
    [Header("Phase Settings")]
    public int phase1HealthThreshold = 50;
    public float timeBetweenActions = 3f;
    private bool isPhase2 = false;
    private bool phaseTransitioned = false;
    private bool battleStarted = false;

    [Header("Movement Settings")]
    public float movementSpeed = 2f;
    public float movementRange = 3f;
    public float movementChangeInterval = 2f;
    private Vector2 movementTarget;
    private float lastMovementChangeTime;
    private Vector2 initialPosition;

    [Header("Summoning Settings")]
    public GameObject archerPrefab;
    public GameObject swordsmanPrefab;
    public GameObject stunnerPrefab;
    public Transform[] summonPoints;
    public float summonCooldown = 10f;
    private float lastSummonTime;

    [Header("Ice Boulder Attack")]
    public GameObject iceBoulderPrefab;
    public Transform iceBoulderSpawnPoint;
    public float iceBoulderSpeed = 10f;

    [Header("Multi-directional Attack")]
    public GameObject smallProjectilePrefab;
    public int projectilesCount = 12;
    public float multiAttackDuration = 10f;
    public float multiAttackInterval = 0.5f;
    private bool isMultiAttacking = false;

    [Header("Bouncing Ball Attack")]
    public GameObject bouncingBallPrefab;
    public float bouncingBallSpeed = 8f;
    public int maxBounces = 10;

    [Header("Homing Missile Attack")]
    public GameObject homingMissilePrefab;
    public float homingMissileSpeed = 5f;
    public float homingRotationSpeed = 200f;

    [Header("Animation Triggers")]
    public float walkTriggerInterval = 0.5f; // Интервал активации триггера Walk во время движения
    private float lastWalkTriggerTime;

    private Transform player;
    public NPCHealthDisplay healthSystem;
    public float health;
    public Animator Anim;
    public CameraEffects CE;
    private Rigidbody2D rb;
    private Collider2D bossCollider;

    // Флаг, блокирующий движение во время атаки
    private bool isPerformingAttack = false;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        healthSystem = GetComponent<NPCHealthDisplay>();
        rb = GetComponent<Rigidbody2D>();
        bossCollider = GetComponent<Collider2D>();
        initialPosition = transform.position;

        if (rb != null)
        {
            rb.gravityScale = 0;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.linearVelocity = Vector2.zero;
        }

        if (bossCollider != null)
        {
            bossCollider.isTrigger = true;
        }

        lastSummonTime = -summonCooldown;
        movementTarget = initialPosition;
        lastWalkTriggerTime = Time.time;
    }

    private void Update()
    {
        if (!battleStarted) return;

        health = healthSystem.currentHealth;
        if (health < phase1HealthThreshold && !phaseTransitioned)
        {
            isPhase2 = true;
            phaseTransitioned = true;
            timeBetweenActions *= 0.7f;
            movementSpeed *= 1.3f;
            Debug.Log("Переход во вторую фазу!");
        }

        HandleMovement();
    }

    private void HandleMovement()
    {
        if (!battleStarted) return;

        // Если босс выполняет атаку – стоим на месте и не активируем Walk
        if (isPerformingAttack)
        {
            if (rb != null)
                rb.linearVelocity = Vector2.zero;
            return;
        }

        // Смена цели движения по таймеру
        if (Time.time - lastMovementChangeTime > movementChangeInterval)
        {
            SetNewMovementTarget();
            lastMovementChangeTime = Time.time;
        }

        if (rb != null)
        {
            Vector2 direction = (movementTarget - (Vector2)transform.position).normalized;
            rb.linearVelocity = direction * movementSpeed;

            // Если цель почти достигнута – задаём новую
            if (Vector2.Distance(transform.position, movementTarget) < 0.5f)
            {
                SetNewMovementTarget();
            }

            // Триггер Walk при движении
            if (rb.linearVelocity.magnitude > 0.1f)
            {
                if (Time.time - lastWalkTriggerTime > walkTriggerInterval)
                {
                    Anim.SetTrigger("Walk");
                    lastWalkTriggerTime = Time.time;
                }
            }
            else
            {
                // Если стоим – сбрасываем таймер, чтобы при начале движения триггер сработал не сразу
                lastWalkTriggerTime = Time.time;
            }
        }
    }

    private void SetNewMovementTarget()
    {
        if (!battleStarted) return;

        Vector2 randomOffset = Random.insideUnitCircle * movementRange;
        movementTarget = initialPosition + randomOffset;
    }

    // Метод для остановки движения при начале атаки
    private void StartAttack()
    {
        isPerformingAttack = true;
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
        lastWalkTriggerTime = Time.time; // чтобы после атаки триггер Walk не сработал мгновенно
    }

    // Метод для возобновления движения после атаки
    private void EndAttack()
    {
        isPerformingAttack = false;
        lastMovementChangeTime = Time.time; // обновляем таймер, чтобы движение продолжилось плавно
    }

    public void StartBoss()
    {
        battleStarted = true;
        SetNewMovementTarget();
        lastMovementChangeTime = Time.time;
        StartCoroutine(BossBehavior());
    }

    private IEnumerator BossBehavior()
    {
        while (battleStarted)
        {
            if (Time.time - lastSummonTime > summonCooldown && !isPhase2)
            {
                SummonMinions();
                lastSummonTime = Time.time;
            }

            if (!isMultiAttacking && isPhase2)
            {
                int attackType = Random.Range(0, isPhase2 ? 4 : 2);

                switch (attackType)
                {
                    case 0:
                        IceBoulderAttack();
                        break;
                    case 1:
                        StartCoroutine(MultiDirectionalAttack());
                        break;
                    case 2:
                        BouncingBallAttack();
                        break;
                    case 3:
                        HomingMissileAttack();
                        break;
                }
            }

            yield return new WaitForSeconds(timeBetweenActions);
        }
    }

    private void SummonMinions()
    {
        if (!battleStarted) return;

        StartAttack(); // останавливаем движение на время призыва
        Anim.SetTrigger("AtackPriziv");

        int a = Random.Range(0, 2);
        if (a == 1)
        {
            SummonAtRandomPoint(archerPrefab);
        }
        else
        {
            SummonAtRandomPoint(swordsmanPrefab);
            SummonAtRandomPoint(stunnerPrefab);
        }

        // Можно вызвать EndAttack сразу, или через задержку, если анимация длинная
        EndAttack();
    }

    private void SummonAtRandomPoint(GameObject minionPrefab)
    {
        if (!battleStarted) return;

        if (summonPoints.Length == 0 || minionPrefab == null) return;

        int pointIndex = Random.Range(0, summonPoints.Length);
        Instantiate(minionPrefab, summonPoints[pointIndex].position, Quaternion.identity);
    }

    private void IceBoulderAttack()
    {
        if (!battleStarted) return;

        StartAttack();
        Anim.SetTrigger("AtackStand");

        if (iceBoulderPrefab == null || iceBoulderSpawnPoint == null)
        {
            EndAttack();
            return;
        }

        GameObject boulder = Instantiate(iceBoulderPrefab, iceBoulderSpawnPoint.position, Quaternion.identity);
        Vector2 direction = (player.position - iceBoulderSpawnPoint.position).normalized;
        boulder.GetComponent<Rigidbody2D>().linearVelocity = direction * iceBoulderSpeed;

        EndAttack(); // Движение возобновится после атаки
    }

    private IEnumerator MultiDirectionalAttack()
    {
        if (!battleStarted) yield break;

        StartAttack(); // останавливаем на всё время атаки
        isMultiAttacking = true;
        float endTime = Time.time + multiAttackDuration;

        while (Time.time < endTime && battleStarted)
        {
            for (int i = 0; i < projectilesCount; i++)
            {
                Anim.SetTrigger("AtackUni");
                CE.CameraShake(0.1f, 1f);

                float angle = i * (360f / projectilesCount);
                Vector2 direction = Quaternion.Euler(0, 0, angle) * Vector2.right;

                GameObject projectile = Instantiate(smallProjectilePrefab, transform.position, Quaternion.identity);
                projectile.GetComponent<Rigidbody2D>().linearVelocity = direction * 5f;
            }

            yield return new WaitForSeconds(multiAttackInterval);
        }

        isMultiAttacking = false;
        EndAttack(); // возобновляем движение после завершения атаки
    }

    private void BouncingBallAttack()
    {
        if (!battleStarted) return;

        StartAttack();
        Anim.SetTrigger("AtackStand");

        if (bouncingBallPrefab == null)
        {
            EndAttack();
            return;
        }

        GameObject ball = Instantiate(bouncingBallPrefab, transform.position, Quaternion.identity);
        Vector2 direction = (player.position - transform.position).normalized;

        BouncingProjectile bp = ball.GetComponent<BouncingProjectile>();
        if (bp != null)
        {
            bp.SetDirection(direction);
        }
        else
        {
            Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = direction * bouncingBallSpeed;
            }
        }

        EndAttack();
    }

    private void HomingMissileAttack()
    {
        if (!battleStarted) return;

        StartAttack();
        Anim.SetTrigger("AtackStand");

        if (homingMissilePrefab == null)
        {
            EndAttack();
            return;
        }

        GameObject missile = Instantiate(homingMissilePrefab, transform.position, Quaternion.identity);
        HomingMissile hm = missile.GetComponent<HomingMissile>();

        if (hm != null)
        {
            hm.SetTarget(player);
        }
        else
        {
            Debug.LogWarning("HomingMissile component not found on homing missile prefab!");
            Rigidbody2D rb = missile.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 direction = (player.position - transform.position).normalized;
                rb.linearVelocity = direction * homingMissileSpeed;
            }
        }

        EndAttack();
    }

    public void Shake()
    {
        CE.CameraShake(0.1f, 1f);
    }

    public void StopBossBattle()
    {
        battleStarted = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
        StopAllCoroutines();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, movementRange);
    }
}