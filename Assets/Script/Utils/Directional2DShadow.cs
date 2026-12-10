using UnityEngine;

public class Directional2DShadow : MonoBehaviour
{
    [Header("Shadow Settings")]
    public float shadowLength = 0.3f;
    public Vector2 lightDirection = new Vector2(0.5f, -1f).normalized;
    public Color shadowColor = new Color(0, 0, 0, 0.4f);
    
    [Header("Size Inheritance")]
    public bool inheritScale = true;
    public bool inheritFlip = true;
    public Vector2 sizeMultiplier = Vector2.one;
    
    [Header("Perspective Settings")]
    public bool enablePerspective = false;
    public float perspectiveIntensity = 0.5f;
    public AnimationCurve perspectiveCurve = AnimationCurve.Linear(0, 0, 1, 1);
    
    [Header("Advanced Shadow Settings")]
    public float blurRadius = 0.1f;
    public int blurQuality = 3;
    public bool fadeWithDistance = false;
    public AnimationCurve fadeCurve = AnimationCurve.Linear(0, 1, 1, 0);
    
    [Header("Sorting Settings")]
    public string sortingLayerName = "Default";
    public int orderInLayer = -1;
    public bool useParentSorting = true;
    
    [Header("Visual Settings")]
    public bool copySprite = true;
    
