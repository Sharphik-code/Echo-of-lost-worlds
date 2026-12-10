using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossControllerChess : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PawnController playerPawn;
    [SerializeField] private HealthSystem playerHealth;
    [SerializeField] private Animator animator;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform spawnPointLeft;
    [SerializeField] private Transform spawnPointRight;

    [Header("Boss Settings")]
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private int maxHitsToDefeat = 20;
    [SerializeField] private float timeBetweenAttacks = 2f;
    [SerializeField] private float teleportInterval = 5f;
    [SerializeField] private float damagePerAttack = 10f;
    [SerializeField] private float activationDelay = 3f;

    [Header("Attack Offsets")]
    [SerializeField] private Vector2 leftKickOffset = new Vector2(-1, 0);
    [SerializeField] private Vector2 rightKickOffset = new Vector2(1, 0);
    [SerializeField] private Vector2 summonOffset1 = new Vector2(-1, 1);
    [SerializeField] private Vector2 summonOffset2 = new Vector2(1, 1);

    [Header("Dodge Settings")]
    [SerializeField] private float kickDamageDelay = 0.25f;        // уменьшено (было 0.5f)
    [SerializeField] private bool enableParry = true;              // теперь true по умолчанию
    [SerializeField] private float parryWindow = 0.15f;            // окно для парирования

    // Состояния
    private enum BossState { Inactive, Activating, Idle, Attacking, Teleporting, Dead }
    private BossState currentState = BossState.Inactive;

    private Vector2Int gridPosition;
    private int currentHits = 0;
    private bool playerInTrigger = false;
    private Coroutine attackCoroutine;
    private Coroutine teleportCoroutine;

    // Поля для парирования
    private bool isParryable = false;
    private bool isParried = false;

    private void Start()
    {
        gridPosition = new Vector2Int(Mathf.RoundToInt(transform.position.x / cellSize),
                                       Mathf.RoundToInt(transform.position.y / cellSize));
        transform.position = GetWorldPosition(gridPosition.x, gridPosition.y);
        currentState = BossState.Inactive;
    }

    private void Update()
    {
        if (currentState == BossState.Dead || currentState == BossState.Inactive || currentState == BossState.Activating) return;
        if (playerHealth.currentHealthPub <= 0) return;

        if (playerInTrigger && currentState != BossState.Attacking)
        {
            StopTeleporting();
            StartAttacking();
        }
        else if (!playerInTrigger && currentState == BossState.Attacking)
        {
            StopAttacking();
            if (currentState != BossState.Dead)
            {
                currentState = BossState.Idle;
                StartTeleporting();
            }
        }
    }

    #region Activation
    public void Activate()
    {
        if (currentState == BossState.Inactive)
        {
            Debug.Log("Boss activated! Playing activation animation...");
            currentState = BossState.Activating;
            animator.SetTrigger("Activate");
            StartCoroutine(ActivationCoroutine());
        }
    }

    private IEnumerator ActivationCoroutine()
    {
        yield return new WaitForSeconds(activationDelay);
        Debug.Log("Boss activation finished, now idling.");
        currentState = BossState.Idle;
        StartTeleporting();
    }
    #endregion

    #region Triggers
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (currentState == BossState.Inactive || currentState == BossState.Activating || currentState == BossState.Dead) return;
        if (other.CompareTag("Player"))
        {
            playerInTrigger = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (currentState == BossState.Inactive || currentState == BossState.Activating || currentState == BossState.Dead) return;
        if (other.CompareTag("Player"))
        {
            playerInTrigger = false;
        }
    }
    #endregion

    #region Combat Logic
    private void StartAttacking()
    {
        if (attackCoroutine != null) StopCoroutine(attackCoroutine);
        attackCoroutine = StartCoroutine(AttackRoutine());
    }

    private void StopAttacking()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
        currentState = BossState.Idle;
    }

    private IEnumerator AttackRoutine()
    {
        currentState = BossState.Attacking;

        while (playerInTrigger && currentState == BossState.Attacking && playerHealth.currentHealthPub > 0)
        {
            int attackType = Random.Range(0, 3);
            switch (attackType)
            {
                case 0:
                    yield return StartCoroutine(LeftKickAttack());
                    break;
                case 1:
                    yield return StartCoroutine(RightKickAttack());
                    break;
                case 2:
                    yield return StartCoroutine(SummonAttack());
                    break;
            }
            yield return new WaitForSeconds(timeBetweenAttacks);
        }

        currentState = BossState.Idle;
        attackCoroutine = null;
    }

    private IEnumerator LeftKickAttack()
    {
        Debug.Log("Left Kick Attack");
        Vector2Int targetPos = playerPawn.currentGridPosition + new Vector2Int(1, 0);
        if (!IsCellFree(targetPos))
        {
            Debug.LogWarning("Target cell occupied, skip");
            yield break;
        }

        TeleportTo(targetPos);
        animator.SetTrigger("LeftKick");

        // Окно парирования
        isParryable = false;
        isParried = false;
        yield return StartCoroutine(ParryWindowCoroutine());   // isParryable = true на parryWindow секунд

        // Запоминаем клетку игрока после окна парирования
        Vector2Int strikeCell = playerPawn.currentGridPosition;
        Debug.DrawLine(transform.position, GetWorldPosition(strikeCell.x, strikeCell.y), Color.red, 1f);

        // Оставшаяся задержка до попадания
        yield return new WaitForSeconds(kickDamageDelay * 0.5f);

        if (playerPawn.currentGridPosition == strikeCell)
        {
            if (enableParry && isParried)
            {
                Debug.Log("LeftKick parried!");
                TakeHit(1);
            }
            else
            {
                playerHealth.TakeDamage(damagePerAttack, gameObject);
                Debug.Log("LeftKick hit!");
            }
        }
        else
        {
            Debug.Log("Player dodged the left kick!");
        }
    }

    private IEnumerator RightKickAttack()
    {
        Debug.Log("Right Kick Attack");
        Vector2Int targetPos = playerPawn.currentGridPosition + new Vector2Int(-1, 0);
        if (!IsCellFree(targetPos))
        {
            Debug.LogWarning("Target cell occupied, skip");
            yield break;
        }

        TeleportTo(targetPos);
        animator.SetTrigger("RightKick");

        isParryable = false;
        isParried = false;
        yield return StartCoroutine(ParryWindowCoroutine());

        Vector2Int strikeCell = playerPawn.currentGridPosition;
        Debug.DrawLine(transform.position, GetWorldPosition(strikeCell.x, strikeCell.y), Color.red, 1f);

        yield return new WaitForSeconds(kickDamageDelay * 0.5f);

        if (playerPawn.currentGridPosition == strikeCell)
        {
            if (enableParry && isParried)
            {
                Debug.Log("RightKick parried!");
                TakeHit(1);
            }
            else
            {
                playerHealth.TakeDamage(damagePerAttack, gameObject);
                Debug.Log("RightKick hit!");
            }
        }
        else
        {
            Debug.Log("Player dodged the right kick!");
        }
    }

    private IEnumerator ParryWindowCoroutine()
    {
        isParryable = true;
        yield return new WaitForSeconds(parryWindow);
        isParryable = false;
    }

    // Публичный метод, вызывается извне (например, из атаки игрока)
    public void Parry()
    {
        if (isParryable && !isParried)
        {
            isParried = true;
            Debug.Log("Boss attack parried by player!");
        }
    }

    private IEnumerator SummonAttack()
    {
        Debug.Log("Summon enemies");
        animator.SetTrigger("Summon");
        yield return new WaitForSeconds(0.5f);

        Vector2 spawnPos1 = GetWorldPosition(gridPosition.x + (int)summonOffset1.x, gridPosition.y + (int)summonOffset1.y);
        Vector2 spawnPos2 = GetWorldPosition(gridPosition.x + (int)summonOffset2.x, gridPosition.y + (int)summonOffset2.y);

        if (spawnPointLeft != null) spawnPos1 = spawnPointLeft.position;
        if (spawnPointRight != null) spawnPos2 = spawnPointRight.position;

        Instantiate(enemyPrefab, spawnPos1, Quaternion.identity);
        Instantiate(enemyPrefab, spawnPos2, Quaternion.identity);
    }
    #endregion

    #region Teleportation
    private void StartTeleporting()
    {
        if (currentState == BossState.Inactive || currentState == BossState.Activating || currentState == BossState.Dead) return;
        if (teleportCoroutine != null) StopCoroutine(teleportCoroutine);
        teleportCoroutine = StartCoroutine(TeleportRoutine());
    }

    private void StopTeleporting()
    {
        if (teleportCoroutine != null)
        {
            StopCoroutine(teleportCoroutine);
            teleportCoroutine = null;
        }
    }

    private IEnumerator TeleportRoutine()
    {
        currentState = BossState.Teleporting;
        while (!playerInTrigger && currentState == BossState.Teleporting && currentState != BossState.Dead)
        {
            Vector2Int newPos = GetRandomNearbyCell(playerPawn.currentGridPosition, 2, 4);
            if (IsCellFree(newPos)) TeleportTo(newPos);
            yield return new WaitForSeconds(teleportInterval);
        }
        currentState = BossState.Idle;
        teleportCoroutine = null;
    }

    private void TeleportTo(Vector2Int newGridPos)
    {
        gridPosition = newGridPos;
        transform.position = GetWorldPosition(gridPosition.x, gridPosition.y);
        animator.SetTrigger("Teleport");
    }

    private Vector2Int GetRandomNearbyCell(Vector2Int center, int minDist, int maxDist)
    {
        List<Vector2Int> candidates = new List<Vector2Int>();
        for (int x = -maxDist; x <= maxDist; x++)
            for (int y = -maxDist; y <= maxDist; y++)
            {
                int dist = Mathf.Abs(x) + Mathf.Abs(y);
                if (dist >= minDist && dist <= maxDist)
                    candidates.Add(center + new Vector2Int(x, y));
            }
        return candidates.Count > 0 ? candidates[Random.Range(0, candidates.Count)] : center;
    }
    #endregion

    #region Utilities
    private Vector2 GetWorldPosition(int x, int y) => new Vector2(x * cellSize, y * cellSize);
    private bool IsCellFree(Vector2Int cell)
    {
        Vector2 worldPos = GetWorldPosition(cell.x, cell.y);
        return Physics2D.OverlapBox(worldPos, Vector2.one * cellSize * 0.5f, 0, obstacleLayer) == null;
    }

    public void TakeHit(int damage = 1)
    {
        if (currentState == BossState.Inactive || currentState == BossState.Activating || currentState == BossState.Dead) return;
        currentHits += damage;
        Debug.Log($"Boss hit {damage}, total: {currentHits}/{maxHitsToDefeat}");
        animator.SetTrigger("Hit");
        if (currentHits >= maxHitsToDefeat) Die();
    }

    private void Die()
    {
        currentState = BossState.Dead;
        animator.SetTrigger("Death");
        StopAllCoroutines();
        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 2f);
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;
        Gizmos.color = Color.magenta;
        Vector2 center = GetWorldPosition(gridPosition.x, gridPosition.y);
        Gizmos.DrawWireCube(center, Vector3.one * cellSize * 0.9f);
    }
    #endregion
}