using UnityEngine;

public static class ProgressManager
{
    // Сохранить последнюю сцену для указанного слота
    public static void SetLastScene(string sceneName, int slot)
    {
        string key = $"LastScene_slot{slot}";
        PlayerPrefs.SetString(key, sceneName);
        PlayerPrefs.Save();
    }

    // Получить последнюю сцену для текущего слота
    public static string GetLastScene()
    {
        return GetLastScene(SaveManager.CurrentSlot);
    }

    // Получить последнюю сцену для конкретного слота
    public static string GetLastScene(int slot)
    {
        string key = $"LastScene_slot{slot}";
        if (PlayerPrefs.HasKey(key))
            return PlayerPrefs.GetString(key);
        else
            return "MainMenu"; // сцена по умолчанию
    }
}