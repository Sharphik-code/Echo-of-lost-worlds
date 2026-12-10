using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MoneyText : MonoBehaviour
{
    public static int Coins;
    Text text;
    public GameObject Blok;
    public bool Use = false;

    public void Start()
    {
        // Загружаем монеты для текущего слота
        string key = $"money_slot{SaveManager.CurrentSlot}";
        if (PlayerPrefs.HasKey(key))
        {
            Coins = PlayerPrefs.GetInt(key);
        }
        text = GetComponent<Text>();
    }

    // Update is called once per frame
    public void Update()
    {
        // Сохраняем монеты в текущий слот
        string key = $"money_slot{SaveManager.CurrentSlot}";
        PlayerPrefs.SetInt(key, Coins);
        text.text = Coins.ToString();
        if (Coins >= 2 && Use)
            Blok.SetActive(false);
    }

    public void MoneyUp()
    {
        Coins += 1;
    }

    public void MoneyClear()
    {
        Coins = 0;
    }

    // Перезагрузить значение из PlayerPrefs (вызывается при смене слота)
    public static void ReloadFromSlot()
    {
        string key = $"money_slot{SaveManager.CurrentSlot}";
        if (PlayerPrefs.HasKey(key))
            Coins = PlayerPrefs.GetInt(key);
        else
            Coins = 0;
    }
}