using UnityEngine;

public class HomingBullet : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 5f;
    public float rotationSpeed = 200f;
    public float lifeTime = 10f;
    public float damage = 10f;
    public LayerMask damageLayers; // ��������� ����� ���� ��� �����

    private Transform player;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        Destroy(gameObject, lifeTime);

        // ������������� ���� ������ ������
        if (damageLayers.value == 0)
            damageLayers = LayerMask.GetMask("Default");
    }

    private void FixedUpdate()
    {
        if (player == null) return;

        Vector2 direction = (player.position - transform.position).normalized;
        float rotateAmount = Vector3.Cross(direction, transform.up).z;
        rb.angularVelocity = -rotateAmount * rotationSpeed;
        rb.linearVelocity = transform.up * speed;
    }

    /*private void OnTriggerEnter2D(Collider2D other)
    {
        // �������� �� ���� ������ ���� (����� ������)
        if (((1 << other.gameObject.layer) & damageLayers) != 0)
        {
            HealthSystem health = other.GetComponent<HealthSystem>();
            if (health != null)
            {
                health.TakeDamage(damage, gameObject);
                Debug.Log($"������ ���� {damage} ������", this);
            }
            Destroy(gameObject);
        }
    }*/
}