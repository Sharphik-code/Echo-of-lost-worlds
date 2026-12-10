using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSaver : MonoBehaviour
{
    void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        // Сохраняем только если это не диалоговая сцена
        if (!currentScene.Contains("Dialogue") && !currentScene.Contains("Dialog"))
        {
            SaveCurrentScene();
        }
    }

    public static void SaveCurrentScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        ProgressManager.SetLastScene(currentScene, SaveManager.CurrentSlot);
        Debug.Log($"Сохранена сцена: {currentScene} в слот {SaveManager.CurrentSlot}");
    }
}