using UnityEngine;

public class PlatformShakeOnTouch : MonoBehaviour
{
    [Header("Настройки дрожания")]
    public float shakeMagnitude = 0.03f;
    public float shakeSpeed = 15f;
    
    private Vector3 originalPosition;
    private bool isPlayerTouching = false;
    private float shakeTimer;
    private Vector3 randomOffset;

    void Start()
    {
        // Сохраняем исходную позицию
        originalPosition = transform.position;
    }

    void Update()
    {
        if (isPlayerTouching)
        {
            // Обновляем таймер для плавного дрожания
            shakeTimer += Time.deltaTime * shakeSpeed;
            
            // Генерируем новое смещение с периодичностью
            if (shakeTimer >= 1f)
            {
                randomOffset = Random.insideUnitSphere * shakeMagnitude;
                // Обнуляем Z для 2D, чтобы не было смещения в глубину
                randomOffset.z = 0;
                shakeTimer = 0f;
            }
            
            // Применяем дрожание к платформе
            transform.position = originalPosition + randomOffset;
        }
        else
        {
            // Возвращаем платформу в исходную позицию
            transform.position = originalPosition;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Начинаем дрожание при касании игрока
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerTouching = true;
            originalPosition = transform.position; // Обновляем базовую позицию
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        // Прекращаем дрожание когда игрок уходит
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerTouching = false;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        // Продолжаем дрожание пока игрок на платформе
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerTouching = true;
            // Периодически обновляем базовую позицию на случай движения платформы
            if (Time.frameCount % 30 == 0)
            {
                originalPosition = transform.position - randomOffset;
            }
        }
    }
}