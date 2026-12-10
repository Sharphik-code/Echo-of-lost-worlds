using UnityEngine;

public class TabTransparencyController : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    
    [Header("Настройки прозрачности")]
    [SerializeField] private float pressedAlpha = 1f;    // Максимальная прозрачность (непрозрачный)
    [SerializeField] private float releasedAlpha = 0f;   // Минимальная прозрачность (полностью прозрачный)
    
    void Start()
    {
        // Получаем компонент SpriteRenderer
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Проверяем, что компонент существует
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer не найден на объекте: " + gameObject.name);
        }
        
        // Устанавливаем начальную прозрачность (когда Tab не нажата)
        SetAlpha(releasedAlpha);
    }
    
    void Update()
    {
        // Проверяем нажата ли клавиша Tab
        if (Input.GetKey(KeyCode.Tab))
        {
            // Если Tab нажата - максимальная прозрачность
            SetAlpha(pressedAlpha);
        }
        else
        {
            // Если Tab не нажата - минимальная прозрачность
            SetAlpha(releasedAlpha);
        }
    }
    
    // Метод для установки прозрачности
    private void SetAlpha(float alpha)
    {
        if (spriteRenderer != null)
        {
            Color currentColor = spriteRenderer.color;
            currentColor.a = alpha;
            spriteRenderer.color = currentColor;
        }
    }
}