using UnityEngine;
using System.Collections.Generic;
using System;
using System.Reflection;
using UnityEngine.SceneManagement;

/// <summary>
/// Полная перезагрузка дочерних объектов и компонентов из префаба,
/// при этом позиция, поворот, масштаб, имя и активность корневого объекта НЕ меняются.
/// </summary>
public class PrefabFullLoader : MonoBehaviour
{
    [Header("Префаб-источник оформления")]
    [SerializeField] private GameObject sourcePrefab;

    [Header("Настройки")]
    [SerializeField] private bool loadOnAwake = true;
    [SerializeField] private bool loadOnSceneLoad = false;

    [Tooltip("Типы компонентов, которые не будут удалены с корневого объекта (по имени типа)")]
    [SerializeField] private List<string> excludedComponentTypeNames = new List<string>()
    {
        "Transform",
        "PrefabFullLoader"
    };

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        if (loadOnSceneLoad)
            SceneManager.sceneLoaded += OnSceneLoaded;

        if (loadOnAwake && sourcePrefab != null)
            ReloadFromPrefab();
    }

    private void OnDestroy()
    {
        if (loadOnSceneLoad)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (sourcePrefab != null)
            ReloadFromPrefab();
    }

    /// <summary>
    /// Публичный метод для принудительной перезагрузки из назначенного префаба.
    /// </summary>
    public void ReloadFromAssignedPrefab()
    {
        if (sourcePrefab != null)
            ReloadFromPrefab();
    }

    /// <summary>
    /// Загружает оформление из указанного префаба (или из sourcePrefab).
    /// Расположение корневого объекта остаётся прежним.
    /// </summary>
    public void ReloadFromPrefab(GameObject prefab = null)
    {
        if (prefab == null)
            prefab = sourcePrefab;

        if (prefab == null)
        {
            Debug.LogError("Не назначен префаб для загрузки оформления.");
            return;
        }

        // 1. Инстанциируем префаб неактивным (чтобы не срабатывали Awake/Start)
        GameObject instance = Instantiate(prefab, Vector3.zero, Quaternion.identity);
        instance.SetActive(false);

        // 2. Удаляем с текущего объекта все компоненты, кроме исключённых
        RemoveAllComponentsExceptExcluded();

        // 3. Копируем компоненты из инстанса (без изменения Transform и исключённых)
        CopyComponentsFrom(instance);

        // 4. Удаляем всех текущих дочерних объектов
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        // 5. Перемещаем всех детей инстанса к текущему объекту (локальные координаты сохраняются)
        List<Transform> childrenToMove = new List<Transform>();
        foreach (Transform child in instance.transform)
        {
            childrenToMove.Add(child);
        }

        foreach (Transform child in childrenToMove)
        {
            child.SetParent(transform, false); // worldPositionStays = false → локальные координаты не меняются
        }

        // 6. Уничтожаем пустой инстанс
        Destroy(instance);

        // Корневой объект остался на том же месте, с тем же именем и активностью.
    }

    private void RemoveAllComponentsExceptExcluded()
    {
        Component[] components = GetComponents<Component>();
        foreach (Component comp in components)
        {
            if (comp == null) continue;
            string typeName = comp.GetType().Name;
            if (excludedComponentTypeNames.Contains(typeName)) continue;

            Destroy(comp);
        }
    }

    private void CopyComponentsFrom(GameObject source)
    {
        foreach (Component sourceComp in source.GetComponents<Component>())
        {
            if (sourceComp == null) continue;
            string typeName = sourceComp.GetType().Name;

            if (typeName == "Transform" || excludedComponentTypeNames.Contains(typeName))
                continue;

            // Добавляем такой же компонент на текущий объект, если его ещё нет
            Component targetComp = gameObject.GetComponent(sourceComp.GetType());
            if (targetComp == null)
                targetComp = gameObject.AddComponent(sourceComp.GetType());

            // Копируем все сериализуемые поля
            CopySerializedFields(sourceComp, targetComp);
        }
    }

    private void CopySerializedFields(Component source, Component target)
    {
        Type type = source.GetType();
        FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        foreach (FieldInfo field in fields)
        {
            if (!field.IsPublic && !Attribute.IsDefined(field, typeof(SerializeField)))
                continue;

            object value = field.GetValue(source);
            field.SetValue(target, value);
        }
    }
}