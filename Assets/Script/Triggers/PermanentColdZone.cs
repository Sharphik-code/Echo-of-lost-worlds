using UnityEngine;

/// <summary>
/// Компонент, который при активации на сцене применяет к игроку перманентный эффект холода.
/// Разместите на любом GameObject в сцене, где должен действовать холод.
/// </summary>
public class PermanentColdZone : MonoBehaviour
{
    [Header("Настройки")]
    [Tooltip("Если true, эффект будет применён при старте сцены (игрок должен уже существовать).")]
    public bool applyOnStart = true;

    [Tooltip("Если true, эффект будет применён при входе игрока в триггер этой зоны.")]
    public bool applyOnTriggerEnter = false;

    [Tooltip("Радиус зоны (если используется триггер).")]
    public float triggerRadius = 5f;

    private bool effectApplied = false;

    private void Start()
    {
        // Настраиваем коллайдер, если нужно
        if (applyOnTriggerEnter)
        {
            SphereCollider sphere = gameObject.AddComponent<SphereCollider>();
            sphere.radius = triggerRadius;
            sphere.isTrigger = true;
        }

        if (applyOnStart)
        {
            ApplyColdToPlayer();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (applyOnTriggerEnter && !effectApplied && other.CompareTag("Player"))
        {
            ApplyColdToPlayer();
        }
    }

    private void ApplyColdToPlayer()
    {
        if (EffectManager.Instance != null)
        {
            // Применяем перманентный эффект холода (duration = -1)
            EffectManager.Instance.ApplyCold(999999f);
            effectApplied = true;
            Debug.Log("PermanentColdZone: Эффект холода применён к игроку.");
        }
        else
        {
            Debug.LogError("PermanentColdZone: EffectManager не найден в сцене!");
        }
    }
}