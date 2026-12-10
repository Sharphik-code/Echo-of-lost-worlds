using UnityEngine;

public class ScaleObject : MonoBehaviour
{
    [SerializeField] private float scaleSpeed = 1.0f; // Скорость изменения размера
    [SerializeField] private float minScale = 0.5f;   // Минимальный размер
    [SerializeField] private float maxScale = 2.0f;    // Максимальный размер

    void Update()
    {
        // Увеличиваем размер при нажатии W
        if (Input.GetKey(KeyCode.W))
        {
            Vector3 newScale = transform.localScale + Vector3.one * scaleSpeed * Time.deltaTime;
            newScale = Vector3.Min(newScale, Vector3.one * maxScale); // Ограничиваем максимумом
            transform.localScale = newScale;
        }
        // Уменьшаем размер при нажатии S
        else if (Input.GetKey(KeyCode.S))
        {
            Vector3 newScale = transform.localScale - Vector3.one * scaleSpeed * Time.deltaTime;
            newScale = Vector3.Max(newScale, Vector3.one * minScale); // Ограничиваем минимумом
            transform.localScale = newScale;
        }
    }
}