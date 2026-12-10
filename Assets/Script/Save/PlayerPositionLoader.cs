using UnityEngine;
using System.Collections;

public class PlayerPositionLoader : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private bool loadOnStart = true; // загружать позицию при старте

    private void Start()
    {
        if (loadOnStart)
        {
            // Ждём один кадр, чтобы все системы (инвентарь, здоровье) загрузились
            StartCoroutine(LoadPositionAfterFrame());
        }
    }

    private IEnumerator LoadPositionAfterFrame()
    {
        yield return null; // пропустить один кадр

        int slot = SaveManager.CurrentSlot;
        string keyX = $"PlayerPosX_slot{slot}";
        string keyY = $"PlayerPosY_slot{slot}";
        string keyZ = $"PlayerPosZ_slot{slot}";

        if (PlayerPrefs.HasKey(keyX) && PlayerPrefs.HasKey(keyY))
        {
            float x = PlayerPrefs.GetFloat(keyX);
            float y = PlayerPrefs.GetFloat(keyY);
            float z = PlayerPrefs.HasKey(keyZ) ? PlayerPrefs.GetFloat(keyZ) : transform.position.z;

            Vector3 savedPos = new Vector3(x, y, z);
            transform.position = savedPos;
            Debug.Log($"Позиция игрока загружена из слота {slot}: {savedPos}");
        }
        else
        {
            Debug.Log($"Для слота {slot} нет сохранённой позиции.");
        }
    }

    /// <summary>
    /// Очищает сохранённую позицию для текущего слота.
    /// </summary>
    public static void ClearPosition()
    {
        int slot = SaveManager.CurrentSlot;
        PlayerPrefs.DeleteKey($"PlayerPosX_slot{slot}");
        PlayerPrefs.DeleteKey($"PlayerPosY_slot{slot}");
        PlayerPrefs.DeleteKey($"PlayerPosZ_slot{slot}");
    }
}