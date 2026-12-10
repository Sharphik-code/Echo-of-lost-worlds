using UnityEngine;

public class DebugPosition : MonoBehaviour
{
    public bool showDebugInfo = true;
    public LayerMask groundLayer;

    void Update()
    {
        if (!showDebugInfo) return;

        if (Input.GetMouseButtonDown(0))
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogError("Main Camera не найдена!");
                return;
            }

            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 1000f, groundLayer))
            {
                Debug.Log($"Клик в позиции мира: {hit.point}");

                // Показываем сетку
                float gridSize = 10f;
                Vector3 snapped = new Vector3(
                    Mathf.Round(hit.point.x / gridSize) * gridSize,
                    0,
                    Mathf.Round(hit.point.z / gridSize) * gridSize
                );

                Debug.Log($"Привязка к сетке: {snapped}");

                // Визуализируем
                GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.transform.position = snapped;
                sphere.transform.localScale = Vector3.one * 0.5f;

                Renderer sphereRenderer = sphere.GetComponent<Renderer>();
                if (sphereRenderer != null)
                {
                    // Создаем новый материал желтого цвета
                    Material yellowMat = new Material(Shader.Find("Standard"));
                    yellowMat.color = Color.yellow;
                    sphereRenderer.material = yellowMat;
                }

                Destroy(sphere, 2f);
            }
            else
            {
                Debug.Log("Луч не попал в землю (groundLayer)");
            }
        }
    }
}