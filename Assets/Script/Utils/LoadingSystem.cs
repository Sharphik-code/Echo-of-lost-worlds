using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class LoadingSystem : MonoBehaviour
{
    [Header("Клавиши и цвета")]
    public KeyCode[] keys = { KeyCode.Z, KeyCode.X, KeyCode.C };
    public Color[] keyColors = { Color.red, Color.green, Color.blue };

    [Header("Настройки нот")]
    public GameObject notePrefab;          // префаб ноты (UI Image + дочерний текст)
    public Transform noteParent;           // родительский RectTransform (пустой объект на Canvas)
    public float noteSpeed = 500f;         // скорость падения нот (пикселей в секунду)
    public float spawnLeadTime = 1.5f;     // за сколько секунд до удара появляется нота

    [Header("Окна точности")]
    public float perfectWindow = 0.06f;    // ± сек для Perfect
    public float goodWindow = 0.15f;       // ± сек для Good
    public float missWindow = 0.25f;       // если нота ушла за линию дальше этого — промах

    [Header("Прогресс")]
    public float progressPerfect = 0.1f;   // прибавка к слайдеру за Perfect
    public float progressGood = 0.05f;     // прибавка за Good
    public float progressMiss = -0.05f;    // штраф за промах

    [Header("Ноты (паттерн)")]
    public Note[] notes;                   // можно задать вручную
    public bool autoGenerate = true;       // если true — автоматически генерируется паттерн
    public float bpm = 120f;
    public int beatsToGenerate = 32;

    [Header("Слайдер, камера и сцена")]
    public Slider loadingSlider;
    public Camera loadingCamera;
    public Transform cameraStartPoint;
    public Transform cameraEndPoint;
    public string sceneName;
    public LoadSceneMode loadSceneMode = LoadSceneMode.Single;

    [System.Serializable]
    public struct Note
    {
        public float time;       // время в секундах от старта, когда нужно нажать клавишу
        public KeyCode key;      // одна из Z, X, C
    }

    private float songTime;              // текущее время трека
    private bool isPlaying = false;      // игра начнётся после небольшой задержки
    private float currentProgress;
    private Queue<Note> notesQueue;
    private List<ActiveNote> activeNotes = new List<ActiveNote>();

    private class ActiveNote
    {
        public Note data;
        public GameObject obj;
        public RectTransform rect;
        public bool judged;
    }

    void Start()
    {
        // Если нужно, чтобы ноты начинали падать сразу после запуска, раскомментируйте следующую строку:
        // isPlaying = true;
        // А так — даём пару секунд на подготовку (задержка через корутину).
        StartCoroutine(StartCountdown());

        if (autoGenerate || notes == null || notes.Length == 0)
        {
            GenerateRandomNotes();
        }

        var sorted = new List<Note>(notes);
        sorted.Sort((a, b) => a.time.CompareTo(b.time));
        notesQueue = new Queue<Note>(sorted);

        currentProgress = 0f;
        songTime = 0f;
    }

    System.Collections.IEnumerator StartCountdown()
    {
        // Здесь можно вывести обратный отсчёт на UI
        yield return new WaitForSeconds(2f);   // задержка перед стартом
        isPlaying = true;
    }

    void Update()
    {
        if (!isPlaying) return;

        // Увеличиваем время песни
        songTime += Time.deltaTime;

        // Спавн новых нот с фиксированным опережением
        while (notesQueue.Count > 0 && notesQueue.Peek().time <= songTime + spawnLeadTime)
        {
            SpawnNote(notesQueue.Dequeue());
        }

        // Обработка нажатий
        foreach (KeyCode key in keys)
        {
            if (Input.GetKeyDown(key))
            {
                JudgeHit(key);
            }
        }

        // Двигаем ноты и проверяем промахи
        for (int i = activeNotes.Count - 1; i >= 0; i--)
        {
            ActiveNote an = activeNotes[i];
            if (an.judged)
            {
                Destroy(an.obj);
                activeNotes.RemoveAt(i);
                continue;
            }

            // Позиция: Y = 0 в момент удара
            float noteY = (an.data.time - songTime) * noteSpeed;
            an.rect.anchoredPosition = new Vector2(0, noteY);

            // Если нота опустилась ниже линии промаха
            if (songTime - an.data.time > missWindow)
            {
                MissNote(an);
                Destroy(an.obj);
                activeNotes.RemoveAt(i);
            }
        }

        // Обновляем слайдер
        if (loadingSlider != null)
            loadingSlider.value = currentProgress;

        // Двигаем камеру
        if (loadingCamera != null && cameraStartPoint != null && cameraEndPoint != null)
        {
            float cameraX = Mathf.Lerp(
                cameraStartPoint.position.x,
                cameraEndPoint.position.x,
                currentProgress
            );
            Vector3 pos = loadingCamera.transform.position;
            pos.x = cameraX;
            loadingCamera.transform.position = pos;
        }

        // Завершение загрузки
        if (currentProgress >= 0.99f)
        {
            Debug.Log("Загрузка завершена!");
            SceneManager.LoadScene(sceneName, loadSceneMode);
        }
    }

    void SpawnNote(Note note)
    {
        GameObject go = Instantiate(notePrefab, noteParent);
        RectTransform rt = go.GetComponent<RectTransform>();
        if (rt == null)
        {
            Debug.LogError("Note prefab must have a RectTransform!");
            return;
        }

        // Цвет по клавише
        Image img = go.GetComponent<Image>();
        if (img != null)
        {
            int keyIndex = System.Array.IndexOf(keys, note.key);
            if (keyIndex >= 0 && keyIndex < keyColors.Length)
                img.color = keyColors[keyIndex];
        }

        // Текст с буквой (Z, X, C)
        // Если используете TextMeshPro, замените на:
        // TMP_Text label = go.GetComponentInChildren<TMP_Text>();
        Text label = go.GetComponentInChildren<Text>();
        if (label != null)
            label.text = note.key.ToString();

        // Стартовая позиция: всегда на высоте spawnLeadTime * noteSpeed
        float startY = spawnLeadTime * noteSpeed;
        rt.anchoredPosition = new Vector2(0, startY);

        activeNotes.Add(new ActiveNote
        {
            data = note,
            obj = go,
            rect = rt,
            judged = false
        });
    }

    void JudgeHit(KeyCode pressedKey)
    {
        // Ищем ближайшую необработанную ноту с той же клавишей
        ActiveNote best = null;
        float bestDiff = float.MaxValue;

        foreach (ActiveNote an in activeNotes)
        {
            if (an.judged || an.data.key != pressedKey) continue;
            float diff = Mathf.Abs(songTime - an.data.time);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                best = an;
            }
        }

        if (best == null) return; // нет подходящих нот

        if (bestDiff <= perfectWindow)
        {
            currentProgress = Mathf.Clamp01(currentProgress + progressPerfect);
            Debug.Log("Perfect!");
        }
        else if (bestDiff <= goodWindow)
        {
            currentProgress = Mathf.Clamp01(currentProgress + progressGood);
            Debug.Log("Good");
        }
        else
        {
            // Слишком большое расхождение — считаем промахом
            MissNote(best);
            return;
        }

        // Нота отбита
        best.judged = true;
    }

    void MissNote(ActiveNote an)
    {
        currentProgress = Mathf.Clamp01(currentProgress + progressMiss);
        an.judged = true;
        Debug.Log("Miss");
    }

    void GenerateRandomNotes()
    {
        float beatInterval = 60f / bpm;
        int total = beatsToGenerate;
        notes = new Note[total];
        for (int i = 0; i < total; i++)
        {
            notes[i] = new Note
            {
                time = i * beatInterval,
                key = keys[Random.Range(0, keys.Length)]
            };
        }
    }

    void OnDrawGizmosSelected()
    {
        if (cameraStartPoint != null && cameraEndPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(cameraStartPoint.position, cameraEndPoint.position);
            Gizmos.DrawWireSphere(cameraStartPoint.position, 0.5f);
            Gizmos.DrawWireSphere(cameraEndPoint.position, 0.5f);
        }
    }
}