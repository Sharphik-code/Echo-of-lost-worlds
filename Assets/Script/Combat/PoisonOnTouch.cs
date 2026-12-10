using UnityEngine;

public class PoisonOnTouch2D : MonoBehaviour
{
    public float damagePerSecond = 5f;
    public float duration = 5f;
    public bool destroyOnTrigger = false;
    public float destroyDelay = 0.1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ApplyPoison();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            ApplyPoison();
        }
    }

    private void ApplyPoison()
    {
        if (EffectManager.Instance != null)
        {
            // Применяем эффект к объекту EffectManager (на нём есть HealthSystem)
            EffectManager.Instance.ApplyPoison(damagePerSecond, duration, EffectManager.Instance.gameObject);
            Debug.Log($"Poison applied to {EffectManager.Instance.gameObject.name}");

            if (destroyOnTrigger)
            {
                Destroy(gameObject, destroyDelay);
            }
        }
        else
        {
            Debug.LogError("EffectManager.Instance not found!");
        }
    }
}