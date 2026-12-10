using System.Collections.Generic;
using UnityEngine;

public class GameStateManager : MonoBehaviour  // Наследуем MonoBehaviour
{
    private static readonly Dictionary<string, bool> _boolStates = new Dictionary<string, bool>();

    public static void SetState(string key, bool value)
    {
        if (_boolStates.TryGetValue(key, out bool currentValue) && currentValue == value)
            return;

        _boolStates[key] = value;
        PlayerPrefs.SetInt(key, value ? 1 : 0);
    }

    public static bool GetState(string key, bool defaultValue = false)
    {
        if (_boolStates.TryGetValue(key, out bool cachedValue))
            return cachedValue;

        if (PlayerPrefs.HasKey(key))
        {
            bool savedValue = PlayerPrefs.GetInt(key) == 1;
            _boolStates[key] = savedValue;
            return savedValue;
        }

        _boolStates[key] = defaultValue;
        return defaultValue;
    }

    public static void ClearCache() => _boolStates.Clear();
    public static void SaveAll() => PlayerPrefs.Save();
    public static void ResetAll()
    {
        PlayerPrefs.DeleteAll();
        _boolStates.Clear();
    }
}