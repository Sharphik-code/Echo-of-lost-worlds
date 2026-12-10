using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI; // Используем стандартный UI Text

public class MenuSceneUnlocker : MonoBehaviour
{
    public enum SceneType { Type1, Type2, Type3 }

    [System.Serializable]
    public class SceneUnlock
    {
        public string sceneName;
        public GameObject targetObject;
        public SceneType type; // Выбор типа в инспекторе
    }

    [Header("Настройки")]
    [SerializeField] private List<SceneUnlock> unlocks = new List<SceneUnlock>();

    [Header("Текстовые поля (Legacy)")]
    [SerializeField] private Text type1CounterText;
    [SerializeField] private Text type2CounterText;
    [SerializeField] private Text type3CounterText;

    [Header("Действие при старте")]
    [SerializeField] private bool updateOnStart = true;

    private void Start()
    {
        if (updateOnStart)
        {
            UpdateUnlocks();
        }
    }

    public void UpdateUnlocks()
    {
        List<string> visitedScenes = SceneTracker.GetVisitedScenes();

        foreach (var unlock in unlocks)
        {
            if (unlock.targetObject != null)
            {
                bool isVisited = visitedScenes.Contains(unlock.sceneName);
                unlock.targetObject.SetActive(isVisited);
            }
        }

        UpdateCounters();
    }

    private void UpdateCounters()
    {
        // Переменные для подсчета: активные / всего
        int t1A = 0, t1T = 0;
        int t2A = 0, t2T = 0;
        int t3A = 0, t3T = 0;

        foreach (var unlock in unlocks)
        {
            if (unlock.targetObject == null) continue;

            switch (unlock.type)
            {
                case SceneType.Type1:
                    t1T++;
                    if (unlock.targetObject.activeSelf) t1A++;
                    break;
                case SceneType.Type2:
                    t2T++;
                    if (unlock.targetObject.activeSelf) t2A++;
                    break;
                case SceneType.Type3:
                    t3T++;
                    if (unlock.targetObject.activeSelf) t3A++;
                    break;
            }
        }

        // Вывод в текст, если поля назначены
        if (type1CounterText != null) type1CounterText.text = t1A + "/" + t1T;
        if (type2CounterText != null) type2CounterText.text = t2A + "/" + t2T;
        if (type3CounterText != null) type3CounterText.text = t3A + "/" + t3T;
    }

    public void Refresh()
    {
        UpdateUnlocks();
    }
}
