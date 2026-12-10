using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenOnRightClick : MonoBehaviour
{
    [Header("Настройки перехода")]
    public int targetSceneIndex = 0;
    [Tooltip("Тег объекта с анимацией (должен быть в сцене)")]
    public string animationObjectTag = "TransitionAnim";
    public AudioSource audioSource;

    [Header("Настройки мыши")]
    public float clickCooldown = 0.5f;

    private GameObject animationObject;
    private bool canClick = true;
    private Camera mainCamera;

    void Start()
    {
        // Находим камеру если не установлена вручную
        if (mainCamera == null)
            mainCamera = Camera.main;

        // Ищем объект с анимацией по тегу (даже неактивный)
        FindAnimationObjectByTag();
    }

    // Метод для поиска объекта анимации по тегу
    private void FindAnimationObjectByTag()
    {
        // Ищем среди всех объектов в сцене, включая неактивные
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            // Проверяем тег и что объект находится в текущей сцене
            if (obj.CompareTag(animationObjectTag) && obj.scene == gameObject.scene)
            {
                animationObject = obj;
                Debug.Log($"Найден объект анимации: {obj.name} (неактивный: {!obj.activeSelf})");
                return;
            }
        }

        // Альтернативный метод поиска (иногда работает лучше)
        if (animationObject == null)
        {
            // Создаем временный родительский объект для поиска в иерархии
            GameObject[] rootObjects = gameObject.scene.GetRootGameObjects();

            foreach (GameObject root in rootObjects)
            {
                animationObject = FindObjectInChildren(root.transform, animationObjectTag);
                if (animationObject != null)
                {
                    Debug.Log($"Найден объект анимации в иерархии: {animationObject.name}");
                    return;
                }
            }
        }

        if (animationObject == null)
        {
            Debug.LogWarning($"Не удалось найти объект с тегом '{animationObjectTag}'. " +
                           "Убедитесь, что объект существует в сцене и имеет правильный тег.");
        }
    }

    // Рекурсивный поиск в дочерних объектах
    private GameObject FindObjectInChildren(Transform parent, string tag)
    {
        // Проверяем сам объект
        if (parent.CompareTag(tag))
            return parent.gameObject;

        // Проверяем всех детей
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            GameObject found = FindObjectInChildren(child, tag);
            if (found != null)
                return found;
        }

        return null;
    }

    void Update()
    {
        // Проверяем нажатие правой кнопки мыши
        if (Input.GetMouseButtonDown(1) && canClick)
        {
            // Проверяем, что мышь нажата на этот объект
            if (IsMouseOverObject())
            {
                StartCoroutine(TransitionToScene());
            }
        }
    }

    // Проверяем, находится ли курсор над объектом
    private bool IsMouseOverObject()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            // Можно также проверять через родительские объекты для сложных моделей
            return hit.collider.gameObject == this.gameObject ||
                   hit.collider.transform.IsChildOf(this.transform);
        }

        return false;
    }

    // Основная корутина перехода
    private IEnumerator TransitionToScene()
    {
        canClick = false; // Запрещаем повторные нажатия

        // Воспроизводим звук если есть
        if (audioSource != null)
            audioSource.Play();

        // Активируем анимацию если есть
        if (animationObject != null)
        {
            animationObject.SetActive(true);
            Debug.Log($"Анимация запущена: {animationObject.name}");

            // Ждем завершения анимации
            yield return new WaitForSeconds(1.6666667f);
        }
        else
        {
            // Если объект не найден, ждем немного
            yield return new WaitForSeconds(0.1f);
        }

        // Загружаем сцену
        if (targetSceneIndex >= 0 && targetSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log($"Переход на сцену: {targetSceneIndex}");
            SceneManager.LoadScene(targetSceneIndex);
        }
        else
        {
            Debug.LogError($"Неверный индекс сцены: {targetSceneIndex}");
            canClick = true; // Разрешаем клики снова
        }
    }

    // Публичный метод для принудительного поиска объекта
    public void FindAnimationObject()
    {
        FindAnimationObjectByTag();
    }
}