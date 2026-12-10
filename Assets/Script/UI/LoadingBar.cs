using UnityEngine;
using UnityEngine.UI;

public class LoadingBar : MonoBehaviour
{
    [Header("Настройки")]
    public float moveSpeed = 1f;
    public float barLength = 100f;
    public float currentPosition = 0f;

    [Header("Ссылки")]
    public Slider progressBar;
    public Text taskText;

    void Update()
    {
        // Управление  
        float input = Input.GetAxis("Horizontal");
        currentPosition += input * moveSpeed * Time.deltaTime;
        currentPosition = Mathf.Clamp(currentPosition, 0, barLength);

        // Обновление UI  
        progressBar.value = currentPosition;

        // Проверка заданий  
        CheckTasks();
    }

    void CheckTasks()
    {
        if (currentPosition >= 20f && currentPosition < 30f)
        {
            //taskText.text = "Задание: Перетащите файлы в папку 'Документы'";
            // Здесь можно активировать систему перетаскивания  
        }
        else if (currentPosition >= 50f)
        {
            //taskText.text = "Задание: Переименуйте файл в 'Отчет_2023.docx'";
        }
    }
}