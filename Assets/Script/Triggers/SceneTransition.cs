using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    [Header("Настройки камеры")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float zoomOutDuration = 1.5f;
    [SerializeField] private float zoomOutSize = 15f;
    [SerializeField] private float zoomInDuration = 0.3f;
    [SerializeField] private float zoomInSize = 2f;

    [Header("Настройки перехода")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private float transitionDelay = 0.1f;

    private float originalSize;
    private bool isTransitioning = false;

    public GameObject gbasd;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        originalSize = mainCamera.orthographicSize;
    }

    // Метод для запуска перехода (можно вызвать из других скриптов)
    public void StartTransition(string sceneName = "")
    {
        if (isTransitioning) return;

        if (!string.IsNullOrEmpty(sceneName))
            nextSceneName = sceneName;

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("Не указано имя сцены!");
            return;
        }

        StartCoroutine(TransitionCoroutine());
    }

    private IEnumerator TransitionCoroutine()
    {
        isTransitioning = true;

        // Фаза 1: Медленное отдаление
        float elapsedTime = 0f;
        while (elapsedTime < zoomOutDuration)
        {
            mainCamera.orthographicSize = Mathf.Lerp(
                originalSize,
                zoomOutSize,
                elapsedTime / zoomOutDuration
            );
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        mainCamera.orthographicSize = zoomOutSize;

        yield return new WaitForSeconds(transitionDelay);

        gbasd.SetActive(true);

        // Фаза 2: Быстрое приближение
        elapsedTime = 0f;
        while (elapsedTime < zoomInDuration)
        {
            mainCamera.orthographicSize = Mathf.Lerp(
                zoomOutSize,
                zoomInSize,
                elapsedTime / zoomInDuration
            );
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        mainCamera.orthographicSize = zoomInSize;

        // Загрузка новой сцены
        SceneManager.LoadScene(nextSceneName);
    }

    // Метод для кнопки UI (если нужно)
    public void TransitionToNextScene()
    {
        StartTransition();
    }
}