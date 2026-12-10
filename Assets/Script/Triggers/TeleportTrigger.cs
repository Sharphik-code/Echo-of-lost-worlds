using UnityEngine;

public class TeleportTrigger : MonoBehaviour
{
    [Header("Настройки телепортации")]
    public TeleportDirection2D direction = TeleportDirection2D.Up;
    public float distance = 5f;
    
    [Header("Визуальные эффекты")]
    public bool showGizmos = true;
    public Color gizmoColor = Color.green;
    public Transform cam;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, есть ли у объекта тег "Player"
        if (other.CompareTag("Player"))
        {
            TeleportPlayer(other.transform);
        }
    }
    
    private void TeleportPlayer(Transform playerTransform)
    {
        Vector2 newPosition = playerTransform.position;
        
        // Вычисляем новую позицию в зависимости от направления
        switch (direction)
        {
            case TeleportDirection2D.Up:
                newPosition += Vector2.up * distance;
                break;
            case TeleportDirection2D.Down:
                newPosition += Vector2.down * distance;
                break;
            case TeleportDirection2D.Left:
                newPosition += Vector2.left * distance;
                break;
            case TeleportDirection2D.Right:
                newPosition += Vector2.right * distance;
                break;
        }
        
        // Телепортируем игрока
        playerTransform.position = newPosition;
        
	cam.position = playerTransform.position;

        Debug.Log($"Игрок телепортирован {direction} на {distance} единиц");
    }
    
    // Визуализация в редакторе
    private void OnDrawGizmos()
    {
        if (!showGizmos) return;
        
        Gizmos.color = gizmoColor;
        
        Vector2 directionVector = Vector2.zero;
        switch (direction)
        {
            case TeleportDirection2D.Up:
                directionVector = Vector2.up;
                break;
            case TeleportDirection2D.Down:
                directionVector = Vector2.down;
                break;
            case TeleportDirection2D.Left:
                directionVector = Vector2.left;
                break;
            case TeleportDirection2D.Right:
                directionVector = Vector2.right;
                break;
        }
        
        // Рисуем линию от триггера в направлении телепортации
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)directionVector * distance);
        
        // Рисуем круг в конечной точке
        Gizmos.DrawWireSphere(transform.position + (Vector3)directionVector * distance, 0.5f);
        
        // Рисуем прямоугольник самого триггера (если есть BoxCollider2D)
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            Gizmos.DrawWireCube(transform.position, boxCollider.size);
        }
    }
}

// Перечисление для выбора направления
public enum TeleportDirection2D
{
    Up,
    Down,
    Left,
    Right
}