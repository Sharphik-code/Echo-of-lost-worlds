using UnityEngine;
using System.Collections;

public class EnemyPawn : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float cellSize = 1f;
    public LayerMask obstacleLayer;          // Препятствия (стены, другие враги)

    [Header("Combat Settings")]
    public float attackDamage = 10f;
    public float attackCooldown = 1f;         // Задержка между атаками

    [Header("Patrol Settings")]
    public int patrolRadius = 3;               // Радиус патруля от начальной позиции

    [Header("References")]
    public Transform playerTransform;          // Ссылка на игрока
    private HealthSystem playerHealth;         // Компонент здоровья игрока

    private Vector2Int currentGridPosition;
    private Vector2Int startGridPosition;      // Начальная позиция в сетке
    private Vector3 targetPosition;
    private bool isMoving = false;
    private bool isAttacking = false;

    void Start()
    {
        // Инициализация позиции
        currentGridPosition = new Vector2Int(
            Mathf.RoundToInt(transform.position.x / cellSize),
            Mathf.RoundToInt(transform.position.y / cellSize)
        );
        startGridPosition = currentGridPosition;
        targetPosition = transform.position;

        // Поиск игрока, если не назначен
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
                playerHealth = player.GetComponent<HealthSystem>();
            }
        }
        else
        {
            playerHealth = playerTransform.GetComponent<HealthSystem>();
        }

        // Запуск корутины пошагового поведения
        StartCoroutine(TakeTurnWhenPossible());
    }

    void Update()
    {
        // Плавное движение
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving = false;
                // После завершения движения обновляем сетку
                currentGridPosition = new Vector2Int(
                    Mathf.RoundToInt(transform.position.x / cellSize),
                    Mathf.RoundToInt(transform.position.y / cellSize)
                );
            }
        }
    }

    IEnumerator TakeTurnWhenPossible()
    {
        while (true)
        {
            PawnController playerController = playerTransform.GetComponent<PawnController>();
            if (playerController != null)
            {
                yield return new WaitUntil(() => !playerController.IsMoving);
            }
            else
            {
                yield return new WaitForSeconds(1f);
            }

            PerformTurn();
            yield return new WaitForSeconds(0.2f);
        }
    }

    void PerformTurn()
    {
        // Проверяем возможность атаки по диагонали
        Vector2Int[] attackDirections = {
            new Vector2Int(1, 1),
            new Vector2Int(-1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, -1)
        };

        foreach (var dir in attackDirections)
        {
            Vector2Int attackPos = currentGridPosition + dir;
            Vector2 worldPos = GetWorldPosition(attackPos.x, attackPos.y);

            Collider2D hit = Physics2D.OverlapBox(worldPos, Vector2.one * cellSize * 0.5f, 0, 1 << playerTransform.gameObject.layer);
            if (hit != null && hit.transform == playerTransform)
            {
                AttackPlayer();
                return; // Атака завершает ход
            }
        }

        // Если не атакуем, патрулируем
        Patrol();
    }

    void Patrol()
    {
        // Список возможных направлений (вверх, вниз, влево, вправо)
        Vector2Int[] directions = {
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0)
        };

        // Перемешиваем направления для случайного порядка
        Shuffle(directions);

        foreach (Vector2Int dir in directions)
        {
            Vector2Int newGridPos = currentGridPosition + dir;

            // Проверяем, что новая позиция в пределах радиуса патруля от начальной
            if (Mathf.Abs(newGridPos.x - startGridPosition.x) > patrolRadius ||
                Mathf.Abs(newGridPos.y - startGridPosition.y) > patrolRadius)
                continue;

            // Проверяем, свободна ли клетка
            Vector2 worldPos = GetWorldPosition(newGridPos.x, newGridPos.y);
            Collider2D obstacle = Physics2D.OverlapBox(worldPos, Vector2.one * cellSize * 0.5f, 0, obstacleLayer);
            Collider2D playerHere = Physics2D.OverlapBox(worldPos, Vector2.one * cellSize * 0.5f, 0, 1 << playerTransform.gameObject.layer);

            if (obstacle == null && playerHere == null)
            {
                MoveToPosition(newGridPos);
                return;
            }
        }

        // Если никуда не можем пойти, остаёмся на месте
        Debug.Log($"{name} не может двигаться в патруле.");
    }

    void MoveToPosition(Vector2Int gridPos)
    {
        targetPosition = GetWorldPosition(gridPos.x, gridPos.y);
        isMoving = true;
    }

    Vector2 GetWorldPosition(int x, int y)
    {
        return new Vector2(x * cellSize, y * cellSize);
    }

    void AttackPlayer()
    {
        if (isAttacking) return;

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage, gameObject);
            StartCoroutine(AttackCooldown());
        }
    }

    IEnumerator AttackCooldown()
    {
        isAttacking = true;
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }

    // Простая функция перемешивания массива
    void Shuffle<T>(T[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int r = Random.Range(0, i + 1);
            T temp = array[i];
            array[i] = array[r];
            array[r] = temp;
        }
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = Color.red;
        Vector2 center = GetWorldPosition(currentGridPosition.x, currentGridPosition.y);
        Gizmos.DrawWireCube(center, Vector2.one * cellSize * 0.9f);

        // Отобразить радиус патруля
        Gizmos.color = Color.green;
        Vector2 startCenter = GetWorldPosition(startGridPosition.x, startGridPosition.y);
        Gizmos.DrawWireCube(startCenter, Vector2.one * cellSize * (patrolRadius * 2 + 1));

        // Клетки для атаки
        Gizmos.color = Color.yellow;
        foreach (var dir in new Vector2Int[] { new Vector2Int(1, 1), new Vector2Int(-1, 1), new Vector2Int(1, -1), new Vector2Int(-1, -1) })
        {
            Vector2 pos = GetWorldPosition(currentGridPosition.x + dir.x, currentGridPosition.y + dir.y);
            Gizmos.DrawWireCube(pos, Vector2.one * cellSize * 0.5f);
        }
    }
}