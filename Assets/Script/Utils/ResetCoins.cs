using UnityEngine;

public class ResetCoins : MonoBehaviour
{
    public MoneyText MoneyText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoneyText.MoneyClear();
    }

    // Update is called once per frame
    void Update()
    {
        MoneyText.MoneyClear();
    }
}
