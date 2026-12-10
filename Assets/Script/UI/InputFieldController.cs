using UnityEngine;
using UnityEngine.UI;

public class InputFieldController : MonoBehaviour
{
    [Header("Input Field")]
    [Tooltip("Ссылка на поле ввода. Если не задана, будет взята с этого же объекта.")]
    [SerializeField] private InputField inputField;

    [Header("Correct Answer")]
    [Tooltip("Текст, который считается правильным (регистр не учитывается).")]
    [SerializeField] private string correctText = "password";

    [Header("Objects to Activate")]
    [Tooltip("Массив объектов, которые будут активированы при успешном вводе.")]
    [SerializeField] private GameObject[] objectsToActivate;

    private void Start()
    {
        // Если ссылка не назначена в инспекторе, пытаемся получить компонент на этом же объекте
        if (inputField == null)
            inputField = GetComponent<InputField>();

        if (inputField != null)
        {
            // Подписываемся на событие окончания редактирования
            inputField.onEndEdit.AddListener(OnEndEdit);
        }
        else
        {
            Debug.LogError("InputField не найден! Пожалуйста, назначьте его в инспекторе.");
        }
    }

    // Вызывается, когда пользователь завершает редактирование (потеря фокуса или нажатие Enter)
    private void OnEndEdit(string text)
    {
        // Проверяем, было ли нажатие клавиши Enter (или Return на цифровой клавиатуре)
        if (Input.GetKey(KeyCode.Return) || Input.GetKey(KeyCode.KeypadEnter))
        {
            // Сравниваем введённый текст с правильным (без учёта регистра)
            if (text.Equals(correctText, System.StringComparison.OrdinalIgnoreCase))
            {
                // Скрываем поле ввода
                inputField.gameObject.SetActive(false);

                // Активируем каждый объект из массива
                foreach (GameObject obj in objectsToActivate)
                {
                    if (obj != null)
                    {
                        obj.SetActive(true);
                    }
                }
            }
        }
    }

    private void OnDestroy()
    {
        // Отписываемся от события, чтобы избежать ошибок при уничтожении объекта
        if (inputField != null)
        {
            inputField.onEndEdit.RemoveListener(OnEndEdit);
        }
    }
}