using UnityEngine;
using UnityEngine.SceneManagement; // Required for scene management
using System.Collections; // Required for IEnumerator

public class UniversalTrigger : MonoBehaviour
{
    [Tooltip("Тег объекта, который активирует триггер")]
    public string triggerTag = "Player";

    [Header("Телепортация")]
    public GameObject objectToTeleport;
    public Transform teleportTarget;

    [Header("Анимация")]
    public Animator animator;
    public string animationTriggerName;
    public string preSceneAnimationTriggerName; // Новая переменная для анимации перед переходом

    [Header("Активация объекта")]
    public GameObject objectToToggle;
    public bool setActive = true;

    [Header("Управление движением")]
    public bool toggleMovement = false;
    public bool movementEnabled = false; // true = включить, false = выключить
    public mario playerController; // Ссылка на скрипт игрока
    public SwimmingController2D playerController2;

    [Header("Вызов функции")]
    public MonoBehaviour scriptToCall;
    public string functionName;
    public string functionParameter;
    public bool enableInt = false;
    public int IsInt = 0;

    [Header("Переход на другую сцену")]
    public bool enableSceneTransition = false;
    public string sceneName;
    public LoadSceneMode loadSceneMode = LoadSceneMode.Single;
    public float sceneTransitionDelay = 1.166666666666667f; // Время задержки перед переходом
    public AudioSource AS;

    [Header("Воспроизведение музыки")]
    public bool enableMusicPlay = false;
    public AudioSource audioSource;
    public AudioClip musicClip;
    public bool loopMusic = true;
    public bool stopCurrentMusic = false;

    [Header("Действия")]
    public bool enableTeleportation = false;
    public bool enableAnimation = false;
    public bool enableObjectToggle = false;
    public bool enableMovementToggle = false;
    public bool enableFunctionCall = false;
    public bool enableMusicControl = false;

    private bool isTransitioning = false; // Флаг для предотвращения повторного срабатывания
    public InventorySystem inventorySystem;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(triggerTag) && !isTransitioning)
        {
            if (enableTeleportation && objectToTeleport != null && teleportTarget != null)
            {
                objectToTeleport.transform.position = teleportTarget.position;
                Debug.Log("Телепортация: " + objectToTeleport.name + " → " + teleportTarget.name);
            }

            if (enableAnimation && animator != null)
            {
                animator.SetTrigger(animationTriggerName);
                Debug.Log("Анимация запущена: " + animationTriggerName);
            }

            if (enableObjectToggle && objectToToggle != null)
            {
                objectToToggle.SetActive(setActive);
                Debug.Log("Объект " + objectToToggle.name + (setActive ? " включён" : " выключен"));
            }

            if (enableMovementToggle && playerController != null)
            {
                if (playerController != null)
                    playerController.SetMovementEnabled(movementEnabled);
                else
                    playerController2.enabled = false;
                Debug.Log("Движение игрока " + (movementEnabled ? "разрешено" : "заблокировано"));
            }

            if (enableFunctionCall && scriptToCall != null)
            {
                if (enableInt)
                {
                    scriptToCall.SendMessage(functionName, IsInt);
                }
                else
                {
                    scriptToCall.Invoke(functionName, 0f);
                }
                Debug.Log("Вызвана функция: " + functionName + (enableInt ? " с параметрами" : ""));
            }

            if (enableSceneTransition && !string.IsNullOrEmpty(sceneName))
            {
                isTransitioning = true;
                StartCoroutine(TransitionWithAnimation());
            }

            if (enableMusicControl && audioSource != null)
            {
                if (stopCurrentMusic)
                {
                    audioSource.Stop();
                    Debug.Log("Музыка остановлена");
                }

                if (musicClip != null)
                {
                    audioSource.clip = musicClip;
                    audioSource.loop = loopMusic;
                    audioSource.Play();
                    Debug.Log("Воспроизведение музыки: " + musicClip.name + " (loop: " + loopMusic + ")");
                }
            }
        }
    }

    private IEnumerator TransitionWithAnimation()
    {
        inventorySystem.SaveInventory();
        // Активируем анимацию перед переходом
        if (objectToToggle != null)
        {
            AS.Play();
            objectToToggle.SetActive(setActive);
            Debug.Log("Объект " + objectToToggle.name + (setActive ? " включён" : " выключен"));
        }

        // Ждем указанное время
        yield return new WaitForSeconds(sceneTransitionDelay);

        // Переходим на сцену
        SceneManager.LoadScene(sceneName, loadSceneMode);
        Debug.Log("Переход на сцену: " + sceneName + " (режим: " + loadSceneMode + ")");
    }
}