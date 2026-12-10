using UnityEngine;

public class MarioMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float maxJumps = 2; // ������� ������ ��� � Mario

    [Header("Mario Physics")]
    [SerializeField] private float airControl = 0.6f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;

    [Header("Animation Settings")]
    [SerializeField] private bool enableWalkAnimations = true;
    [SerializeField] private Animator animator;
    [SerializeField] private string walkAnimationParameter = "IsWalking";
    [SerializeField] private string idleAnimationParameter = "IsIdle";

    private Rigidbody2D rb;
    private bool isFacingRight = true;
    private float horizontalInput;
    private int jumpsRemaining;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        jumpsRemaining = (int)maxJumps;

        // ��������� ������� ���������, ���� �������� ��������
        if (enableWalkAnimations && animator == null)
        {
            animator = GetComponent<Animator>();
            if (animator == null)
            {
                Debug.LogWarning("Animator not found! Walk animations will not work.");
                enableWalkAnimations = false;
            }
        }
    }

    private void Update()
    {
        // �������� ����
        horizontalInput = Input.GetAxis("Horizontal");

        // ������ ��� ������� � ������� �������
        if (Input.GetButtonDown("Jump") && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
        }

        // ������� ���������
        if ((horizontalInput > 0 && !isFacingRight) || (horizontalInput < 0 && isFacingRight))
        {
            Flip();
        }

        // ������ ������ Mario-�����
        if (rb.linearVelocity.y < 0) // �������
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetButton("Jump")) // �������� ������
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }

        // ���������� ����������
        if (enableWalkAnimations && animator != null)
        {
            bool isMoving = Mathf.Abs(horizontalInput) > 0.1f;
            bool isGrounded = jumpsRemaining == maxJumps;

            if (isGrounded)
            {
                animator.SetBool(walkAnimationParameter, isMoving);
                animator.SetBool(idleAnimationParameter, !isMoving);
            }
            else
            {
                // � ������� ����� ��������� �������� ������/������� ��� �������� ��� ����
                animator.SetBool(walkAnimationParameter, false);
                animator.SetBool(idleAnimationParameter, false);
            }
        }
    }

    private void FixedUpdate()
    {
        // �������� � ������ ���������
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;
        float moveForce = horizontalInput * currentSpeed;

        // ����������� �������� � �������
        if (jumpsRemaining < maxJumps) // ���� �� � �������
        {
            moveForce *= airControl;
        }

        rb.linearVelocity = new Vector2(moveForce, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // ���������� ������ ��� ������� ������ ����������
        jumpsRemaining = (int)maxJumps;
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // ������ ��� ���������/���������� ��������
    public void EnableWalkAnimations(bool enable)
    {
        enableWalkAnimations = enable;

        if (animator != null)
        {
            animator.SetBool(walkAnimationParameter, false);
            animator.SetBool(idleAnimationParameter, false);
        }
    }

    public bool AreWalkAnimationsEnabled()
    {
        return enableWalkAnimations;
    }
}