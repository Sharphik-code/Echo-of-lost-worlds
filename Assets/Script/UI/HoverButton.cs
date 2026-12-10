using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HoverButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Настройки анимации")]
    public float scaleMultiplier = 1.2f; // Множитель увеличения
    public float animationDuration = 0.2f; // Длительность анимации
    
    private Vector3 originalScale;
    private Vector3 targetScale;
    private bool isHovering = false;
    private float animationTimer = 0f;

    void Start()
    {
        // Сохраняем оригинальный размер
        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    void Update()
    {
        // Плавная анимация изменения размера
        if (transform.localScale != targetScale)
        {
            animationTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(animationTimer / animationDuration);
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, progress);
        }
    }

    // Вызывается при наведении курсора
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        targetScale = originalScale * scaleMultiplier;
        animationTimer = 0f;
    }

    // Вызывается при уходе курсора
    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        targetScale = originalScale;
        animationTimer = 0f;
    }
}