using UnityEngine;

public class IceBoulder : MonoBehaviour
{
    [SerializeField] private float damage = 20f;
    [SerializeField] private GameObject impactEffect;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("HI"))
        {
            // Наносим урон игроку
            if (collision.gameObject.CompareTag("Player"))
            {
                HealthHelp playerHealth = collision.gameObject.GetComponent<HealthHelp>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage, gameObject);
                }
            }

            // Создаем эффект удара
            if (impactEffect != null)
            {
                Instantiate(impactEffect, transform.position, Quaternion.identity);
            }

            // Уничтожаем глыбу
            Destroy(gameObject);
        }
    }
}