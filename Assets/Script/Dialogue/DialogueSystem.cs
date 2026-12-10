using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;
using System.Collections;

// ================== МНОГОЯЗЫЧНОСТЬ: Новый класс для перевода реплики ==================
[System.Serializable]
public class DialogueTranslation
{
    public string languageCode;   // "ru", "en", "de" и т.д.
    [TextArea(1, 5)]
    public string text;
}
// ====================================================================================

[System.Serializable]
public class DialogueLine
{
    public string text;                     // Оригинальный русский текст (запасной вариант)
    public Sprite emotion;

    [Header("Voice Settings")]
    public bool useVoice = true;
    public AudioClip voiceClip;

    [Header("Text Display Settings")]
    public bool useCustomTextSettings = false;
    public float textSpeed = 0.05f;
    public float commaPause = 0.1f;
    public float dotPause = 0.3f;

    [Header("Event Settings")]
    public bool useEvent = true;
    public DialogueEvent dialogueEvent;

    [Header("Choices (Branching)")]
    public List<DialogueChoice> choices;

    // МНОГОЯЗЫЧНОСТЬ: Добавляем массив переводов реплики
    [Header("Localization")]
    public List<DialogueTranslation> translations = new List<DialogueTranslation>();
}

[System.Serializable]
public class DialogueChoice
{
    public string choiceText;               // Оригинальный русский текст выбора
    public List<DialogueLine> responseLines;

    // МНОГОЯЗЫЧНОСТЬ: Переводы текста выбора
    [Header("Localization")]
    public List<DialogueTranslation> translations = new List<DialogueTranslation>();
}

[System.Serializable]
public class DialogueEvent
{
    public enum EventType
    {
        None,
        CameraMove,
        PlayAnimation,
        ActivateObject,
        DeactivateObject,
        TriggerFunction,
        ToggleObject
    }

    public EventType eventType = EventType.None;

    [Header("Настройки камеры")]
    public Transform cameraTarget;
    public float cameraMoveSpeed = 2f;

    [Header("Настройки анимации")]
    public Animator targetAnimator;
    public string animationName;
    public string triggerName;

    [Header("Object Settings")]
    public GameObject targetObject;
    public bool IsMe = false;

    [Header("Function Settings")]
    public MonoBehaviour targetScript;
    public string functionName;
    public string stringParameter;
    public int intParameter;
    public float floatParameter;
    public bool boolParameter;

    public bool resetAfterDialogue = true;
}

