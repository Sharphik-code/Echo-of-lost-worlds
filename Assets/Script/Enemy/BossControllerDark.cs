using System.Collections;
using UnityEngine;

public class BossControllerDark : MonoBehaviour
{
    [Header("Attack Settings")]
    public float startDelay = 3f;
    public float timeBetweenAttacks = 2f;
    public GameObject bouncingBulletPrefab;
    public GameObject bigCrystalPrefab;
    public Transform[] bouncingBulletSpawnPoints;
    public Transform chestLaserOrigin;
    public Transform handLaserOrigin;
    public Transform bigCrystalSpawnPoint;

    [Header("Laser Settings")]
    public LayerMask collisionLayers;
    public float laserDuration = 1.5f;
    public float laserAimError = 0.2f;
    
    [Header("Laser Visual Settings")]
    public Material laserMaterial;          // можно оставить пустым
    public Texture laserTexture;
    public Color chestLaserColor = Color.red;
    public Color handLaserColor = Color.blue;
    public float chestLaserWidth = 0.3f;
    public float handLaserWidth = 0.2f;
    public float laserScrollSpeed = 2f;
    public int laserSortingOrder = 10;

    [Header("Bouncing Bullet Settings")]
    public float bulletInitialSpeed = 10f;
    public float bulletSpeedIncrease = 2f;
    public int bulletVolleys = 3;           // сколько "залпов" пуль подряд
    public float timeBetweenVolleys = 0.35f;

    [Header("Big Crystal Settings")]
    public float crystalInitialSpeed = 5f;
    public float crystalSpeedIncrease = 3f;
    public float crystalAccelerationTime = 1f;
    public int crystalCount = 3;            // сколько кристаллов сразу
    public float timeBetweenCrystals = 0.2f;

    private Animator animator;
    private bool isAttacking;
    private Transform player;
    private LineRenderer chestLaser;
    private LineRenderer handLaser;
    private NPCHealthDisplay healthDisplay;

    private static readonly int ChestLaserTrigger = Animator.StringToHash("ChestLaser");
    private static readonly int HandLaserTrigger = Animator.StringToHash("HandLaser");
    private static readonly int BouncingBulletTrigger = Animator.StringToHash("BouncingBullet");
    private static readonly int BigCrystalTrigger = Animator.StringToHash("BigCrystal");

    void Start()
    {
        animator = GetComponent<Animator>();
        healthDisplay = GetComponent<NPCHealthDisplay>();
        
        // Если NPCHealthDisplay отсутствует, босс будет атаковать бесконечно (или пока не уничтожен)
        if (healthDisplay == null)
            Debug.LogWarning("BossControllerDark: компонент NPCHealthDisplay не найден. Босс будет атаковать бесконечно.");
        
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player == null)
        {
            Debug.LogError("BossControllerDark: Игрок не найден! Босс отключён.");
            enabled = false;
            return;
        }

        if (bigCrystalSpawnPoint == null)
            bigCrystalSpawnPoint = transform;

