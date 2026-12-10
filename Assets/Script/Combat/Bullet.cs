using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 10f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // �������������� �������� ��� ��������
        if (rb.linearVelocity != Vector2.zero)
        {
            UpdateRotation();
        }
    }

    void Update()
    {
        // ���������� ���������� �������� ��� ��������
        if (rb.linearVelocity != Vector2.zero)
        {
            UpdateRotation();
        }
    }

    void UpdateRotation()
    {
        // �������� ����������� ��������
        Vector2 moveDirection = rb.linearVelocity.normalized;

        // ��������� ���� �������� (� ��������)
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;

        // ������������� ����, ���� ������ ���������� ���������� ����
        angle += 90f; // +90 ��������, ��� ��� �� ��������� ������ ������� ����

        // ��������� �������
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("HI"))
        {
            collision.GetComponent<NPCHealthDisplay>().TakeDamage(damage + UndertaleStyleSwordAttack.Up / 2);
            Destroy(gameObject);
        }
        else if (!collision.CompareTag("Player") && !collision.isTrigger)
        {
            //Destroy(gameObject);
        }
    }
    
}