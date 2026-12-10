using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GlitchManager : MonoBehaviour
{
    [Header("Glitch Settings")]
    public GlitchController glitchController;
    public float defaultDuration = 2f;
    public float maxIntensity = 0.5f;

    [Header("Scheduled Activations")]
    public List<ScheduledGlitch> scheduledGlitches = new List<ScheduledGlitch>();

    private Coroutine currentGlitchCoroutine;
    private List<Coroutine> scheduledCoroutines = new List<Coroutine>();
    private bool isInitialized = false;

    [System.Serializable]
    public class ScheduledGlitch
    {
        public float activateAtSecond = 10f;
        public float duration = 2f;
        public float intensity = 0.5f;
        public bool oneTimeOnly = true;
        [HideInInspector] public bool hasActivated = false;
    }

    void Start()
    {
        Initialize();
    }

    void Initialize()
    {
        if (isInitialized) return;

        // Автоматически находим GlitchController если не назначен в инспекторе
        if (glitchController == null)
        {
            glitchController = FindObjectOfType<GlitchController>();
        }

        // Убеждаемся, что глюки выключены при старте
        if (glitchController != null)
        {
            glitchController.intensity = 0f;
        }

        // Запускаем все запланированные активации
        StartAllScheduledGlitches();
        
        isInitialized = true;
    }

    // Основная функция для активации глюков
    public void ActivateGlitch(float duration = 0f, float intensity = -1f)
    {
        if (!isInitialized) Initialize();

        // Используем значения по умолчанию если не указаны
        float actualDuration = duration > 0 ? duration : defaultDuration;
        float actualIntensity = intensity >= 0 ? intensity : maxIntensity;

        // Останавливаем предыдущую корутину если она активна
        if (currentGlitchCoroutine != null)
        {
            StopCoroutine(currentGlitchCoroutine);
        }

        // Запускаем новую корутину
        currentGlitchCoroutine = StartCoroutine(GlitchRoutine(actualDuration, actualIntensity));
    }

    // Функция для быстрой активации с настройками по умолчанию
    public void ActivateGlitch()
    {
        ActivateGlitch(defaultDuration, maxIntensity);
    }

    // Запланировать активацию глюков на определенной секунде
    public void ScheduleGlitchAtTime(float activateAtSecond, float duration = 0f, float intensity = -1f)
    {
        if (!isInitialized) Initialize();

        float actualDuration = duration > 0 ? duration : defaultDuration;
        float actualIntensity = intensity >= 0 ? intensity : maxIntensity;

        Coroutine coroutine = StartCoroutine(ScheduledGlitchRoutine(activateAtSecond, actualDuration, actualIntensity));
        scheduledCoroutines.Add(coroutine);
    }

    // Запускает все запланированные глюки из списка в инспекторе
    private void StartAllScheduledGlitches()
    {
        foreach (ScheduledGlitch glitch in scheduledGlitches)
        {
            if (!glitch.oneTimeOnly || !glitch.hasActivated)
            {
                Coroutine coroutine = StartCoroutine(ScheduledGlitchFromListRoutine(glitch));
                scheduledCoroutines.Add(coroutine);
            }
        }
    }

    // Корутина для запланированного глюка из списка
    private IEnumerator ScheduledGlitchFromListRoutine(ScheduledGlitch glitch)
    {
        if (glitch.activateAtSecond > 0)
        {
            // Ждем нужное количество секунд от старта
            yield return new WaitForSeconds(glitch.activateAtSecond);
        }

        // Проверяем, не был ли глюк отменен за время ожидания
        if (this == null || glitchController == null) yield break;

        // Активируем глюк
        ActivateGlitch(glitch.duration, glitch.intensity);
        glitch.hasActivated = true;

        // Если глюк повторяющийся, перезапускаем корутину
        if (!glitch.oneTimeOnly)
        {
            StartCoroutine(ScheduledGlitchFromListRoutine(glitch));
        }
    }

    // Корутина для запланированной активации
    private IEnumerator ScheduledGlitchRoutine(float activateAtSecond, float duration, float intensity)
    {
        if (activateAtSecond > 0)
        {
            // Ждем нужное количество секунд от старта
            yield return new WaitForSeconds(activateAtSecond);
        }

        // Проверяем, не был ли глюк отменен за время ожидания
        if (this == null || glitchController == null) yield break;

        // Активируем глюк
        ActivateGlitch(duration, intensity);
    }

    // Корутина для управления глюками
    private IEnumerator GlitchRoutine(float duration, float intensity)
    {
        if (glitchController == null)
        {
            Debug.LogWarning("GlitchController не найден!");
            yield break;
        }

        //Debug.Log($"Glitch started at: {Time.time}, duration: {duration}, intensity: {intensity}");

        // Плавное включение глюков
        float timer = 0f;
        float fadeInTime = duration * 0.2f; // 20% времени на включение

        while (timer < fadeInTime)
        {
            timer += Time.deltaTime;
            glitchController.intensity = Mathf.Lerp(0f, intensity, timer / fadeInTime);
            yield return null;
        }

        glitchController.intensity = intensity;

        // Ждем основное время
        yield return new WaitForSeconds(duration * 0.6f); // 60% времени на основную фазу

        // Плавное выключение глюков
        timer = 0f;
        float fadeOutTime = duration * 0.2f; // 20% времени на выключение

        while (timer < fadeOutTime)
        {
            timer += Time.deltaTime;
            glitchController.intensity = Mathf.Lerp(intensity, 0f, timer / fadeOutTime);
            yield return null;
        }

        // Гарантируем, что интенсивность вернулась к 0
        glitchController.intensity = 0f;
        currentGlitchCoroutine = null;
        
        //Debug.Log($"Glitch ended at: {Time.time}");
    }

    // Функция для немедленного выключения глюков
    public void StopGlitchImmediately()
    {
        if (currentGlitchCoroutine != null)
        {
            StopCoroutine(currentGlitchCoroutine);
            currentGlitchCoroutine = null;
        }

        // Останавливаем все запланированные корутины
        foreach (Coroutine coroutine in scheduledCoroutines)
        {
            if (coroutine != null)
                StopCoroutine(coroutine);
        }
        scheduledCoroutines.Clear();

        if (glitchController != null)
        {
            glitchController.intensity = 0f;
        }
    }

    // Проверка, активны ли сейчас глюки
    public bool IsGlitchActive()
    {
        return currentGlitchCoroutine != null || (glitchController != null && glitchController.intensity > 0f);
    }

    void OnDestroy()
    {
        // Останавливаем все корутины при уничтожении объекта
        StopGlitchImmediately();
    }
}