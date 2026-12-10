using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Патрулирование")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 2f;
    public float waitTime = 1f;

    [Header("Боевые параметры")]
    public float detectionRadius = 5f;
    public float attackRange = 2f;
    public float attackCooldown = 3f;
    public float attackDuration = 0.5f;
    public float attackDelay = 0.4f;          // задержка перед выстрелом после начала анимации
    public GameObject bulletPrefab;

    [Header("Ссылки")]
    public Transform player;
    public Animator animator;

    private int currentPatrolIndex;
    private float waitCounter;
    private float attackTimer;
    private bool isAttacking;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentPatrolIndex = 0;
        waitCounter = waitTime;
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRadius)
        {
            if (distanceToPlayer <= attackRange && !isAttacking && attackTimer <= 0)
            {
                StartAttack();
            }
            else if (!isAttacking)
            {
                MoveTowardsPlayer();
            }
        }
        else
        {
            Patrol();
        }

        if (attackTimer > 0) attackTimer -= Time.deltaTime;
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        Vector2 targetPosition = patrolPoints[currentPatrolIndex].position;
        if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
        {
            if (waitCounter <= 0)
            {
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                waitCounter = waitTime;
            }
            else
            {
                waitCounter -= Time.deltaTime;
                rb.linearVelocity = Vector2.zero;
            }
        }
        else
        {
            Vector2 moveDirection = (targetPosition - (Vector2)transform.position).normalized;
            rb.linearVelocity = moveDirection * patrolSpeed;
        }
    }

    void MoveTowardsPlayer()
    {
        Vector2 direction = ((Vector2)player.position - (Vector2)transform.position).normalized;
        rb.linearVelocity = direction * patrolSpeed * 1.5f;
    }

    void StartAttack()
    {
        isAttacking = true;
        rb.linearVelocity = Vector2.zero;
        if (animator != null)
            animator.SetTrigger("Attack");
        attackTimer = attackCooldown;

        // Запускаем выстрел с задержкой
        Invoke(nameof(SpawnBullet), attackDelay);
        // Завершение атаки через attackDuration (обычно равно длине анимации)
        Invoke(nameof(EndAttack), attackDuration);
    }

    void SpawnBullet()
    {
        if (bulletPrefab == null || player == null) return;

        Vector2 direction = ((Vector2)player.position - (Vector2)transform.position).normalized;
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        if (bulletRb != null)
            bulletRb.linearVelocity = direction * 5f;

        LookAtTarget2D lookScript = bullet.GetComponent<LookAtTarget2D>();
        if (lookScript != null)
            lookScript.target = player;
    }

    void EndAttack()
    {
        isAttacking = false;
    }
}