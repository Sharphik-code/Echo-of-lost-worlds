using UnityEngine;

public class SmallProjectile : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private GameObject hitEffect;

    public HealthHelp playerHealth;
    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealth = other.GetComponent<HealthHelp>();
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
            if (hitEffect != null)
            {
                Instantiate(hitEffect, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}