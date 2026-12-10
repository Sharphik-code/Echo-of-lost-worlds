using UnityEngine;

public class StaticShooter : MonoBehaviour
{
    [Header("Настройки стрельбы")]
    public GameObject bulletPrefab;   // Префаб снаряда
    public float fireRate = 1f;       // Количество выстрелов в секунду
    public float bulletSpeed = 5f;    // Скорость полёта снаряда
    public Vector2 fireDirection = Vector2.up; // Направление стрельбы

    [Header("Настройки поворота снарядов")]
    public bool rotateToDirection = true;   // Поворачивать снаряд по направлению движения
    public Vector3 rotationOffset = Vector3.zero; // Дополнительный угол поворота (в градусах)

    [Header("Опционально")]
    public bool startOnAwake = true;   // Начинать стрельбу сразу при создании
    public float startDelay = 0f;      // Задержка перед началом стрельбы

    private float nextFireTime;

    void Start()
    {
        if (startOnAwake)
        {
            if (startDelay > 0f)
                Invoke("StartShooting", startDelay);
            else
                StartShooting();
        }
    }

    void StartShooting()
    {
        nextFireTime = Time.time + 1f / fireRate;
    }

    void Update()
    {
        if (!startOnAwake) return;

        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning("StaticShooter: bulletPrefab не назначен!", gameObject);
            return;
        }

        // Создаём снаряд в позиции стреляющего объекта
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);

        // Задаём скорость через Rigidbody2D
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        Vector2 direction = fireDirection.normalized;
        Vector2 velocity = direction * bulletSpeed;

        if (rb != null)
        {
            rb.linearVelocity = velocity;

            // Поворот снаряда
            if (rotateToDirection)
            {
                // Вычисляем угол по направлению движения
                float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
                // Применяем поворот (Z - ось для 2D)
                bullet.transform.rotation = Quaternion.Euler(0, 0, angle + rotationOffset.z);
            }
            else
            {
                // Применяем фиксированный поворот (если нужен)
                bullet.transform.rotation = Quaternion.Euler(rotationOffset);
            }
        }
        else
        {
            Debug.LogWarning("У снаряда нет компонента Rigidbody2D! Скорость и поворот не будут применены.");
        }

        // Уничтожить снаряд через 5 секунд, чтобы не засорять сцену
        Destroy(bullet, 15f);
    }

    // Публичный метод для ручного вызова выстрела
    public void Fire()
    {
        Shoot();
    }

    // Изменить направление стрельбы во время работы
    public void SetFireDirection(Vector2 newDirection)
    {
        fireDirection = newDirection;
    }

    // Изменить настройки поворота во время работы
    public void SetRotation(bool rotate, Vector3 offset)
    {
        rotateToDirection = rotate;
        rotationOffset = offset;
    }
}