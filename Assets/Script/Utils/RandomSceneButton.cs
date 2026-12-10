using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

[System.Serializable]
public struct SceneWithChance
{
    public string sceneName; // Имя сцены
    [Range(0, 100)]
    public float chance; // Шанс от 0 до 100%
}

public class RandomSceneButton : MonoBehaviour
{
    [Header("Настройки сцен со шансами")]
    public SceneWithChance[] scenes; // Массив сцен со шансами

    [Header("Целевая сцена для портала")]
    public string targetSceneForPortal; // Сцена, на которую ведет портал

    [Header("Настройки анимации и сохранений")]
    public GameObject objectToToggle; // Объект для анимации перехода
    public AudioSource audioSource; // Аудиоисточник для звука перехода
    public InventorySystem inventorySystem; // Система инвентаря для сохранения

    [Header("Время анимации")]
    public float animationTime = 1.6666667f; // Время анимации перехода

    private Button button;
    private static string lastPortalTargetScene; // Статическая переменная для хранения целевой сцены

    void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClick);
        }

        // Предупреждения об отсутствующих компонентах
        if (objectToToggle == null)
        {
            Debug.LogWarning("Не назначен объект для анимации перехода!");
        }

        if (audioSource == null)
        {
            Debug.LogWarning("Не назначен аудиоисточник для звука перехода!");
        }

        if (inventorySystem == null)
        {
            Debug.LogWarning("Не назначена система инвентаря для сохранения!");
        }
    }

    public void OnButtonClick()
    {
        if (scenes.Length == 0)
        {
            Debug.LogError("Не добавлены сцены в массив!");
            return;
        }

        // Сохраняем инвентарь перед переходом
        if (inventorySystem != null)
        {
            inventorySystem.SaveInventory();
        }
        else
        {
            Debug.Log("НЕТ inventorySystem!!!");
        }

        // Выбираем случайную сцену на основе шансов
        string selectedScene = GetRandomScene();

        // Сохраняем целевую сцену для портала в статической переменной
        lastPortalTargetScene = targetSceneForPortal;

        // Запускаем корутину перехода с анимацией
        StartCoroutine(TransitionWithAnimation(selectedScene));
    }

    private IEnumerator TransitionWithAnimation(string sceneName)
    {
        // Активируем анимацию перед переходом
        if (objectToToggle != null)
        {
            // Воспроизводим звук перехода
            if (audioSource != null)
            {
                audioSource.Play();
            }

            objectToToggle.SetActive(true);
            Debug.Log("Активирована анимация перехода");

            // Ждем указанное время анимации
            yield return new WaitForSeconds(animationTime);
        }

        // Загружаем выбранную сцену
        if (!string.IsNullOrEmpty(sceneName))
        {
            Debug.Log("Переход на сцену: " + sceneName);
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("Имя сцены пустое!");
        }
    }

    private string GetRandomScene()
    {
        // Проверяем сумму шансов
        float totalChance = 0f;
        foreach (var scene in scenes)
        {
            totalChance += scene.chance;
        }

        // Если сумма не 100%, нормализуем
        if (Math.Abs(totalChance - 100f) > 0.01f)
        {
            Debug.LogWarning($"Сумма шансов не равна 100% ({totalChance}%). Шансы будут нормализованы.");
        }

        // Генерируем случайное число от 0 до 100
        float randomValue = UnityEngine.Random.Range(0f, 100f);
        float cumulativeChance = 0f;

        // Ищем сцену по шансу
        foreach (var scene in scenes)
        {
            float normalizedChance = (scene.chance / totalChance) * 100f;
            cumulativeChance += normalizedChance;

            if (randomValue <= cumulativeChance)
            {
                Debug.Log($"Выбрана сцена: {scene.sceneName} с шансом {scene.chance}%");
                return scene.sceneName;
            }
        }

        // Если что-то пошло не так, возвращаем первую сцену
        return scenes[0].sceneName;
    }

    // Статический метод для получения целевой сцены портала
    public static string GetPortalTargetScene()
    {
        return lastPortalTargetScene;
    }

    // Метод для очистки сохраненной сцены (опционально)
    public static void ClearPortalTargetScene()
    {
        lastPortalTargetScene = null;
    }
}