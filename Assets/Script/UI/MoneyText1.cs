using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MoneyText1 : MonoBehaviour
{
    public static int Coins;
    Text text;
    public GameObject Blok;
    public bool Use = false;

    public void Start()
    {
        string key = $"money2_slot{SaveManager.CurrentSlot}";
        if (PlayerPrefs.HasKey(key))
        {
            Coins = PlayerPrefs.GetInt(key);
        }
        text = GetComponent<Text>();
    }

    public void Update()
    {
        string key = $"money2_slot{SaveManager.CurrentSlot}";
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

    public static void ReloadFromSlot()
    {
        string key = $"money2_slot{SaveManager.CurrentSlot}";
        if (PlayerPrefs.HasKey(key))
            Coins = PlayerPrefs.GetInt(key);
        else
            Coins = 0;
    }
}