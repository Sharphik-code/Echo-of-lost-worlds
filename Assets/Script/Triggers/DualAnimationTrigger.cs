using UnityEngine;
using System.Collections;

public class DualAnimationTrigger : MonoBehaviour
{
    [Header("Настройки анимаций")]
    [Tooltip("Первый анимируемый объект")]
    public Animator firstAnimator;
    [Tooltip("Имя триггера анимации для первого объекта")]
    public string firstAnimationTrigger = "Activate";

    [Tooltip("Второй анимируемый объект")]
    public Animator secondAnimator;
    [Tooltip("Имя триггера анимации для второго объекта")]
    public string secondAnimationTrigger = "Activate";

    [Header("Настройки триггера")]
    [Tooltip("Тег объекта, который может активировать триггер")]
    public string activatorTag = "Player";
    [Tooltip("Нужно ли уничтожать триггер после использования")]
    public bool destroyAfterTrigger = true;
    [Tooltip("Задержка перед активацией (секунды)")]
    public float activationDelay = 0f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!hasTriggered && other.CompareTag(activatorTag))
        {
            hasTriggered = true;
            StartCoroutine(TriggerAnimationsWithDelay());
        }
    }

    private IEnumerator TriggerAnimationsWithDelay()
    {
        // Ждем указанную задержку
        if (activationDelay > 0)
            yield return new WaitForSeconds(activationDelay);

        // Активируем анимации
        if (firstAnimator != null)
            firstAnimator.SetTrigger(firstAnimationTrigger);

        if (secondAnimator != null)
            secondAnimator.SetTrigger(secondAnimationTrigger);

        // Уничтожаем триггер если нужно
        if (destroyAfterTrigger)
            Destroy(gameObject);
    }

    // Альтернативный вариант для 2D триггеров
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasTriggered && other.CompareTag(activatorTag))
        {
            hasTriggered = true;
            StartCoroutine(TriggerAnimationsWithDelay());
            GetComponent<Collider2D>().enabled = false;
        }
    }
}