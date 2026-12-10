using UnityEngine;

public class TilemapStuckFix : MonoBehaviour
{
    [Header("Настройки исправления застреваний")]
    [SerializeField] private float checkDistance = 0.1f;
    [SerializeField] private float pushForce = 2f;
    [SerializeField] private LayerMask tilemapLayer = 1;
    [SerializeField] private float checkRate = 0.2f;
    
    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private float lastCheckTime;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D не найден на игроке!");
            enabled = false;
        }
    }
    
    void Update()
    {
        // Проверяем с определенной частотой, а не каждый кадр
        if (Time.time - lastCheckTime < checkRate) return;
        
        lastCheckTime = Time.time;
        CheckAndFixStuck();
    }
    
    private void CheckAndFixStuck()
    {
        if (rb.linearVelocity.magnitude > 0.1f) return; // Игрок движется - всё ок
        
        // Проверяем коллизии со всех сторон
        Vector2[] directions = {
            Vector2.up, Vector2.down, Vector2.left, Vector2.right,
            new Vector2(0.7f, 0.7f), new Vector2(-0.7f, 0.7f),
            new Vector2(0.7f, -0.7f), new Vector2(-0.7f, -0.7f)
        };
        
        foreach (Vector2 direction in directions)
        {
            RaycastHit2D hit = Physics2D.Raycast(
                transform.position, 
                direction, 
                checkDistance, 
                tilemapLayer
            );
            
            if (hit.collider != null)
            {
                // Нашли коллизию с тайлмапом - отталкиваем игрока
                Vector2 pushDirection = -hit.normal;
                rb.MovePosition(rb.position + pushDirection * pushForce * Time.fixedDeltaTime);
                Debug.Log("Исправлено застревание в направлении: " + direction);
                break;
            }
        }
    }
    
    // Визуализация лучей в редакторе
    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;
        
        Gizmos.color = Color.yellow;
        Vector2[] directions = {
            Vector2.up, Vector2.down, Vector2.left, Vector2.right,
            new Vector2(0.7f, 0.7f), new Vector2(-0.7f, 0.7f),
            new Vector2(0.7f, -0.7f), new Vector2(-0.7f, -0.7f)
        };
        
        foreach (Vector2 direction in directions)
        {
            Gizmos.DrawRay(transform.position, direction * checkDistance);
        }
    }
}