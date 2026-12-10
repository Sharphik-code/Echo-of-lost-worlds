using UnityEngine;
using System.Collections;
using System.Threading.Tasks;
using System.Collections.Generic;

public class Checkpoint : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool autoSaveOnTrigger = true;

    private bool hasBeenSpawnPoint = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (autoSaveOnTrigger && other.CompareTag(playerTag))
        {
            StartCoroutine("ActivateCheckpoint");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (autoSaveOnTrigger && other.CompareTag(playerTag))
        {
            StartCoroutine("ActivateCheckpoint");
        }
    }

    public IEnumerator ActivateCheckpoint()
    {
        yield return new WaitForSeconds(1f);

        // Если игрок уже появлялся на этом чекпоинте, больше не сохраняем
        if (hasBeenSpawnPoint)
            yield break;   // был return;

        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        if (player == null)
        {
            Debug.LogError("Игрок с тегом " + playerTag + " не найден!");
            yield break;   // был return;
        }

        float distance = Vector3.Distance(player.transform.position, transform.position);
        if (distance < 0.01f)
        {
            hasBeenSpawnPoint = true;
            Debug.Log("Чекпоинт: игрок появился на точке, сохранение на этом месте больше не будет работать.");
            yield break;   // был return;
        }

        SavePlayerPosition(player.transform.position);

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveGame();
            Debug.Log("Чекпоинт активирован: игра сохранена в слот " + SaveManager.CurrentSlot);
        }
        else
        {
            Debug.LogError("SaveManager не найден!");
        }
    }

    private void SavePlayerPosition(Vector3 position)
    {
        int slot = SaveManager.CurrentSlot;
        PlayerPrefs.SetFloat($"PlayerPosX_slot{slot}", position.x);
        PlayerPrefs.SetFloat($"PlayerPosY_slot{slot}", position.y);
        PlayerPrefs.SetFloat($"PlayerPosZ_slot{slot}", position.z);
        PlayerPrefs.Save();
    }
}