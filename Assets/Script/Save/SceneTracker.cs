using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class SceneTracker : MonoBehaviour
{
    private static SceneTracker instance;
    private const string VISITED_SCENES_KEY = "VisitedScenes";
    private List<string> visitedScenes = new List<string>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            LoadVisitedScenes();
            SceneManager.sceneLoaded += OnSceneLoaded;
            // Добавляем текущую сцену, если она ещё не в списке (например, меню)
            AddCurrentScene();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AddScene(scene.name);
    }

    private void AddCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        AddScene(sceneName);
    }

    private void AddScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        // Исключаем сцены, которые не нужно отслеживать (например, "Смерть", "MainMenu" и т.д.)
        // Можно настроить через массив исключений, но для простоты добавим проверку.
        // Если нужно исключать определённые сцены, добавьте условие.
        if (sceneName == "Смерть" || sceneName == "MainMenu") return;

        if (!visitedScenes.Contains(sceneName))
        {
            visitedScenes.Add(sceneName);
            SaveVisitedScenes();
            Debug.Log($"Сцена '{sceneName}' добавлена в список посещённых.");
        }
    }

    private void LoadVisitedScenes()
    {
        if (PlayerPrefs.HasKey(VISITED_SCENES_KEY))
        {
            string json = PlayerPrefs.GetString(VISITED_SCENES_KEY);
            visitedScenes = JsonUtility.FromJson<SceneList>(json)?.scenes ?? new List<string>();
        }
        else
        {
            visitedScenes = new List<string>();
        }
    }

    private void SaveVisitedScenes()
    {
        SceneList wrapper = new SceneList { scenes = visitedScenes };
        string json = JsonUtility.ToJson(wrapper);
        PlayerPrefs.SetString(VISITED_SCENES_KEY, json);
        PlayerPrefs.Save();
    }

    // Метод для получения списка посещённых сцен (используется в MenuSceneUnlocker)
    public static List<string> GetVisitedScenes()
    {
        if (instance == null) return new List<string>();
        return instance.visitedScenes;
    }

    // Вспомогательный класс для сериализации списка
    [System.Serializable]
    private class SceneList
    {
        public List<string> scenes;
    }
}