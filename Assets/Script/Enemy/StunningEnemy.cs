using UnityEngine;
using System.Collections;

public class StunningEnemy : MonoBehaviour
{
    [Header("Настройки оглушения")]
    public float stunDuration = 2f; // Длительность оглушения

    [Header("Настройки движения")]
    public Transform[] patrolPoints; // Массив точек патрулирования
    public float moveSpeed = 3f; // Скорость движения
    public float waitTime = 1f; // Время ожидания на точке
    public float detectionRange = 5f; // Дистанция обнаружения игрока

    private int currentPointIndex = 0;
    private bool isWaiting = false;
    private Transform player;
    private bool isChasing = false;
    private Vector2 lastPlayerPosition;
    private Coroutine stunCoroutine; // Ссылка на корутину стана

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        // Начинаем патрулирование
        if (patrolPoints.Length > 0)
        {
            StartCoroutine(PatrolRoutine());
        }
    }

    private void Update()
    {
        // Проверка расстояния до игрока
        if (player != null && Vector2.Distance(transform.position, player.position) < detectionRange)
        {
            if (!isChasing)
            {
                StopCoroutine(PatrolRoutine());
                isChasing = true;
            }
            ChasePlayer();
        }
        else if (isChasing)
        {
            isChasing = false;
            StartCoroutine(PatrolRoutine());
        }
    }

    private IEnumerator PatrolRoutine()
    {
        while (true)
        {
            if (patrolPoints.Length == 0) yield break;

            // Движение к текущей точке
            Vector2 targetPosition = patrolPoints[currentPointIndex].position;
            while (Vector2.Distance(transform.position, targetPosition) > 0.1f)
            {
                transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
                yield return null;
            }

            // Ожидание на точке
            isWaiting = true;
            yield return new WaitForSeconds(waitTime);
            isWaiting = false;

            // Переход к следующей точке
            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
        }
    }

    private void ChasePlayer()
    {
        lastPlayerPosition = player.position;
        transform.position = Vector2.MoveTowards(transform.position, lastPlayerPosition, moveSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Проверяем, что столкнулись с игроком
        TopDownCharacterController playerController = collision.gameObject.GetComponent<TopDownCharacterController>();
        if (playerController != null)
        {
            // Оглушаем игрока
            stunCoroutine = StartCoroutine(StunPlayer(playerController));
        }
    }

    private IEnumerator StunPlayer(TopDownCharacterController playerController)
    {
        // Сохраняем оригинальную скорость
        float originalSpeed = playerController.speed;

        // Устанавливаем скорость в 0 (оглушение)
        playerController.speed = 0f;

        // Ждем указанное количество секунд
        yield return new WaitForSeconds(stunDuration);

        // Восстанавливаем оригинальную скорость только если игрок существует
        if (playerController != null)
        {
            playerController.speed = originalSpeed;
        }
    }

    private void OnDestroy()
    {
        //playerController.speed = 3;
        isWaiting = false;
        // При уничтожении врага восстанавливаем скорость игрока
        if (player != null)
        {
            TopDownCharacterController playerController = player.GetComponent<TopDownCharacterController>();
            if (playerController != null && stunCoroutine != null)
            {
                StopCoroutine(stunCoroutine);
                playerController.speed = playerController.GetComponent<TopDownCharacterController>().speed; // Восстанавливаем оригинальную скорость
            }
        }
    }

    // Визуализация радиуса обнаружения в редакторе
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}