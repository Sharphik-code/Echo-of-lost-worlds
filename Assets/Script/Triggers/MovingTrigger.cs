using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MovingTrigger : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f; // Скорость движения
    [SerializeField] private GameObject objectToActivate; // Объект, который нужно активировать
    [SerializeField] private string playerTag = "Player"; // Тег игрока
    [SerializeField] private GameObject objectToActivateAfterDelay;

    private void Update()
    {
        // Постоянное движение вправо
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Проверяем, столкнулись ли с игроком
        if (collision.CompareTag(playerTag))
        {
            // Останавливаем время
            //Time.timeScale = 0f;

            // Активируем объект, если он задан
            if (objectToActivate != null)
            {
                objectToActivate.SetActive(true);
            }
            StartCoroutine(ActivateSecondObjectAfterDelay());
        }
    }

    // Для отладки: можно включить визуализацию коллайдера в сцене
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, GetComponent<Collider2D>().bounds.size);
    }
    private IEnumerator ActivateSecondObjectAfterDelay()
    {
        yield return new WaitForSecondsRealtime(3f);

        if (objectToActivateAfterDelay != null)
        {
            objectToActivateAfterDelay.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}