using UnityEngine;

public class ChaoticBat : MonoBehaviour
{
    [Header("Настройки полёта")]
    [SerializeField] private float speed = 2f;               // скорость перемещения
    [SerializeField] private float noiseScale = 0.5f;        // масштаб шума (чем больше, тем резче смена направления)
    [SerializeField] private float amplitudeX = 1.5f;        // амплитуда хаотичности по горизонтали
    [SerializeField] private float amplitudeY = 1f;          // амплитуда хаотичности по вертикали
    [SerializeField] private Vector2 startPosition;          // исходная точка (необязательно, если используется начальная позиция объекта)

    [Header("Отражение спрайта")]
    [SerializeField] private SpriteRenderer spriteRenderer;  // для поворота мыши в сторону движения
    [SerializeField] private bool flipSprite = true;

    private Rigidbody2D rb;
    private float noiseOffsetX;
    private float noiseOffsetY;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        rb.gravityScale = 0f;            // летучая мышь не падает
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        // если спрайт не назначен, попробуем взять автоматически
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        
        // запоминаем стартовую позицию, если она не задана явно
        if (startPosition == Vector2.zero)
            startPosition = transform.position;
        
        // случайные сдвиги для шума, чтобы каждая мышь двигалась по-своему
        noiseOffsetX = Random.Range(0f, 1000f);
        noiseOffsetY = Random.Range(0f, 1000f);
    }

    private void Update()
    {
        // генерируем плавные случайные координаты относительно стартовой позиции
        float t = Time.time * noiseScale;
        float perlinX = Mathf.PerlinNoise(t + noiseOffsetX, 0f) * 2f - 1f;  // диапазон [-1, 1]
        float perlinY = Mathf.PerlinNoise(0f, t + noiseOffsetY) * 2f - 1f;

        Vector2 targetPos = startPosition + new Vector2(perlinX * amplitudeX, perlinY * amplitudeY);
        Vector2 direction = (targetPos - (Vector2)transform.position).normalized;

        // двигаем мышь с помощью физики
        rb.linearVelocity = direction * speed;

        // поворачиваем спрайт в сторону движения
        if (flipSprite && spriteRenderer != null && Mathf.Abs(direction.x) > 0.01f)
        {
            spriteRenderer.flipX = direction.x > 0;
        }
    }

    // Для отладки: можно визуализировать стартовую позицию и область блуждания
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(Application.isPlaying ? startPosition : (Vector2)transform.position, 0.2f);
        Gizmos.color = new Color(1, 1, 0, 0.2f);
        Gizmos.DrawWireCube(Application.isPlaying ? startPosition : (Vector2)transform.position, 
                           new Vector2(amplitudeX * 2f, amplitudeY * 2f));
    }
}