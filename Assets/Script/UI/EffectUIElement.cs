using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class EffectUIElement : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [System.Serializable]
    public struct EffectIconEntry
    {
        public string effectTypeName;
        public Sprite icon;
    }

    [Header("UI References")]
    public Image effectIcon;
    public Text effectNameText;
    public Text timerText;
    public Text descriptionText;
    public Image backgroundImage;
    public CanvasGroup canvasGroup;

    [Header("Icon Settings")]
    public EffectIconEntry[] effectIcons;
    public Sprite defaultIcon;

    [Header("Animation Settings")]
    public float fadeInTime = 0.3f;
    public float fadeOutTime = 0.5f;

    private Effect currentEffect;
    private bool isHovering = false;

    private void Awake()
    {
        FindUIComponents();

        if (descriptionText != null)
            descriptionText.gameObject.SetActive(false);

        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        canvasGroup.alpha = 0f;
    }

    private void FindUIComponents()
    {
        if (effectIcon == null)
        {
            Transform iconTransform = transform.Find("Icon");
            effectIcon = iconTransform != null ? iconTransform.GetComponent<Image>() : GetComponentInChildren<Image>();
        }

        if (effectNameText == null)
        {
            Transform nameTransform = transform.Find("NameText");
            effectNameText = nameTransform != null ? nameTransform.GetComponent<Text>() : GetComponentInChildren<Text>();
        }

        if (timerText == null)
        {
            Transform timerTransform = transform.Find("TimerText");
            if (timerTransform != null)
                timerText = timerTransform.GetComponent<Text>();
        }

        if (descriptionText == null)
        {
            Transform descTransform = transform.Find("DescriptionText");
            if (descTransform != null)
                descriptionText = descTransform.GetComponent<Text>();
        }

        if (backgroundImage == null)
            backgroundImage = GetComponent<Image>();
    }

    public void Initialize(Effect effect)
    {
        if (effect == null) return;

        currentEffect = effect;
        FindUIComponents();

        Sprite iconSprite = GetIconForEffect(effect);
        if (effectIcon != null)
        {
            effectIcon.sprite = iconSprite;
            effectIcon.preserveAspect = true;
        }

        if (effectNameText != null)
        {
            effectNameText.text = effect.GetLocalizedName();       // ← ЛОКАЛИЗАЦИЯ
            effectNameText.color = effect.displayColor;
        }

        UpdateTimer(effect.timeRemaining);

        if (descriptionText != null)
        {
            descriptionText.text = effect.GetLocalizedDescription(); // ← ЛОКАЛИЗАЦИЯ
            descriptionText.color = effect.displayColor;
        }

        if (backgroundImage != null)
        {
            backgroundImage.color = new Color(effect.displayColor.r, effect.displayColor.g, effect.displayColor.b, 0.2f);
        }

        // Подписка на смену языка
        LanguageManager.OnLanguageChanged += OnLanguageChanged;

        StartCoroutine(FadeIn());
    }

    private void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
        currentEffect = null;
        StopAllCoroutines();
    }

    private void OnLanguageChanged()
    {
        if (currentEffect == null) return;

        if (effectNameText != null)
            effectNameText.text = currentEffect.GetLocalizedName();

        if (descriptionText != null && isHovering)
            descriptionText.text = currentEffect.GetLocalizedDescription();
        else if (descriptionText != null && !isHovering)
            descriptionText.text = currentEffect.GetLocalizedDescription(); // обновим на будущее
    }

    private Sprite GetIconForEffect(Effect effect)
    {
        string key = effect.IconKey;
        foreach (var entry in effectIcons)
        {
            if (entry.effectTypeName == key)
                return entry.icon;
        }
        Debug.LogWarning($"EffectUIElement: No icon found for effect type '{key}'. Using default icon.");
        return defaultIcon;
    }

    public void UpdateIcon(Sprite newIcon, Color newColor)
    {
        if (effectIcon != null)
        {
            effectIcon.sprite = newIcon ?? defaultIcon;
            effectIcon.color = newColor;
        }
    }

    private IEnumerator FadeIn()
    {
        float elapsed = 0f;
        while (elapsed < fadeInTime)
        {
            if (canvasGroup != null)
                canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeInTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (canvasGroup != null)
            canvasGroup.alpha = 1f;
    }

    private IEnumerator FadeOut()
    {
        float elapsed = 0f;
        float startAlpha = canvasGroup != null ? canvasGroup.alpha : 1f;

        while (elapsed < fadeOutTime)
        {
            if (canvasGroup != null)
                canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeOutTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        Destroy(gameObject);
    }

    public void UpdateTimer(float timeRemaining)
    {
        if (timerText != null && currentEffect != null)
        {
            if (currentEffect.isPermanent || currentEffect.duration <= 0)
            {
                timerText.text = "∞";
                timerText.color = Color.white;
            }
            else
            {
                int seconds = Mathf.CeilToInt(timeRemaining);
                timerText.text = seconds.ToString();

                if (seconds <= 3)
                    timerText.color = Color.red;
                else if (seconds <= 10)
                    timerText.color = Color.yellow;
                else
                    timerText.color = Color.green;
            }
        }
    }

    public void UpdateDisplay(Effect effect)
    {
        if (effect != currentEffect) return;

        UpdateTimer(effect.timeRemaining);

        Sprite newIcon = GetIconForEffect(effect);
        if (effectIcon != null && effectIcon.sprite != newIcon)
            effectIcon.sprite = newIcon;

        if (descriptionText != null && isHovering)
            descriptionText.text = effect.GetLocalizedDescription();  // ← ЛОКАЛИЗАЦИЯ

        if (effectNameText != null)
            effectNameText.text = effect.GetLocalizedName();          // ← ЛОКАЛИЗАЦИЯ
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        if (descriptionText != null)
        {
            descriptionText.text = currentEffect?.GetLocalizedDescription(); // ← ЛОКАЛИЗАЦИЯ
            descriptionText.gameObject.SetActive(true);
        }

        transform.localScale = Vector3.one * 1.05f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        if (descriptionText != null)
            descriptionText.gameObject.SetActive(false);

        transform.localScale = Vector3.one * 1f;
    }

    public void RemoveEffect()
    {
        StartCoroutine(FadeOut());
    }
}