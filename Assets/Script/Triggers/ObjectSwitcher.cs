using UnityEngine;

public class ObjectSwitcher : MonoBehaviour
{
    // Статическая переменная
    public static float staticValue = 0f;

    // Пороговое значение для проверки
    public float threshold = 10f;

    // Объект для активации
    public GameObject objectToActivate;

    // Объект для деактивации
    public GameObject objectToDeactivate;

    void Update()
    {
        // Проверяем значение статической переменной
        if (staticValue > threshold)
        {
            // Активируем один объект и деактивируем другой
            if (objectToActivate != null)
                objectToActivate.SetActive(true);

            if (objectToDeactivate != null)
                objectToDeactivate.SetActive(false);
        }
        else
        {
            // Обратное действие, если значение меньше порога (опционально)
            if (objectToActivate != null)
                objectToActivate.SetActive(false);

            if (objectToDeactivate != null)
                objectToDeactivate.SetActive(true);
        }
    }
}