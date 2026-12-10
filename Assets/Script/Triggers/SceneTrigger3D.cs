using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTrigger3D : MonoBehaviour
{
    public GameObject objectToActivate; // Объект, который нужно активировать при касании
    public string sceneToLoad; // Имя сцены для загрузки

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что коснулся объект с тегом "Player"
        if (other.CompareTag("Player"))
        {
            // Активируем первый объект
            if (objectToActivate != null)
            {
                objectToActivate.SetActive(true);
            }

            // Запускаем корутину для загрузки сцены через 1.66667 секунды
            StartCoroutine(LoadSceneAfterDelay());
        }
    }

    private IEnumerator LoadSceneAfterDelay()
    {
        // Ждем 1.66667 секунды
        yield return new WaitForSeconds(1.66667f);

        // Загружаем указанную сцену
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}