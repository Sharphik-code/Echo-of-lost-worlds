using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class AutoClickerButton : MonoBehaviour
{
    [Header("Параметры")]
    public double cost = 100;
    public double cost2 = 1000;
    public double soulsPerSecond = 1;
    public double soulsPerSecond2 = 7;

    [Header("Кнопка 1")]
    public Button buyButton;
    public Text buttonText;
    public ClickerCore clickerCore;

    [Header("Кнопка 2")]
    public Button buyButton2;
    public Text buttonText2;

    private int clickerCount = 0;
    private int clickerCount2 = 0;

    void Start()
    {
        buyButton.onClick.AddListener(BuyAutoClicker);
        buyButton2.onClick.AddListener(BuyAutoClicker2);
        UpdateButtonText();

        // Подписка на смену языка
        LanguageManager.OnLanguageChanged += UpdateButtonText;
    }

    void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= UpdateButtonText;
    }

    void Update()
    {
        if (clickerCount > 0)
        {
            clickerCore.souls += clickerCount * soulsPerSecond * Time.deltaTime;
            clickerCore.souls += clickerCount2 * soulsPerSecond2 * Time.deltaTime;
            clickerCore.UpdateUI();
        }

        buyButton.interactable = (clickerCore.souls >= cost);
        buyButton2.interactable = (clickerCore.souls >= cost2);
    }

    public void BuyAutoClicker()
    {
        if (clickerCore.souls >= cost)
        {
            clickerCore.souls -= cost;
            clickerCount++;
            cost *= 1.15;
            UpdateButtonText();
            clickerCore.UpdateUI();
            StartCoroutine(ButtonEffect(buyButton));
        }
    }

    public void BuyAutoClicker2()
    {
        if (clickerCore.souls >= cost2)
        {
            clickerCore.souls -= cost2;
            clickerCount2++;
            cost2 *= 1.15;
            UpdateButtonText();
            clickerCore.UpdateUI();
            StartCoroutine(ButtonEffect(buyButton2));
        }
    }

    void UpdateButtonText()
    {
        // Используем локализацию из ClickerCore
        ClickerLocalizedStrings loc = clickerCore.localizedStrings.Count > 0 
            ? clickerCore.GetLocalizedStrings() 
            : new ClickerLocalizedStrings();

        string soulsLower = loc.soulsLabel.ToLower();
        
        buttonText.text = $"{loc.buyAutoClickerTitle}\n({cost:F1} {soulsLower})\n{loc.purchasedLabel}: {clickerCount}";
        buttonText2.text = $"{loc.buyAutoClickerTitleLvl2}\n({cost2:F1} {soulsLower})\n{loc.purchasedLabel}: {clickerCount2}";
    }

    IEnumerator ButtonEffect(Button btn)
    {
        Image buttonImage = btn.GetComponent<Image>();
        Color originalColor = buttonImage.color;
        buttonImage.color = Color.green;

        yield return new WaitForSeconds(0.3f);

        buttonImage.color = originalColor;
    }
}