using UnityEngine;
using UnityEngine.SceneManagement;

public class ClearDontDestroyOnLoad : MonoBehaviour
{
    [Tooltip("Исключить этот GameObject из удаления")]
    [SerializeField] private bool preserveThisObject = true;

    [Tooltip("Дополнительные объекты для сохранения (по имени)")]
    [SerializeField] private string[] preserveObjectNames = { "MusicManager", "GameManager" };

    private void Start()
    {
        // Находим все объекты в сцене DontDestroyOnLoad
        GameObject[] dontDestroyObjects = GetDontDestroyOnLoadObjects();

        foreach (GameObject obj in dontDestroyObjects)
        {
            // Проверяем исключения
            if (ShouldPreserveObject(obj))
                continue;

            // Уничтожаем объект
            Destroy(obj);
        }
    }

    private GameObject[] GetDontDestroyOnLoadObjects()
    {
        // Создаем временный GameObject для доступа к сцене DontDestroyOnLoad
        GameObject temp = null;
        try
        {
            temp = new GameObject("Temp");
            DontDestroyOnLoad(temp);
            Scene dontDestroyScene = temp.scene;

            // Получаем все корневые объекты в сцене DontDestroyOnLoad
            GameObject[] rootObjects = dontDestroyScene.GetRootGameObjects();

            // Уничтожаем временный объект
            Destroy(temp);

            return rootObjects;
        }
        catch
        {
            if (temp != null)
                Destroy(temp);
            return new GameObject[0];
        }
    }

    private bool ShouldPreserveObject(GameObject obj)
    {
        // Исключаем текущий объект, если включена опция
        if (preserveThisObject && obj == gameObject)
            return true;

        // Проверяем по имени в списке исключений
        foreach (string name in preserveObjectNames)
        {
            if (obj.name == name || obj.name.StartsWith(name + "(Clone)"))
                return true;
        }

        return false;
    }

    // Опционально: можно вызвать очистку из других мест
    public static void ClearAllPersistentObjects(bool keepCurrentObject = false)
    {
        GameObject[] dontDestroyObjects = GameObject.FindObjectsOfType<GameObject>();

        foreach (GameObject obj in dontDestroyObjects)
        {
            // Проверяем, находится ли объект в DontDestroyOnLoad
            if (obj.scene.name == "DontDestroyOnLoad")
            {
                // Пропускаем текущий объект, если нужно
                if (keepCurrentObject && obj.activeInHierarchy)
                    continue;

                Destroy(obj);
            }
        }
    }
}