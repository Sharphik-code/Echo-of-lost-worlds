using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.SceneManagement;

public class SceneSwitchButton : MonoBehaviour, IPointerDownHandler
{
    public string sceneName;
    [SerializeField] private float minHoldTime = 0.2f;
    [SerializeField] private float clickRadius = 50f;

    private bool isPressed;
    private float pressTime;
    private Vector2 pressPosition;

    // Основной метод для UI Button
    public void OnButtonClick()
    {
        StartCoroutine(SwitchSceneRoutine());
    }

    // Резервный метод для touch/pointer событий
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isPressed)
        {
            isPressed = true;
            pressTime = Time.unscaledTime;
            pressPosition = eventData.position;
            StartCoroutine(CheckHold());
        }
    }

    private IEnumerator CheckHold()
    {
        yield return new WaitForSeconds(minHoldTime);

        if (isPressed && IsWithinRadius())
        {
            StartCoroutine(SwitchSceneRoutine());
        }
        isPressed = false;
    }

    private bool IsWithinRadius()
    {
        Vector2 currentPos = Input.mousePosition;
#if !UNITY_EDITOR && (UNITY_IOS || UNITY_ANDROID)
        if (Input.touchCount > 0) currentPos = Input.GetTouch(0).position;
#endif

        return Vector2.Distance(pressPosition, currentPos) <= clickRadius;
    }

    private IEnumerator SwitchSceneRoutine()
    {
        // Блокируем повторные нажатия
        if (isPressed) yield break;
        isPressed = true;

        // Получаем EventSystem
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem != null)
        {
            eventSystem.enabled = false;
            Debug.Log("EventSystem disabled");
        }

        // Добавляем визуальную обратную связь
        Image buttonImage = GetComponent<Image>();
        Color originalColor = buttonImage.color;
        buttonImage.color = Color.gray;

        // Ждем пока анимация не закончится
        yield return new WaitForSecondsRealtime(0.1f);

        // Восстанавливаем цвет
        buttonImage.color = originalColor;

        // Загружаем сцену
        Debug.Log($"Loading scene: {sceneName}");
        SceneManager.LoadScene(sceneName);

        // Включаем EventSystem (на всякий случай)
        if (eventSystem != null)
        {
            // Для новой сцены EventSystem создастся автоматически
        }
    }

    // Резервный метод для вызова из других скриптов
    public void SwitchScene()
    {
        if (!isPressed)
        {
            StartCoroutine(SwitchSceneRoutine());
        }
    }
}