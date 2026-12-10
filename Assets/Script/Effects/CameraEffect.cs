using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System.IO;

[DefaultExecutionOrder(-100)] // Запускаем раньше всех
public class CameraEffect : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float moveDuration = 1.0f;
    [SerializeField] private bool useUpdateInsteadOfCoroutine = false;
    [SerializeField] private bool enableLogging = true;

    private Camera targetCamera;
    private float cameraWidth;
    private bool isMoving = false;
    private Vector3? targetPosition;

    private void Awake()
    {
        InitializeCamera();
        LogSystemInfo();
    }

    private void InitializeCamera()
    {
        // Поиск камеры всеми возможными способами
        targetCamera = Camera.main;

        if (targetCamera == null)
        {
            targetCamera = FindObjectOfType<Camera>();
            LogWarning("Main camera not found! Using first available camera.");
        }

        if (targetCamera == null)
        {
            LogError("No cameras in scene!");
            enabled = false;
            return;
        }

        UpdateCameraWidth();
    }

    private void UpdateCameraWidth()
    {
        float cameraHeight = 2f * targetCamera.orthographicSize;
        cameraWidth = cameraHeight * Screen.width / Screen.height;
        Log($"Camera width calculated: {cameraWidth} (Screen: {Screen.width}x{Screen.height})");
    }

    private void Start()
    {
#if !UNITY_EDITOR
        // Дополнительные проверки только в билде
        StartCoroutine(DelayedInitialization());
#endif
    }

    private IEnumerator DelayedInitialization()
    {
        yield return new WaitForEndOfFrame();
        Log("Delayed initialization after frame");
        ForceReinitialize();
    }

    private void ForceReinitialize()
    {
        StopAllCoroutines();
        isMoving = false;
        targetPosition = null;
        InitializeCamera();
    }

    private void Update()
    {
        if (!useUpdateInsteadOfCoroutine) return;

        if (targetPosition.HasValue)
        {
            targetCamera.transform.position = Vector3.MoveTowards(
                targetCamera.transform.position,
                targetPosition.Value,
                cameraWidth * Time.unscaledDeltaTime / moveDuration);

            if (Vector3.Distance(targetCamera.transform.position, targetPosition.Value) < 0.01f)
            {
                targetPosition = null;
                isMoving = false;
                Log("Movement completed via Update");
            }
        }
    }

    public void MoveCameraLeft() => MoveCameraHorizontal(-1);
    public void MoveCameraRight() => MoveCameraHorizontal(1);

    private void MoveCameraHorizontal(int direction)
    {
        if (isMoving) return;

        if (targetCamera == null)
        {
            LogError("Camera is null! Reinitializing...");
            ForceReinitialize();
            if (targetCamera == null) return;
        }

        float distance = direction * cameraWidth;
        Log($"Starting movement: {(direction > 0 ? "Right" : "Left")}");

        if (useUpdateInsteadOfCoroutine)
        {
            targetPosition = targetCamera.transform.position + new Vector3(distance, 0, 0);
            isMoving = true;
        }
        else
        {
            StartCoroutine(MoveCameraRoutine(distance));
        }
    }

    private IEnumerator MoveCameraRoutine(float distance)
    {
        isMoving = true;
        Vector3 startPos = targetCamera.transform.position;
        Vector3 endPos = startPos + new Vector3(distance, 0, 0);
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);
            targetCamera.transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        targetCamera.transform.position = endPos;
        isMoving = false;
        Log($"Coroutine movement completed to {endPos}");
    }

    private void LogSystemInfo()
    {
        Log($"System info:\n" +
            $"OS: {SystemInfo.operatingSystem}\n" +
            $"GPU: {SystemInfo.graphicsDeviceName}\n" +
            $"Screen: {Screen.width}x{Screen.height} ({Screen.currentResolution})\n" +
            $"TimeScale: {Time.timeScale}\n" +
            $"EventSystem: {EventSystem.current != null}");
    }

    private void Log(string message)
    {
        if (!enableLogging) return;
        Debug.Log($"[CameraEffect] {message}");
        WriteToLogFile(message);
    }

    private void LogWarning(string message)
    {
        Debug.LogWarning($"[CameraEffect] {message}");
        WriteToLogFile($"WARNING: {message}");
    }

    private void LogError(string message)
    {
        Debug.LogError($"[CameraEffect] {message}");
        WriteToLogFile($"ERROR: {message}");
    }

    private void WriteToLogFile(string message)
    {
#if !UNITY_EDITOR
        try
        {
            string path = Path.Combine(Application.persistentDataPath, "camera_effect_log.txt");
            File.AppendAllText(path, $"{System.DateTime.Now:HH:mm:ss.fff} - {message}\n");
        }
        catch { /* Игнорируем ошибки записи */ }
#endif
    }

    // Ручной сброс через инспектор
    [ContextMenu("Force Reinitialize")]
    public void ForceReinitializePublic()
    {
        ForceReinitialize();
    }
}