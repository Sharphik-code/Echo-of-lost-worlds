using UnityEngine;

public class RotatingMover : MonoBehaviour
{
    [Header("Настройки движения")]
    [Tooltip("Скорость перемещения (единиц в секунду)")]
    public float moveSpeed = 2f;

    [Tooltip("Массив точек пути (порядок обхода задаётся в редакторе)")]
    public Transform[] waypoints;

    [Header("Настройки вращения")]
    [Tooltip("Скорость вращения (градусов в секунду)")]
    public float rotateSpeed = 180f;

    // Индекс текущей целевой точки
    private int currentWaypointIndex = 0;

    private void Start()
    {
        // Если массив точек пуст или не назначен, выдаём предупреждение
        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogWarning("Не назначены точки пути для объекта " + gameObject.name);
        }
    }

    private void Update()
    {
        // Вращение объекта вокруг оси Z (для 2D)
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);

        // Если массив точек существует и не пуст, двигаемся
        if (waypoints != null && waypoints.Length > 0)
        {
            MoveToNextWaypoint();
        }
    }

    private void MoveToNextWaypoint()
    {
        // Получаем позицию текущей целевой точки
        Vector3 targetPosition = waypoints[currentWaypointIndex].position;

        // Плавно перемещаем объект к цели
        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        // Проверяем, достигнута ли точка (с небольшим допуском)
        if (Vector2.Distance(transform.position, targetPosition) < 0.01f)
        {
            // Переходим к следующей точке (циклически)
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }
}