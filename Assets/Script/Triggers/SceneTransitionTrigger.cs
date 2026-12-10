using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionTrigger : MonoBehaviour
{
    [Header("Настройки перехода")]
    public string targetSceneName; // Имя сцены для перехода
    public KeyCode interactionKey = KeyCode.E; // Клавиша для взаимодействия
    
    [Header("Настройки подсказки")]
    public GameObject hintUI; // UI элемент подсказки
    public string hintText = "Нажмите E для перехода"; // Текст подсказки
    
    private bool isPlayerInTrigger = false;
        public InventorySystem inventorySystem;
    
    void Start()
    {
        // Скрываем подсказку при старте
        if (hintUI != null)
        {
            hintUI.SetActive(false);
        }
    }
    
    void Update()
    {
        // Проверяем, если игрок в триггере и нажал клавишу E
        if (isPlayerInTrigger && Input.GetKeyDown(interactionKey))
        {
            TransitionToScene();
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, что в триггер вошел игрок
        if (other.CompareTag("Player"))
        {
            isPlayerInTrigger = true;
            ShowHint(true);
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        // Проверяем, что из триггера вышел игрок
        if (other.CompareTag("Player"))
        {
            isPlayerInTrigger = false;
            ShowHint(false);
        }
    }
    
    // Для 3D коллайдеров
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInTrigger = true;
            ShowHint(true);
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInTrigger = false;
            ShowHint(false);
        }
    }
    
    void ShowHint(bool show)
    {
        if (hintUI != null)
        {
            hintUI.SetActive(show);
        }
    }
    
    void TransitionToScene()
    {
        if (!string.IsNullOrEmpty(targetSceneName))
        {
            inventorySystem.SaveInventory();
            Debug.Log("Переход на сцену: " + targetSceneName);
            SceneManager.LoadScene(targetSceneName);
        }
        else
        {
            Debug.LogWarning("Имя целевой сцены не указано!");
        }
    }
}