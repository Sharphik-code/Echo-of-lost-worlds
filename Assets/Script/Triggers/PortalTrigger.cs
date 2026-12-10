using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PortalTrigger : MonoBehaviour
{
    [Header("Настройки портала")]
    public string defaultScene; // Сцена по умолчанию, если кнопка не использовалась

    [Header("Настройки анимации и сохранений")]
    public GameObject objectToToggle; // Объект для анимации перехода
    public AudioSource audioSource; // Аудиоисточник для звука перехода
    public InventorySystem inventorySystem; // Система инвентаря для сохранения

    [Header("Время анимации")]
    public float animationTime = 1.6666667f; // Время анимации перехода

    [Header("Настройки триггера")]
    public string playerTag = "Player"; // Тег игрока

    private void Start()
    {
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

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, что в триггер вошел игрок
        if (other.gameObject.CompareTag(playerTag))
        {
            StartCoroutine(TransportPlayerWithAnimation());
        }
    }

    private IEnumerator TransportPlayerWithAnimation()
    {
        // Сохраняем инвентарь перед переходом
        if (inventorySystem != null)
        {
            inventorySystem.SaveInventory();
        }
        else
        {
            Debug.Log("НЕТ inventorySystem!!!");
        }

        // Получаем целевую сцену из скрипта кнопки
        string targetScene = RandomSceneButton.GetPortalTargetScene();

        // Если целевая сцена не установлена, используем сцену по умолчанию
        if (string.IsNullOrEmpty(targetScene))
        {
            targetScene = defaultScene;
        }

        // Проверяем существование сцены
        if (!string.IsNullOrEmpty(targetScene))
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
                Debug.Log("Активирована анимация перехода портала");

                // Ждем указанное время анимации
                yield return new WaitForSeconds(animationTime);
            }

            Debug.Log($"Портал перемещает на сцену: {targetScene}");
            SceneManager.LoadScene(targetScene);
        }
        else
        {
            Debug.LogWarning("Целевая сцена не указана!");
        }
    }

    // Альтернативный метод для 3D коллизий (если нужно)
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(playerTag))
        {
            StartCoroutine(TransportPlayerWithAnimation());
        }
    }
}