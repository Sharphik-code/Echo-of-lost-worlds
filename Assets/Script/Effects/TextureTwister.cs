using UnityEngine;
public class TextureTwister : MonoBehaviour
{
    [Header("Настройки кручения")]
    public float twistSpeed = 0.5f;
    public float twistIntensity = 0.1f;
    public bool randomizeDirection = true;

    private Material objectMaterial;
    private Vector2 initialOffset;
    private float direction = 1f;
    private Renderer objRenderer;
    void Start()
    {
        objRenderer = GetComponent<Renderer>();
        if (objRenderer != null && objRenderer.material != null)
        {
            // Создаем инстанс материала
            objectMaterial = new Material(objRenderer.material);
            objRenderer.material = objectMaterial;
            initialOffset = objectMaterial.mainTextureOffset;

            if (randomizeDirection)
                direction = Random.value > 0.5f ? 1f : -1f;
        }
        else
        {
            Debug.LogError("TextureTwister: Renderer or material not found!", this);
        }
    }
    void Update()
    {
        if (objectMaterial == null) return;

        // Рассчитываем кручение
        float twist = Mathf.Sin(Time.time * twistSpeed) * twistIntensity;
        Vector2 newOffset = initialOffset + new Vector2(twist * direction, twist * direction);

        objectMaterial.mainTextureOffset = newOffset;
    }
    // Для дополнительного безумия
    public void TurboTwist()
    {
        twistSpeed *= 3f;
        twistIntensity *= 2f;
        Invoke("ResetTwist", 2f);
    }
    private void ResetTwist()
    {
        twistSpeed /= 3f;
        twistIntensity /= 2f;
    }
}