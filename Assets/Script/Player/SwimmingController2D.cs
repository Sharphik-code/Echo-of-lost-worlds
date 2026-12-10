using UnityEngine;

public class SwimmingController2D : MonoBehaviour, ICharacterController
{
    [Header("Movement Settings")]
    public float swimSpeed = 5f;
    public float rotationSpeed = 10f;
    public float maxVerticalTilt = 30f;
    public float maxHorizontalTilt = 15f;

    [Header("Animation")]
    public Animator animator;
    public string swimAnimationBool = "IsSwimming";

    [Header("Sprite Flipping")]
    public bool flipSpriteBasedOnDirection = true;

    private Rigidbody2D rb;
    private Vector2 inputDirection;
    private float targetRotation;
    private bool isMoving;
    private float currentRotation;
    private SpriteRenderer spriteRenderer;
    private bool isFacingRight = true;

    // --- Для принудительного направления и блокировки ---
    private bool facingForced = false;
    private Vector2 forcedFacingDirection;
    private bool movementLocked = false;
    private Vector2 lastMovementDirection = Vector2.right;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponent<Animator>();

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            Debug.LogWarning("SpriteRenderer не найден! Отзеркаливание не будет работать.");
    }

    void Update()
    {
        // --- Если движение не заблокировано, обрабатываем обычный ввод ---
        if (!movementLocked)
        {
            inputDirection = new Vector2(
                Input.GetAxis("Horizontal"),
                Input.GetAxis("Vertical")
            ).normalized;

            rb.linearVelocity = inputDirection * swimSpeed;

            isMoving = inputDirection != Vector2.zero;

            if (animator != null)
                animator.SetBool(swimAnimationBool, isMoving);

            // Обновляем последнее направление движения
            if (isMoving)
                lastMovementDirection = inputDirection;

            // Обычное отзеркаливание (только если нет принудительного направления)
            if (flipSpriteBasedOnDirection && spriteRenderer != null && !facingForced)
                HandleSpriteFlipping();
        }
        else
        {
            // Если движение заблокировано, останавливаем физику и анимацию
            rb.linearVelocity = Vector2.zero;
            isMoving = false;
            if (animator != null)
                animator.SetBool(swimAnimationBool, false);
        }

        // --- Принудительное направление имеет приоритет ---
        if (facingForced)
            ApplyForcedFacing();

        // --- Поворот через Transform (работает всегда) ---
        if (!facingForced && isMoving)
        {
            float forwardTilt = inputDirection.y * maxVerticalTilt;
            float horizontalTilt = -inputDirection.x * maxHorizontalTilt;
            targetRotation = forwardTilt + horizontalTilt;
        }
        else if (!facingForced)
        {
            targetRotation = 0f;
        }

        currentRotation = Mathf.LerpAngle(currentRotation, targetRotation, rotationSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0f, 0f, currentRotation);
    }

    // --- Оригинальный метод отзеркаливания (инвертирован) ---
    void HandleSpriteFlipping()
    {
        float horizontalInput = Input.GetAxis("Horizontal");

        if (horizontalInput > 0.1f) // Движение вправо
        {
            if (!spriteRenderer.flipX) // Если сейчас не отзеркален
            {
                spriteRenderer.flipX = true;
                isFacingRight = true;
            }
        }
        else if (horizontalInput < -0.1f) // Движение влево
        {
            if (spriteRenderer.flipX) // Если сейчас отзеркален
            {
                spriteRenderer.flipX = false;
                isFacingRight = false;
            }
        }
    }

    // --- Реализация ICharacterController ---
    public void SetForcedFacingDirection(Vector2 direction)
    {
        if (direction.magnitude < 0.1f) return;
        facingForced = true;
        forcedFacingDirection = direction.normalized;
        ApplyForcedFacing();
    }

    public void ClearForcedFacing()
    {
        facingForced = false;

        // Восстанавливаем направление по последнему движению (инвертировано)
        if (spriteRenderer != null)
            spriteRenderer.flipX = lastMovementDirection.x > 0;

        // Сбрасываем поворот
        targetRotation = 0f;
    }

    public void LockMovement(bool locked)
    {
        movementLocked = locked;
        if (locked) rb.linearVelocity = Vector2.zero;
    }

    public void SetLastMovementDirection(Vector2 direction)
    {
        if (direction.magnitude > 0.1f)
            lastMovementDirection = direction.normalized;
    }

    private void ApplyForcedFacing()
    {
        if (!facingForced) return;

        // Угол поворота из направления (0° = вправо)
        float angle = Mathf.Atan2(forcedFacingDirection.y, forcedFacingDirection.x) * Mathf.Rad2Deg;
        targetRotation = -angle; // подберите нужную формулу под ваш спрайт

        // Отзеркаливание (инвертировано)
        if (spriteRenderer != null)
            spriteRenderer.flipX = forcedFacingDirection.x > 0;
    }
}