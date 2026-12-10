using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private Transform leftPoint;      // Левая точка патруля
    [SerializeField] private Transform rightPoint;     // Правая точка патруля
    [SerializeField] private float patrolSpeed = 2f;

    [Header("Chase Settings")]
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float detectionRadius = 5f;   // Радиус обнаружения игрока
    [SerializeField] private LayerMask playerLayer;        // Слой, на котором находится игрок
    [SerializeField] private LayerMask obstacleLayer;      // Стены/платформы (чтобы игрок не обнаруживался сквозь стены)

    [Header("Damage")]
    [SerializeField] private int damageAmount = 5;
    [SerializeField] private string playerTag = "Player";

    public HealthSystem HS;

    // Компоненты
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Transform playerTransform;

    // Состояния
    private enum State { Patrol, Chase }
    private State currentState = State.Patrol;

    // Для патруля
    private Transform currentPatrolTarget;
    private int direction = 1; // 1 - вправо, -1 - влево

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Ищем игрока по тегу (один раз в старте, но можно и каждый раз в Update, если игрок может меняться)
        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        if (player != null)
            playerTransform = player.transform;
        else
            Debug.LogError("Игрок с тегом " + playerTag + " не найден!");

        // Устанавливаем начальную цель патруля (правую точку)
        if (leftPoint != null && rightPoint != null)
            currentPatrolTarget = rightPoint;
        else
            Debug.LogError("Не назначены точки патруля (leftPoint/rightPoint)!");
    }

    private void Update()
    {
        // Проверяем, видим ли игрока (с учётом препятствий)
        bool playerDetected = DetectPlayer();

        // Переключаем состояния в зависимости от обнаружения
        if (playerDetected && currentState != State.Chase)
        {
            currentState = State.Chase;
        }
        else if (!playerDetected && currentState != State.Patrol)
        {
            currentState = State.Patrol;
        }

        // Выполняем действие в зависимости от состояния
        switch (currentState)
        {
            case State.Patrol:
                Patrol();
                break;
            case State.Chase:
                Chase();
                break;
        }

        // Обновляем направление спрайта
        UpdateSpriteDirection();
    }

    // Проверка: видит ли враг игрока?
    private bool DetectPlayer()
    {
        if (playerTransform == null) return false;

        // Проверяем, есть ли игрок в радиусе
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRadius, playerLayer);
        if (hits.Length == 0) return false;

        // Берём первого попавшегося игрока (обычно он один)
        Transform detectedPlayer = hits[0].transform;

        // Проверяем, не закрыт ли игрок препятствием
        Vector2 directionToPlayer = (detectedPlayer.position - transform.position).normalized;
        float distanceToPlayer = Vector2.Distance(transform.position, detectedPlayer.position);
        RaycastHit2D obstacleHit = Physics2D.Raycast(transform.position, directionToPlayer, distanceToPlayer, obstacleLayer);

        // Если луч упёрся в препятствие раньше, чем достиг игрока — игрок не виден
        return obstacleHit.collider == null;
    }

    // Патрулирование между точками
    private void Patrol()
    {
        if (currentPatrolTarget == null) return;

        // Двигаемся к текущей цели
        Vector2 targetPosition = currentPatrolTarget.position;
        float step = patrolSpeed * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, step);

        // Определяем направление движения (для спрайта)
        float moveX = targetPosition.x - transform.position.x;
        if (Mathf.Abs(moveX) > 0.01f)
        {
            direction = moveX > 0 ? 1 : -1;
        }

        // Если достигли цели, переключаемся на другую точку
        if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
        {
            currentPatrolTarget = currentPatrolTarget == rightPoint ? leftPoint : rightPoint;
        }
    }

    // Преследование игрока
    private void Chase()
    {
        if (playerTransform == null) return;

        // Двигаемся по горизонтали к игроку (сохраняя вертикальную позицию)
        float targetX = playerTransform.position.x;
        float currentX = transform.position.x;

        // Определяем направление
        if (Mathf.Abs(targetX - currentX) > 0.1f)
        {
            direction = targetX > currentX ? 1 : -1;
        }

        // Перемещаем объект (либо через transform, либо через Rigidbody2D)
        // Вариант 1: через transform (просто, но без физики)
        // float step = chaseSpeed * Time.deltaTime;
        // transform.position = new Vector2(Mathf.MoveTowards(transform.position.x, targetX, step), transform.position.y);

        // Вариант 2: через Rigidbody2D (с сохранением гравитации) — рекомендуемый
        rb.linearVelocity = new Vector2(direction * chaseSpeed, rb.linearVelocity.y);
    }

    // Обновление отражения спрайта
    private void UpdateSpriteDirection()
    {
        if (direction == -1)
            spriteRenderer.flipX = true;   // Спрайт повёрнут вправо, поэтому при движении влево отражаем
        else
            spriteRenderer.flipX = false;
    }

    // Нанесение урона при столкновении
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag))
        {
            HealthSystem health = collision.gameObject.GetComponent<HealthSystem>();
            if (health != null)
            {
                health.TakeDamage(damageAmount);
                Debug.Log("Враг атаковал игрока");
            }
            else
            {
                health = HS;
                health.TakeDamage(damageAmount);
                Debug.Log("Враг атаковал игрока");
            }
        }
    }

    // Визуализация радиуса обнаружения в редакторе (для удобства настройки)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}