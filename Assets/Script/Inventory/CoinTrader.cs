using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class CoinTrader : MonoBehaviour
{
    [Header("Настройки подсказки")]
    public GameObject promptText;          // Текст подсказки (например "Нажми E, чтобы обменять монету")

    [Header("Настройки отображения выигрыша")]
    public GameObject winTextObject;       // Текст для показа выигрыша (должен быть дочерним объектом и располагаться над персонажем)
    public float winTextDuration = 1f;     // Время отображения выигрыша (сек)

    private bool playerInRange = false;    // Игрок в зоне?
    private Text winTextComponent;          // Компонент Text для выигрыша

    void Start()
    {
        // Изначально скрываем подсказку и текст выигрыша
        if (promptText != null)
            promptText.SetActive(false);

        if (winTextObject != null)
        {
            winTextComponent = winTextObject.GetComponent<Text>();
            winTextObject.SetActive(false);
        }
    }

    void Update()
    {
        // Если игрок в зоне и нажата E – пробуем обменять
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            TryTrade();
        }
    }

    // Попытка обмена
    void TryTrade()
    {
        // Проверяем, есть ли у игрока хотя бы одна монета
        if (MoneyText.Coins >= 1)
        {
            // Забираем одну монету
            MoneyText.Coins -= 1;

            // Генерируем выигрыш от 0 до 2
            int winAmount = Random.Range(0, 3); // 0, 1 или 2

            // Добавляем выигрыш игроку
            MoneyText.Coins += winAmount;

            // Показываем выигрыш над торговцем
            ShowWinText(winAmount);
        }
        else
        {
            // Если монет нет – можно вывести сообщение (опционально)
            Debug.Log("Недостаточно монет!");
        }
    }

    // Показать текст с выигрышем и скрыть через заданное время
    void ShowWinText(int amount)
    {
        if (winTextObject != null && winTextComponent != null)
        {
            winTextComponent.text = amount.ToString();
            winTextObject.SetActive(true);
            StartCoroutine(HideWinTextAfterDelay(winTextDuration));
        }
    }

    IEnumerator HideWinTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        winTextObject.SetActive(false);
    }

    // При входе игрока в триггер
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (promptText != null)
                promptText.SetActive(true);
        }
    }

    // При выходе из триггера
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (promptText != null)
                promptText.SetActive(false);
        }
    }
}