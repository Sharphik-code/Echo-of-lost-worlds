using UnityEngine;

/// <summary>
/// ��������� ������������ ���������: �������� ��������� ����,
/// �������� � ���, ������� ����, ������������� ������ �� ����������� ��������.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Collider2D))]
public class ScorpionAI : MonoBehaviour
{
    [Header("��������� ��������")]
    [SerializeField] private float moveSpeed = 3f;           // �������� ������������
    [SerializeField] private float wanderRadius = 10f;       // ������ ������ ��������� ����
    [SerializeField] private float minDistanceToTarget = 0.5f; // ���������, ����������� ����������� ����
    [SerializeField] private float pauseDuration = 2f;       // ����� ����� ���������� ����

    [Header("����������� �����������")]
    [SerializeField] private float obstacleCheckDistance = 0.8f; // ����� ���� �������� �����
    [SerializeField] private float sideCheckDistance = 0.6f;     // ����� ����� �� �����
    [SerializeField] private LayerMask obstacleLayer;            // ����, �� ������� ��������� �����/�����������

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 targetPosition;       // ������� ����
    private float pauseTimer;             // ������ �����
    private bool isMoving = true;         // ���� �������� (false �� ����� �����)
    private float stuckTimer;            // ������ ��� ����������� �����������
    private const float STUCK_TIME_LIMIT = 5f; // ����� ��� ����������� � ���� � ���� ������ ����

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // ���������� ������ ������� ������
        spriteRenderer.flipX = false;

        // ������� ������ ��������� ����
        PickNewTarget();

        // ��������� Rigidbody2D: 
        rb.gravityScale = 0;               // �������� �� ������
        rb.freezeRotation = true;          // �� ��������� �� ������
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // ��� ������� ������������� ������������
    }

    void Update()
    {
        // �������������� ������� �� ����������� ��������
        UpdateSpriteFlip();

        // ���� �� ����� � ��� � �� ���������
        if (!isMoving)
        {
            pauseTimer += Time.deltaTime;
            if (pauseTimer >= pauseDuration)
            {
                isMoving = true;
                pauseTimer = 0f;
                PickNewTarget();
            }
            return;
        }

        // ���������, ���������� �� ����
        float distanceToTarget = Vector2.Distance(transform.position, targetPosition);
        if (distanceToTarget <= minDistanceToTarget)
        {
            // �������� ���� � �����
            isMoving = false;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // ������ �� ������, ���� �������� �������
        float prevDistance = distanceToTarget;
        stuckTimer += Time.deltaTime;
        if (stuckTimer >= STUCK_TIME_LIMIT)
        {
            // ������� ����� �� ����� ������� ���� � �������� �����
            PickNewTarget();
            stuckTimer = 0f;
        }
    }

    void FixedUpdate()
    {
        if (!isMoving) return;

        // ����������� � ����
        Vector2 direction = -((Vector2)targetPosition - rb.position).normalized;

        // ��������� �����������
        Vector2 avoidance = GetAvoidanceDirection(direction);

        // ����������� ����������� � ���� � ��������� (��������� ���������)
        Vector2 moveDirection = direction + avoidance * 2f; // ����������� �������� ���������
        moveDirection.Normalize();

        // ��������� ��������
        rb.linearVelocity = moveDirection * moveSpeed;
    }

    /// <summary>
    /// ���������� ����������� ��������� �� ����������� �� ������ �����.
    /// </summary>
    private Vector2 GetAvoidanceDirection(Vector2 forward)
    {
        Vector2 origin = (Vector2)transform.position;

        // ��� �����
        RaycastHit2D hitForward = Physics2D.Raycast(origin, forward, obstacleCheckDistance, obstacleLayer);
        // ���� ����� � ������ (���������������)
        Vector2 left = new Vector2(-forward.y, forward.x);   // ������� �� -90
        Vector2 right = new Vector2(forward.y, -forward.x);  // ������� �� +90

        RaycastHit2D hitLeft = Physics2D.Raycast(origin, left, sideCheckDistance, obstacleLayer);
        RaycastHit2D hitRight = Physics2D.Raycast(origin, right, sideCheckDistance, obstacleLayer);

        // ������ ���� � ��������� ��� �������
        Debug.DrawRay(origin, forward * obstacleCheckDistance, Color.red);
        Debug.DrawRay(origin, left * sideCheckDistance, Color.green);
        Debug.DrawRay(origin, right * sideCheckDistance, Color.blue);

        // ���� ������� ����������� � ���������� � �� �������, ��� ��������
        if (hitForward.collider != null)
        {
            if (hitLeft.collider == null)
                return left;            // ����� �������� � ������ �����
            if (hitRight.collider == null)
                return right;           // ������ �������� � ������ ������
            // ���� ������ � �����, � ������ � ��������������� �����
            return -forward;
        }

        // ���� ������� ��������, �� ����������� ����� ������ � ������ ������������
        if (hitLeft.collider != null)
            return right;   // ����� ����� � ������������ ���� ������
        if (hitRight.collider != null)
            return left;    // ����� ������ � ������������ ���� �����

        return Vector2.zero; // ��� �����������
    }

    /// <summary>
    /// �������� ����� ��������� ������� � �������� wanderRadius.
    /// </summary>
    private void PickNewTarget()
    {
        Vector2 randomPoint = Random.insideUnitCircle * wanderRadius;
        targetPosition = (Vector2)transform.position + randomPoint;

        // ���������� ������ �����������
        stuckTimer = 0f;
    }

    /// <summary>
    /// ������������� ������ � ����������� �� �������������� ��������.
    /// </summary>
    private void UpdateSpriteFlip()
    {
        // ���� �������� ������������ � �������� ������ �� �����������
        if (rb.linearVelocity.x > 0.1f)
            spriteRenderer.flipX = false;
        else if (rb.linearVelocity.x < -0.1f)
            spriteRenderer.flipX = true;
    }

    // ������������ ������� ��������� � ���� � ���������
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, wanderRadius);

        if (Application.isPlaying)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(targetPosition, 0.3f);
            Gizmos.DrawLine(transform.position, targetPosition);
        }
    }
}