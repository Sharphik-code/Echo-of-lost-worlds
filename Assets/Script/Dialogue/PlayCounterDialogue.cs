using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class PlayCounterDialogue : MonoBehaviour
{
    [Header("Text Display")]
    public Text dialogueText;
    public float defaultTextSpeed = 0.05f;
    public float defaultCommaPause = 0.1f;
    public float defaultDotPause = 0.3f;

    [Header("Play-based Text Settings")]
    public List<PlayBasedText> playBasedTexts = new List<PlayBasedText>();
    [SerializeField] private GameObject objectToActivateOnDeath;

    [Header("Voice Settings")]
    public AudioClip voiceClip;

    private int playCount = 0;
    private string playCountKey = "PlayCount";
    private bool isDialogueActive = false;
    private bool isTyping = false;
    private string currentText;
    private Coroutine typingCoroutine;

    [System.Serializable]
    public class PlayBasedText
    {
        public int minPlays;
        public int maxPlays;
        [TextArea(3, 5)]
        public string text;
        public AudioClip customVoiceClip;
    }

    void Start()
    {
        // Загружаем количество воспроизведений (смертей) из PlayerPrefs
        playCount = PlayerPrefs.GetInt(playCountKey, 0);

        // Увеличиваем счетчик
        playCount++;
        PlayerPrefs.SetInt(playCountKey, playCount);
        PlayerPrefs.Save();

        Debug.Log($"Текущее количество воспроизведений: {playCount}");

        StartDialogue();
    }

    public void StartDialogue()
    {
        if (dialogueText == null)
        {
            Debug.LogError("Dialogue Text is not assigned!");
            return;
        }

        isDialogueActive = true;
        currentText = GetTextBasedOnPlayCount();

        PlayVoiceClip();

        typingCoroutine = StartCoroutine(TypeText(currentText));
    }

    private string GetTextBasedOnPlayCount()
    {
        foreach (var playText in playBasedTexts)
        {
            if (playCount >= playText.minPlays && playCount <= playText.maxPlays)
            {
                if (playText.customVoiceClip != null)
                {
                    voiceClip = playText.customVoiceClip;
                }
                return playText.text;
            }
        }

        if (playBasedTexts.Count > 0)
            return playBasedTexts[0].text;

        return "Произошла ошибка. Текст не найден.";
    }

    private void PlayVoiceClip()
    {
        if (voiceClip != null)
        {
            AudioSource.PlayClipAtPoint(voiceClip, Camera.main.transform.position);
        }
    }

    private IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char c in text)
        {
            dialogueText.text += c;

            if (c == ',')
                yield return new WaitForSeconds(defaultCommaPause);
            else if (c == '.' || c == '!' || c == '?')
                yield return new WaitForSeconds(defaultDotPause);
            else
                yield return new WaitForSeconds(defaultTextSpeed);
        }

        isTyping = false;
        yield return new WaitForSeconds(1f);
        ReturnToGame();
    }

    public void EndDialogue()
    {
        isDialogueActive = false;
        ReturnToGame();
    }

    private void ReturnToGame()
    {
        if (objectToActivateOnDeath != null)
            objectToActivateOnDeath.SetActive(true);

        StartCoroutine(LoadGameAfterDelay());
    }

    private IEnumerator LoadGameAfterDelay()
    {
        yield return new WaitForSecondsRealtime(2f);

        // Загружаем сцену из текущего слота (последнее сохранение)
        string sceneToLoad = ProgressManager.GetLastScene(SaveManager.CurrentSlot);
        if (string.IsNullOrEmpty(sceneToLoad) || sceneToLoad == "Смерть" || sceneToLoad == SceneManager.GetActiveScene().name)
        {
            Debug.LogWarning("Некорректная сцена для загрузки. Загружаем MainMenu.");
            sceneToLoad = "MainMenu";
        }

        SceneManager.LoadScene(sceneToLoad);
    }

    public static void ResetPlayCount()
    {
        PlayerPrefs.SetInt("PlayCount", 0);
        PlayerPrefs.Save();
        Debug.Log("Счетчик воспроизведений сброшен!");
    }

    public static int GetPlayCount()
    {
        return PlayerPrefs.GetInt("PlayCount", 0);
    }

    public static void SetPlayCount(int count)
    {
        PlayerPrefs.SetInt("PlayCount", count);
        PlayerPrefs.Save();
        Debug.Log($"Счетчик воспроизведений установлен на: {count}");
    }
}