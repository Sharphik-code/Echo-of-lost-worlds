using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class CSSBlurEffect : MonoBehaviour
{
    [Header("Blur Settings")]
    [Range(0, 10)]
    [SerializeField] private float blurAmount = 5f;
    
    [Range(1, 10)]
    [SerializeField] private int iterations = 4;
    
    [SerializeField] private bool updateInRealTime = false;
    
    private Material blurMaterial;
    private Image image;
    
    private static readonly int BlurSize = Shader.PropertyToID("_BlurSize");
    private static readonly int Iterations = Shader.PropertyToID("_Iterations");
    
    void Start()
    {
        image = GetComponent<Image>();
        
        // Создаем материал с шейдером GaussianBlur
        Shader blurShader = Shader.Find("Custom/GaussianBlur");
        if (blurShader != null)
        {
            blurMaterial = new Material(blurShader);
            image.material = blurMaterial;
        }
        else
        {
            Debug.LogError("Shader 'Custom/GaussianBlur' not found! Please create the shader first.");
            return;
        }
        
        UpdateBlurProperties();
    }
    
    void Update()
    {
        if (updateInRealTime)
        {
            UpdateBlurProperties();
        }
    }
    
    void UpdateBlurProperties()
    {
        if (blurMaterial != null)
        {
            blurMaterial.SetFloat(BlurSize, blurAmount);
            blurMaterial.SetInt(Iterations, iterations);
        }
    }
    
    // Методы для изменения параметров из других скриптов
    public void SetBlurAmount(float amount)
    {
        blurAmount = Mathf.Clamp(amount, 0, 10);
        UpdateBlurProperties();
    }
    
    public void SetIterations(int newIterations)
    {
        iterations = Mathf.Clamp(newIterations, 1, 10);
        UpdateBlurProperties();
    }
    
    public float GetBlurAmount() => blurAmount;
    public int GetIterations() => iterations;
    
    void OnValidate()
    {
        if (Application.isPlaying && blurMaterial != null)
        {
            UpdateBlurProperties();
        }
    }
    
    void OnDestroy()
    {
        // Очищаем материал при уничтожении объекта
        if (blurMaterial != null)
        {
            Destroy(blurMaterial);
        }
    }
}