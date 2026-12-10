using UnityEngine;

public class FanController : MonoBehaviour
{
    [Header("Настройки вентилятора")]
    [Tooltip("Направление ветра (нормализованный вектор)")]
    public Vector2 windDirection = Vector2.up;

    [Tooltip("Минимальное время между толчками (чтобы не сдувать каждый кадр)")]
    public float pushCooldown = 0.5f;

    [Tooltip("Если true – толкать всё время, пока пешка в зоне; если false – только при входе")]
    public bool pushOnStay = false;

    [Tooltip("Слой препятствий (должен совпадать со слоем в PawnController)")]
    public LayerMask obstacleLayer;

    private float lastPushTime;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (Time.time - lastPushTime < pushCooldown) return;

        PawnController pawn = other.GetComponent<PawnController>();
        if (pawn != null)
        {
            TryPushPawn(pawn);
            lastPushTime = Time.time;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!pushOnStay) return;
        if (Time.time - lastPushTime < pushCooldown) return;

        PawnController pawn = other.GetComponent<PawnController>();
        if (pawn != null)
        {
            TryPushPawn(pawn);
            lastPushTime = Time.time;
        }
    }

    private void TryPushPawn(PawnController pawn)
    {
        // Не толкаем, если пешка уже движется
        if (pawn.IsMoving) return;

        // Преобразуем направление ветра в целочисленное смещение по сетке (-1, 0, 1)
        Vector2Int directionInt = GetGridDirection(windDirection);
        Vector2Int newGridPos = pawn.currentGridPosition + directionInt;

        // Вычисляем мировую позицию целевой клетки
        Vector2 worldPos = new Vector2(newGridPos.x * pawn.cellSize, newGridPos.y * pawn.cellSize);

        // Проверяем, свободна ли клетка от препятствий
        Collider2D obstacle = Physics2D.OverlapBox(
            worldPos,
            Vector2.one * pawn.cellSize * 0.5f,
            0f,
            obstacleLayer
        );

        if (obstacle == null)
        {
            // Клетка свободна – перемещаем пешку
            pawn.MoveToPosition(newGridPos, false);
            Debug.Log($"[Fan] Пешка сдута на позицию {newGridPos}");
        }
        else
        {
            Debug.Log($"[Fan] Клетка {newGridPos} занята объектом {obstacle.name}, сдуть не удалось");
        }
    }

    private Vector2Int GetGridDirection(Vector2 dir)
    {
        int x = 0, y = 0;
        if (Mathf.Abs(dir.x) > 0.5f) x = (int)Mathf.Sign(dir.x);
        if (Mathf.Abs(dir.y) > 0.5f) y = (int)Mathf.Sign(dir.y);
        return new Vector2Int(x, y);
    }

    private void OnDrawGizmosSelected()
    {
        // Визуализация направления ветра в редакторе
        Gizmos.color = Color.cyan;
        Vector3 center = transform.position;
        Vector3 direction = windDirection.normalized;
        Gizmos.DrawRay(center, direction);

        // Стрелка на конце
        Vector3 right = Quaternion.Euler(0, 0, 30) * -direction * 0.3f;
        Vector3 left = Quaternion.Euler(0, 0, -30) * -direction * 0.3f;
        Gizmos.DrawRay(center + direction, right);
        Gizmos.DrawRay(center + direction, left);
    }
}