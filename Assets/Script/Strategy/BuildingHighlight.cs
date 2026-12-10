using UnityEngine;
using System.Collections.Generic;

public class BuildingHighlight : MonoBehaviour
{
    [Header("Настройки подсветки")]
    public Color tintColor = new Color(1f, 1f, 0.7f, 1f); // Светло-желтый оттенок
    [Range(0f, 1f)] public float tintStrength = 0.3f; // Сила оттенка (0-1)
    [Range(0f, 2f)] public float brightnessBoost = 0.2f; // Увеличение яркости
    public bool highlightOnHover = true;
    public bool highlightChildren = true;

    [Header("Эффекты")]
    public bool useEmission = false;
    [Range(0f, 1f)] public float emissionStrength = 0.5f;

    // Приватные переменные
    private List<Renderer> buildingRenderers = new List<Renderer>();
    private List<Material[]> originalMaterials = new List<Material[]>();
    private List<Color[]> originalColors = new List<Color[]>();
    private List<Color[]> originalEmissionColors = new List<Color[]>();
    private bool isHighlighted = false;
    private Dictionary<Material, Material> highlightMaterialsCache = new Dictionary<Material, Material>();

    void Start()
    {
        CollectBuildingRenderers();
        SaveOriginalMaterials();

        Debug.Log($"BuildingHighlight: найдено {buildingRenderers.Count} рендереров для подсветки");
    }

    void OnMouseEnter()
    {
        if (highlightOnHover && !isHighlighted)
        {
            ApplyHighlight();
        }
    }

    void OnMouseExit()
    {
        if (highlightOnHover && isHighlighted)
        {
            RemoveHighlight();
        }
    }

    void OnDestroy()
    {
        if (isHighlighted)
        {
            RemoveHighlight();
        }

        ClearMaterialCache();
    }

    void CollectBuildingRenderers()
    {
        buildingRenderers.Clear();

        // Рендереры текущего объекта
        Renderer[] selfRenderers = GetComponents<Renderer>();
        buildingRenderers.AddRange(selfRenderers);

        // Рендереры дочерних объектов
        if (highlightChildren)
        {
            Renderer[] childRenderers = GetComponentsInChildren<Renderer>(true);
            foreach (Renderer childRenderer in childRenderers)
            {
                // Исключаем дубликаты
                if (!buildingRenderers.Contains(childRenderer))
                {
                    buildingRenderers.Add(childRenderer);
                }
            }
        }
    }

