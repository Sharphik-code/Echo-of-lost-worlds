using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Контроллер персонажа, выполняющего последовательность действий после исчезновения коллайдера в указанной точке.
/// </summary>
public class ComplexCharacterController : MonoBehaviour
{
    [Header("Параметры триггера")]
    [Tooltip("Точка, в которой проверяется наличие коллайдера")]
    [SerializeField] private Transform checkPoint;
    [Tooltip("Слои, учитываемые при проверке")]
    [SerializeField] private LayerMask checkLayerMask = ~0;
    [Tooltip("Как часто проверять (сек)")]
    [SerializeField] private float checkInterval = 0.1f;
    [Tooltip("Начинать проверку автоматически при старте")]
    [SerializeField] private bool startCheckingOnAwake = true;

    [Header("Настройки движения")]
    [Tooltip("Скорость перемещения")]
    [SerializeField] private float moveSpeed = 5f;
    [Tooltip("Дистанция, считающаяся достижением цели")]
    [SerializeField] private float arrivalThreshold = 0.05f;
    [Tooltip("Использовать Rigidbody2D (рекомендуется для физики)")]
    [SerializeField] private bool useRigidbody2D = true;

    [Header("Последовательность действий")]
    [Tooltip("Список шагов, выполняемых после исчезновения коллайдера")]
    [SerializeField] private List<ActionStep> actionSteps = new List<ActionStep>();

    // Компоненты
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    // Состояния
    private enum CharacterState { WaitingForTrigger, Moving, Finished }
    private CharacterState currentState = CharacterState.WaitingForTrigger;
    private int currentStepIndex = 0;
    private Vector2 currentTarget;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            Debug.LogError("SpriteRenderer не найден на " + gameObject.name);

        if (useRigidbody2D)
        {
            rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                Debug.LogWarning("Rigidbody2D не найден, useRigidbody2D отключён.");
                useRigidbody2D = false;
            }
        }
    }

    private void Start()
    {
        if (startCheckingOnAwake)
            StartChecking();
    }

    /// <summary>
    /// Запустить периодическую проверку коллайдера.
    /// </summary>
    public void StartChecking()
    {
        if (checkPoint == null)
        {
            Debug.LogError("CheckPoint не назначен. Проверка невозможна.");
            return;
        }

        StartCoroutine(CheckForColliderRoutine());
    }

    private IEnumerator CheckForColliderRoutine()
    {
        while (currentState == CharacterState.WaitingForTrigger)
        {
            Collider2D hit = Physics2D.OverlapPoint(checkPoint.position, checkLayerMask);
            if (hit == null)
            {
                // Коллайдер пропал — запускаем последовательность
                StartActionSequence();
                yield break;
            }
            yield return new WaitForSeconds(checkInterval);
        }
    }

    /// <summary>
    /// Принудительно запустить последовательность действий (например, по нажатию кнопки).
    /// </summary>
    public void StartActionSequence()
    {
        if (actionSteps.Count == 0)
        {
            Debug.LogWarning("Нет ни одного шага в последовательности.");
            return;
        }

        if (currentState != CharacterState.WaitingForTrigger)
            return;

        currentState = CharacterState.Moving;
        currentStepIndex = 0;
        SetCurrentTargetFromStep();
        Debug.Log("Последовательность действий запущена.");
    }

    private void SetCurrentTargetFromStep()
    {
        if (actionSteps.Count > currentStepIndex)
            currentTarget = actionSteps[currentStepIndex].targetPosition;
    }

    private void Update()
    {
        if (currentState != CharacterState.Moving)
            return;

        // Движение к цели
        Vector2 currentPos = useRigidbody2D ? rb.position : (Vector2)transform.position;
        Vector2 newPos = Vector2.MoveTowards(currentPos, currentTarget, moveSpeed * Time.deltaTime);

        if (useRigidbody2D)
            rb.MovePosition(newPos);
        else
            transform.position = newPos;

        // Проверка достижения цели
        if (Vector2.Distance(currentPos, currentTarget) <= arrivalThreshold)
        {
            ExecuteStepAction(actionSteps[currentStepIndex]);

            currentStepIndex++;
            if (currentStepIndex >= actionSteps.Count)
            {
                currentState = CharacterState.Finished;
                Debug.Log("Последовательность завершена.");
            }
            else
            {
                SetCurrentTargetFromStep();
            }
        }
    }

    private void ExecuteStepAction(ActionStep step)
    {
        // Смена спрайта
        if (step.spriteToSet != null && spriteRenderer != null)
            spriteRenderer.sprite = step.spriteToSet;

        // Вызов пользовательского события
        step.onStepCompleted?.Invoke();

        // Здесь можно добавить другие действия (анимации, звуки, эффекты)
    }

    /// <summary>
    /// Остановить выполнение последовательности (перевести в завершённое состояние).
    /// </summary>
    public void StopSequence()
    {
        currentState = CharacterState.Finished;
    }

    /// <summary>
    /// Сбросить состояние в ожидание триггера и возобновить проверку.
    /// </summary>
    public void ResetToWaiting()
    {
        currentState = CharacterState.WaitingForTrigger;
        currentStepIndex = 0;
        StartChecking();
    }

    // Визуализация точек в редакторе
    private void OnDrawGizmosSelected()
    {
        if (checkPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(checkPoint.position, 0.2f);
        }

        if (actionSteps != null)
        {
            Gizmos.color = Color.green;
            foreach (var step in actionSteps)
                Gizmos.DrawWireSphere(step.targetPosition, 0.2f);
        }
    }
}

/// <summary>
/// Класс, описывающий один шаг последовательности.
/// </summary>
[System.Serializable]
public class ActionStep
{
    [Tooltip("Целевая позиция, куда двигаться на этом шаге")]
    public Vector2 targetPosition;

    [Tooltip("Спрайт, который установится при достижении цели (можно оставить пустым)")]
    public Sprite spriteToSet;

    [Tooltip("Событие, вызываемое при завершении шага (для звуков, анимаций и т.п.)")]
    public UnityEvent onStepCompleted;
}