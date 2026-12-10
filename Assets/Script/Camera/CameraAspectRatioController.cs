using UnityEngine;

public class CameraAspectRatioController : MonoBehaviour
{
    public float targetAspect = 16f / 9f; // Желаемое соотношение (например, 16:9)

    private Camera _camera;

    private void Start()
    {
        _camera = GetComponent<Camera>();
        UpdateCameraRect();
    }

    private void Update()
    {
        UpdateCameraRect();
    }

    private void UpdateCameraRect()
    {
        float currentAspect = (float)Screen.width / Screen.height;
        float scaleHeight = currentAspect / targetAspect;

        Rect rect = _camera.rect;

        if (scaleHeight < 1f) // Если экран уже, чем нужно (вертикальные полосы)
        {
            rect.width = 1f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1f - scaleHeight) / 2f;
        }
        else // Если экран шире, чем нужно (горизонтальные полосы)
        {
            float scaleWidth = 1f / scaleHeight;
            rect.width = scaleWidth;
            rect.height = 1f;
            rect.x = (1f - scaleWidth) / 2f;
            rect.y = 0;
        }

        _camera.rect = rect;
    }
}