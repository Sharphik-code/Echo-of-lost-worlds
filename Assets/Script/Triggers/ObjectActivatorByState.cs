using UnityEngine;

/// <summary>
/// Скрипт для постоянной синхронизации активности двух объектов.
/// В каждом кадре проверяется активность sourceObject,
/// и targetObject активируется или деактивируется соответственно.
/// </summary>
public class ObjectActivatorByState : MonoBehaviour
{
    [Tooltip("Объект, состояние активности которого отслеживается.")]
    [SerializeField] private GameObject sourceObject;

    [Tooltip("Объект, который будет активироваться/деактивироваться в зависимости от sourceObject.")]
    [SerializeField] private GameObject targetObject;

    private void Update()
    {
        // Проверяем, что оба объекта назначены в инспекторе
        if (sourceObject == null || targetObject == null)
            return;

        // Проверяем активность sourceObject (activeInHierarchy учитывает иерархию родителей)
        bool isSourceActive = sourceObject.activeInHierarchy;

        // Если текущее состояние targetObject не соответствует нужному — меняем
        if (targetObject.activeSelf != isSourceActive)
        {
            targetObject.SetActive(isSourceActive);
        }
    }
}