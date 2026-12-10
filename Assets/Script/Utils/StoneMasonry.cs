using UnityEngine;
using UnityEngine.UI;

public class StoneMasonry : MonoBehaviour
{
    [Header("Настройки взаимодействия")]
    public KeyCode interactKey = KeyCode.E;
    public int stoneMasonryCost = 1;

    [Header("Визуальные элементы")]
    public GameObject tooltipUI;
    public Sprite upgradedSprite; 
    public Collider2D masonryCollider; // Collider который активируется после постройки

    private SpriteRenderer spriteRenderer;
    private bool isUpgraded = false;
    private bool playerInRange = false;
    private bool isBlinking = false;
    private float blinkTimer = 0f;
    private Color originalColor;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        HideTooltip();
        
        // Отключаем collider до постройки
        if (masonryCollider != null)
            masonryCollider.enabled = false;
    }

    private void Update()
    {
        if (playerInRange && !isUpgraded)
        {
            if (Input.GetKeyDown(interactKey))
            {
                TryUpgradeObject();
            }
        }

        // Анимация мигания до постройки
        if (!isUpgraded && isBlinking)
        {
            UpdateBlinking();
        }
    }

    private void TryUpgradeObject()
    {
        // Проверяем наличие каменной кладки в ResourceManager
        bool hasStoneMasonry = ResourceManager.Instance.TryUseStoneMasonry(stoneMasonryCost);

        if (hasStoneMasonry)
        {
            UpgradeObject();
            Debug.Log("Каменная кладка построена!");
        }
        else
        {
            Debug.Log($"Необходимо {stoneMasonryCost} каменной кладки в инвентаре!");
            // Можно добавить визуальную/звуковую обратную связь
        }
    }

    private void UpgradeObject()
    {
        isUpgraded = true;
        isBlinking = false;
        HideTooltip();

        // Возвращаем нормальный цвет
        spriteRenderer.color = originalColor;

        // Меняем спрайт если нужно
        if (upgradedSprite != null)
        {
            spriteRenderer.sprite = upgradedSprite;
        }

        // Активируем collider после постройки
        if (masonryCollider != null)
            masonryCollider.enabled = true;

        // Вызываем событие постройки
        OnMasonryBuilt();
    }

    private void UpdateBlinking()
    {
        blinkTimer += Time.deltaTime;
        float alpha = Mathf.PingPong(blinkTimer * 2f, 0.6f) + 0.4f; // Мигание между 0.4 и 1.0 прозрачности
        
        Color newColor = originalColor;
        newColor.a = alpha;
        spriteRenderer.color = newColor;
    }

    private void OnMasonryBuilt()
    {
        // Здесь можно добавить логику, которая выполняется после постройки каменной кладки
        // Например: уведомить другие системы, добавить бонусы и т.д.
    }

    private void ShowTooltip()
    {
        if (tooltipUI != null) 
        {
            tooltipUI.SetActive(true);
            UpdateTooltipText();
        }
        
        // Запускаем мигание когда игрок в зоне и объект не построен
        if (!isUpgraded)
        {
            isBlinking = true;
            blinkTimer = 0f;
        }
    }

    private void UpdateTooltipText()
    {
        Text tooltipText = tooltipUI.GetComponentInChildren<Text>();
        if (tooltipText != null)
        {
            tooltipText.text = $"Нажмите {interactKey} чтобы построить\n(требуется: {stoneMasonryCost} каменная кладка)";
        }
    }

    private void HideTooltip()
    {
        if (tooltipUI != null) 
            tooltipUI.SetActive(false);
        
        // Останавливаем мигание когда игрок уходит
        isBlinking = false;
        
        // Возвращаем нормальную прозрачность
        if (!isUpgraded)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isUpgraded)
        {
            playerInRange = true;
            ShowTooltip();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            HideTooltip();
        }
    }

    // Методы для проверки состояния
    public bool IsUpgraded()
    {
        return isUpgraded;
    }

    public bool IsPlayerInRange()
    {
        return playerInRange;
    }
}