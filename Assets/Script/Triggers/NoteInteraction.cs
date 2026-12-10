using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class NoteLocalizedContent
{
    public string languageCode = "ru";
    [TextArea(3, 10)]
    public string localizedText;
}

public class NoteInteraction : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject noteUI;
    [SerializeField] private Text noteText;
    [SerializeField] private GameObject notePodskaz;

    [Header("Текст записки (русский, запасной)")]
    [SerializeField] [TextArea(3, 10)]
    private string noteContent = "Тут текст записки...";

    [Header("Локализация текста записки")]
    [SerializeField] private List<NoteLocalizedContent> localizedContents = new List<NoteLocalizedContent>();

    private bool isPlayerNear = false;
    private bool isNoteOpen = false;
    public AudioSource audioSource;

    private void Start()
    {
        if (noteUI != null)
            noteUI.SetActive(false);

        // Подписка на смену языка
        LanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        // Если записка открыта, обновляем текст
        if (isNoteOpen)
        {
            noteText.text = GetLocalizedContent();
        }
    }

    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            if (isNoteOpen)
                CloseNote();
            else
                OpenNote();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            if (notePodskaz != null)
                notePodskaz.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            CloseNote();
            if (notePodskaz != null)
                notePodskaz.SetActive(false);
        }
    }

    private string GetLocalizedContent()
    {
        // Если список переводов пуст, возвращаем оригинальный текст
        if (localizedContents == null || localizedContents.Count == 0)
            return noteContent;

        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var loc in localizedContents)
        {
            if (loc.languageCode == currentLang && !string.IsNullOrEmpty(loc.localizedText))
                return loc.localizedText;
        }

        // Перевод не найден
        bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
        if (isDefault)
            return noteContent;
        else
            return noteContent + "\n\n(не переведено)";
    }

    public void OpenNote()
    {
        if (noteUI == null || noteText == null) return;

        noteText.text = GetLocalizedContent();
        noteUI.SetActive(true);
        Time.timeScale = 0f;
        isNoteOpen = true;
	audioSource.Play();

        if (notePodskaz != null)
            notePodskaz.SetActive(false);
    }

    public void CloseNote()
    {
        if (noteUI == null) return;

        noteUI.SetActive(false);
        Time.timeScale = 1f;
        isNoteOpen = false;
    }

    private void OnDrawGizmos()
    {
        // Визуализация триггера в редакторе
        Gizmos.color = Color.yellow;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
        }
    }
}