using UnityEngine;

public class SimpleObstacle : MonoBehaviour
{
    [Header("Obstacle Settings")]
    public int health = 1;
    public GameObject destructionEffect;

    void Start()
    {
        // Убедимся, что у препятствия есть коллайдер
        if (GetComponent<Collider2D>() == null)
        {
            gameObject.AddComponent<BoxCollider2D>();
        }
    }

    public void TakeDamage()
    {
        health--;

        if (health <= 0)
        {
            DestroyObstacle();
        }
    }

    void DestroyObstacle()
    {
        if (destructionEffect != null)
        {
            Instantiate(destructionEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}