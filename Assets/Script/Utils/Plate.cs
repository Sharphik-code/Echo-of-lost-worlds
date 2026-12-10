using UnityEngine;

public class Plate : MonoBehaviour
{
    public GameObject currentObject; // Текущий объект на плите

    public void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, что объект может быть помещен на плиту
        // (можно добавить тег или слой для фильтрации)
        if (other.gameObject.tag != "Player")
        {
            currentObject = other.gameObject;
        }
    }

    /*private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject == currentObject)
        {
            currentObject = null;
        }
    }*/
}