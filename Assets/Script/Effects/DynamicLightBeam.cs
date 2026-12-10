using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class DynamicLightBeam : MonoBehaviour
{
    [Header("Basic Settings")]
    public float beamLength = 10f;
    public float beamWidth = 0.5f;
    public Color beamColor = new Color(1f, 1f, 0.8f, 0.3f);
    
    [Header("Collision Detection")]
    public LayerMask obstacleMask = -1;
    public bool useCollisionDetection = true;
    
    [Header("Animation")]
    public bool animateBeam = false;
    public float pulseSpeed = 1f;
    public float pulseIntensity = 0.1f;
    
    private Mesh mesh;
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private float currentLength;
    
    void Start()
    {
        // Устанавливаем слой объекта на 2 (User Layer 2)
        gameObject.layer = 2;
        
        InitializeComponents();
        CreateBeamMaterial();
        UpdateBeamMesh();
        
        // Дополнительная настройка рендерера для работы с Layer 2
        ConfigureRendererForLayer2();
    }
    
    void InitializeComponents()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
        mesh = new Mesh();
        meshFilter.mesh = mesh;
    }
    
    void ConfigureRendererForLayer2()
    {
        // Убеждаемся, что рендерер игнорирует камеры, которые не должны видеть Layer 2
        meshRenderer.renderingLayerMask = 1 << 2; // Рендерится только для масок, включающих бит 2
        
        // Альтернативный подход: настройка через материал
        meshRenderer.material.renderQueue = 3000; // Устанавливаем свой render queue
    }
    
    void CreateBeamMaterial()
    {
        var material = new Material(Shader.Find("Sprites/Default"));
        material.color = beamColor;
        
        // Настройки материала для лучшей работы с Layer 2
        material.SetInt("_ZWrite", 0); // Отключаем запись в Z-buffer
        material.SetInt("_Cull", 0);   // Отключаем culling
        
        meshRenderer.material = material;
        
        // Настройка рендеринга
        meshRenderer.sortingLayerName = "Default";
        meshRenderer.sortingOrder = 100;
    }
    
    void Update()
    {
        UpdateBeamLength();
        
        if (animateBeam)
        {
            AnimateBeam();
        }
        
        UpdateBeamMesh();
    }
    
    void UpdateBeamLength()
    {
        if (useCollisionDetection)
        {
            currentLength = GetActualBeamLength();
        }
        else
        {
            currentLength = beamLength;
        }
    }
    
    float GetActualBeamLength()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position, 
            transform.up, 
            beamLength, 
            obstacleMask
        );
        
        if (hit.collider != null)
        {
            Debug.DrawLine(transform.position, hit.point, Color.yellow);
            return hit.distance;
        }
        
        Debug.DrawRay(transform.position, transform.up * beamLength, Color.yellow);
        return beamLength;
    }
    
    void AnimateBeam()
    {
        float pulse = Mathf.Sin(Time.time * pulseSpeed) * pulseIntensity;
        meshRenderer.material.color = beamColor * (1f + pulse);
    }
    
    void UpdateBeamMesh()
    {
        Vector3[] vertices = new Vector3[4];
        Vector2[] uv = new Vector2[4];
        int[] triangles = new int[6];
        
        // Основание луча (широкое)
        vertices[0] = new Vector3(-beamWidth / 2, 0, 0);
        vertices[1] = new Vector3(beamWidth / 2, 0, 0);
        
        // Конец луча (узкий)
        float endWidth = beamWidth * 0.5f;
        vertices[2] = new Vector3(-endWidth / 2, currentLength, 0);
        vertices[3] = new Vector3(endWidth / 2, currentLength, 0);
        
        // UV координаты
        uv[0] = new Vector2(0, 0);
        uv[1] = new Vector2(1, 0);
        uv[2] = new Vector2(0, 1);
        uv[3] = new Vector2(1, 1);
        
        // Треугольники
        triangles[0] = 0;
        triangles[1] = 2;
        triangles[2] = 1;
        triangles[3] = 1;
        triangles[4] = 2;
        triangles[5] = 3;
        
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }
    
    // Метод для проверки видимости на Layer 2
    public bool IsVisibleOnLayer2()
    {
        return gameObject.layer == 2 && meshRenderer.enabled;
    }
    
    // Методы для управления видимостью
    public void ShowBeam()
    {
        meshRenderer.enabled = true;
        gameObject.layer = 2;
    }
    
    public void HideBeam()
    {
        meshRenderer.enabled = false;
    }
    
    public void ToggleBeam()
    {
        meshRenderer.enabled = !meshRenderer.enabled;
    }
    
    // Визуализация в редакторе
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, transform.up * beamLength);
    }
    
    #if UNITY_EDITOR
    void OnValidate()
    {
        // В редакторе автоматически устанавливаем слой на 2
        if (!Application.isPlaying)
        {
            gameObject.layer = 2;
        }
    }
    #endif
}