public class DialogueSystem : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public Text dialogueText;
    public Image npcFace;

    [Header("Settings")]
    public List<DialogueLine> dialogueLines;
    public Camera mainCamera;
    public float cameraDefaultSpeed = 5f;
    public KeyCode continueKey = KeyCode.Space;

    [Header("Default Text Display Settings")]
    public float defaultTextSpeed = 0.05f;
    public float defaultCommaPause = 0.1f;
    public float defaultDotPause = 0.3f;
    public bool instantText = false;

    [Header("Player Control")]
    public MonoBehaviour playerController;
    public string playerTag = "Player";

    [Header("Interaction Mode")]
    public bool requireInteractionKey = false;
    public KeyCode interactionKey = KeyCode.E;
    public GameObject interactionHint;

    [Header("Continue Arrow")]
    public GameObject continueArrow;

    [Header("Typing Sound")]
    public AudioClip typingSound;
    [Range(0f, 0.5f)] public float typingSoundProbability = 0.5f;

    [Header("Choice UI")]
    public GameObject choicesPanel;
    public Button[] choiceButtons;

    // Внутренние переменные
    private List<DialogueLine> currentDialogueList;
    private int currentIndex;
    private bool isDialogueActive = false;
    private Vector3 originalCameraPosition;
    private Quaternion originalCameraRotation;
    private bool isCameraMoving = false;
    private Transform currentCameraTarget;
    private float currentCameraSpeed;
    private List<GameObject> activatedObjects = new List<GameObject>();
    private List<GameObject> deactivatedObjects = new List<GameObject>();
    private List<MonoBehaviour> activatedScripts = new List<MonoBehaviour>();
    private Animator lastUsedAnimator;
    private string lastAnimationName;
    private Animator playerAnimator;
    private SpriteRenderer playerSprite;
    private Rigidbody2D playerRb;
    private string currentText;
    private int currentCharIndex;
    private float lastCharTime;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    private float currentTextSpeed;
    private float currentCommaPause;
    private float currentDotPause;
    private bool awaitingContinue = false;
    private DialogueLine currentLine;

    private bool playerInTrigger = false;
    private bool dialogueAlreadyStarted = false;

    void Start()
    {
        MigrateLegacySettings(dialogueLines);

        if (dialoguePanel != null)
            Debug.Log("Dialogue Panel is well!");
        else
            Debug.LogError("Dialogue Panel is not assigned!");

        if (interactionHint != null)
            interactionHint.SetActive(false);

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera != null)
        {
            originalCameraPosition = mainCamera.transform.position;
            originalCameraRotation = mainCamera.transform.rotation;
        }
        if (playerController == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag(playerTag);
            if (player != null) playerController = player.GetComponent<MonoBehaviour>();
        }

        if (choicesPanel != null)
            choicesPanel.SetActive(false);
    }

    private void MigrateLegacySettings(List<DialogueLine> lines)
    {
        if (lines == null) return;
        foreach (var line in lines)
        {
            if (line == null) continue;

            if (!line.useCustomTextSettings && (line.textSpeed > 0f || line.commaPause > 0f || line.dotPause > 0f))
            {
                line.useCustomTextSettings = true;
            }

            if (line.choices != null)
            {
                foreach (var choice in line.choices)
                {
                    if (choice != null && choice.responseLines != null)
                    {
                        MigrateLegacySettings(choice.responseLines);
                    }
                }
            }
        }
    }

    void Update()
    {
        if (isDialogueActive && Input.GetKeyDown(continueKey))
        {
            dialoguePanel.SetActive(true);
            if (isTyping)
            {
                CompleteCurrentText();
            }
            else if (awaitingContinue)
            {
                OnContinueClicked();
            }
        }

        if (requireInteractionKey && playerInTrigger && !dialogueAlreadyStarted && Input.GetKeyDown(interactionKey))
        {
            dialogueAlreadyStarted = true;
            if (interactionHint != null)
                interactionHint.SetActive(false);

            StartDialogue(dialogueLines);

            if (GetComponent<Collider2D>() != null)
                GetComponent<Collider2D>().enabled = false;
        }

        if (isCameraMoving && currentCameraTarget != null)
        {
            MoveCameraToTarget();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            if (requireInteractionKey)
            {
                if (dialogueAlreadyStarted)
                    return;

                playerInTrigger = true;
                if (interactionHint != null)
                    interactionHint.SetActive(true);
            }
            else
            {
                StartDialogue(dialogueLines);
                if (GetComponent<Collider2D>() != null)
                    GetComponent<Collider2D>().enabled = false;
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag) && requireInteractionKey)
        {
            playerInTrigger = false;
            if (interactionHint != null)
                interactionHint.SetActive(false);
        }
    }

    public void StartDialogue(List<DialogueLine> lines)
    {
        if (dialoguePanel == null || dialogueText == null || npcFace == null)
        {
            Debug.LogError("UI components are not properly assigned!");
            return;
        }

        MigrateLegacySettings(lines);

        currentDialogueList = new List<DialogueLine>(lines);
        currentIndex = 0;

        playerAnimator = playerController?.GetComponent<Animator>();
        playerSprite = playerController?.GetComponent<SpriteRenderer>();
        playerRb = playerController?.GetComponent<Rigidbody2D>();

        dialoguePanel.SetActive(true);
        isDialogueActive = true;

        if (playerController != null)
        {
            playerController.enabled = false;
            Rigidbody2D rb = playerController.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }

        if (playerAnimator != null)
        {
            AnimatorStateInfo state = playerAnimator.GetCurrentAnimatorStateInfo(0);
            playerAnimator.Play(state.fullPathHash, 0, 0f);
            playerAnimator.speed = 0f;
        }

        if (playerRb != null) playerRb.linearVelocity = Vector2.zero;

        if (choicesPanel != null) choicesPanel.SetActive(false);
        if (continueArrow != null) continueArrow.SetActive(false);
        awaitingContinue = false;

        ShowNextLine();
    }

    // МНОГОЯЗЫЧНОСТЬ: Получение локализованного текста реплики
    private string GetLocalizedLineText(DialogueLine line)
{
    if (line == null) return "";

    // Если переводов нет, возвращаем оригинальный текст
    if (line.translations == null || line.translations.Count == 0)
        return line.text;

    string currentLang = LanguageManager.CurrentLanguage;
    foreach (var t in line.translations)
    {
        if (t.languageCode == currentLang)
            return t.text;
    }

    // Перевод не найден
    bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
    if (isDefault)
        return line.text;   // для русского без пометки
    else
        return line.text + "";
}

