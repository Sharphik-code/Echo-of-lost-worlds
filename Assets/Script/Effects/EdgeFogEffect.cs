using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class EdgeFogEffect : MonoBehaviour
{
    public Material effectMaterial;
    public Color fogColor = new Color(0.5f, 0.6f, 0.7f);
    [Range(0, 2)] public float fogIntensity = 1.0f;
    [Range(0.5f, 4)] public float fogPower = 2.0f;

    private Color baseFogColor;          // исходный цвет тумана (из инспектора)
    private Color currentFogColor;       // плавно мен€ющийс€ цвет
    private Color targetFogColor;        // цвет, к которому стремимс€
    private Coroutine damageFogCoroutine;

    private void Awake()
    {
        baseFogColor = fogColor;
        currentFogColor = fogColor;
        targetFogColor = fogColor;
    }

    private void Update()
    {
        // ѕлавный переход к целевому цвету в рантайме
        if (Application.isPlaying)
        {
            currentFogColor = Color.Lerp(currentFogColor, targetFogColor, Time.deltaTime * 10f);
        }
        else
        {
            currentFogColor = fogColor; // в редакторе сразу берЄм значение из инспектора
        }
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (effectMaterial == null)
        {
            Graphics.Blit(source, destination);
            return;
        }

        effectMaterial.SetColor("_FogColor", currentFogColor);
        effectMaterial.SetFloat("_FogIntensity", fogIntensity);
        effectMaterial.SetFloat("_FogPower", fogPower);

        Graphics.Blit(source, destination, effectMaterial);
    }

    /// <summary>
    /// ¬ызвать, чтобы временно окрасить туман в красный цвет (например, при получении урона).
    /// </summary>
    /// <param name="intensity">»нтенсивность красного (0Ц1).</param>
    /// <param name="duration">ƒлительность эффекта в секундах.</param>
    public void TriggerDamageFog(float intensity = 1f, float duration = 0.3f)
    {
        if (damageFogCoroutine != null)
            StopCoroutine(damageFogCoroutine);

        damageFogCoroutine = StartCoroutine(DamageFogRoutine(intensity, duration));
    }

    private System.Collections.IEnumerator DamageFogRoutine(float intensity, float duration)
    {
        Color damageColor = new Color(1f, 0f, 0f) * intensity;
        targetFogColor = damageColor;
        yield return new WaitForSeconds(duration);
        targetFogColor = baseFogColor;
        damageFogCoroutine = null;
    }
}