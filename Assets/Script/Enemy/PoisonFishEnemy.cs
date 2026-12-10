using UnityEngine;

public class PoisonFishEnemy : MonoBehaviour
{
    [Header("��������� ��������")]
    public GameObject poisonProjectilePrefab; // ������ ��������� �������
    public Transform firePoint; // ����� ��������
    public float shootInterval = 3f; // �������� ����� ����������
    public float projectileSpeed = 5f; // �������� �������

    [Header("��������� ����������� ������")]
    public float detectionRange = 10f; // ��������� ����������� ������
    public LayerMask playerLayer; // ���� ������
    public LayerMask obstacleLayer; // ���� �����������

    private Transform player; // ������ �� ������
    private float shootTimer; // ������ ��� ��������

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        shootTimer = shootInterval; // ������������� �������
    }

    void Update()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        if (distanceToPlayer <= detectionRange)
        {
            // �������������� � ������
            FacePlayer();

            // �������� � ����������
            shootTimer -= Time.deltaTime;
            if (shootTimer <= 0)
            {
                ShootPoison();
                shootTimer = shootInterval;
            }
        }
    }

    bool PlayerInSight()
    {
        if (player == null) return false;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        if (distanceToPlayer > detectionRange) return false;

        Vector2 directionToPlayer = (player.position - transform.position).normalized;
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            directionToPlayer,
            detectionRange,
            playerLayer | obstacleLayer
        );

        // ���� ��� ����� � ������ � ��� ����������� �� ����
        return hit.collider != null && hit.collider.CompareTag("Player");
    }

    void FacePlayer()
    {
        if (player.position.x > transform.position.x)
        {
            // ����� ������ - ������� ������
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else
        {
            // ����� ����� - ������� �����
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    void ShootPoison()
    {
        if (poisonProjectilePrefab == null || firePoint == null) return;
        Debug.Log("Created");
        // ������� ������
        GameObject projectile = Instantiate(
            poisonProjectilePrefab,
            firePoint.position,
            firePoint.rotation
        );
        projectile.GetComponent<LookAtTarget2D>().target = player;

        // ���������� ������ � ������
        Vector2 direction = (player.position - firePoint.position).normalized;
        projectile.GetComponent<Rigidbody2D>().linearVelocity = direction * projectileSpeed;

        // ���������� ������ ����� ����� (�� ������, ���� �� ������ �� �������)
        Destroy(projectile, 5f);
    }

    // ������������ ���� ����������� � ���������
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}