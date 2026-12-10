using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private float parallaxSpeed = 0.5f;
    [SerializeField] private Camera _targetCamera; // Можно назначить вручную

    private Vector3 _lastCameraPosition;
    private bool _isInitialized = false;

    private void Start()
    {
        TryInitialize();
    }

    private void LateUpdate()
    {
        if (!_isInitialized)
        {
            TryInitialize();
            return;
        }

        if (_targetCamera == null) // На случай, если камера пропала во время игры
        {
            _isInitialized = false;
            return;
        }

        Vector3 deltaMovement = _targetCamera.transform.position - _lastCameraPosition;
        transform.position += deltaMovement * parallaxSpeed;
        _lastCameraPosition = _targetCamera.transform.position;
    }

    private void TryInitialize()
    {
        if (_targetCamera == null)
        {
            _targetCamera = Camera.main; // Пытаемся найти Main Camera
            if (_targetCamera == null) return; // Если камеры нет, выходим
        }

        _lastCameraPosition = _targetCamera.transform.position;
        _isInitialized = true;
    }
}