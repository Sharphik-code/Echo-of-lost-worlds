using UnityEngine;
using System.Collections;

public class GrowingPlant : MonoBehaviour
{
    [Header("Growth")]
    public int currentStage = 0;
    private const int MAX_STAGE = 6;

    [Header("References")]
    public SpriteRenderer plantRenderer;

    private PlantData plantData;
    private Coroutine growthCoroutine;

    private void Awake()
    {
        if (plantRenderer == null)
            plantRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(PlantData data)
    {
        plantData = data;
        currentStage = 0;
        UpdateVisual();

        if (growthCoroutine != null)
            StopCoroutine(growthCoroutine);
        growthCoroutine = StartCoroutine(GrowCoroutine());
    }

    private IEnumerator GrowCoroutine()
    {
        while (currentStage < MAX_STAGE - 1)
        {
            float waitTime = plantData != null ? plantData.minutesPerStage * 60f : 60f;
            yield return new WaitForSeconds(waitTime);
            currentStage++;
            UpdateVisual();
        }
    }

    private void UpdateVisual()
    {
        if (plantRenderer == null || plantData == null) return;

        if (currentStage >= 0 && currentStage < plantData.growthStages.Length)
            plantRenderer.sprite = plantData.growthStages[currentStage];
    }

    private void OnDestroy()
    {
        if (growthCoroutine != null)
            StopCoroutine(growthCoroutine);
    }
}
