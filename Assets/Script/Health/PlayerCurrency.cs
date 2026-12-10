using UnityEngine;
using UnityEngine.UI;

public class PlayerCurrency : MonoBehaviour
{
    [Header("UI")]
    public Text currencyText;           // Текстовое поле для отображения количества валюты (только число)
    public Text promptText;             // Текстовое поле для подсказки

    [Header("Settings")]
    public int currency = 0;             // Текущее количество валюты
    public Animator targetAnimator;      // Аниматор, в котором нужно активировать триггер
    public string triggerName = "Activate"; // Имя триггера в аниматоре

    private GameObject currentPickup;    // Ссылка на предмет, с которым игрок может взаимодействовать
    private bool isNearPickup = false;   // Флаг нахождения рядом с предметом
    private bool alreadyActivated = false; // Чтобы триггер сработал только один раз

    void Start()
    {
        UpdateCurrencyUI();
        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isNearPickup && Input.GetKeyDown(KeyCode.E))
        {
            PickupItem();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Pickup"))
        {
            currentPickup = other.gameObject;
            isNearPickup = true;
            ShowPrompt(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Pickup") && other.gameObject == currentPickup)
        {
            isNearPickup = false;
            currentPickup = null;
            ShowPrompt(false);
        }
    }

    private void ShowPrompt(bool show)
    {
        if (promptText != null)
        {
            promptText.gameObject.SetActive(show);
            if (show)
                promptText.text = "Нажмите E, чтобы подобрать";
        }
    }

    private void PickupItem()
    {
        if (currentPickup != null)
        {
            currency++;
            UpdateCurrencyUI();

            Destroy(currentPickup);
            isNearPickup = false;
            currentPickup = null;
            ShowPrompt(false);

            // Проверяем условие и активируем триггер в аниматоре
            if (currency >= 5 && !alreadyActivated && targetAnimator != null)
            {
                targetAnimator.SetTrigger(triggerName);
                alreadyActivated = true;
                // Можно добавить звук, эффекты и т.д.
            }
        }
    }

    private void UpdateCurrencyUI()
    {
        if (currencyText != null)
            currencyText.text = currency.ToString(); // Только число
    }
}