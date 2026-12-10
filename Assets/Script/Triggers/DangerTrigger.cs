using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Компонент для триггера опасности на Tilemap.
/// При нахождении пешки в триггере над указанными клетками создаются спрайты,
/// которые мигают красным (2 раза), затем белым (с уроном). Цикл повторяется,
/// пока пешка внутри триггера.
/// </summary>
public class DangerTrigger : MonoBehaviour
{
    [Header("Настройки клеток")]
    [Tooltip("Tilemap, на которой находятся клетки")]
    [SerializeField] private Tilemap targetTilemap;

    [Tooltip("Список координат клеток (в координатах тайлов)")]
    [SerializeField] private List<Vector3Int> cellPositions;

    [Tooltip("Размер спрайта (обычно совпадает с размером клетки)")]
    [SerializeField] private float cellSize = 1f;

    [Header("Настройки мигания")]
    [Tooltip("Префаб спрайта для отображения (должен иметь SpriteRenderer)")]
    [SerializeField] private GameObject blinkSpritePrefab;

    [Tooltip("Цвет красного мигания")]
    [SerializeField] private Color redColor = Color.red;

    [Tooltip("Цвет белой вспышки")]
    [SerializeField] private Color whiteColor = Color.white;

    [Tooltip("Длительность одной фазы (сек)")]
    [SerializeField] private float blinkDuration = 0.2f;

    [Tooltip("Количество красных миганий перед белой вспышкой")]
    [SerializeField] private int redBlinks = 2;

    [Tooltip("Урон при белой вспышке (0 – без урона)")]
    [SerializeField] private float damageOnFlash = 10f;

    [Header("Ссылки")]
    [Tooltip("Система здоровья игрока (для нанесения урона)")]
    [SerializeField] private HealthSystem playerHealth;

    // Список созданных спрайтов
    private List<GameObject> activeSprites = new List<GameObject>();

    // Флаг нахождения игрока внутри триггера
    private bool isPlayerInside = false;

    // Ссылка на текущую корутину
    private Coroutine blinkCoroutine;

    private void Awake()
    {
        if (targetTilemap == null)
            targetTilemap = FindObjectOfType<Tilemap>();

        if (blinkSpritePrefab == null)
            Debug.LogError("Не назначен префаб спрайта для мигания!", this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isPlayerInside)
        {
            isPlayerInside = true;

            // Создаём спрайты на клетках
            CreateSprites();

            // Запускаем цикл мигания
            if (blinkCoroutine != null)
                StopCoroutine(blinkCoroutine);
            blinkCoroutine = StartCoroutine(BlinkLoop());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;

            // Останавливаем корутину
            if (blinkCoroutine != null)
            {
                StopCoroutine(blinkCoroutine);
                blinkCoroutine = null;
            }

            // Уничтожаем созданные спрайты
            DestroySprites();
        }
    }

    /// <summary>
    /// Создаёт спрайты на указанных клетках.
    /// </summary>
    private void CreateSprites()
    {
        if (blinkSpritePrefab == null) return;

        foreach (Vector3Int cellPos in cellPositions)
        {
            // Получаем мировую позицию центра клетки
            Vector3 worldPos = targetTilemap.GetCellCenterWorld(cellPos);

            // Создаём спрайт
            GameObject spriteObj = Instantiate(blinkSpritePrefab, worldPos, Quaternion.identity, transform);
            activeSprites.Add(spriteObj);

            // Устанавливаем размер (если нужно)
            // Можно задать масштаб через transform.localScale, если спрайт не подогнан
            // spriteObj.transform.localScale = Vector3.one * cellSize;
        }
    }

    /// <summary>
    /// Уничтожает все созданные спрайты.
    /// </summary>
    private void DestroySprites()
    {
        foreach (GameObject sprite in activeSprites)
        {
            if (sprite != null)
                Destroy(sprite);
        }
        activeSprites.Clear();
    }

    /// <summary>
    /// Цикл мигания: выполняется, пока игрок внутри.
    /// </summary>
    private IEnumerator BlinkLoop()
    {
        // Пока игрок внутри, повторяем цикл
        while (isPlayerInside)
        {
            // Красные мигания
            for (int i = 0; i < redBlinks; i++)
            {
                SetSpritesColor(redColor);
                yield return new WaitForSeconds(blinkDuration);

                SetSpritesColor(Color.clear); // прозрачный (невидимый)
                yield return new WaitForSeconds(blinkDuration);
            }

            // Белая вспышка
            SetSpritesColor(whiteColor);

            // Наносим урон, если указан и игрок ещё внутри
            if (damageOnFlash > 0 && playerHealth != null && isPlayerInside)
            {
                playerHealth.TakeDamage(damageOnFlash);
            }

            yield return new WaitForSeconds(blinkDuration);

            // Убираем белый (прозрачный)
            SetSpritesColor(Color.clear);

            // Небольшая пауза перед следующим циклом (можно убрать или регулировать)
            yield return new WaitForSeconds(0.1f);
        }
    }

    /// <summary>
    /// Устанавливает цвет всем активным спрайтам.
    /// </summary>
    private void SetSpritesColor(Color color)
    {
        foreach (GameObject sprite in activeSprites)
        {
            if (sprite == null) continue;

            SpriteRenderer sr = sprite.GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = color;
        }
    }

    // Для визуализации клеток в редакторе
    private void OnDrawGizmosSelected()
    {
        if (targetTilemap == null) return;

        Gizmos.color = Color.yellow;
        foreach (Vector3Int cellPos in cellPositions)
        {
            Vector3 worldPos = targetTilemap.GetCellCenterWorld(cellPos);
            Gizmos.DrawWireCube(worldPos, Vector3.one * cellSize);
        }
    }
}