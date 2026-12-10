using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rand : MonoBehaviour
{
    public int NumberScene;
    private int OI;
    private int LastOI = -1; // Инициализируем значением, которого не может быть при рандоме
    public int Krutok;
    public GameObject[] Ob;
    public bool StartB;
    public void Krutit()
    {
        

        for (int i = 0; i < Krutok; i++)
        {
            do
            {
                OI = Random.Range(0, NumberScene);
            }
            while (OI == LastOI); // Повторяем пока не получим число, отличное от предыдущего

            LastOI = OI; // Запоминаем текущее число для следующей итерации

            // Активируем соответствующий объект
            if (OI >= 0 && OI < Ob.Length)
            {
                Ob[OI].SetActive(true);
            }
            else
            {
                Debug.LogError($"Индекс {OI} выходит за границы массива Ob!");
            }
        }
    }

    void Update()
    {
        // Можно оставить пустым или добавить функционал
    }
    public void Start()
    {
        if (StartB)
            Krutit();
    }
}