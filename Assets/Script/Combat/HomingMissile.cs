using UnityEngine;

public class HomingMissile : MonoBehaviour
{
    [SerializeField] private float damage = 25f;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float rotationSpeed = 200f;
    [SerializeField] private GameObject explosionEffect;
    
    private Transform target;
    private Rigidbody2D rb;
    [SerializeField] private float lifetime = 5f;

    private void Awake()
    {
        Destroy(gameObject, lifetime);
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
    }

    private void FixedUpdate()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        // Получаем направление к цели
        Vector2 direction = (Vector2)target.position - rb.position;
        direction.Normalize();

        // Вычисляем угол поворота
        float rotateAmount = Vector3.Cross(direction, transform.right).z;
        
        // Поворачиваем ракету
        rb.angularVelocity = -rotateAmount * rotationSpeed;
        
        // Двигаем ракету вперед по ее текущему направлению
        rb.linearVelocity = transform.right * speed;

        // Альтернативный способ поворота (раскомментируйте если нужно):
         float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
         Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
         transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotationSpeed * Time.deltaTime);
         rb.linearVelocity = transform.right * speed;
    }

    private void OnCollisionEnter2D(Collider2D other)
    {
        // Проверяем столкновение с игроком
        if (other.CompareTag("Player"))
        {
            HealthHelp playerHealth = other.GetComponent<HealthHelp>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage, gameObject);
            }
            
            // Создаем эффект взрыва при попадании в игрока
            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
        // Взрываемся при столкновении с другими объектами (кроме тега "HI")
        else if (!other.CompareTag("HI") && !other.CompareTag("Enemy"))
        {
            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }

    // Добавляем визуализацию для отладки
    private void OnDrawGizmos()
    {
        if (target != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, target.position);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            HealthHelp playerHealth = other.GetComponent<HealthHelp>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage, gameObject);
            }
            if (playerHealth == null)
            {
                Debug.Log("Health is u");
            }
        }

        if (!other.CompareTag("Enemy") && !other.CompareTag("HI") && !other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}