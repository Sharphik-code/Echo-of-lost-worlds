using System.Collections;
using UnityEngine;

public class KnightAura : MonoBehaviour
{
    [Header("Основные")]
    public SpriteRenderer sourceSprite;
    public float spawnInterval = 0.2f;
    public int maxParticles = 30;

    [Header("Точка появления")]
    public Vector2 spawnOffset = Vector2.zero;
    public float spawnRandomRadius = 0f;
    public Vector2 spawnRandomRange = Vector2.zero;
    public bool useLocalOffset = true;
    public bool useSpriteCenter = false;   // использовать центр спрайта вместо transform.position

    [Header("Сортировка")]
    public SortingMode sortingMode = SortingMode.InheritFromSource;
    public string customSortingLayer = "Default";
    public int customSortingOrder = 0;

    [Header("Движение")]
    public float speed = 2f;
    public float fadeOutTime = 1f;
    public float randomDirectionAngle = 360f;
    public bool rotateTowardsDirection = false;
    public bool useWorldSpace = false;      // теперь по умолчанию false (локальные координаты)

    [Header("Внешний вид")]
    public Color startColor = new Color(0.5f, 0, 0, 1);
    public Color endColor = new Color(0, 0, 0, 0);
    public Vector2 scaleMultiplier = Vector2.one;
    public AnimationCurve scaleOverLifetime = AnimationCurve.Linear(0, 1, 1, 0.5f);

    public enum SortingMode { InheritFromSource, Custom }

    private Transform thisTransform;
    private int currentParticles = 0;
    private Vector3 spriteCenter; // кэшируем центр спрайта, если useSpriteCenter=true

    void Start()
    {
        thisTransform = transform;

        if (sourceSprite == null)
            sourceSprite = GetComponent<SpriteRenderer>();

        if (sourceSprite == null)
        {
            Debug.LogError("KnightAura: не найден SpriteRenderer!");
            enabled = false;
            return;
        }

        // Если используем центр спрайта, вычисляем его один раз (предполагаем, что спрайт не меняется)
        if (useSpriteCenter && sourceSprite.sprite != null)
        {
            spriteCenter = sourceSprite.sprite.bounds.center;
        }

        InvokeRepeating(nameof(SpawnParticle), 0f, spawnInterval);
    }

    void SpawnParticle()
    {
        if (maxParticles > 0 && currentParticles >= maxParticles)
            return;

        Vector3 spawnPos = GetSpawnPosition();

        GameObject particle = new GameObject("AuraParticle");
        particle.transform.position = spawnPos;

        // Если используем локальное пространство, делаем частицу дочерней
        if (!useWorldSpace)
            particle.transform.SetParent(thisTransform);

        SpriteRenderer sr = particle.AddComponent<SpriteRenderer>();
        sr.sprite = sourceSprite.sprite;
        sr.color = startColor;
        ApplySorting(sr);

        float angle = Random.Range(0f, randomDirectionAngle);
        Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;

        StartCoroutine(MoveParticle(particle, direction, sr));
        currentParticles++;
    }

    private Vector3 GetSpawnPosition()
    {
        Vector3 basePos = thisTransform.position;
        if (useSpriteCenter)
            basePos += thisTransform.TransformDirection(spriteCenter); // добавляем смещение центра спрайта

        if (useLocalOffset)
        {
            Vector3 localOffset = spawnOffset;
            if (spawnRandomRadius > 0f)
            {
                Vector2 rand = Random.insideUnitCircle * spawnRandomRadius;
                localOffset += new Vector3(rand.x, rand.y, 0);
            }
            else if (spawnRandomRange != Vector2.zero)
            {
                float rx = Random.Range(-spawnRandomRange.x, spawnRandomRange.x);
                float ry = Random.Range(-spawnRandomRange.y, spawnRandomRange.y);
                localOffset += new Vector3(rx, ry, 0);
            }
            return thisTransform.TransformPoint(localOffset);
        }
        else
        {
            Vector3 worldOffset = spawnOffset;
            if (spawnRandomRadius > 0f)
            {
                Vector2 rand = Random.insideUnitCircle * spawnRandomRadius;
                worldOffset += new Vector3(rand.x, rand.y, 0);
            }
            else if (spawnRandomRange != Vector2.zero)
            {
                float rx = Random.Range(-spawnRandomRange.x, spawnRandomRange.x);
                float ry = Random.Range(-spawnRandomRange.y, spawnRandomRange.y);
                worldOffset += new Vector3(rx, ry, 0);
            }
            return basePos + worldOffset;
        }
    }

    private void ApplySorting(SpriteRenderer sr)
    {
        switch (sortingMode)
        {
            case SortingMode.InheritFromSource:
                sr.sortingLayerID = sourceSprite.sortingLayerID;
                sr.sortingOrder = sourceSprite.sortingOrder;
                break;
            case SortingMode.Custom:
                sr.sortingLayerName = customSortingLayer;
                sr.sortingOrder = customSortingOrder;
                break;
        }
    }

    IEnumerator MoveParticle(GameObject particle, Vector2 direction, SpriteRenderer sr)
    {
        float elapsed = 0f;
        Transform pTrans = particle.transform;
        Vector3 startPos = pTrans.position; // для мировых координат; для локальных startPos не так важен, т.к. мы двигаем относительно родителя
        Vector3 startScale = Vector3.one;

        while (elapsed < fadeOutTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeOutTime;

            // Если мировые координаты — двигаем в мире, если локальные — в локальном пространстве
            if (useWorldSpace)
            {
                // Движение в мировых координатах от начальной точки
                float distance = speed * elapsed;
                pTrans.position = startPos + (Vector3)(direction * distance);
            }
            else
            {
                // Движение в локальном пространстве относительно родителя (босса)
                // Просто смещаем локальную позицию
                float distance = speed * elapsed;
                pTrans.localPosition = (Vector3)(direction * distance);
            }

            // Цвет
            sr.color = Color.Lerp(startColor, endColor, t);

            // Масштаб
            float scaleFactor = scaleOverLifetime.Evaluate(t);
            Vector3 baseScale = startScale * scaleFactor;
            pTrans.localScale = new Vector3(
                baseScale.x * scaleMultiplier.x,
                baseScale.y * scaleMultiplier.y,
                baseScale.z
            );

            if (rotateTowardsDirection)
            {
                float rotAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                pTrans.rotation = Quaternion.Euler(0, 0, rotAngle);
            }

            yield return null;
        }

        Destroy(particle);
        currentParticles--;
    }

    void OnDestroy()
    {
        CancelInvoke();
        StopAllCoroutines();
    }
}