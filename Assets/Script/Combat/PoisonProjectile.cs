using UnityEngine;

public class PoisonProjectile : MonoBehaviour
{
    [Header("Настройки урона")]
    public int damage = 10;
    public float poisonDuration = 3f; // Длительность эффекта яда
    public float poisonInterval = 0.5f; // Интервал между тиками яда
    public int poisonDamagePerTick = 2; // Урон за каждый тик

    [Header("Эффекты")]
    public GameObject hitEffect; // Эффект при попадании

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

            // Создаем эффект попадания
            //if (hitEffect != null)
            //{
                //Instantiate(hitEffect, transform.position, Quaternion.identity);
            //}

            // Уничтожаем снаряд
            Destroy(gameObject);
        }
        else if (!collision.CompareTag("HI") && !collision.isTrigger)
        {
            // Столкновение с препятствием (но не с другими врагами)
            if (hitEffect != null)
            {
                Instantiate(hitEffect, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}