        CreateLasers();
        StartCoroutine(BossRoutine());
    }

    void CreateLasers()
    {
        chestLaser = CreateLaserLine("ChestLaser", chestLaserColor, chestLaserWidth);
        handLaser  = CreateLaserLine("HandLaser",  handLaserColor,  handLaserWidth);
    }

    LineRenderer CreateLaserLine(string name, Color color, float width)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(transform);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;
        obj.transform.localScale = Vector3.one;
        obj.layer = gameObject.layer;

        LineRenderer lr = obj.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.useWorldSpace = true;

        Material mat;
        if (laserMaterial != null)
            mat = new Material(laserMaterial);
        else
        {
            Shader shader = Shader.Find("Unlit/Color") ?? Shader.Find("Sprites/Default");
            mat = new Material(shader);
        }
        mat.color = color;
        if (laserTexture != null)
            mat.mainTexture = laserTexture;
        lr.material = mat;
        lr.textureMode = LineTextureMode.Stretch;

        lr.startWidth = width;
        lr.endWidth = width;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            lr.sortingLayerName = sr.sortingLayerName;
            lr.sortingOrder = sr.sortingOrder + laserSortingOrder;
        }
        else
        {
            lr.sortingLayerName = "Default";
            lr.sortingOrder = laserSortingOrder;
        }

        lr.enabled = false;
        return lr;
    }

    IEnumerator BossRoutine()
    {
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            // Проверяем здоровье, если компонент есть
            if (healthDisplay != null && healthDisplay.GetCurrentHealth() <= 0)
            {
                DisableAllLasers();
                yield break;
            }

            if (!isAttacking && player != null)
            {
                // Лазерные атаки (0 и 1) отключены — используем только 2 и 3
                int randomAttack = Random.Range(2, 4);
                yield return StartCoroutine(PerformAttack(randomAttack));
                yield return new WaitForSeconds(timeBetweenAttacks);
            }
            yield return null;
        }
    }

    IEnumerator PerformAttack(int attackIndex)
    {
        isAttacking = true;
        try
        {
            switch (attackIndex)
            {
                // ====== ЛАЗЕРНЫЕ АТАКИ ОТКЛЮЧЕНЫ ======
                // case 0: // Лазер из груди
                //     if (chestLaserOrigin != null)
                //     {
                //         animator.SetTrigger(ChestLaserTrigger);
                //         yield return new WaitForSeconds(1f);
                //         yield return StartCoroutine(ChestLaserAttack());
                //     }
                //     break;

                // case 1: // Лазер из руки
                //     if (handLaserOrigin != null)
                //     {
                //         animator.SetTrigger(HandLaserTrigger);
                //         yield return new WaitForSeconds(1f);
                //         yield return StartCoroutine(HandLaserAttack());
                //     }
                //     break;
                // ======================================

                case 2: // Отскакивающие пули (ускорено + несколько залпов)
                    animator.SetTrigger(BouncingBulletTrigger);
                    yield return new WaitForSeconds(0.25f);
                    for (int i = 0; i < bulletVolleys; i++)
                    {
                        BouncingBulletAttack();
                        yield return new WaitForSeconds(timeBetweenVolleys);
                    }
                    break;

                case 3: // Большой кристалл (ускорено + несколько кристаллов)
                    animator.SetTrigger(BigCrystalTrigger);
                    yield return new WaitForSeconds(0.3f);
                    for (int i = 0; i < crystalCount; i++)
                    {
                        BigCrystalAttack();
                        yield return new WaitForSeconds(timeBetweenCrystals);
                    }
                    break;
            }

            yield return new WaitForSeconds(0.25f);
        }
        finally
        {
            // Гарантированно выключаем лазеры и сбрасываем флаг
            DisableAllLasers();
            isAttacking = false;
        }
    }

    void DisableAllLasers()
    {
        if (chestLaser != null) chestLaser.enabled = false;
        if (handLaser != null) handLaser.enabled = false;
    }

    // ====== ЛАЗЕРНАЯ АТАКА ИЗ ГРУДИ (ОТКЛЮЧЕНА) ======
    // IEnumerator ChestLaserAttack()
    // {
    //     if (chestLaser == null || chestLaserOrigin == null)
    //         yield break;
    //
    //     chestLaser.enabled = true;
    //     float timer = 0f;
    //
    //     while (timer < laserDuration && player != null)
    //     {
    //         Vector2 direction = CalculateAimWithError(chestLaserOrigin.position, player.position);
    //         UpdateLaser(chestLaser, chestLaserOrigin, direction);
    //
    //         if (chestLaser.material != null && chestLaser.material.mainTexture != null)
    //             chestLaser.material.mainTextureOffset += new Vector2(-Time.deltaTime * laserScrollSpeed, 0);
    //
    //         timer += Time.deltaTime;
    //         yield return null;
    //     }
    //     if (chestLaser != null) chestLaser.enabled = false;
    // }

    // ====== ЛАЗЕРНАЯ АТАКА ИЗ РУКИ (ОТКЛЮЧЕНА) ======
    // IEnumerator HandLaserAttack()
    // {
    //     if (handLaser == null || handLaserOrigin == null)
    //         yield break;
    //
    //     handLaser.enabled = true;
    //     float timer = 0f;
    //
    //     while (timer < laserDuration && player != null)
    //     {
    //         Vector2 direction = CalculateAimWithError(handLaserOrigin.position, player.position);
    //         UpdateLaser(handLaser, handLaserOrigin, direction);
    //
    //         if (handLaser.material != null && handLaser.material.mainTexture != null)
    //             handLaser.material.mainTextureOffset += new Vector2(-Time.deltaTime * laserScrollSpeed, 0);
    //
    //         timer += Time.deltaTime;
    //         yield return null;
    //     }
    //     if (handLaser != null) handLaser.enabled = false;
    // }

    Vector2 CalculateAimWithError(Vector2 from, Vector2 target)
    {
        Vector2 direction = (target - from).normalized;
        float errorX = Random.Range(-laserAimError, laserAimError);
        float errorY = Random.Range(-laserAimError, laserAimError);
        return (direction + new Vector2(errorX, errorY)).normalized;
    }

    void UpdateLaser(LineRenderer laser, Transform origin, Vector2 direction)
    {
        if (laser == null || origin == null) return;

        Vector3 startPos = origin.position;
        laser.SetPosition(0, startPos);

        RaycastHit2D hit = Physics2D.Raycast(startPos, direction, 50f, collisionLayers);
        Vector3 endPos = hit.collider ? hit.point : startPos + (Vector3)direction * 50f;
        laser.SetPosition(1, endPos);

        if (hit.collider != null && hit.collider.CompareTag("Player"))
        {
            HealthSystem playerHealth = hit.collider.GetComponent<HealthSystem>();
            if (playerHealth != null)
                playerHealth.TakeDamage(1);
        }
    }

    void BouncingBulletAttack()
    {
        if (bouncingBulletSpawnPoints == null || bouncingBulletSpawnPoints.Length == 0) return;

        foreach (Transform sp in bouncingBulletSpawnPoints)
        {
            if (sp != null && bouncingBulletPrefab != null)
            {
                GameObject bullet = Instantiate(bouncingBulletPrefab, sp.position, sp.rotation);
                StartCoroutine(AccelerateBullet(bullet));
            }
        }
    }

    IEnumerator AccelerateBullet(GameObject bullet)
    {
        if (bullet == null) yield break;

        BouncingProjectile projectile = bullet.GetComponent<BouncingProjectile>();
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (projectile != null && rb != null)
        {
            Vector2 dir = Random.Range(0, 2) == 0
                ? new Vector2(-1f, -1f).normalized
                : new Vector2(1f, -1f).normalized;

            float targetSpeed = bulletInitialSpeed + bulletSpeedIncrease;
            float elapsed = 0f;
            float accelTime = 0.5f;

            rb.linearVelocity = dir * bulletInitialSpeed;

            while (elapsed < accelTime && bullet != null)
            {
                float t = elapsed / accelTime;
                if (rb != null)
                    rb.linearVelocity = dir * Mathf.Lerp(bulletInitialSpeed, targetSpeed, t);
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (rb != null)
                rb.linearVelocity = dir * targetSpeed;
        }
    }

    void BigCrystalAttack()
    {
        if (player == null || bigCrystalPrefab == null || bigCrystalSpawnPoint == null) return;

        Vector3 spawnPos = bigCrystalSpawnPoint.position;
        GameObject crystal = Instantiate(bigCrystalPrefab, spawnPos, Quaternion.identity);
        Vector2 dir = CalculateAimWithError(spawnPos, player.position);
        StartCoroutine(AccelerateCrystal(crystal, dir));
    }

    IEnumerator AccelerateCrystal(GameObject crystal, Vector2 direction)
    {
        if (crystal == null) yield break;

        Rigidbody2D rb = crystal.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            float targetSpeed = crystalInitialSpeed + crystalSpeedIncrease;
            float elapsed = 0f;

            rb.linearVelocity = direction * crystalInitialSpeed;

            while (elapsed < crystalAccelerationTime && crystal != null)
            {
                float t = elapsed / crystalAccelerationTime;
                if (rb != null)
                    rb.linearVelocity = direction * Mathf.Lerp(crystalInitialSpeed, targetSpeed, t);
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (rb != null)
                rb.linearVelocity = direction * targetSpeed;
        }
    }

    void OnDisable()
    {
        // На случай деактивации объекта – выключаем лазеры
        DisableAllLasers();
    }

    void OnDestroy()
    {
        StopAllCoroutines();
        DisableAllLasers();

        if (chestLaser != null && chestLaser.material != null)
            Destroy(chestLaser.material);
        if (handLaser != null && handLaser.material != null)
            Destroy(handLaser.material);
    }
}