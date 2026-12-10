using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class TVScreenEffect : MonoBehaviour
{
    [Range(0, 1)]
    public float scanlineIntensity = 0.1f;

    [Range(0, 100)]
    public float scanlineSpeed = 20f;

    [Range(0, 1)]
    public float noiseIntensity = 0.05f;

    [Range(0, 1)]
    public float vignetteIntensity = 0.2f;

    [Range(0, 1)]
    public float colorBleed = 0.05f;

    public Material tvMaterial;

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (tvMaterial != null)
        {
            tvMaterial.SetFloat("_ScanlineIntensity", scanlineIntensity);
            tvMaterial.SetFloat("_ScanlineSpeed", scanlineSpeed);
            tvMaterial.SetFloat("_NoiseIntensity", noiseIntensity);
            tvMaterial.SetFloat("_VignetteIntensity", vignetteIntensity);
            tvMaterial.SetFloat("_ColorBleed", colorBleed);
            tvMaterial.SetFloat("_TimeUnscaled", Time.unscaledTime);

            Graphics.Blit(source, destination, tvMaterial);
        }
        else
        {
            Graphics.Blit(source, destination);
        }
    }
}