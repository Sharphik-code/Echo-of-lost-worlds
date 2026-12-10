using UnityEngine;

public class UndertaleEnemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float chaseDistance = 5f;
    [SerializeField] private float attackDistance = 1.5f;

    [Header("Attack")]
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float attackDuration = 0.5f;
    [SerializeField] private LayerMask playerLayer;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;
    private bool isAttacking = false;
    private float lastAttackTime = 0f;
    public GameObject HealthSystem;

    // Новые поля для парирования
    private bool isParryable = false;
    private bool isParried = false;
    private NPCHealthDisplay npcHealth;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        npcHealth = GetComponent<NPCHealthDisplay>();
    }

    private void Update()
    {
        if (player == null || isAttacking) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= chaseDistance && distanceToPlayer > attackDistance)
        {
            ChasePlayer();
        }
        else if (distanceToPlayer <= attackDistance && Time.time >= lastAttackTime + attackCooldown)
        {
            Attack();
        }
        else
        {
            StopMovement();
        }
    }

    private void ChasePlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    private void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
    }

    private void Attack()
    {
        isAttacking = true;
        lastAttackTime = Time.time;
        if (animator != null)
            animator.SetTrigger("Attack");

        isParryable = true;
        isParried = false;

        Invoke("DealDamage", attackDuration * 0.5f);
        Invoke("ResetAttack", attackDuration);
    }

    private void DealDamage()
    {
        isParryable = false;

        if (isParried) return;

        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(transform.position, attackDistance, playerLayer);
        foreach (Collider2D playerCollider in hitPlayers)
        {
            if (playerCollider.CompareTag("Player"))
            {
                HealthSystem.GetComponent<HealthSystem>().TakeDamage(20f);
                Debug.Log("Player hit!");
            }
        }
    }

    private void ResetAttack()
    {
        isAttacking = false;
        isParryable = false;
        isParried = false;
    }

    public void Parry()
    {
        if (isParryable)
        {
            isParried = true;
            if (npcHealth != null)
            {
                npcHealth.ShowParryText(transform.position + Vector3.up * 1.5f);
            }
            Debug.Log("Атака парирована!");
        }
    }

    public bool IsParryable()
    {
        return isParryable;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseDistance);
    }
}