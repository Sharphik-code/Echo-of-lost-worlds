using UnityEngine;

public class ArrowController : MonoBehaviour
{
    public float speed = 5f;
    private Vector3 direction;
    
    public void SetDirection(Vector3 newDirection)
    {
        direction = newDirection.normalized;
        
        // Поворачиваем стрелу в направлении движения
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void Update()
    {
        // Движение стрелы
        if (direction != Vector3.zero)
        {
            transform.position += direction * speed * Time.deltaTime;
        }
    }

    void OnBecameInvisible()
    {
        // Уничтожаем стрелу, когда она уходит за пределы камеры
        Destroy(gameObject);
    }
}