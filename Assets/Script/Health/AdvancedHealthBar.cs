using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

public class AdvancedHealthBar : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float healthAnimDuration = 0.2f;
    [SerializeField] private float damageAnimDuration = 0.8f;
    [SerializeField] private float healAnimDuration = 0.4f;
    [SerializeField] private float damageDelay = 0.3f;
    
    [Header("Visual Effects")]
    [SerializeField] private Gradient healthGradient = new Gradient();
    [SerializeField] private bool showDamageEffect = true;
    [SerializeField] private bool showHealEffect = true;
    
    // Автоматически создаваемые слайдеры
    private Slider mainSlider;
    private Slider damageSlider;
    private Slider healSlider;
    private CanvasGroup canvasGroup;
    
    private float previousHealth;
    private bool isInitialized = false;

    void Start()
    {
        InitializeHealthBar();
    }

    private void InitializeHealthBar()
    {
        if (isInitialized) return;
        
        mainSlider = GetComponent<Slider>();
        if (mainSlider == null)
        {
            Debug.LogError("AdvancedHealthBar requires a Slider component!");
            return;
        }

        // Создаем слайдер для анимации урона
        if (showDamageEffect)
        {
            damageSlider = CreateSecondarySlider("DamageSlider", new Color(1f, 0.3f, 0.3f, 0.7f), 1);
        }
        
        // Создаем слайдер для анимации лечения
        if (showHealEffect)
        {
            healSlider = CreateSecondarySlider("HealSlider", new Color(0.3f, 1f, 0.3f, 0.5f), 2);
        }

        // Настраиваем основной слайдер
        SetupMainSlider();
        
        previousHealth = mainSlider.value;
        isInitialized = true;
    }

    private Slider CreateSecondarySlider(string name, Color color, int siblingIndex)
    {
        // Создаем новый GameObject для слайдера
        GameObject sliderGO = new GameObject(name);
        sliderGO.transform.SetParent(transform.parent);
        sliderGO.transform.SetSiblingIndex(siblingIndex);
        
        // Копируем transform и rect transform
        sliderGO.transform.position = transform.position;
        sliderGO.transform.localScale = transform.localScale;
        
        RectTransform originalRT = GetComponent<RectTransform>();
        RectTransform newRT = sliderGO.AddComponent<RectTransform>();
        newRT.sizeDelta = originalRT.sizeDelta;
        newRT.anchorMin = originalRT.anchorMin;
        newRT.anchorMax = originalRT.anchorMax;
        newRT.anchoredPosition = originalRT.anchoredPosition;
        newRT.pivot = originalRT.pivot;
        
        // Добавляем компоненты
        Slider newSlider = sliderGO.AddComponent<Slider>();
        CanvasGroup cg = sliderGO.AddComponent<CanvasGroup>();
        
        // Настраиваем слайдер
        newSlider.direction = mainSlider.direction;
        newSlider.minValue = mainSlider.minValue;
        newSlider.maxValue = mainSlider.maxValue;
        newSlider.value = mainSlider.value;
        
        // Создаем background
        GameObject bgGO = new GameObject("Background");
        bgGO.transform.SetParent(sliderGO.transform);
        Image bgImage = bgGO.AddComponent<Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.3f);
        
        // Создаем fill area и fill
        GameObject fillAreaGO = new GameObject("Fill Area");
        fillAreaGO.transform.SetParent(sliderGO.transform);
        RectTransform fillAreaRT = fillAreaGO.AddComponent<RectTransform>();
        fillAreaRT.anchorMin = new Vector2(0, 0.25f);
        fillAreaRT.anchorMax = new Vector2(1, 0.75f);
        fillAreaRT.offsetMin = Vector2.zero;
        fillAreaRT.offsetMax = Vector2.zero;
        
        GameObject fillGO = new GameObject("Fill");
        fillGO.transform.SetParent(fillAreaGO.transform);
        Image fillImage = fillGO.AddComponent<Image>();
        fillImage.color = color;
        fillImage.rectTransform.anchorMin = Vector2.zero;
        fillImage.rectTransform.anchorMax = Vector2.one;
        fillImage.rectTransform.offsetMin = Vector2.zero;
        fillImage.rectTransform.offsetMax = Vector2.zero;
        
        // Настраиваем fill для слайдера
        newSlider.fillRect = fillImage.rectTransform;
        
        return newSlider;
    }

    private void SetupMainSlider()
    {
        // Убеждаемся, что у основного слайдера есть Image для fill
        if (mainSlider.fillRect != null)
        {
            Image fillImage = mainSlider.fillRect.GetComponent<Image>();
            if (fillImage != null)
            {
                // Настраиваем градиент
                UpdateHealthColor(mainSlider.value);
            }
        }
    }

    public void UpdateHealthBar(float currentHealth, float maxHealth = 1f)
    {
        if (!isInitialized) InitializeHealthBar();
        
        float normalizedHealth = currentHealth / maxHealth;
        bool isHealing = normalizedHealth > previousHealth;
        
        // Обновляем цвет здоровья
        UpdateHealthColor(normalizedHealth);
        
        if (isHealing)
        {
            OnHeal(normalizedHealth);
        }
        else
        {
            OnDamage(normalizedHealth);
        }
        
        previousHealth = normalizedHealth;
    }

    public void UpdateHealthBarDirect(float normalizedHealth)
    {
        if (!isInitialized) InitializeHealthBar();
        
        bool isHealing = normalizedHealth > previousHealth;
        
        // Обновляем цвет здоровья
        UpdateHealthColor(normalizedHealth);
        
        if (isHealing)
        {
            OnHeal(normalizedHealth);
        }
        else
        {
            OnDamage(normalizedHealth);
        }
        
        previousHealth = normalizedHealth;
    }

    private void UpdateHealthColor(float healthPercent)
    {
        if (mainSlider.fillRect != null)
        {
            Image fillImage = mainSlider.fillRect.GetComponent<Image>();
            if (fillImage != null && healthGradient != null)
            {
                fillImage.color = healthGradient.Evaluate(healthPercent);
            }
        }
    }

    private void OnHeal(float targetHealth)
    {
        // Анимация основного здоровья
        mainSlider.DOValue(targetHealth, healthAnimDuration)
            .SetEase(Ease.OutQuad);
        
        // Анимация лечения (зеленый слайдер)
        if (healSlider != null)
        {
            healSlider.value = previousHealth;
            healSlider.DOValue(targetHealth, healAnimDuration)
                .SetEase(Ease.OutQuad);
        }
    }

    private void OnDamage(float targetHealth)
    {
        // Анимация основного здоровья
        mainSlider.DOValue(targetHealth, healthAnimDuration)
            .SetEase(Ease.OutQuad);
        
        // Анимация урона (красный слайдер с задержкой)
        if (damageSlider != null)
        {
            damageSlider.value = previousHealth;
            damageSlider.DOValue(targetHealth, damageAnimDuration)
                .SetDelay(damageDelay)
                .SetEase(Ease.OutQuad);
        }
    }

    // Метод для быстрого обновления без нормализации
    public void SetHealth(float value)
    {
        if (!isInitialized) InitializeHealthBar();
        UpdateHealthBarDirect(value);
    }

    // Включить/выключить видимость health bar
    public void ShowHealthBar(bool show, float fadeDuration = 0.3f)
    {
        if (!isInitialized) InitializeHealthBar();
        
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        
        canvasGroup.DOFade(show ? 1f : 0f, fadeDuration);
    }

    void OnDestroy()
    {
        // Очистка при уничтожении объекта
        if (damageSlider != null && damageSlider.gameObject != null)
            Destroy(damageSlider.gameObject);
        if (healSlider != null && healSlider.gameObject != null)
            Destroy(healSlider.gameObject);
    }
}