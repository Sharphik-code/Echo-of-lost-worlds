using UnityEngine;
using System.Collections;

public class BossAI : MonoBehaviour
{
    [Header("Характеристики")]
    public int meleeDamage = 10;
    public int heavyDamage = 30;
    public int rangedDamage = 8;
    public int jumpDamage = 20;
    public float moveSpeed = 3f;
    public float dashSpeed = 12f;
    public float dashDuration = 0.3f;
    public float meleeRange = 2f;
    public float heavyAttackRange = 2.5f;
    public float detectionRadius = 10f;

    [Header("Кулдауны и тайминги")]
    public float meleeCooldown = 1.5f;
    public float heavyCooldown = 8f;
    public float heavyChargeTime = 1.5f;
    public float dashCooldown = 4f;
    public float rangedCooldown = 5f;
    public float jumpCooldown = 10f;
    public float jumpDelay = 1.2f;        // время с момента прыжка до приземления

    [Header("Дистанции для новых атак")]
    public float minRangedRange = 3f;     // дальняя атака только если игрок дальше этого расстояния
    public float maxRangedRange = 8f;     // и не дальше этого (иначе не достанет)
    public float maxJumpRange = 6f;       // прыжок только если игрок в этом радиусе

    [Header("Снаряды и эффекты")]
    public GameObject bulletPrefab;           // снаряд для дальней атаки
    public float projectileSpeed = 7f;
    public GameObject jumpIndicatorPrefab;    // зона предупреждения (красный круг и т.п.)
    public GameObject heavyChargeEffect;
    public float heavyChargeEffectTime = 1.5f;

    [Header("Ссылки")]
    public Transform player;
    public Animator animator;

