using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using System;

[System.Serializable]
public class EffectLocalizationEntry
{
    public string effectTypeName;  // Имя класса эффекта: "SpeedEffect", "PoisonEffect" и т.д.
    
    [Header("Переводы")]
    public List<LocalizedEffectStrings> translations = new List<LocalizedEffectStrings>();
}

public class EffectUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Transform effectsPanel;
    public GameObject effectPrefab;
    public VerticalLayoutGroup verticalLayoutGroup;

    [Header("Настройки отображения")]
    public float updateInterval = 0.5f;
    public int maxVisibleEffects = 10;
    public float spacingBetweenEffects = 10f;
    public float effectElementHeight = 50f;
    public float effectElementWidth = 200f;

    [Header("Автоматическое скрытие")]
    public bool autoHideEffects = false;
    public float hideDelay = 3f;
    public float showDuration = 2f;

    [Header("Внешний вид")]
    public Color normalTimerColor = Color.green;
    public Color warningTimerColor = Color.red;
    public int nameFontSize = 14;
    public int timerFontSize = 12;

    // ================== ЛОКАЛИЗАЦИЯ ЭФФЕКТОВ ==================
    [Header("Локализация эффектов")]
    [Tooltip("Настройте переводы для каждого типа эффекта. Ключ — имя класса эффекта (например, SpeedEffect).")]
    public List<EffectLocalizationEntry> effectLocalizations = new List<EffectLocalizationEntry>();
    // ===========================================================

    private Dictionary<Effect, EffectUIElement> effectUIElements = new Dictionary<Effect, EffectUIElement>();
    private List<Effect> effectOrder = new List<Effect>();
    private float updateTimer;
    private float hideTimer;
    private bool isHidden = false;

    public static EffectUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        InitializeUI();
        LanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        // При смене языка обновляем все активные эффекты
        foreach (var kvp in effectUIElements)
        {
            if (kvp.Value != null && kvp.Key != null)
            {
                ApplyLocalizationToEffect(kvp.Key);
                kvp.Value.UpdateDisplay(kvp.Key);
            }
        }
    }

    /// <summary>
    /// Применяет переводы к эффекту из настроек EffectUI
    /// </summary>
    private void ApplyLocalizationToEffect(Effect effect)
    {
        if (effect == null) return;

        string effectTypeName = effect.GetType().Name;

        foreach (var entry in effectLocalizations)
        {
            if (entry.effectTypeName == effectTypeName)
            {
                // Заменяем или добавляем переводы в эффект
                if (effect.localizedStrings == null)
                    effect.localizedStrings = new List<LocalizedEffectStrings>();

                effect.localizedStrings.Clear();
                foreach (var trans in entry.translations)
                {
                    effect.localizedStrings.Add(new LocalizedEffectStrings
                    {
                        languageCode = trans.languageCode,
                        localizedName = trans.localizedName,
                        localizedDescription = trans.localizedDescription
                    });
                }
                return;
            }
        }

        // Если перевод не найден, оставляем пустой список
        // (будет использоваться русский запасной текст)
        if (effect.localizedStrings == null)
            effect.localizedStrings = new List<LocalizedEffectStrings>();
        else
            effect.localizedStrings.Clear();
    }

    /// <summary>
    /// Возвращает локализованные строки для эффекта (для внешнего использования)
    /// </summary>
    public LocalizedEffectStrings GetLocalizedStringsForEffect(Effect effect)
    {
        if (effect == null) return null;

        string effectTypeName = effect.GetType().Name;
        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var entry in effectLocalizations)
        {
            if (entry.effectTypeName == effectTypeName)
            {
                foreach (var trans in entry.translations)
                {
                    if (trans.languageCode == currentLang)
                        return trans;
                }

                // Ищем русский как запасной
                foreach (var trans in entry.translations)
                {
                    if (trans.languageCode == "ru" || trans.languageCode == LanguageManager.DefaultLanguage)
                        return trans;
                }
            }
        }

        return null;
    }

    private void InitializeUI()
    {
        if (effectsPanel == null)
        {
            effectsPanel = transform;
            Debug.LogWarning("Effects Panel not assigned, using current transform");
        }

        if (effectPrefab == null)
        {
            Debug.LogError("Effect Prefab not assigned in EffectUI!");
            return;
        }

        if (verticalLayoutGroup == null)
        {
            verticalLayoutGroup = effectsPanel.GetComponent<VerticalLayoutGroup>();
            if (verticalLayoutGroup == null)
                verticalLayoutGroup = effectsPanel.gameObject.AddComponent<VerticalLayoutGroup>();
        }

        verticalLayoutGroup.spacing = spacingBetweenEffects;
        verticalLayoutGroup.childAlignment = TextAnchor.UpperCenter;
        verticalLayoutGroup.childControlHeight = true;
        verticalLayoutGroup.childControlWidth = true;
        verticalLayoutGroup.childForceExpandHeight = false;
        verticalLayoutGroup.childForceExpandWidth = false;

        ContentSizeFitter sizeFitter = effectsPanel.GetComponent<ContentSizeFitter>();
        if (sizeFitter == null)
            sizeFitter = effectsPanel.gameObject.AddComponent<ContentSizeFitter>();
        sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

        ShowEffects();
    }

    private void Update()
    {
        updateTimer -= Time.deltaTime;
        if (updateTimer <= 0)
        {
            UpdateEffectTimers();
            updateTimer = updateInterval;
        }

        if (autoHideEffects)
            HandleAutoHide();
    }

    private void HandleAutoHide()
    {
        if (effectUIElements.Count > 0)
        {
            hideTimer -= Time.deltaTime;
            if (hideTimer <= 0 && !isHidden)
                HideEffects();
        }
        else
        {
            isHidden = false;
            if (effectsPanel != null)
                effectsPanel.gameObject.SetActive(false);
        }
    }

    public void ShowEffects()
    {
        if (effectsPanel != null)
        {
            effectsPanel.gameObject.SetActive(true);
            isHidden = false;
            hideTimer = showDuration;
        }
    }

    public void HideEffects()
    {
        if (effectsPanel != null && effectUIElements.Count > 0)
        {
            effectsPanel.gameObject.SetActive(false);
            isHidden = true;
        }
    }

    public void AddEffect(Effect effect)
    {
        if (effect == null || effectUIElements.ContainsKey(effect) || effectsPanel == null || effectPrefab == null)
            return;

        // Применяем локализацию из настроек EffectUI
        ApplyLocalizationToEffect(effect);

        if (autoHideEffects)
            ShowEffects();

        GameObject effectUI = Instantiate(effectPrefab, effectsPanel);
        EffectUIElement uiElement = effectUI.GetComponent<EffectUIElement>();

        if (uiElement != null)
        {
            uiElement.Initialize(effect);

            RectTransform rectTransform = effectUI.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.pivot = new Vector2(0.5f, 1f);
                rectTransform.anchorMin = new Vector2(0.5f, 1f);
                rectTransform.anchorMax = new Vector2(0.5f, 1f);
                rectTransform.anchoredPosition = Vector2.zero;
                rectTransform.sizeDelta = new Vector2(effectElementWidth, effectElementHeight);
            }
        }
        else
        {
            Debug.LogError("Failed to get EffectUIElement component from prefab!");
            Destroy(effectUI);
            return;
        }

        effectUIElements.Add(effect, uiElement);
        effectOrder.Add(effect);
        UpdateEffectsOrder();

        Debug.Log($"Эффект добавлен в UI: {effect.GetLocalizedName()}");
    }

    public void RemoveEffect(Effect effect)
    {
        if (effect == null) return;

        if (effectUIElements.TryGetValue(effect, out EffectUIElement uiElement))
        {
            uiElement.RemoveEffect();
            effectUIElements.Remove(effect);
            effectOrder.Remove(effect);
            UpdateEffectsOrder();
        }
    }

    private void UpdateEffectsOrder()
    {
        effectOrder.RemoveAll(effect => effect == null);

        while (effectOrder.Count > maxVisibleEffects)
        {
            Effect oldestEffect = effectOrder[0];
            RemoveEffect(oldestEffect);
        }

        for (int i = 0; i < effectOrder.Count; i++)
        {
            if (effectUIElements.TryGetValue(effectOrder[i], out EffectUIElement uiElement))
                uiElement.transform.SetSiblingIndex(effectOrder.Count - 1 - i);
        }
    }

    private void UpdateEffectTimers()
    {
        foreach (var kvp in effectUIElements.ToList())
        {
            Effect effect = kvp.Key;
            EffectUIElement uiElement = kvp.Value;

            if (effect == null || uiElement == null)
            {
                effectUIElements.Remove(effect);
                effectOrder.Remove(effect);
                continue;
            }

            uiElement.UpdateTimer(effect.timeRemaining);
        }
    }

    public void ClearAllEffects()
    {
        foreach (var uiElement in effectUIElements.Values)
        {
            if (uiElement != null)
                uiElement.RemoveEffect();
        }
        effectUIElements.Clear();
        effectOrder.Clear();

        if (autoHideEffects)
            HideEffects();
    }

    public void UpdateEffectDisplay()
    {
        foreach (var kvp in effectUIElements)
        {
            Effect effect = kvp.Key;
            EffectUIElement uiElement = kvp.Value;
            if (uiElement != null)
            {
                ApplyLocalizationToEffect(effect);
                uiElement.UpdateDisplay(effect);
            }
        }
    }

    // Методы для настройки из кода
    public void SetUpdateInterval(float newInterval) => updateInterval = Mathf.Max(0.1f, newInterval);
    public void SetSpacing(float newSpacing)
    {
        spacingBetweenEffects = newSpacing;
        if (verticalLayoutGroup != null)
            verticalLayoutGroup.spacing = newSpacing;
    }

    public void SetElementSize(float width, float height)
    {
        effectElementWidth = width;
        effectElementHeight = height;
        UpdateAllElementSizes();
    }

    public void SetTimerColors(Color normalColor, Color warningColor)
    {
        normalTimerColor = normalColor;
        warningTimerColor = warningColor;
        UpdateAllElementTimers();
    }

    public void SetFontSizes(int nameSize, int timerSize)
    {
        nameFontSize = nameSize;
        timerFontSize = timerSize;
    }

    private void UpdateAllElementSizes()
    {
        foreach (var uiElement in effectUIElements.Values)
        {
            if (uiElement != null)
            {
                RectTransform rectTransform = uiElement.GetComponent<RectTransform>();
                if (rectTransform != null)
                    rectTransform.sizeDelta = new Vector2(effectElementWidth, effectElementHeight);
            }
        }
    }

    private void UpdateAllElementTimers()
    {
        foreach (var kvp in effectUIElements)
        {
            if (kvp.Value != null && kvp.Key != null)
                kvp.Value.UpdateTimer(kvp.Key.timeRemaining);
        }
    }

    public void ToggleAutoHide()
    {
        autoHideEffects = !autoHideEffects;
        if (!autoHideEffects)
            ShowEffects();
    }

    public void ForceShowEffects()
    {
        ShowEffects();
        hideTimer = showDuration;
    }
}