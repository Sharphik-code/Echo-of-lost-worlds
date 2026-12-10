using UnityEngine;

public class PawnController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float moveSpeed2 = 100f;
    public float cellSize = 1f;

    [Header("References")]
    public LayerMask obstacleLayer;

    // ��������: ������ ���������, ����� ���������� ��� ������ �������
    public Vector2Int currentGridPosition;

    private Vector3 targetPosition;
    public bool isMoving = false;
    public bool isMoving2 = false;

    public bool IsMoving => isMoving;

    void Start()
    {
        currentGridPosition = new Vector2Int(0, 0);
        transform.position = new Vector3(0, 0, 0);
        targetPosition = transform.position;

        Debug.Log("Pawn Controller �������. ���� �����������: " + obstacleLayer.value);
    }

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving = false;
            }
        }
        if (isMoving2)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed2 * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving2 = false;
            }
        }

        HandleKeyboardInput();
    }

    Vector2 GetWorldPosition(int x, int y)
    {
        return new Vector2(x * cellSize, y * cellSize);
    }

    void HandleKeyboardInput()
    {
        if (isMoving) return; // �� ������������ ���� �� ����� ��������

        // ��������� ������� ����� ������� �������� (WASD ��� �������)
        bool wPressed = Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);
        bool aPressed = Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow);
        bool sPressed = Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow);
        bool dPressed = Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow);

        if (!wPressed && !aPressed && !sPressed && !dPressed)
            return;

        // ���������� ������� ��������� ���� ������ (�������)
        bool wHeld = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        bool aHeld = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        bool sHeld = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool dHeld = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);

        // ��������� ������ ����������� �� ������ ������� ������
        Vector2Int direction = Vector2Int.zero;
        if (wHeld) direction.y += 1;
        if (sHeld) direction.y -= 1;
        if (aHeld) direction.x -= 1;
        if (dHeld) direction.x += 1;

        // ��������� ������ ����� (y > 0)
        if (direction.y > 0)
        {
            if (direction.x != 0)
            {
                TryMoveDiagonal(direction);
            }
            else
            {
                TryMoveForward();
            }
        }
        // ������� ����� ��� � ������� ��� ��������� ������������
    }

    void TryMoveForward()
    {
        Vector2Int forwardPos = currentGridPosition + new Vector2Int(0, 1);
        Vector2 worldForwardPos = GetWorldPosition(forwardPos.x, forwardPos.y);

        Debug.Log($"��������� ������ ������: {forwardPos}");

        // ������������� ������� ��������
        Debug.DrawRay(worldForwardPos, Vector2.up * 0.5f, Color.red, 1f);
        Debug.DrawRay(worldForwardPos, Vector2.right * 0.5f, Color.red, 1f);

        Collider2D forwardCollider = Physics2D.OverlapBox(
            worldForwardPos,
            Vector2.one * cellSize * 0.5f,
            0,
            obstacleLayer
        );

        if (forwardCollider == null)
        {
            Debug.Log("������ ������ ��������, ���� �����");
            MoveToPosition(forwardPos);
        }
        else
        {
            Debug.Log($"���������� ����������� �������: {forwardCollider.gameObject.name}");
            // �� ���� ������, ���� ���� �����������
        }
    }

    void TryMoveDiagonal(Vector2Int diagonalDirection)
    {
        Vector2Int diagonalPos = currentGridPosition + diagonalDirection;
        Vector2 worldDiagonalPos = GetWorldPosition(diagonalPos.x, diagonalPos.y);

        Debug.Log($"��������� ���������: {diagonalPos}");

        Collider2D diagonalCollider = Physics2D.OverlapBox(
            worldDiagonalPos,
            Vector2.one * cellSize * 0.5f,
            0,
            obstacleLayer
        );

        if (diagonalCollider != null)
        {
            Debug.Log($"�� ��������� {diagonalPos} ������� �����������: {diagonalCollider.gameObject.name}");
            Debug.Log($"���� �� ��������� � ���������� �����������");
            MoveToPosition(diagonalPos, true);
        }
        else
        {
            Debug.Log($"��������� {diagonalPos} ��������, �� ����� �� ����� ���� �� ��������� ��� ������");
        }
    }

    // ��������: ������ ���������, ����� ���������� ��� ���������� �����
    public void MoveToPosition(Vector2Int gridPos, bool destroyObstacle = false)
    {
        Debug.Log($"��������� �� ������� {gridPos}, destroyObstacle = {destroyObstacle}");

        if (destroyObstacle)
        {
            Vector2 worldPos = GetWorldPosition(gridPos.x, gridPos.y);
            Collider2D obstacle = Physics2D.OverlapBox(
                worldPos,
                Vector2.one * cellSize * 0.5f,
                0,
                obstacleLayer
            );

            if (obstacle != null)
            {
                Debug.Log($"���������� �����������: {obstacle.gameObject.name}");
                Destroy(obstacle.gameObject);
            }
            else
            {
                Debug.LogWarning("�� ������� ����������� ��� �����������!");
            }
        }

        currentGridPosition = gridPos;
        targetPosition = GetWorldPosition(gridPos.x, gridPos.y);
        isMoving = true;

        Debug.Log($"����� �������: {currentGridPosition}");
    }

    // ��������: ������ ���������, ����� ���������� ��� ���������� �����
    public void MoveToPosition2(Vector2Int gridPos, bool destroyObstacle = false)
    {
        Debug.Log($"��������� �� ������� {gridPos}, destroyObstacle = {destroyObstacle}");

        if (destroyObstacle)
        {
            Vector2 worldPos = GetWorldPosition(gridPos.x, gridPos.y);
            Collider2D obstacle = Physics2D.OverlapBox(
                worldPos,
                Vector2.one * cellSize * 0.5f,
                0,
                obstacleLayer
            );

            if (obstacle != null)
            {
                Debug.Log($"���������� �����������: {obstacle.gameObject.name}");
                Destroy(obstacle.gameObject);
            }
            else
            {
                Debug.LogWarning("�� ������� ����������� ��� �����������!");
            }
        }

        currentGridPosition = gridPos;
        targetPosition = GetWorldPosition(gridPos.x, gridPos.y);
        isMoving2 = true;

        Debug.Log($"����� �������: {currentGridPosition}");
    }

    void OnDrawGizmos()
    {
        // ������������ ������� �������
        Gizmos.color = Color.green;
        Vector2 center = GetWorldPosition(currentGridPosition.x, currentGridPosition.y);
        Gizmos.DrawWireCube(center, Vector3.one * cellSize * 0.9f);

        // ������������ ������� �������� ������
        Gizmos.color = Color.red;
        Vector2 forwardPos = GetWorldPosition(currentGridPosition.x, currentGridPosition.y + 1);
        Gizmos.DrawWireCube(forwardPos, Vector3.one * cellSize * 0.5f);

        // ������������ ����������
        Gizmos.color = Color.blue;
        Vector2 leftDiagPos = GetWorldPosition(currentGridPosition.x - 1, currentGridPosition.y + 1);
        Vector2 rightDiagPos = GetWorldPosition(currentGridPosition.x + 1, currentGridPosition.y + 1);
        Gizmos.DrawWireCube(leftDiagPos, Vector3.one * cellSize * 0.5f);
        Gizmos.DrawWireCube(rightDiagPos, Vector3.one * cellSize * 0.5f);
    }
}