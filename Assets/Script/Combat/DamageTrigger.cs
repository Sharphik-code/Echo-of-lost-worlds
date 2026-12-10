using UnityEngine;

[RequireComponent(typeof(Collider2D))] // Автоматически добавляет Collider2D (для 2D)
// [RequireComponent(typeof(Collider))] // Раскомментируйте для 3D
public class DamageTrigger : MonoBehaviour
{
    [Header("Настройки урона")]
    [SerializeField] private float damageAmount = 10f; // Сколько урона наносить
    [SerializeField] private string targetTag = "Player"; // По какому тегу наносить урон
    [SerializeField] private bool destroyAfterHit = false; // Уничтожать ли триггер после касания

    [Header("Опциональные эффекты")]
    [SerializeField] private GameObject hitEffectPrefab; // Эффект при попадании (например, искры)
    [SerializeField] private AudioClip hitSound; // Звук при попадании

    private void OnTriggerEnter2D(Collider2D other) // Для 2D-столкновений
    {
        if (other.CompareTag(targetTag))
        {
            ApplyDamage(other.gameObject);
        }
    }

    // Раскомментируйте для 3D:
    /*
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            ApplyDamage(other.gameObject);
        }
    }
    */

    private void ApplyDamage(GameObject target)
    {
        // Пытаемся найти компонент HealthSystem у цели
        HealthSystem healthSystem = target.GetComponent<HealthSystem>();

        if (healthSystem != null)
        {
            healthSystem.TakeDamage(damageAmount); // Наносим урон

            // Проигрываем эффекты (если они есть)
            if (hitEffectPrefab != null)
            {
                Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            }

            if (hitSound != null)
            {
                AudioSource.PlayClipAtPoint(hitSound, transform.position);
            }

            // Уничтожаем триггер, если нужно
            if (destroyAfterHit)
            {
                Destroy(gameObject);
            }
        }
    }
}