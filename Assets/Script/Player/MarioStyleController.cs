using UnityEngine;

public class MarioStyleController : MonoBehaviour, ICharacterController
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float groundCheckDistance = 0.2f;
    public float wallCheckDistance = 0.6f;
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.1f;

    [Header("Variable Jump")]
    public bool enableVariableJump = true;
    [Range(0f, 1f)] public float jumpCutMultiplier = 0.5f;

    [Header("Wall Slide")]
    public float slideSpeed = 3f;   // постоянная скорость падения при скольжении по стене

    [Header("Components")]
    public Animator animator;
    public Rigidbody2D rb;
    public Transform groundCheck;
    public Transform frontCheck;

    [Header("Layers")]
    public LayerMask groundLayer;

    private bool isGrounded;
    private bool isTouchingFront;
    private bool isWallSliding;
    private bool facingRight = true;
    private bool isOnLadder = false;

    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    private float horizontalInput;

    private bool canJump = false;
    private bool isWallJump = false;
    private bool hasWallJumped = false;
    private bool LadderTF = false;   // оставлено из оригинала, если нужно

    private bool facingForced = false;
    private Vector2 forcedFacingDirection;
    private bool movementLocked = false;
    private Vector2 lastMovementDirection = Vector2.right;

    void Update()
    {
        if (!movementLocked)
        {
            GetInput();
            CheckGround();
            CheckFront();
            HandleCoyoteTime();
            HandleWallSlide();          // теперь только определяет состояние, скорость не меняет
            HandleJump();
            HandleVariableJump();
        }
        else
        {
            horizontalInput = 0f;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        UpdateAnimations();

        if (facingForced)
            ApplyForcedFacing();
    }

    void FixedUpdate()
    {
        if (!movementLocked)
        {
            HandleMovement();       // учитывает isWallSliding
            ApplyWallSlide();       // применяет скорость скольжения
        }
    }

    void GetInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (horizontalInput != 0f)
            lastMovementDirection = new Vector2(Mathf.Sign(horizontalInput), 0);

        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }

        if (jumpBufferCounter > 0)
            jumpBufferCounter -= Time.deltaTime;
    }

    void CheckGround()
    {
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, groundLayer);
        isGrounded = hit.collider != null && !hit.collider.isTrigger;

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
            hasWallJumped = false;
        }
    }

    void CheckFront()
    {
        Vector2 direction = facingRight ? Vector2.right : Vector2.left;
        float checkHeight = 1.0f;
        int rayCount = 7;
        bool hitDetected = false;

        for (int i = 0; i < rayCount; i++)
        {
            float offset = (i / (float)(rayCount - 1)) * checkHeight - (checkHeight / 2);
            Vector2 checkPoint = (Vector2)frontCheck.position + Vector2.up * offset;

            RaycastHit2D hit = Physics2D.Raycast(checkPoint, direction, wallCheckDistance, groundLayer);
            if (hit.collider != null && !hit.collider.isTrigger)
            {
                hitDetected = true;
                break;
            }
        }
        isTouchingFront = hitDetected;
    }

    void HandleCoyoteTime()
    {
        if (!isGrounded && !isOnLadder)
            coyoteTimeCounter -= Time.deltaTime;
    }

    // Только определяет, скользим ли мы сейчас (без изменения скорости)
    void HandleWallSlide()
    {
        isWallSliding = isTouchingFront && !isGrounded && !isOnLadder && horizontalInput != 0 &&
                        Mathf.Sign(horizontalInput) == (facingRight ? 1 : -1);
    }

    // Применяет постоянную скорость падения при скольжении
    void ApplyWallSlide()
    {
        if (isWallSliding)
        {
            // Горизонтальную обнуляем, вертикальную ставим фиксированно вниз
            rb.linearVelocity = new Vector2(0f, -slideSpeed);
        }
    }

    void HandleJump()
    {
        canJump = false;
        isWallJump = false;

        if (jumpBufferCounter > 0)
        {
            if (isOnLadder)
            {
                canJump = true;
                isWallJump = false;
            }
            else if (coyoteTimeCounter > 0)
            {
                canJump = true;
                isWallJump = false;
                hasWallJumped = false;
            }
            else if (isWallSliding && !hasWallJumped)
            {
                canJump = true;
                isWallJump = true;
                hasWallJumped = true;
            }
        }

        if (canJump)
        {
            Jump(isWallJump);
            jumpBufferCounter = 0;
            if (!isOnLadder) coyoteTimeCounter = 0;
        }
    }

    void HandleVariableJump()
    {
        if (!enableVariableJump || isOnLadder)
            return;

        if (Input.GetButtonUp("Jump"))
        {
            Vector2 vel = rb.linearVelocity;
            if (vel.y > 0)
            {
                vel.y *= jumpCutMultiplier;
                rb.linearVelocity = vel;
            }
        }
    }

    void HandleMovement()
    {
        if (!facingForced)
        {
            // Разворот (можно при желании запретить разворот при скольжении, но оставим как есть)
            if (horizontalInput > 0 && !facingRight)
                Flip();
            else if (horizontalInput < 0 && facingRight)
                Flip();
        }

        // Если скользим — не меняем горизонтальную скорость (она будет 0 из ApplyWallSlide)
        if (!isWallSliding)
        {
            rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
        }
        // иначе ничего не делаем, скорость уже обновляется в ApplyWallSlide
    }

    void Jump(bool isWallJump = false)
    {
        if (isWallJump)
        {
            float wallJumpDirection = facingRight ? -1f : 1f;
            rb.linearVelocity = new Vector2(wallJumpDirection * moveSpeed * 1.2f, jumpForce);
            Flip();
        }
        else
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    void UpdateAnimations()
    {
        animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
        animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);
        animator.SetBool("IsGrounded", isGrounded);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            isOnLadder = true;
            hasWallJumped = false;
        }
        else if (collision.CompareTag("NoLadder"))
        {
            canJump = false;
            isWallJump = false;
            hasWallJumped = false;
            LadderTF = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            isOnLadder = false;
        }
        else if (collision.CompareTag("NoLadder"))
        {
            canJump = false;
            isWallJump = false;
            hasWallJumped = false;
            LadderTF = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * groundCheckDistance);
        }

        if (frontCheck != null)
        {
            Vector2 direction = facingRight ? Vector2.right : Vector2.left;
            float checkHeight = 1.0f;
            int rayCount = 7;

            for (int i = 0; i < rayCount; i++)
            {
                float offset = (i / (float)(rayCount - 1)) * checkHeight - (checkHeight / 2);
                Vector2 checkPoint = (Vector2)frontCheck.position + Vector2.up * offset;

                Gizmos.color = isTouchingFront ? Color.blue : Color.yellow;
                Gizmos.DrawLine(checkPoint, checkPoint + (Vector2)direction * wallCheckDistance);
            }
        }
    }

    // Остальные методы интерфейса без изменений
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
        bool shouldFaceRight = lastMovementDirection.x > 0;
        if (shouldFaceRight != facingRight)
            Flip();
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
        bool shouldFaceRight = forcedFacingDirection.x > 0;
        if (shouldFaceRight != facingRight)
            Flip();
    }
}