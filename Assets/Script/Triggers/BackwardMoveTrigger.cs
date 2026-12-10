using UnityEngine;

public class BackwardMoveTrigger : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("���������� ������ ��� ����������� �����")]
    public int cellsBack = 30;

    [Tooltip("���������� �� ����������� �� ������� ������")]
    public bool destroyObstacleOnTarget = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // ���������, ���� �� � ��������� ������� ��������� PawnController
        PawnController pawn = other.GetComponent<PawnController>();
        if (pawn == null)
            return;

        Debug.Log($"����� ����� � �������. ���������� �� {cellsBack} ������ �����.");

        // ��������� ����� ������� � ����� (����� = ���������� Y)
        Vector2Int newGridPos = new Vector2Int(
            pawn.currentGridPosition.x,
            pawn.currentGridPosition.y - cellsBack
        );

        // ���������� ������������ ����� MoveToPosition ��� �������� �����������
        pawn.MoveToPosition2(newGridPos, destroyObstacleOnTarget);
    }
}