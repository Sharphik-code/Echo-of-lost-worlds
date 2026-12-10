using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class RemoveFromDontDestroy : MonoBehaviour
{
    [Header("Настройки")]
    public bool removeOnAwake = false;
    public bool removeOnStart = true;
    public bool destroyAfterRemoval = false;
    public float delayBeforeRemoval = 0f;

    [Header("Ссылки")]
    public GameObject[] objectsToRemove;

    void Awake()
    {
        if (removeOnAwake)
        {
            StartCoroutine(RemoveWithDelay());
        }
    }

    void Start()
    {
        if (removeOnStart)
        {
            StartCoroutine(RemoveWithDelay());
        }
    }

    IEnumerator RemoveWithDelay()
    {
        if (delayBeforeRemoval > 0)
        {
            yield return new WaitForSeconds(delayBeforeRemoval);
        }

        RemoveObjectsFromDontDestroy();
    }

    public void RemoveObjectsFromDontDestroy()
    {
        if (objectsToRemove == null || objectsToRemove.Length == 0)
        {
            Debug.LogWarning("Нет объектов для удаления из DontDestroyOnLoad");
            return;
        }

        foreach (GameObject obj in objectsToRemove)
        {
            if (obj != null)
            {
                RemoveFromDontDestroyOnLoad(obj);
            }
        }
    }

    void RemoveFromDontDestroyOnLoad(GameObject obj)
    {
        // 1. Создаем временный контейнер в текущей сцене
        GameObject tempContainer = new GameObject("TempContainer_" + obj.name);
        SceneManager.MoveGameObjectToScene(tempContainer, SceneManager.GetActiveScene());

        // 2. Делаем объект временным дочерним элементом
        obj.transform.parent = tempContainer.transform;

        // 3. Удаляем родителя, возвращая в текущую сцену
        obj.transform.parent = null;

        // 4. Уничтожаем временный контейнер
        Destroy(tempContainer);

        // 5. Опционально: уничтожаем сам объект
        if (destroyAfterRemoval)
        {
            Destroy(obj);
        }

        Debug.Log($"Объект {obj.name} убран из DontDestroyOnLoad");
    }

    // Альтернативный метод через SceneManager.MoveGameObjectToScene
    public void RemoveUsingSceneManager(GameObject obj)
    {
        try
        {
            // Перемещаем объект из DontDestroyOnLoad в текущую сцену
            SceneManager.MoveGameObjectToScene(obj, SceneManager.GetActiveScene());

            // После этого при смене сцены объект будет уничтожен
            Debug.Log($"Объект {obj.name} перемещен в текущую сцену");

            if (destroyAfterRemoval)
            {
                Destroy(obj);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Ошибка при перемещении объекта {obj.name}: {e.Message}");
        }
    }

    // Метод для удаления по имени
    public void RemoveObjectByName(string objectName)
    {
        GameObject obj = GameObject.Find(objectName);
        if (obj != null)
        {
            RemoveUsingSceneManager(obj);
        }
        else
        {
            Debug.LogWarning($"Объект {objectName} не найден");
        }
    }

    // Метод для поиска и удаления всех менеджеров
    public void FindAndRemoveAllManagers()
    {
        // Находим все объекты с определенными тегами или компонентами
        string[] managerTags = { "Manager", "System", "Controller" };

        foreach (string tag in managerTags)
        {
            GameObject[] managers = GameObject.FindGameObjectsWithTag(tag);
            foreach (GameObject manager in managers)
            {
                RemoveUsingSceneManager(manager);
            }
        }
    }
}