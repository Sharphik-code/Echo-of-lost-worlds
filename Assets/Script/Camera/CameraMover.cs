using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Camera))]
public class CameraMover : MonoBehaviour
{
    [Header("���������")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float moveDistance = 18f;
    [SerializeField] private bool useFixedUpdate = true;

    private Camera _camera;
    private bool _isMoving;
    private Vector3 _targetPos;
    private WaitForEndOfFrame _waitForEndOfFrame;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        _waitForEndOfFrame = new WaitForEndOfFrame();

        // �������������� ��������� ������
        _camera.orthographic = true;
        _camera.nearClipPlane = -100f;
        _camera.farClipPlane = 100f;
    }

    public void MoveLeft() => StartMovement(Vector3.left);
    public void MoveRight() => StartMovement(Vector3.right);

    private void StartMovement(Vector3 direction)
    {
        if (_isMoving) return;

        _targetPos = transform.position + direction * moveDistance;
        _isMoving = true;

        if (useFixedUpdate)
        {
            StartCoroutine(MoveInFixedUpdate());
        }
        else
        {
            StartCoroutine(MoveInNormalUpdate());
        }
    }

    private IEnumerator MoveInFixedUpdate()
    {
        while (Vector3.Distance(transform.position, _targetPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _targetPos,
                moveSpeed * Time.fixedDeltaTime);

            yield return new WaitForFixedUpdate();
            ForceCameraUpdate(); // ���������� �����!
        }

        FinalizeMovement();
    }

    private IEnumerator MoveInNormalUpdate()
    {
        while (Vector3.Distance(transform.position, _targetPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _targetPos,
                moveSpeed * Time.unscaledDeltaTime);

            yield return _waitForEndOfFrame;
            ForceCameraUpdate(); // ���������� �����!
        }

        FinalizeMovement();
    }

    private void ForceCameraUpdate()
    {
        // �������������� ������ ������
        _camera.Render();

        // ������������� �������������
        if (Physics.autoSyncTransforms)
            Physics.SyncTransforms();

        // ������� ������� (��� GL)
        GL.InvalidateState();
    }

    private void FinalizeMovement()
    {
        transform.position = _targetPos;
        _isMoving = false;

        // �������� ������
        _camera.Render();
        Debug.Log("[Camera] �������� ���������. �������: " + transform.position);
    }
}