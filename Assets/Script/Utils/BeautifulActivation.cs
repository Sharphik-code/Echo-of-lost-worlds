using System.Collections;
using UnityEngine;
using UnityEngine.UI; // для Graphic (Image, Text и др.)

/// <summary>
/// Скрипт для красивой автоматической анимации при активации объекта.
/// Поддерживает эффекты: изменение прозрачности (Fade), масштабирование (Scale) и оба сразу.
/// </summary>
public class BeautifulActivation : MonoBehaviour
{
    [Header("Основные настройки")]
    [Tooltip("Длительность эффекта (сек)")]
    public float duration = 0.5f;
    [Tooltip("Задержка перед началом эффекта (сек)")]
    public float delay = 0f;
    [Tooltip("Анимационная кривая (0 -> начало, 1 -> конец)")]
    public AnimationCurve curve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Тип эффекта")]
    public EffectType effectType = EffectType.Both;

    [Header("Автоматический запуск")]
    [Tooltip("Автоматически запускать анимацию появления при активации объекта (OnEnable)")]
    public bool autoPlayOnEnable = true;
    [Tooltip("При старте сцены установить объект в неактивное состояние (alpha=0, scale=0)")]
    public bool disableOnStart = false;
    [Tooltip("После завершения Hide() выключить объект (gameObject.SetActive(false))")]
    public bool disableAfterHide = true;

    [Header("Дополнительно")]
    [Tooltip("Сбрасывать ли состояние в 0 перед Show() (иначе анимация начнётся с текущих значений)")]
    public bool resetOnShow = true;
    [Tooltip("Игнорировать Time.timeScale (для UI)")]
    public bool useUnscaledTime = false;

    // Компоненты для работы
    private CanvasGroup canvasGroup;
    private SpriteRenderer spriteRenderer;
    private Graphic graphic; // для UI элементов (Image, Text и др.)
    private Transform trans;
    private Vector3 originalScale;

    // Перечисление типов эффекта
    public enum EffectType
    {
        Fade,   // только прозрачность
        Scale,  // только масштаб
        Both    // и прозрачность, и масштаб
    }

    private void Awake()
    {
        trans = transform;
        originalScale = trans.localScale;

        // Пытаемся найти подходящие компоненты для прозрачности (в порядке приоритета)
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            graphic = GetComponent<Graphic>();
    }

    private void Start()
    {
        if (disableOnStart)
        {
            SetAlpha(0f);
            if (effectType != EffectType.Fade)
                trans.localScale = Vector3.zero;
        }
    }

    private void OnEnable()
    {
        if (autoPlayOnEnable)
        {
            Show();
        }
    }

    /// <summary> Показать объект с эффектом </summary>
    public void Show()
    {
        StopAllCoroutines();
        StartCoroutine(ShowCoroutine());
    }

    /// <summary> Скрыть объект с эффектом </summary>
    public void Hide()
    {
        StopAllCoroutines();
        StartCoroutine(HideCoroutine());
    }

    private IEnumerator ShowCoroutine()
    {
        // Убедимся, что объект включен (на случай, если вызвали Show вручную)
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        if (delay > 0f)
            yield return Wait(delay);

        // Если нужно, сбрасываем начальное состояние
        if (resetOnShow)
        {
            SetAlpha(0f);
            if (effectType != EffectType.Fade)
                trans.localScale = Vector3.zero;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float curveValue = curve.Evaluate(t); // значение по кривой

            // Применяем эффекты
            if (effectType == EffectType.Fade || effectType == EffectType.Both)
                SetAlpha(Mathf.Lerp(0f, 1f, curveValue));

            if (effectType == EffectType.Scale || effectType == EffectType.Both)
                trans.localScale = Vector3.Lerp(Vector3.zero, originalScale, curveValue);

            yield return null;
        }

        // Финальное состояние (гарантия точности)
        if (effectType == EffectType.Fade || effectType == EffectType.Both)
            SetAlpha(1f);
        if (effectType == EffectType.Scale || effectType == EffectType.Both)
            trans.localScale = originalScale;
    }

    private IEnumerator HideCoroutine()
    {
        if (delay > 0f)
            yield return Wait(delay);

        float elapsed = 0f;
        // Запоминаем начальные значения (текущие)
        float startAlpha = GetCurrentAlpha();
        Vector3 startScale = trans.localScale;

        while (elapsed < duration)
        {
            elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float curveValue = curve.Evaluate(t); // кривая применяется в обратном направлении

            if (effectType == EffectType.Fade || effectType == EffectType.Both)
                SetAlpha(Mathf.Lerp(startAlpha, 0f, curveValue));

            if (effectType == EffectType.Scale || effectType == EffectType.Both)
                trans.localScale = Vector3.Lerp(startScale, Vector3.zero, curveValue);

            yield return null;
        }

        // Финальное состояние
        if (effectType == EffectType.Fade || effectType == EffectType.Both)
            SetAlpha(0f);
        if (effectType == EffectType.Scale || effectType == EffectType.Both)
            trans.localScale = Vector3.zero;

        if (disableAfterHide)
            gameObject.SetActive(false);
    }

    // Вспомогательный метод для ожидания с учётом unscaledTime
    private IEnumerator Wait(float time)
    {
        if (useUnscaledTime)
        {
            float start = Time.unscaledTime;
            while (Time.unscaledTime < start + time)
                yield return null;
        }
        else
        {
            yield return new WaitForSeconds(time);
        }
    }

    // Установка альфа-канала для доступного компонента
    private void SetAlpha(float alpha)
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = alpha;
        }
        else if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = alpha;
            spriteRenderer.color = c;
        }
        else if (graphic != null)
        {
            Color c = graphic.color;
            c.a = alpha;
            graphic.color = c;
        }
    }

    // Получение текущего значения альфа (для Hide, чтобы плавно уходить с текущего)
    private float GetCurrentAlpha()
    {
        if (canvasGroup != null)
            return canvasGroup.alpha;
        if (spriteRenderer != null)
            return spriteRenderer.color.a;
        if (graphic != null)
            return graphic.color.a;
        return 1f; // если компонента нет, считаем что объект видим
    }
}