    void SaveOriginalMaterials()
    {
        originalMaterials.Clear();
        originalColors.Clear();
        originalEmissionColors.Clear();

        foreach (Renderer renderer in buildingRenderers)
        {
            if (renderer != null)
            {
                // Сохраняем оригинальные материалы
                Material[] mats = renderer.sharedMaterials;
                originalMaterials.Add(mats);

                // Сохраняем оригинальные цвета
                Color[] colors = new Color[mats.Length];
                Color[] emissionColors = new Color[mats.Length];

                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null) continue;

                    // Основной цвет
                    if (mats[i].HasProperty("_Color"))
                    {
                        colors[i] = mats[i].color;
                    }
                    else if (mats[i].HasProperty("_BaseColor"))
                    {
                        colors[i] = mats[i].GetColor("_BaseColor");
                    }
                    else
                    {
                        colors[i] = Color.white;
                    }

                    // Цвет эмиссии
                    if (mats[i].HasProperty("_EmissionColor"))
                    {
                        emissionColors[i] = mats[i].GetColor("_EmissionColor");
                    }
                    else if (mats[i].HasProperty("_Emission"))
                    {
                        emissionColors[i] = mats[i].GetColor("_Emission");
                    }
                    else
                    {
                        emissionColors[i] = Color.black;
                    }
                }

                originalColors.Add(colors);
                originalEmissionColors.Add(emissionColors);
            }
        }
    }

    void ApplyHighlight()
    {
        if (buildingRenderers.Count == 0) return;

        isHighlighted = true;

        for (int i = 0; i < buildingRenderers.Count; i++)
        {
            Renderer renderer = buildingRenderers[i];
            if (renderer == null) continue;

            Material[] originalMats = originalMaterials[i];
            Material[] highlightMats = new Material[originalMats.Length];

            for (int j = 0; j < originalMats.Length; j++)
            {
                Material originalMat = originalMats[j];
                if (originalMat == null) continue;

                // Создаем или получаем материал с подсветкой из кэша
                if (!highlightMaterialsCache.ContainsKey(originalMat))
                {
                    Material highlightMat = new Material(originalMat);
                    highlightMat.name = originalMat.name + "_Highlighted";
                    highlightMaterialsCache[originalMat] = highlightMat;
                }

                Material highlightMatInstance = highlightMaterialsCache[originalMat];
                highlightMats[j] = highlightMatInstance;

                Color originalColor = originalColors[i][j];
                Color originalEmission = originalEmissionColors[i][j];

                // Применяем оттенок к основному цвету
                ApplyTintToMaterial(highlightMatInstance, originalColor, originalEmission);
            }

            renderer.sharedMaterials = highlightMats;
        }
    }

    void ApplyTintToMaterial(Material material, Color originalColor, Color originalEmission)
    {
        // 1. Добавляем оттенок к основному цвету
        if (material.HasProperty("_Color"))
        {
            Color tintedColor = BlendTint(originalColor, tintColor, tintStrength);
            material.color = tintedColor;
        }
        else if (material.HasProperty("_BaseColor"))
        {
            Color tintedColor = BlendTint(originalColor, tintColor, tintStrength);
            material.SetColor("_BaseColor", tintedColor);
        }

        // 2. Добавляем небольшое увеличение яркости
        if (material.HasProperty("_Color"))
        {
            Color currentColor = material.color;
            Color brighterColor = Color.Lerp(currentColor, Color.white, brightnessBoost * 0.3f);
            material.color = brighterColor;
        }

        // 3. Добавляем эмиссию, если включено
        if (useEmission)
        {
            if (material.HasProperty("_EmissionColor"))
            {
                Color emissionTint = tintColor * emissionStrength;
                Color finalEmission = originalEmission + emissionTint;
                material.SetColor("_EmissionColor", finalEmission);
                material.EnableKeyword("_EMISSION");
            }
            else if (material.HasProperty("_Emission"))
            {
                Color emissionTint = tintColor * emissionStrength;
                Color finalEmission = originalEmission + emissionTint;
                material.SetColor("_Emission", finalEmission);
            }
        }
    }

    Color BlendTint(Color baseColor, Color tint, float strength)
    {
        // Смешиваем цвета через умножение для естественного оттенка
        Color blended = Color.Lerp(baseColor, baseColor * tint, strength);

        // Немного увеличиваем насыщенность
        Color.RGBToHSV(blended, out float h, out float s, out float v);
        s = Mathf.Clamp(s + (tintStrength * 0.1f), 0f, 1f);
        v = Mathf.Clamp(v + (brightnessBoost * 0.1f), 0f, 1f);

        return Color.HSVToRGB(h, s, v);
    }

    void RemoveHighlight()
    {
        if (!isHighlighted || buildingRenderers.Count == 0) return;

        isHighlighted = false;

        for (int i = 0; i < buildingRenderers.Count; i++)
        {
            Renderer renderer = buildingRenderers[i];
            if (renderer == null) continue;

            // Восстанавливаем оригинальные материалы
            renderer.sharedMaterials = originalMaterials[i];
        }
    }

    void ClearMaterialCache()
    {
        foreach (var cachedMaterial in highlightMaterialsCache.Values)
        {
            if (cachedMaterial != null)
            {
                if (Application.isPlaying)
                    Destroy(cachedMaterial);
                else
                    DestroyImmediate(cachedMaterial);
            }
        }
        highlightMaterialsCache.Clear();
    }

    // Методы для ручного управления

    /// <summary>
    /// Включить подсветку с оттенком
    /// </summary>
    public void EnableHighlight()
    {
        if (!isHighlighted)
        {
            ApplyHighlight();
        }
    }

    /// <summary>
    /// Выключить подсветку
    /// </summary>
    public void DisableHighlight()
    {
        if (isHighlighted)
        {
            RemoveHighlight();
        }
    }

    /// <summary>
    /// Переключить подсветку
    /// </summary>
    public void ToggleHighlight()
    {
        if (isHighlighted)
            DisableHighlight();
        else
            EnableHighlight();
    }

    /// <summary>
    /// Установить параметры подсветки
    /// </summary>
    public void SetHighlightSettings(Color newTintColor, float newTintStrength, float newBrightness)
    {
        tintColor = newTintColor;
        tintStrength = Mathf.Clamp01(newTintStrength);
        brightnessBoost = Mathf.Clamp(newBrightness, 0f, 2f);

        if (isHighlighted)
        {
            ApplyHighlight();
        }
    }

    /// <summary>
    /// Обновить список рендереров
    /// </summary>
    public void RefreshRenderers()
    {
        if (isHighlighted)
        {
            RemoveHighlight();
        }

        ClearMaterialCache();
        CollectBuildingRenderers();
        SaveOriginalMaterials();

        if (isHighlighted)
        {
            ApplyHighlight();
        }
    }

    /// <summary>
    /// Проверить, подсвечено ли здание
    /// </summary>
    public bool IsHighlighted()
    {
        return isHighlighted;
    }

    /// <summary>
    /// Получить текущий цвет подсветки
    /// </summary>
    public Color GetCurrentTint()
    {
        return tintColor;
    }

    // Визуализация в редакторе
    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        if (isHighlighted)
        {
            Gizmos.color = tintColor;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 3f, 0.5f);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
        {
            Gizmos.color = tintColor;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 2f, Vector3.one * 2f);
        }
    }
}