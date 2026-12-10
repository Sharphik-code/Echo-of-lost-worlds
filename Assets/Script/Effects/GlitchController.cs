using UnityEngine;

[RequireComponent(typeof(Camera))]
public class GlitchController : MonoBehaviour
{
    [Range(0, 1)] public float intensity = 0.05f;
    public float speed = 1f;
    
    // Назначьте через инспектор
    [SerializeField] private Material glitchMaterial;
    
    void Awake()
    {
        // Если материал не назначен, попробуем найти
        if (glitchMaterial == null)
        {
            glitchMaterial = new Material(Shader.Find("Custom/WorldTransitionGlitch"));
            if (glitchMaterial == null)
            {
                Debug.LogError("Glitch shader not found!");
                this.enabled = false;
            }
        }
    }
    
    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (glitchMaterial != null && intensity > 0.001f)
        {
            glitchMaterial.SetFloat("_GlitchAmount", intensity);
            glitchMaterial.SetFloat("_BlockSize", 64);
            glitchMaterial.SetFloat("_RGBShift", intensity * 0.05f);
            
            Graphics.Blit(src, dest, glitchMaterial);
        }
        else
        {
            Graphics.Blit(src, dest);
        }
    }
    
    void OnDestroy()
    {
        // Уничтожаем только если создали динамически
        if (glitchMaterial != null && glitchMaterial.name.Contains("Instance"))
            Destroy(glitchMaterial);
    }
}