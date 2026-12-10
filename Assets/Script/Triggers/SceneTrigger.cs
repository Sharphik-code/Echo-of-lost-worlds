using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTrigger : MonoBehaviour
{
    [SerializeField] private string sceneToLoad; // Имя сцены для загрузки

    private void OnTriggerEnter2D(Collider2D other) // <- Обратите внимание на Collider2D
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}