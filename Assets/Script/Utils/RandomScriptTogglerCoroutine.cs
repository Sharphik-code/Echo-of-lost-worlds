using UnityEngine;
using System.Collections;

public class RandomScriptTogglerCoroutine : MonoBehaviour
{
    public MonoBehaviour targetScript;
    public float minInterval = 1f;
    public float maxInterval = 5f;

    IEnumerator Start()
    {
        while (true)
        {
            // Ждем случайное время
            yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));

            // Переключаем состояние
            targetScript.enabled = !targetScript.enabled;
        }
    }
}