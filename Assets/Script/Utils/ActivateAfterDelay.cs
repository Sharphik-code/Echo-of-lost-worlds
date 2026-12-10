using UnityEngine;

public class ActivateAfterDelay : MonoBehaviour
{
    public GameObject targetObject; // Ссылка на объект, который нужно активировать
    public float delay = 5f; // Задержка в секундах

    private bool buttonPressed = false;
    private float timer = 0f;

    // Этот метод можно вызвать через UI Button (OnClick)
    public void OnButtonPressed()
    {
        buttonPressed = true;
        timer = 0f;
    }

    void Update()
    {
        if (buttonPressed)
        {
            timer += Time.deltaTime;
            
            if (timer >= delay)
            {
                targetObject.SetActive(true);
                buttonPressed = false; // Сбрасываем флаг
            }
        }
    }
}