using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UpgradePanelController : MonoBehaviour
{
    [Header("Ссылки на объекты")]
    public GameObject panel3D;
    public Material cloudMaterial;
    public RawImage radarRawImage;
    public RadarChartController radarChart; // ссылка на скрипт диаграммы

    [Header("Настройки анимации")]
    public float fadeDuration = 1.0f;
    public bool animateScale = true;
    public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public float scaleFrom = 0.9f;
    public float scaleTo = 1.0f;
    public float cloudTargetAlpha = 1f; // можно поставить 2, если материал поддерживает

    private bool isOpen = false;
    private Coroutine fadeCoroutine;
    private Vector3 originalScale;

    void Start()
    {
        if (panel3D != null)
            panel3D.SetActive(false);

        if (cloudMaterial != null)
            cloudMaterial.SetFloat("_Alpha", 0f);

        if (radarRawImage != null)
        {
            Color c = radarRawImage.color;
            c.a = 0f;
            radarRawImage.color = c;
            originalScale = radarRawImage.rectTransform.localScale;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
            SetOpen(!isOpen);
    }

    public void SetOpen(bool open)
    {
        if (open == isOpen) return;
        isOpen = open;

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadePanel(open));
    }

    private IEnumerator FadePanel(bool open)
    {
        if (open && panel3D != null)
            panel3D.SetActive(true);

        // включаем/выключаем анимацию вершин
        if (radarChart != null)
            radarChart.SetAnimate(open);

        float elapsed = 0f;
        float startAlphaCloud = cloudMaterial != null ? cloudMaterial.GetFloat("_Alpha") : 0f;
        float startAlphaRadar = radarRawImage != null ? radarRawImage.color.a : 0f;
        float targetAlphaCloud = open ? cloudTargetAlpha : 0f;
        float targetAlphaRadar = open ? 1f : 0f;

        Vector3 startScale, targetScale;
        if (open)
        {
            startScale = originalScale * scaleFrom;
            targetScale = originalScale * scaleTo;
        }
        else
        {
            startScale = radarRawImage != null ? radarRawImage.rectTransform.localScale : originalScale;
            targetScale = originalScale * scaleFrom;
        }

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);

            // альфа тучи
            if (cloudMaterial != null)
            {
                float currentAlphaCloud = Mathf.Lerp(startAlphaCloud, targetAlphaCloud, t);
                cloudMaterial.SetFloat("_Alpha", currentAlphaCloud);
            }

            // альфа и масштаб диаграммы
            if (radarRawImage != null)
            {
                Color c = radarRawImage.color;
                c.a = Mathf.Lerp(startAlphaRadar, targetAlphaRadar, t);
                radarRawImage.color = c;

                if (animateScale)
                {
                    float scaleT = scaleCurve.Evaluate(t);
                    Vector3 newScale = Vector3.Lerp(startScale, targetScale, scaleT);
                    radarRawImage.rectTransform.localScale = newScale;
                }
            }

            yield return null;
        }

        // финальные значения
        if (cloudMaterial != null)
            cloudMaterial.SetFloat("_Alpha", targetAlphaCloud);
        if (radarRawImage != null)
        {
            Color c = radarRawImage.color;
            c.a = targetAlphaRadar;
            radarRawImage.color = c;
            if (animateScale)
                radarRawImage.rectTransform.localScale = targetScale;
        }

        if (!open && panel3D != null)
            panel3D.SetActive(false);

        fadeCoroutine = null;
    }
}