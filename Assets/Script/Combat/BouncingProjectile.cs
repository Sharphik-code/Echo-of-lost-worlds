using UnityEngine;

public class BouncingProjectile : MonoBehaviour
{
    [SerializeField] private float damage = 15f;
    [SerializeField] private int maxBounces = 5;
    [SerializeField] private float speed = 8f;
    [SerializeField] private GameObject bounceEffect;
    [SerializeField] private LayerMask bounceLayers; // Добавляем слой для отскоков
    
    private int currentBounces = 0;
    private Rigidbody2D rb;
    private Vector2 lastVelocity;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Устанавливаем физические свойства для отскока
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void Update()
    {
        // Сохраняем текущую скорость для расчетов отскока
        lastVelocity = rb.linearVelocity;
    }

    // Новый метод для установки направления
    public void SetDirection(Vector2 direction)
    {
        if (rb != null)
        {
            rb.linearVelocity = direction.normalized * speed;
        }
    }

    private void OnCollision2D(Collision2D collision)
    {
        // Наносим урон игроку
        if (collision.gameObject.CompareTag("Player"))
        {
            HealthHelp playerHealth = collision.gameObject.GetComponent<HealthHelp>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage, gameObject);
                
                Debug.Log("BoncYES");
            }
            else
            {
                Debug.Log("Bonc");
            }
        }

        // Обрабатываем отскок от стен и других объектов
        if (((1 << collision.gameObject.layer) & bounceLayers) != 0)
        {
            HandleBounce(collision);
        }

        // Создаем эффект отскока
        if (bounceEffect != null)
        {
            Instantiate(bounceEffect, transform.position, Quaternion.identity);
        }

        // Уничтожаем после максимального количества отскоков
        currentBounces++;
        if (currentBounces >= maxBounces)
        {
            Destroy(gameObject);
        }
    }

    private void HandleBounce(Collision2D collision)
    {
        // Рассчитываем направление отскока
        Vector2 reflection = Vector2.Reflect(lastVelocity.normalized, collision.contacts[0].normal);
        
        // Устанавливаем новую скорость с сохранением величины
        rb.linearVelocity = reflection * speed;
        
        // Поворачиваем объект в направлении движения
        float angle = Mathf.Atan2(reflection.y, reflection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
}