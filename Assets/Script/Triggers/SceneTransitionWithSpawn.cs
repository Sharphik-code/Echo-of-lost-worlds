using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionWithSpawn : MonoBehaviour
{
    [Header("Настройки перехода")]
    public GameObject transitionObject;   // объект для анимации (затемнение и т.п.)
    public AudioSource audioSource;       // звук при переходе
    public int sceneIndex;                // номер сцены (особенный мир)
    public int spawnIndex;                // индекс спауна (1 или 2)

    // Этот метод вызывается кнопкой через OnClick()
    public void OnButtonClick()
    {
        StartCoroutine(Transition());
    }

    private IEnumerator Transition()
    {
        // Сохраняем индекс спауна в текущий слот
        int currentSlot = SaveManager.CurrentSlot;
        PlayerPrefs.SetInt($"SpawnPointIndex_slot{currentSlot}", spawnIndex);
        PlayerPrefs.Save();

        // Для обратной совместимости (если GameManager используется где-то ещё)
        GameManager.spawnPointIndex = spawnIndex;

        // Включаем анимацию перехода
        if (transitionObject != null)
        {
            transitionObject.SetActive(true);
            Debug.Log($"Объект {transitionObject.name} включён");
        }

        // Проигрываем звук
        if (audioSource != null)
        {
            audioSource.Play();
        }

        // Ждём ровно столько, сколько длится анимация (1.6666667 сек)
        yield return new WaitForSeconds(1.6666667f);

        // Загружаем целевую сцену
        SceneManager.LoadScene(sceneIndex);
        Debug.Log($"Переход на сцену {sceneIndex} со спауном {spawnIndex} (слот {currentSlot})");
    }
}