private string GetLocalizedChoiceText(DialogueChoice choice)
{
    if (choice == null) return "";

    if (choice.translations == null || choice.translations.Count == 0)
        return choice.choiceText;

    string currentLang = LanguageManager.CurrentLanguage;
    foreach (var t in choice.translations)
    {
        if (t.languageCode == currentLang)
            return t.text;
    }

    bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
    if (isDefault)
        return choice.choiceText;
    else
        return choice.choiceText + "";
}

    void ShowNextLine()
    {
        dialoguePanel.SetActive(true);
        if (isCameraMoving)
        {
            isCameraMoving = false;
            currentCameraTarget = null;
        }

        if (continueArrow != null) continueArrow.SetActive(false);
        awaitingContinue = false;

        if (currentIndex >= currentDialogueList.Count)
        {
            EndDialogue();
            return;
        }

        currentLine = currentDialogueList[currentIndex];
        currentIndex++;

        // МНОГОЯЗЫЧНОСТЬ: Заменяем текст локализованной версией
        currentText = GetLocalizedLineText(currentLine);

        isTyping = true;
        currentCharIndex = 0;
        lastCharTime = Time.time;

        if (currentLine.useCustomTextSettings)
        {
            currentTextSpeed = currentLine.textSpeed > 0 ? currentLine.textSpeed : defaultTextSpeed;
            currentCommaPause = currentLine.commaPause > 0 ? currentLine.commaPause : defaultCommaPause;
            currentDotPause = currentLine.dotPause > 0 ? currentLine.dotPause : defaultDotPause;
        }
        else
        {
            currentTextSpeed = defaultTextSpeed;
            currentCommaPause = defaultCommaPause;
            currentDotPause = defaultDotPause;
        }

        if (instantText)
        {
            dialogueText.text = currentText;
            isTyping = false;
            awaitingContinue = true;
            if (continueArrow != null) continueArrow.SetActive(true);
        }
        else
        {
            dialogueText.text = "";
            typingCoroutine = StartCoroutine(TypeText(currentLine));
        }

        if (npcFace != null && currentLine.emotion != null)
            npcFace.sprite = currentLine.emotion;

        if (currentLine.useVoice && currentLine.voiceClip != null)
        {
            AudioSource.PlayClipAtPoint(currentLine.voiceClip, Camera.main.transform.position);
        }

        if (currentLine.useEvent)
        {
            ProcessDialogueEvent(currentLine.dialogueEvent);
        }
    }

    private IEnumerator TypeText(DialogueLine line)
    {
        dialoguePanel.SetActive(true);
        while (currentCharIndex < currentText.Length)
        {
            if (Time.time - lastCharTime >= currentTextSpeed)
            {
                char currentChar = currentText[currentCharIndex];
                dialogueText.text += currentChar;
                currentCharIndex++;
                lastCharTime = Time.time;

                if (typingSound != null && !IsPunctuation(currentChar) && UnityEngine.Random.value < typingSoundProbability)
                {
                    AudioSource.PlayClipAtPoint(typingSound, mainCamera.transform.position);
                }

                if (currentChar == ',')
                {
                    yield return new WaitForSeconds(currentCommaPause);
                }
                else if (currentChar == '.' || currentChar == '!' || currentChar == '?')
                {
                    yield return new WaitForSeconds(currentDotPause);
                }
            }
            yield return null;
        }
        isTyping = false;
        awaitingContinue = true;
        if (continueArrow != null) continueArrow.SetActive(true);
    }

    private void CompleteCurrentText()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        dialogueText.text = currentText;
        isTyping = false;
        awaitingContinue = true;
        if (continueArrow != null) continueArrow.SetActive(true);
    }

    private void OnContinueClicked()
    {
        if (continueArrow != null) continueArrow.SetActive(false);
        awaitingContinue = false;

        if (currentLine != null && currentLine.choices != null && currentLine.choices.Count > 0)
        {
            ShowChoices(currentLine.choices);
            return;
        }

        if (currentIndex >= currentDialogueList.Count)
        {
            EndDialogue();
        }
        else
        {
            ShowNextLine();
        }
    }

    private void ShowChoices(List<DialogueChoice> choices)
    {
        if (choicesPanel == null || choiceButtons == null || choiceButtons.Length == 0)
        {
            Debug.LogError("Choice UI components are not assigned!");
            EndDialogue();
            return;
        }

        choicesPanel.SetActive(true);

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (choiceButtons[i] != null)
            {
                choiceButtons[i].gameObject.SetActive(false);
                choiceButtons[i].onClick.RemoveAllListeners();
            }
        }

        int count = Mathf.Min(choices.Count, choiceButtons.Length);
        for (int i = 0; i < count; i++)
        {
            Button btn = choiceButtons[i];
            if (btn != null)
            {
                btn.gameObject.SetActive(true);
                Text btnText = btn.GetComponentInChildren<Text>();
                if (btnText != null)
                {
                    // МНОГОЯЗЫЧНОСТЬ: Локализуем текст кнопки
                    btnText.text = GetLocalizedChoiceText(choices[i]);
                }

                int index = i;
                btn.onClick.AddListener(() => OnChoiceSelected(index));
            }
        }
    }

    private void OnChoiceSelected(int index)
    {
        if (choicesPanel != null) choicesPanel.SetActive(false);

        DialogueChoice chosen = currentLine.choices[index];

        if (chosen.responseLines != null && chosen.responseLines.Count > 0)
        {
            currentDialogueList.InsertRange(currentIndex, chosen.responseLines);
        }

        ShowNextLine();
    }

    private bool IsPunctuation(char c)
    {
        return c == ',' || c == '.' || c == '!' || c == '?' || c == ':' || c == ';' || c == '-';
    }

    void ProcessDialogueEvent(DialogueEvent dialogueEvent)
    {
        if (dialogueEvent == null) return;

        switch (dialogueEvent.eventType)
        {
            case DialogueEvent.EventType.CameraMove:
                if (dialogueEvent.cameraTarget != null && mainCamera != null)
                {
                    currentCameraTarget = dialogueEvent.cameraTarget;
                    currentCameraSpeed = dialogueEvent.cameraMoveSpeed;
                    isCameraMoving = true;
                }
                break;

            case DialogueEvent.EventType.PlayAnimation:
                if (dialogueEvent.targetAnimator != null)
                {
                    lastUsedAnimator = dialogueEvent.targetAnimator;
                    lastAnimationName = dialogueEvent.animationName;

                    if (!string.IsNullOrEmpty(dialogueEvent.triggerName))
                    {
                        dialogueEvent.targetAnimator.SetTrigger(dialogueEvent.triggerName);
                    }
                    else if (!string.IsNullOrEmpty(dialogueEvent.animationName))
                    {
                        dialogueEvent.targetAnimator.Play(dialogueEvent.animationName);
                    }
                }
                break;

            case DialogueEvent.EventType.ActivateObject:
                if (dialogueEvent.targetObject != null)
                {
                    dialogueEvent.targetObject.SetActive(true);
                    if (dialogueEvent.resetAfterDialogue)
                    {
                        activatedObjects.Add(dialogueEvent.targetObject);
                    }
                }
                break;

            case DialogueEvent.EventType.DeactivateObject:
                if (dialogueEvent.targetObject != null)
                {
                    dialogueEvent.targetObject.SetActive(false);
                    if (dialogueEvent.resetAfterDialogue)
                    {
                        deactivatedObjects.Add(dialogueEvent.targetObject);
                    }
                }
                break;

            case DialogueEvent.EventType.ToggleObject:
                if (dialogueEvent.targetObject != null)
                {
                    if (dialogueEvent.IsMe)
                    {
                        ShowNextLine();
                        EndDialogue();
                    }
                    dialogueEvent.targetObject.SetActive(!dialogueEvent.targetObject.activeSelf);
                }
                break;

            case DialogueEvent.EventType.TriggerFunction:
                if (dialogueEvent.targetScript != null && !string.IsNullOrEmpty(dialogueEvent.functionName))
                {
                    System.Type scriptType = dialogueEvent.targetScript.GetType();
                    System.Reflection.MethodInfo method = scriptType.GetMethod(dialogueEvent.functionName);

                    if (method != null)
                    {
                        System.Reflection.ParameterInfo[] parameters = method.GetParameters();

                        if (parameters.Length == 0)
                        {
                            method.Invoke(dialogueEvent.targetScript, null);
                        }
                        else
                        {
                            Type paramType = parameters[0].ParameterType;

                            if (paramType == typeof(string))
                            {
                                method.Invoke(dialogueEvent.targetScript, new object[] { dialogueEvent.stringParameter });
                            }
                            else if (paramType == typeof(int))
                            {
                                method.Invoke(dialogueEvent.targetScript, new object[] { dialogueEvent.intParameter });
                            }
                            else if (paramType == typeof(float))
                            {
                                method.Invoke(dialogueEvent.targetScript, new object[] { dialogueEvent.floatParameter });
                            }
                            else if (paramType == typeof(bool))
                            {
                                method.Invoke(dialogueEvent.targetScript, new object[] { dialogueEvent.boolParameter });
                            }
                        }

                        if (dialogueEvent.resetAfterDialogue)
                        {
                            activatedScripts.Add(dialogueEvent.targetScript);
                        }
                    }
                    else
                    {
                        Debug.LogError($"Function {dialogueEvent.functionName} not found in {scriptType.Name}");
                    }
                }
                break;
        }
    }

    void MoveCameraToTarget()
    {
        if (mainCamera == null || currentCameraTarget == null) return;

        float step = currentCameraSpeed * Time.deltaTime;
        mainCamera.transform.position = Vector3.MoveTowards(mainCamera.transform.position,
            currentCameraTarget.position, step);
        mainCamera.transform.rotation = Quaternion.RotateTowards(mainCamera.transform.rotation,
            currentCameraTarget.rotation, step * 10);

        if (Vector3.Distance(mainCamera.transform.position, currentCameraTarget.position) < 0.1f)
        {
            isCameraMoving = false;
        }
    }

    void ResetAllEvents()
    {
        if (isCameraMoving && mainCamera != null)
        {
            isCameraMoving = false;
            mainCamera.transform.position = originalCameraPosition;
            mainCamera.transform.rotation = originalCameraRotation;
        }

        if (lastUsedAnimator != null)
        {
            lastUsedAnimator.Play("Idle");
        }

        foreach (var obj in activatedObjects)
        {
            //if (obj != null) obj.SetActive(false);
        }
        activatedObjects.Clear();

        foreach (var obj in deactivatedObjects)
        {
            if (obj != null) obj.SetActive(true);
        }
        deactivatedObjects.Clear();
    }

    public void EndDialogue()
    {
        if (playerAnimator != null) playerAnimator.speed = 1f;

        if (playerController != null)
            playerController.enabled = true;

        if (continueArrow != null) continueArrow.SetActive(false);
        if (choicesPanel != null) choicesPanel.SetActive(false);

        dialoguePanel.SetActive(false);
        isDialogueActive = false;
        awaitingContinue = false;

        currentDialogueList = null;
        currentIndex = 0;

        ResetAllEvents();
    }

    public bool IsTyping => isTyping;

    public string CurrentDisplayText
    {
        get => dialogueText.text;
        set => dialogueText.text = value;
    }
}