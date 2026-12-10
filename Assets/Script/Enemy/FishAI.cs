using UnityEngine;

public class FishAI : MonoBehaviour
{
    [SerializeField] private float swimSpeed = 2f;    // �������� ��������
    [SerializeField] private float directionChangeTime = 3f; // ����� �� ����� �����������

    private Rigidbody2D rb;
    private Vector2 swimDirection;
    private float timer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        SetRandomDirection();
    }

    void Update()
    {
        timer += Time.deltaTime;

        // ������ ����������� ������ directionChangeTime ������
        if (timer >= directionChangeTime)
        {
            SetRandomDirection();
            timer = 0;
        }
    }

    void FixedUpdate()
    {
        // ������� ����
        rb.linearVelocity = swimDirection.normalized * swimSpeed;

        // ������������ ���� � ������� �������� (���� �����)
        if (swimDirection.x != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(swimDirection.x) * -3, 3, 3);
        }
    }

    // �������� ��������� �����������
    private void SetRandomDirection()
    {
        swimDirection = new Vector2(
            Random.Range(-1f, 1f),  // X (-1 �����, 1 ������)
            Random.Range(-1f, 1f)    // Y (-1 ����, 1 �����)
        ).normalized;
    }

    // ���� ���� ������������ � ������������ � ������ �����������
    private void OnCollisionEnter2D(Collision2D collision)
    {
        swimDirection = Vector2.Reflect(swimDirection, collision.contacts[0].normal);
    }
}