using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class StyleMenu : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button notesButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private CanvasGroup menuGroup;
    [SerializeField] private RectTransform particlesContainer;

    [Header("Settings Panel")]
    [SerializeField] private CanvasGroup settingsPanel;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Button closeSettingsButton;

    [Header("Notes Panel")]
    [SerializeField] private CanvasGroup notesPanel;
    [SerializeField] private TMP_Text notesContent;
    [SerializeField] private Button closeNotesButton;
    [SerializeField] private List<string> collectedNotes = new List<string>();

    [Header("Animation Settings")]
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private float buttonSpacing = 120f;
    [SerializeField] private float hoverScaleAmount = 1.1f;
    [SerializeField] private float hoverDuration = 0.3f;

    [Header("Audio")]
    [SerializeField] private AudioSource menuMusic;
    [SerializeField] private AudioSource buttonHoverSound;
    [SerializeField] private AudioSource buttonClickSound;

    private Vector3[] buttonOriginalScales;
    private Button[] menuButtons;

    private void Start()
    {
        InitializeMenu();
        AnimateMenuEntrance();
        InvokeRepeating(nameof(AnimateParticles), 0f, 0.1f);

        // Добавляем тестовые заметки
        AddNote("Первая заметка: Добро пожаловать в игру!");
        AddNote("Вторая заметка: Используйте WASD для перемещения");
    }

    private void InitializeMenu()
    {
        menuButtons = new[] { playButton, settingsButton, quitButton, notesButton };
        buttonOriginalScales = new Vector3[menuButtons.Length];

        for (int i = 0; i < menuButtons.Length; i++)
        {
            Button button = menuButtons[i];
            buttonOriginalScales[i] = button.transform.localScale;
            int index = i;
            button.onClick.AddListener(() => OnButtonClick(button));

            EventTrigger trigger = button.gameObject.AddComponent<EventTrigger>();

            var entryPointerEnter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            entryPointerEnter.callback.AddListener((data) => { OnButtonHover(index); });
            trigger.triggers.Add(entryPointerEnter);

            var entryPointerExit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            entryPointerExit.callback.AddListener((data) => { OnButtonExit(index); });
            trigger.triggers.Add(entryPointerExit);
        }

        // Инициализация панели настроек
        settingsPanel.alpha = 0;
        settingsPanel.interactable = false;
        settingsPanel.blocksRaycasts = false;
        closeSettingsButton.onClick.AddListener(HideSettings);
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);

        // Инициализация панели заметок
        notesPanel.alpha = 0;
        notesPanel.interactable = false;
        notesPanel.blocksRaycasts = false;
        closeNotesButton.onClick.AddListener(HideNotes);
        UpdateNotesContent();
    }

    public void AddNote(string noteText)
    {
        collectedNotes.Add(noteText);
        UpdateNotesContent();
    }

    private void UpdateNotesContent()
    {
        notesContent.text = string.Join("\n\n", collectedNotes);
    }

    private void ShowNotes()
    {
        notesPanel.interactable = true;
        notesPanel.blocksRaycasts = true;
        notesPanel.DOFade(1, 0.3f);

        RectTransform notesRect = notesPanel.GetComponent<RectTransform>();
        notesRect.localScale = Vector3.one * 0.9f;
        notesRect.DOScale(1, 0.3f).SetEase(Ease.OutBack);
    }

    private void HideNotes()
    {
        notesPanel.interactable = false;
        notesPanel.blocksRaycasts = false;
        notesPanel.DOFade(0, 0.3f);
    }

    private void AnimateMenuEntrance()
    {
        menuGroup.alpha = 0;
        titleText.transform.localScale = Vector3.zero;

        menuGroup.DOFade(1, fadeDuration).SetEase(Ease.OutQuad);

        titleText.transform.DOScale(1, fadeDuration * 0.8f)
            .SetEase(Ease.OutBack)
            .SetDelay(fadeDuration * 0.2f);

        for (int i = 0; i < menuButtons.Length; i++)
        {
            RectTransform buttonRect = menuButtons[i].GetComponent<RectTransform>();
            Vector3 originalPos = buttonRect.anchoredPosition;
            buttonRect.anchoredPosition = new Vector2(originalPos.x - 200, originalPos.y);

            buttonRect.DOAnchorPosX(originalPos.x, fadeDuration * 0.6f)
                .SetEase(Ease.OutBack)
                .SetDelay(fadeDuration * 0.4f + i * 0.1f);
        }
    }

    private void AnimateParticles()
    {
        if (particlesContainer != null)
        {
            Vector2 mousePos = Input.mousePosition;
            Vector2 normalizedPos = new Vector2(
                mousePos.x / Screen.width - 0.5f,
                mousePos.y / Screen.height - 0.5f);

            particlesContainer.anchoredPosition = normalizedPos * 30f;
        }
    }

    private void OnButtonHover(int buttonIndex)
    {
        menuButtons[buttonIndex].transform.DOScale(
            buttonOriginalScales[buttonIndex] * hoverScaleAmount,
            hoverDuration).SetEase(Ease.OutBack);

        buttonHoverSound.pitch = Random.Range(0.95f, 1.05f);
        buttonHoverSound.Play();
    }

    private void OnButtonExit(int buttonIndex)
    {
        menuButtons[buttonIndex].transform.DOScale(
            buttonOriginalScales[buttonIndex],
            hoverDuration).SetEase(Ease.OutQuad);
    }

    private void OnButtonClick(Button button)
    {
        buttonClickSound.Play();

        Sequence clickSequence = DOTween.Sequence();
        clickSequence.Append(button.transform.DOScale(
            buttonOriginalScales[System.Array.IndexOf(menuButtons, button)] * 0.9f, 0.1f));
        clickSequence.Append(button.transform.DOScale(
            buttonOriginalScales[System.Array.IndexOf(menuButtons, button)] * 1.1f, 0.4f).SetEase(Ease.OutBack));

        if (button == playButton)
        {
            //clickSequence.OnComplete(() => SceneManager.LoadScene("GameScene"));
        }
        else if (button == settingsButton)
        {
            clickSequence.OnComplete(ShowSettings);
        }
        else if (button == notesButton)
        {
            clickSequence.OnComplete(ShowNotes);
        }
        else if (button == quitButton)
        {
            clickSequence.OnComplete(QuitGame);
        }
    }

    private void ShowSettings()
    {
        settingsPanel.interactable = true;
        settingsPanel.blocksRaycasts = true;
        settingsPanel.DOFade(1, 0.3f);

        RectTransform settingsRect = settingsPanel.GetComponent<RectTransform>();
        settingsRect.localScale = Vector3.one * 0.9f;
        settingsRect.DOScale(1, 0.3f).SetEase(Ease.OutBack);
    }

    private void HideSettings()
    {
        settingsPanel.interactable = false;
        settingsPanel.blocksRaycasts = false;
        settingsPanel.DOFade(0, 0.3f);
    }

    private void SetMusicVolume(float volume)
    {
        menuMusic.volume = volume;
    }

    private void SetSFXVolume(float volume)
    {
        buttonHoverSound.volume = volume;
        buttonClickSound.volume = volume;
    }

    private void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