    // Внутренние переменные
    private enum State { Idle, Chase, MeleeAttack, Dash, HeavyCharge, HeavyAttack, RangedAttack, JumpAttack, Cooldown }
    private State currentState = State.Idle;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private float stateTimer;
    private float dashCooldownTimer;
    private float meleeCooldownTimer;
    private float heavyCooldownTimer;
    private float rangedCooldownTimer;
    private float jumpCooldownTimer;
    private bool isFacingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        // Чтобы атаки не случились сразу при появлении
        dashCooldownTimer = dashCooldown / 2f;
        heavyCooldownTimer = heavyCooldown / 2f;
        rangedCooldownTimer = rangedCooldown / 2f;
        jumpCooldownTimer = jumpCooldown / 2f;
    }

    void Update()
    {
        if (player == null) return;

        // Тикаем кулдауны
        if (dashCooldownTimer > 0) dashCooldownTimer -= Time.deltaTime;
        if (meleeCooldownTimer > 0) meleeCooldownTimer -= Time.deltaTime;
        if (heavyCooldownTimer > 0) heavyCooldownTimer -= Time.deltaTime;
        if (rangedCooldownTimer > 0) rangedCooldownTimer -= Time.deltaTime;
        if (jumpCooldownTimer > 0) jumpCooldownTimer -= Time.deltaTime;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        bool playerDetected = distanceToPlayer <= detectionRadius;

        switch (currentState)
        {
            case State.Idle:
                if (playerDetected)
                    ChangeState(State.Chase);
                break;

            case State.Chase:
                if (!playerDetected)
                {
                    ChangeState(State.Idle);
                    break;
                }

                FacePlayer();

                // Приоритеты атак (сверху вниз)
                if (distanceToPlayer <= meleeRange && meleeCooldownTimer <= 0)
                {
                    ChangeState(State.MeleeAttack);
                }
                else if (distanceToPlayer > meleeRange && distanceToPlayer <= detectionRadius
                         && dashCooldownTimer <= 0)
                {
                    ChangeState(State.Dash);
                }
                else if (distanceToPlayer <= heavyAttackRange && heavyCooldownTimer <= 0
                         && Random.value < 0.3f)   // 30% шанс тяжёлой
                {
                    ChangeState(State.HeavyCharge);
                }
                else if (distanceToPlayer >= minRangedRange && distanceToPlayer <= maxRangedRange
                         && rangedCooldownTimer <= 0 && Random.value < 0.5f)   // 50% шанс дальней
                {
                    ChangeState(State.RangedAttack);
                }
                else if (distanceToPlayer <= maxJumpRange && jumpCooldownTimer <= 0
                         && Random.value < 0.4f)   // 40% шанс прыжка
                {
                    ChangeState(State.JumpAttack);
                }
                else
                {
                    // Обычное преследование
                    Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
                    rb.linearVelocity = dir * moveSpeed;
                }
                break;

            case State.MeleeAttack:
                // ничего не делаем, логика в Enter
                break;

            case State.Dash:
                // корутина
                break;

            case State.HeavyCharge:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0)
                    ChangeState(State.HeavyAttack);
                break;

            case State.HeavyAttack:
                // сразу переходит в кулдаун
                break;

            case State.RangedAttack:
                // корутина
                break;

            case State.JumpAttack:
                // корутина
                break;

            case State.Cooldown:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0)
                    ChangeState(State.Chase);
                break;
        }
    }

    void ChangeState(State newState)
    {
        // Выход из предыдущего состояния
        switch (currentState)
        {
            case State.Dash:
                StopCoroutine("DashRoutine");
                break;
            case State.HeavyCharge:
                if (heavyChargeEffect != null)
                    heavyChargeEffect.SetActive(false);
                break;
            case State.JumpAttack:
                // На всякий случай делаем босса снова видимым, если корутина не завершилась
                SetBossVisible(true);
                StopCoroutine("JumpRoutine");
                break;
        }

        currentState = newState;

        // Вход в новое состояние
        switch (newState)
        {
            case State.Idle:
                rb.linearVelocity = Vector2.zero;
                break;

            case State.Chase:
                rb.linearVelocity = Vector2.zero;
                break;

            case State.MeleeAttack:
                rb.linearVelocity = Vector2.zero;
                if (animator != null) animator.SetTrigger("MeleeAttack");
                meleeCooldownTimer = meleeCooldown;
                StartCoroutine(MeleeDamageDelay(0.2f));
                stateTimer = 0.6f;
                ChangeState(State.Cooldown); // сразу уходим в кулдаун
                break;

            case State.Dash:
                FacePlayer();
                StartCoroutine(DashRoutine());
                dashCooldownTimer = dashCooldown;
                break;

            case State.HeavyCharge:
                rb.linearVelocity = Vector2.zero;
                FacePlayer();
                if (animator != null) animator.SetTrigger("HeavyCharge");
                if (heavyChargeEffect != null) heavyChargeEffect.SetActive(true);
                stateTimer = heavyChargeTime;
                heavyCooldownTimer = heavyCooldown;
                break;

            case State.HeavyAttack:
                rb.linearVelocity = Vector2.zero;
                if (animator != null) animator.SetTrigger("HeavyAttack");
                if (heavyChargeEffect != null) heavyChargeEffect.SetActive(false);
                PerformHeavyStrike();
                stateTimer = 0.8f;
                ChangeState(State.Cooldown);
                break;

            case State.RangedAttack:
                rb.linearVelocity = Vector2.zero;
                FacePlayer();
                if (animator != null) animator.SetTrigger("RangedAttack"); // можно свой триггер
                rangedCooldownTimer = rangedCooldown;
                StartCoroutine(RangedAttackRoutine());
                break;

            case State.JumpAttack:
                rb.linearVelocity = Vector2.zero;
                jumpCooldownTimer = jumpCooldown;
                StartCoroutine(JumpRoutine());
                break;

            case State.Cooldown:
                rb.linearVelocity = Vector2.zero;
                stateTimer = 0.5f;
                break;
        }
    }

    // ---------------------- Дальняя атака ----------------------
    IEnumerator RangedAttackRoutine()
    {
        // Небольшая задержка перед выстрелом (как анимация подготовки)
        yield return new WaitForSeconds(0.3f);

        if (bulletPrefab != null && player != null)
        {
            Vector2 direction = ((Vector2)player.position - (Vector2)transform.position).normalized;
            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
            if (bulletRb != null)
                bulletRb.linearVelocity = direction * projectileSpeed;

            // Если у снаряда есть скрипт наведения/поворота – передаём цель
            LookAtTarget2D lookScript = bullet.GetComponent<LookAtTarget2D>();
            if (lookScript != null)
                lookScript.target = player;

            // Если снаряд должен наносить урон – можно добавить компонент, но здесь через HealthSystem
            BossProjectile bp = bullet.GetComponent<BossProjectile>();
            if (bp == null) bp = bullet.AddComponent<BossProjectile>();
            bp.damage = rangedDamage;
        }

        // Анимация длится ещё какое-то время
        yield return new WaitForSeconds(0.4f);
        ChangeState(State.Cooldown);
    }

    // ---------------------- Прыжок ----------------------
    IEnumerator JumpRoutine()
    {
        // Запоминаем точку приземления (позиция игрока в момент начала прыжка)
        Vector2 landPosition = player.position;

        // Босс исчезает (становится невидимым и неуязвимым)
        SetBossVisible(false);

        // Создаём зону предупреждения на месте приземления
        GameObject indicator = null;
        if (jumpIndicatorPrefab != null)
        {
            indicator = Instantiate(jumpIndicatorPrefab, landPosition, Quaternion.identity);
            // Можно увеличивать/мигать и т.п., здесь просто будет висеть jumpDelay секунд
            Destroy(indicator, jumpDelay); // уничтожится после приземления
        }

        // Ждём время полёта
        yield return new WaitForSeconds(jumpDelay);

        // Телепортируемся в точку приземления
        transform.position = landPosition;
        FacePlayer();

        // Делаем босса снова видимым
        SetBossVisible(true);

        // Наносим урон всем в радиусе (или только игроку)
        if (Vector2.Distance(transform.position, player.position) <= meleeRange * 1.5f) // можно шире
        {
            HealthSystem playerHealth = player.GetComponent<HealthSystem>();
            if (playerHealth != null)
                playerHealth.TakeDamage(jumpDamage, gameObject);
        }

        // Анимация приземления
        if (animator != null)
            animator.SetTrigger("JumpLand"); // или HeavyAttack, зависит от анимаций

        // Небольшая заминка после приземления
        yield return new WaitForSeconds(0.5f);
        ChangeState(State.Cooldown);
    }

    // Вспомогательный метод скрытия/показа босса
    void SetBossVisible(bool visible)
    {
        if (spriteRenderer != null)
            spriteRenderer.enabled = visible;
        if (col != null)
            col.enabled = visible;
        // Можно также отключать получение урона, но мы просто прячем коллайдер
    }

    // ---------------------- Рывок (без изменений) ----------------------
    IEnumerator DashRoutine()
    {
        float timer = 0f;
        Vector2 dashDirection = ((Vector2)player.position - (Vector2)transform.position).normalized;

        while (timer < dashDuration)
        {
            rb.linearVelocity = dashDirection * dashSpeed;
            timer += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        if (Vector2.Distance(transform.position, player.position) <= meleeRange && meleeCooldownTimer <= 0)
        {
            ChangeState(State.MeleeAttack);
        }
        else
        {
            ChangeState(State.Cooldown);
        }
    }

    // ---------------------- Обычная атака ----------------------
    IEnumerator MeleeDamageDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (Vector2.Distance(transform.position, player.position) <= meleeRange)
        {
            HealthSystem playerHealth = player.GetComponent<HealthSystem>();
            if (playerHealth != null)
                playerHealth.TakeDamage(meleeDamage, gameObject);
        }
    }

    // ---------------------- Тяжёлая атака ----------------------
    void PerformHeavyStrike()
    {
        if (Vector2.Distance(transform.position, player.position) <= heavyAttackRange)
        {
            HealthSystem playerHealth = player.GetComponent<HealthSystem>();
            if (playerHealth != null)
                playerHealth.TakeDamage(heavyDamage, gameObject);
        }
    }

    // ---------------------- Поворот к игроку ----------------------
    void FacePlayer()
    {
        if (player.position.x > transform.position.x && !isFacingRight)
            Flip();
        else if (player.position.x < transform.position.x && isFacingRight)
            Flip();
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // ---------------------- Урон при наезде во время рывка ----------------------
    void OnTriggerStay2D(Collider2D other)
    {
        if (currentState == State.Dash && other.CompareTag("Player"))
        {
            HealthSystem playerHealth = other.GetComponent<HealthSystem>();
            if (playerHealth != null)
                playerHealth.TakeDamage(meleeDamage / 2, gameObject);
        }
    }

    // ---------------------- Визуализация радиусов ----------------------
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeRange);
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, heavyAttackRange);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, minRangedRange);
        Gizmos.DrawWireSphere(transform.position, maxRangedRange);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, maxJumpRange);
    }
}

// Маленький вспомогательный класс для снаряда (если у тебя уже есть такой, можно не добавлять)
public class BossProjectile : MonoBehaviour
{
    public int damage = 10;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            HealthSystem playerHealth = other.GetComponent<HealthSystem>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damage, gameObject);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Wall") || other.CompareTag("Ground")) // опционально
        {
            Destroy(gameObject);
        }
    }
}