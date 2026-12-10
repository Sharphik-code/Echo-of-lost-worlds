using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class WorldCanvasVisibilityController : MonoBehaviour
{
    private Camera mainCamera;
    private Canvas canvas;
    private GraphicRaycaster raycaster;

    private void Awake()
    {
        mainCamera = Camera.main;
        canvas = GetComponent<Canvas>();
        raycaster = GetComponent<GraphicRaycaster>();
    }

    private void Update()
    {
        if (mainCamera == null || canvas.renderMode != RenderMode.WorldSpace)
            return;

        // Проверяем видимость каждого дочернего элемента
        foreach (RectTransform child in transform)
        {
            if (child.gameObject.activeInHierarchy)
            {
                bool isVisible = IsVisibleOnScreen(child);
                var button = child.GetComponent<Button>();

                if (button != null)
                {
                    button.interactable = isVisible;
                }
            }
        }
    }

    private bool IsVisibleOnScreen(RectTransform rectTransform)
    {
        // Получаем углы UI элемента в мировых координатах
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);

        // Проверяем, находятся ли хотя бы 2 угла в поле зрения камеры
        int visibleCorners = 0;
        foreach (Vector3 corner in corners)
        {
            Vector3 viewportPoint = mainCamera.WorldToViewportPoint(corner);
            if (viewportPoint.x >= 0 && viewportPoint.x <= 1 &&
                viewportPoint.y >= 0 && viewportPoint.y <= 1 &&
                viewportPoint.z > 0)
            {
                visibleCorners++;
                if (visibleCorners >= 2) return true;
            }
        }
        return false;
    }
}