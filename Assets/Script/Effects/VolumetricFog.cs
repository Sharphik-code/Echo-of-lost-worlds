using UnityEngine;

public class VolumetricFog : MonoBehaviour
{
    [Header("Fog Sphere Settings")]
    public float radius = 5f;
    public Color fogColor = new Color(0.7f, 0.7f, 0.8f, 0.3f);
    public Material fogMaterial;
    
    void Start()
    {
        CreateFogSphere();
    }

    void CreateFogSphere()
    {
        GameObject fogSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        fogSphere.name = "FogSphere";
        fogSphere.transform.SetParent(transform);
        fogSphere.transform.localPosition = Vector3.zero;
        fogSphere.transform.localScale = Vector3.one * radius * 2;
        
        Renderer renderer = fogSphere.GetComponent<Renderer>();
        
        // Используем стандартный шейдер для прозрачности
        if (fogMaterial == null)
        {
            fogMaterial = new Material(Shader.Find("Standard"));
            fogMaterial.SetFloat("_Mode", 3); // Transparent mode
            fogMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            fogMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            fogMaterial.SetInt("_ZWrite", 0);
            fogMaterial.DisableKeyword("_ALPHATEST_ON");
            fogMaterial.EnableKeyword("_ALPHABLEND_ON");
            fogMaterial.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            fogMaterial.renderQueue = 3000;
        }
        
        fogMaterial.color = fogColor;
        renderer.material = fogMaterial;
        
        // Убираем коллайдер
        Destroy(fogSphere.GetComponent<Collider>());
        
        // Добавляем вращение для эффекта движения
        fogSphere.AddComponent<RotateSlowly>();
    }
}

public class RotateSlowly : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(0, 5 * Time.deltaTime, 0);
    }
}