    private GameObject shadow;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer shadowRenderer;
    private Vector3 originalScale;
    private Vector3 originalParentScale;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
        originalParentScale = transform.parent != null ? transform.parent.localScale : Vector3.one;
        CreateShadow();
    }

    void CreateShadow()
    {
        // Удаляем старую тень если есть
        if (shadow != null)
            Destroy(shadow);

        // Создаем объект тени
        shadow = new GameObject("2D_Shadow");
        shadow.transform.SetParent(transform);
        shadow.transform.localPosition = Vector3.zero;
        shadow.transform.localRotation = Quaternion.identity;
        
        // Настраиваем рендерер тени
        shadowRenderer = shadow.AddComponent<SpriteRenderer>();
        shadowRenderer.sprite = copySprite ? spriteRenderer.sprite : null;
        shadowRenderer.color = shadowColor;
        
        // Наследуем масштаб
        UpdateShadowScale();
        
        // Настраиваем сортировку
        UpdateShadowSorting();
        
        UpdateShadowPosition();
        
        //Debug.Log($"Shadow created. Sorting: {shadowRenderer.sortingLayerName}, Order: {shadowRenderer.sortingOrder}");
    }

    void Update()
    {
        if (shadow == null) return;
        
        // Обновляем спрайт
        if (copySprite && spriteRenderer.sprite != null)
        {
            shadowRenderer.sprite = spriteRenderer.sprite;
        }
        
        // Обновляем масштаб
        UpdateShadowScale();
        
        // Обновляем сортировку
        UpdateShadowSorting();
        
        // Обновляем отзеркаливание
        if (inheritFlip)
        {
            shadowRenderer.flipX = spriteRenderer.flipX;
            shadowRenderer.flipY = spriteRenderer.flipY;
        }
        
        // Обновляем позицию и перспективу
        UpdateShadowPosition();
        UpdateShadowPerspective();
        UpdateShadowAppearance();
    }

    void UpdateShadowScale()
    {
        if (shadow == null) return;
        
        if (inheritScale)
        {
            // Наследуем масштаб родителя с учетом множителя
            Vector3 parentScale = transform.parent != null ? transform.parent.localScale : Vector3.one;
            Vector3 inheritedScale = new Vector3(
                originalScale.x * parentScale.x * sizeMultiplier.x,
                originalScale.y * parentScale.y * sizeMultiplier.y,
                originalScale.z
            );
            
            shadow.transform.localScale = inheritedScale;
        }
        else
        {
            // Используем оригинальный масштаб с множителем
            shadow.transform.localScale = new Vector3(
                originalScale.x * sizeMultiplier.x,
                originalScale.y * sizeMultiplier.y,
                originalScale.z
            );
        }
    }

    void UpdateShadowSorting()
    {
        if (shadowRenderer == null) return;
        
        if (useParentSorting)
        {
            shadowRenderer.sortingLayerName = spriteRenderer.sortingLayerName;
            shadowRenderer.sortingOrder = spriteRenderer.sortingOrder - 1;
        }
        else
        {
            shadowRenderer.sortingLayerName = sortingLayerName;
            shadowRenderer.sortingOrder = orderInLayer;
        }
    }

    void UpdateShadowPosition()
    {
        if (shadow == null) return;
        
        Vector3 basePosition = (Vector3)(lightDirection * shadowLength);
        
        // Применяем перспективное искажение если включено
        if (enablePerspective)
        {
            // Вычисляем фактор перспективы на основе направления
            float perspectiveFactor = perspectiveCurve.Evaluate(perspectiveIntensity);
            
            // Добавляем искажение позиции для перспективы
            Vector3 perspectiveOffset = new Vector3(
                lightDirection.x * perspectiveFactor * 0.2f,
                lightDirection.y * perspectiveFactor * 0.1f,
                0
            );
            
            shadow.transform.localPosition = basePosition + perspectiveOffset;
        }
        else
        {
            shadow.transform.localPosition = basePosition;
        }
    }

    void UpdateShadowPerspective()
    {
        if (!enablePerspective || shadow == null) return;
        
        // Вычисляем фактор перспективы
        float perspectiveFactor = perspectiveCurve.Evaluate(perspectiveIntensity);
        
        // Применяем перспективное искажение к масштабу
        Vector3 perspectiveScale = shadow.transform.localScale;
        perspectiveScale.x *= (1 + perspectiveFactor * 0.3f);
        perspectiveScale.y *= (1 - perspectiveFactor * 0.1f);
        
        shadow.transform.localScale = perspectiveScale;
        
        // Наклон тени для эффекта перспективы
        float skewAmount = perspectiveFactor * 10f;
        shadow.transform.localRotation = Quaternion.Euler(0, 0, skewAmount);
    }

    void UpdateShadowAppearance()
    {
        if (shadowRenderer == null) return;
        
        Color finalColor = shadowColor;
        
        // Затемнение с расстоянием
        if (fadeWithDistance)
        {
            float distanceFactor = shadowLength * 2f; // Нормализуем фактор расстояния
            float alphaMultiplier = fadeCurve.Evaluate(Mathf.Clamp01(distanceFactor));
            finalColor.a = shadowColor.a * alphaMultiplier;
        }
        
        shadowRenderer.color = finalColor;
    }

    // Методы для управления тенью
    
    public void SetShadowColor(Color newColor)
    {
        shadowColor = newColor;
        if (shadowRenderer != null)
            shadowRenderer.color = shadowColor;
    }
    
    public void SetShadowLength(float newLength)
    {
        shadowLength = newLength;
    }
    
    public void SetLightDirection(Vector2 newDirection)
    {
        lightDirection = newDirection.normalized;
    }
    
    public void SetSizeMultiplier(Vector2 multiplier)
    {
        sizeMultiplier = multiplier;
    }
    
    public void SetInheritScale(bool inherit)
    {
        inheritScale = inherit;
    }
    
    public void SetInheritFlip(bool inherit)
    {
        inheritFlip = inherit;
    }
    
    public void SetPerspectiveEnabled(bool enabled)
    {
        enablePerspective = enabled;
        if (!enabled && shadow != null)
        {
            // Сбрасываем rotation при отключении перспективы
            shadow.transform.localRotation = Quaternion.identity;
        }
    }
    
    public void SetPerspectiveIntensity(float intensity)
    {
        perspectiveIntensity = Mathf.Clamp01(intensity);
    }
    
    public void SetFadeWithDistance(bool fade)
    {
        fadeWithDistance = fade;
    }

    // Методы для управления сортировкой
    public void SetSortingLayer(string layerName)
    {
        sortingLayerName = layerName;
        useParentSorting = false;
        
        if (shadowRenderer != null)
            shadowRenderer.sortingLayerName = layerName;
    }
    
    public void SetOrderInLayer(int order)
    {
        orderInLayer = order;
        useParentSorting = false;
        
        if (shadowRenderer != null)
            shadowRenderer.sortingOrder = order;
    }
    
    public void UseParentSorting(bool useParent)
    {
        useParentSorting = useParent;
    }

    // Вспомогательные методы
    
    [ContextMenu("Update Shadow Immediately")]
    public void UpdateShadowImmediately()
    {
        if (shadow != null)
        {
            UpdateShadowScale();
            UpdateShadowSorting();
            UpdateShadowPosition();
            UpdateShadowPerspective();
            UpdateShadowAppearance();
        }
    }
    
    [ContextMenu("Recreate Shadow")]
    public void RecreateShadow()
    {
        CreateShadow();
    }

    void OnDestroy()
    {
        if (shadow != null)
            Destroy(shadow);
    }
    
    void OnEnable()
    {
        if (shadow == null && spriteRenderer != null)
            CreateShadow();
        else if (shadow != null)
            shadow.SetActive(true);
    }
    
    void OnDisable()
    {
        if (shadow != null)
            shadow.SetActive(false);
    }
    
    // Визуализация в редакторе
    void OnDrawGizmosSelected()
    {
        if (shadow != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, shadow.transform.position);
            
            if (enablePerspective)
            {
                Gizmos.color = Color.red;
                Vector3 perspectiveDirection = (shadow.transform.position - transform.position).normalized;
                Vector3 headPoint = shadow.transform.position + perspectiveDirection * 0.3f;
                Gizmos.DrawLine(shadow.transform.position, headPoint);
            }
        }
    }
}