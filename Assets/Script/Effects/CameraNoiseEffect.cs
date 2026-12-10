using UnityEngine;

[ExecuteInEditMode]
public class CameraNoiseEffect : MonoBehaviour
{
    [Range(0, 1)]
    public float noiseIntensity = 0.5f;

    public Material noiseMaterial;

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (noiseMaterial != null)
        {
            noiseMaterial.SetFloat("_NoiseIntensity", noiseIntensity);
            Graphics.Blit(source, destination, noiseMaterial);
        }
        else
        {
            Graphics.Blit(source, destination);
        }
    }
}