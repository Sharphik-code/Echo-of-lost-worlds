using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

public class TopDownCharacterController : MonoBehaviour, ICharacterController
{
    [Header("Настройки")]
    public float speed = 3f;
    public bool enableFootstepSounds = true;

    [Header("Бег")]
    public float runSpeedMultiplier = 1.3f;
    public float runAnimationMultiplier = 1.3f;
    public float footstepDelayRunning = 0.2f;

    [Header("Рывок")]
    public float dashSpeed = 10f;
    public float dashDuration = 0.075f;
    public float dashCooldown = 1.8f;
    public KeyCode dashKey = KeyCode.LeftControl;
    private bool isDashOnCooldown = false;
    private Vector2 dashDirection;

    [Header("Кастомные анимации")]
    public CustomAnimation[] customAnimations;
    public int defaultAnimationIndex = -1;
    public KeyCode[] animationHotkeys = {
        KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3,
        KeyCode.Alpha4, KeyCode.Alpha5, KeyCode.Alpha6
    };

    private int currentAnimationIndex = -1;
    private float animationTimer = 0f;
    private bool isAnimationLooping = false;

    [System.Serializable]
    public class CustomAnimation
    {
        public string name;
        public string triggerName;
        public float duration = 1f;
        public bool loop = false;
        public bool playOnStart = false;
        public KeyCode hotkey = KeyCode.None;
    }

    [Header("Footstep Particles")]
    public bool enableFootstepParticles = true;
    public bool useTileColorForParticles = true;
    public Color fallbackParticleColor = Color.white;
    public float particleSpeed = 2f;
    public float particleLifetime = 1f;
    public float particleSize = 0.15f;
    public Vector3 particleFootOffset = new Vector3(0f, -0.5f, 0f);
    public float particleSpreadAngle = 30f;
    public int particlesPerEmit = 2;
    [Range(0.2f, 1f)] public float particleDarkenFactor = 0.8f;

    [Header("Цвет из тайла")]
    public int averageSampleSize = 3;
    public bool sampleOnlyOpaque = true;

    private ParticleSystem footstepParticleSystem;

    [Header("Ссылки")]
    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    public AudioSource audioSource;

    [Header("Звуки шагов (основные)")]
    public AudioClip[] footstepSounds;
    public float footstepDelay = 0.35f;
    private float nextFootstepTime;

    [Header("Звуки поверхностей")]
    public SurfaceSoundSet[] surfaceSounds;

    [Header("Проверка поверхности")]
    public LayerMask groundLayer = ~0;
    public float groundCheckDistance = 0.7f;
    public Vector2 groundCheckOffset = Vector2.zero;

    [Header("Привязка поверхностей (объекты)")]
    public FloorSurfaceMapping[] floorSurfaceMappings;

    [Header("Привязка поверхностей (Tilemap)")]
    public TilemapSurfaceMapping[] tilemapSurfaceMappings;

    [System.Serializable]
    public class FloorSurfaceMapping
    {
        public Collider2D targetCollider;
        public SurfaceType surfaceType;
    }

    [System.Serializable]
    public class TilemapSurfaceMapping
    {
        public Tilemap tilemap;
        public TileSurfacePair[] tileSurfacePairs;

        public SurfaceType GetSurfaceType(TileBase tile)
        {
            foreach (var pair in tileSurfacePairs)
            {
                if (pair.tile == tile)
                    return pair.surfaceType;
            }
            return SurfaceType.Default;
        }
    }

    [System.Serializable]
    public struct TileSurfacePair
    {
        public TileBase tile;
        public SurfaceType surfaceType;
    }

    public float speedUp = 3f;
    public float Up = 0f;

    [Header("Состояния")]
    public CharacterState currentState = CharacterState.Idle;

    private float speedBuffTimer = 0f;
    private float speedBuffAmount = 0f;
    private float upgradeSpeedBonus = 0f;

    private float movementStopTimer = 0f;
    private bool isMovementStopped = false;
    private Vector2 savedVelocity;

    private Vector2 lastMovementDirection = Vector2.down;
    private Vector2 currentInputDirection = Vector2.zero;
    private bool isMoving = false;

    private Vector3 lastPosition;
    private bool isAgainstWall = false;
    private float positionChangeThreshold = 0.01f;
    private float noMovementTime = 0f;
    private float wallDetectionTime = 0.1f;

    private bool facingForced = false;
    private Vector2 forcedFacingDirection;
    private bool movementLocked = false;

    public enum SurfaceType
    {
        Default,
        Stone,
        Wood,
        Grass,
        Metal,
        Water,
        Sand,
        Carpet
    }

    [System.Serializable]
    public class SurfaceSoundSet
    {
        public SurfaceType surfaceType;
        public AudioClip[] clips;
    }

    public enum CharacterState
    {
        Idle,
        Walking,
        Running,
        Dashing,
        CustomAnimation,
        MovementStopped
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        if (animator == null)
            Debug.LogError("Не найден компонент Animator!");
        if (rb == null)
            Debug.LogError("Не найден компонент Rigidbody2D!");

        lastPosition = transform.position;
        UpdateAnimatorDirection(Vector2.down);
        InitializeCustomAnimations();

        if (enableFootstepParticles)
            SetupFootstepParticles();
    }

    private void SetupFootstepParticles()
    {
        GameObject particleGO = new GameObject("FootstepParticles");
        particleGO.transform.SetParent(transform);
        particleGO.transform.localPosition = Vector3.zero;
        particleGO.transform.localRotation = Quaternion.identity;

        footstepParticleSystem = particleGO.AddComponent<ParticleSystem>();

        var main = footstepParticleSystem.main;
        main.duration = 1f;
        main.loop = true;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = particleLifetime;
        main.startSpeed = 0f;
        main.startSize = particleSize;
        main.startColor = Color.white;
        main.maxParticles = 200;

        var emission = footstepParticleSystem.emission;
        emission.rateOverTime = 0f;
        emission.enabled = true;

        var shape = footstepParticleSystem.shape;
        shape.enabled = false;

        var renderer = footstepParticleSystem.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;

        Texture2D tex = new Texture2D(2, 2);
        Color[] pixels = new Color[4] { Color.white, Color.white, Color.white, Color.white };
        tex.SetPixels(pixels);
        tex.Apply();

        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.mainTexture = tex;
        renderer.material = mat;

        if (spriteRenderer != null)
        {
            renderer.sortingOrder = spriteRenderer.sortingOrder - 1;
            renderer.sortingLayerID = spriteRenderer.sortingLayerID;
        }
    }

    private void InitializeCustomAnimations()
    {
        if (defaultAnimationIndex >= 0 && defaultAnimationIndex < customAnimations.Length)
            PlayCustomAnimation(defaultAnimationIndex);

        for (int i = 0; i < customAnimations.Length; i++)
        {
            if (customAnimations[i].playOnStart)
            {
                PlayCustomAnimation(i);
                break;
            }
        }
    }

    private void Update()
    {
        if (speedBuffTimer > 0)
        {
            speedBuffTimer -= Time.deltaTime;
            if (speedBuffTimer <= 0)
                speedBuffAmount = 0f;
        }

        if (isMovementStopped)
        {
            movementStopTimer -= Time.deltaTime;
            if (movementStopTimer <= 0)
                ResumeMovement();
        }

        if (speed == 0f)
            speedUp = 0f;
        else
            speedUp = speed + Up + speedBuffAmount + upgradeSpeedBonus;

        if (currentAnimationIndex >= 0)
        {
            if (!isAnimationLooping)
            {
                animationTimer -= Time.deltaTime;
                if (animationTimer <= 0)
                    StopCustomAnimation();
            }
        }
        else if (!isMovementStopped && !movementLocked)
        {
            HandleInput();
            CheckWallCollision();
            UpdateAnimationState();
            UpdateAnimationSpeed();
            CheckAnimationHotkeys();
        }
        else
        {
            if (movementLocked)
            {
                rb.linearVelocity = Vector2.zero;
                isMoving = false;
                if (animator != null)
                    animator.SetBool("IsMoving", false);
            }
        }

        if (facingForced)
            ApplyForcedFacing();
        else
        {
            if (spriteRenderer != null)
                spriteRenderer.flipX = lastMovementDirection.x > 0;
        }

        if (enableFootstepSounds && isMoving && !isAgainstWall &&
           (currentState == CharacterState.Walking || currentState == CharacterState.Running) &&
           currentAnimationIndex < 0 && !isMovementStopped && !movementLocked)
        {
            PlayFootstepSounds();
        }

        if (speed == 0)
            StartCoroutine(RESETSPEED());
    }

    private Color GetTileColorAtFeet()
    {
        Vector2 rayOrigin = (Vector2)transform.position + groundCheckOffset;
        RaycastHit2D[] hits = Physics2D.RaycastAll(rayOrigin, Vector2.down, groundCheckDistance, groundLayer);
        foreach (var hit in hits)
        {
            if (hit.collider.gameObject == gameObject || hit.collider.attachedRigidbody == rb)
                continue;

            Tilemap tilemap = hit.collider.GetComponent<Tilemap>();
            if (tilemap != null)
            {
                Vector3Int cell = tilemap.WorldToCell(hit.point);
                TileBase tile = tilemap.GetTile(cell);
                if (tile != null)
                {
                    Sprite sprite = GetSpriteFromTile(tile);
                    if (sprite != null)
                    {
                        if (sprite.texture.isReadable)
                            return SampleSpriteAverageColor(sprite);
                        else
                            return tilemap.GetColor(cell);
                    }
                    return tilemap.GetColor(cell);
                }
            }

            SpriteRenderer sr = hit.collider.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                if (sr.sprite.texture.isReadable)
                    return SampleSpriteAverageColor(sr.sprite);
                else
                    return sr.color;
            }
        }
        return useTileColorForParticles ? fallbackParticleColor : Random.ColorHSV();
    }

    private Sprite GetSpriteFromTile(TileBase tile)
    {
        if (tile is Tile t) return t.sprite;
        if (tile is RuleTile rTile) return rTile.m_DefaultSprite;
        return null;
    }

    private Color SampleSpriteAverageColor(Sprite sprite)
    {
        Texture2D tex = sprite.texture;
        Rect rect = sprite.rect;

        int sampleSize = Mathf.Max(1, averageSampleSize);
        int half = sampleSize / 2;
        int centerX = Mathf.FloorToInt(rect.x + rect.width / 2f);
        int centerY = Mathf.FloorToInt(rect.y + rect.height / 2f);

        int startX = Mathf.Clamp(centerX - half, (int)rect.x, (int)(rect.x + rect.width - 1));
        int endX = Mathf.Clamp(centerX + half, (int)rect.x, (int)(rect.x + rect.width - 1));
        int startY = Mathf.Clamp(centerY - half, (int)rect.y, (int)(rect.y + rect.height - 1));
        int endY = Mathf.Clamp(centerY + half, (int)rect.y, (int)(rect.y + rect.height - 1));

        Color sum = Color.clear;
        int count = 0;

        for (int y = startY; y <= endY; y++)
        {
            for (int x = startX; x <= endX; x++)
            {
                Color pixel = tex.GetPixel(x, y);
                if (sampleOnlyOpaque && pixel.a < 0.01f)
                    continue;
                sum += pixel;
                count++;
            }
        }

        if (count == 0)
            return tex.GetPixel(centerX, centerY);

        return sum / count;
    }

    private void EmitFootstepParticles()
    {
        if (footstepParticleSystem == null)
            return;

        Vector2 moveDir = lastMovementDirection;
        if (moveDir.magnitude < 0.1f)
            moveDir = currentInputDirection;
        Vector2 opposite = -moveDir.normalized;

        Color baseColor = useTileColorForParticles ? GetTileColorAtFeet() : Random.ColorHSV();
        Color particleColor = new Color(
            baseColor.r * particleDarkenFactor,
            baseColor.g * particleDarkenFactor,
            baseColor.b * particleDarkenFactor,
            1f
        );

        for (int i = 0; i < particlesPerEmit; i++)
        {
            float angle = Random.Range(-particleSpreadAngle, particleSpreadAngle);
            Vector3 randomDir = Quaternion.Euler(0f, 0f, angle) * opposite;
            float speed = particleSpeed * Random.Range(0.8f, 1.2f);
            Vector3 worldPos = transform.TransformPoint(particleFootOffset);

            ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams();
            emitParams.position = worldPos;
            emitParams.velocity = randomDir * speed;
            emitParams.startColor = particleColor;
            emitParams.startSize = particleSize * Random.Range(0.8f, 1.2f);
            emitParams.startLifetime = particleLifetime * Random.Range(0.8f, 1.2f);

            footstepParticleSystem.Emit(emitParams, 1);
        }
    }

    public void SetForcedFacingDirection(Vector2 direction)
    {
        if (direction.magnitude < 0.1f) return;
        facingForced = true;
        forcedFacingDirection = direction.normalized;
        ApplyForcedFacing();
    }

    public void ClearForcedFacing()
    {
        facingForced = false;
        if (!isMoving && lastMovementDirection.magnitude > 0.1f)
        {
            UpdateAnimatorDirection(lastMovementDirection);
            if (spriteRenderer != null)
                spriteRenderer.flipX = lastMovementDirection.x > 0;
        }
    }

    private void ApplyForcedFacing()
    {
        if (!facingForced) return;
        UpdateAnimatorDirection(forcedFacingDirection);
        if (spriteRenderer != null)
            spriteRenderer.flipX = forcedFacingDirection.x > 0;
        lastMovementDirection = forcedFacingDirection;
    }

    public void LockMovement(bool locked)
    {
        if (movementLocked == locked) return;
        movementLocked = locked;
        if (locked)
        {
            rb.linearVelocity = Vector2.zero;
            isMoving = false;
            currentState = CharacterState.Idle;
            if (animator != null)
                animator.SetBool("IsMoving", false);
        }
    }

    private void HandleInput()
    {
        if (movementLocked) return;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        currentInputDirection = new Vector2(moveX, moveY).normalized;

        if (currentInputDirection.magnitude > 0.1f)
        {
            if (!facingForced)
                lastMovementDirection = currentInputDirection;

            isMoving = true;

            if (Input.GetKey(KeyCode.LeftShift))
                currentState = CharacterState.Running;
            else
                currentState = CharacterState.Walking;
        }
        else
        {
            isMoving = false;
            currentState = CharacterState.Idle;
        }

        float currentSpeed = speedUp;

        if (currentState == CharacterState.Running)
            currentSpeed *= runSpeedMultiplier;

        Vector2 movement = currentInputDirection * currentSpeed;

        if (Input.GetKeyDown(dashKey) && !isDashOnCooldown && currentAnimationIndex < 0)
        {
            dashDirection = currentInputDirection;
            StartDash();
        }

        if (currentState != CharacterState.Dashing)
            rb.linearVelocity = movement;
    }

    private void CheckAnimationHotkeys()
    {
        for (int i = 0; i < Mathf.Min(animationHotkeys.Length, customAnimations.Length); i++)
        {
            if (Input.GetKeyDown(animationHotkeys[i]))
            {
                PlayCustomAnimation(i);
                return;
            }
        }

        for (int i = 0; i < customAnimations.Length; i++)
        {
            if (customAnimations[i].hotkey != KeyCode.None &&
                Input.GetKeyDown(customAnimations[i].hotkey))
            {
                PlayCustomAnimation(i);
                return;
            }
        }
    }

    private void CheckWallCollision()
    {
        float positionChange = Vector3.Distance(transform.position, lastPosition);
        bool hasInput = currentInputDirection.magnitude > 0.1f;

        if (hasInput && positionChange < positionChangeThreshold)
        {
            noMovementTime += Time.deltaTime;
            if (noMovementTime >= wallDetectionTime)
                isAgainstWall = true;
        }
        else
        {
            noMovementTime = 0f;
            isAgainstWall = false;
        }

        lastPosition = transform.position;
    }

    private void UpdateAnimationState()
    {
        if (animator == null || currentAnimationIndex >= 0 || currentState == CharacterState.CustomAnimation || facingForced)
            return;

        if (isAgainstWall && currentInputDirection.magnitude > 0.1f)
        {
            UpdateAnimatorDirection(currentInputDirection);
            animator.SetBool("IsMoving", false);
            return;
        }

        if (isMoving && (currentState == CharacterState.Walking || currentState == CharacterState.Running))
        {
            UpdateAnimatorDirection(currentInputDirection);
            animator.SetBool("IsMoving", true);
        }
        else if (currentState == CharacterState.Dashing)
        {
            UpdateAnimatorDirection(dashDirection);
            animator.SetBool("IsMoving", true);
        }
        else
        {
            UpdateAnimatorDirection(lastMovementDirection);
            animator.SetBool("IsMoving", false);
        }
    }

    private void UpdateAnimatorDirection(Vector2 direction)
    {
        if (animator == null) return;
        if (direction.magnitude > 0.1f)
        {
            direction = direction.normalized;
            animator.SetFloat("MoveX", direction.x);
            animator.SetFloat("MoveY", direction.y);
        }
    }

    public void SetLastMovementDirection(Vector2 direction)
    {
        if (direction.magnitude > 0.1f)
        {
            lastMovementDirection = direction.normalized;
            if (!isMoving && !facingForced)
            {
                UpdateAnimatorDirection(lastMovementDirection);
                if (spriteRenderer != null)
                    spriteRenderer.flipX = lastMovementDirection.x > 0;
            }
        }
    }

    public void StopMovement(float duration = 10f)
    {
        if (isMovementStopped) return;

        savedVelocity = rb.linearVelocity;
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;

        movementStopTimer = duration;
        isMovementStopped = true;
        currentState = CharacterState.MovementStopped;

        StopAllCoroutines();

        if (animator != null)
            animator.SetBool("IsMoving", false);

        isAgainstWall = false;
        noMovementTime = 0f;
    }

    public void ResumeMovement()
    {
        if (!isMovementStopped) return;

        rb.isKinematic = false;
        isMovementStopped = false;
        movementStopTimer = 0f;
        currentState = CharacterState.Idle;
        isDashOnCooldown = false;
        isAgainstWall = false;
        noMovementTime = 0f;
    }

    public void ApplySpeedBuff(float amount, float duration)
    {
        speedBuffAmount = amount;
        speedBuffTimer = duration;
    }

    private void FixedUpdate()
    {
        if (currentState == CharacterState.CustomAnimation || currentAnimationIndex >= 0 || isMovementStopped || movementLocked)
            rb.linearVelocity = Vector2.zero;
    }

    private void StartDash()
    {
        currentState = CharacterState.Dashing;
        StartCoroutine(PerformDash());
    }

    private IEnumerator PerformDash()
    {
        isDashOnCooldown = true;
        isAgainstWall = false;
        noMovementTime = 0f;

        lastMovementDirection = dashDirection;
        rb.linearVelocity = dashDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        if (currentState == CharacterState.Dashing)
        {
            currentState = CharacterState.Idle;
            rb.linearVelocity = Vector2.zero;
        }

        yield return new WaitForSeconds(dashCooldown);
        isDashOnCooldown = false;
    }

    private void UpdateAnimationSpeed()
    {
        if (animator == null) return;
        if (currentState == CharacterState.Running && currentAnimationIndex < 0 && !isAgainstWall)
            animator.speed = runAnimationMultiplier;
        else
            animator.speed = 1f;
    }

    public SurfaceType GetCurrentSurfaceType()
    {
        Vector2 rayOrigin = (Vector2)transform.position + groundCheckOffset;
        RaycastHit2D[] hits = Physics2D.RaycastAll(rayOrigin, Vector2.down, groundCheckDistance, groundLayer);

        RaycastHit2D groundHit = default;
        bool found = false;
        foreach (var hit in hits)
        {
            if (hit.collider.gameObject != gameObject && hit.collider.attachedRigidbody != rb)
            {
                groundHit = hit;
                found = true;
                break;
            }
        }

        if (found)
        {
            foreach (var mapping in floorSurfaceMappings)
            {
                if (mapping.targetCollider == groundHit.collider)
                    return mapping.surfaceType;
            }

            Tilemap tilemap = groundHit.collider.GetComponent<Tilemap>();
            if (tilemap != null)
            {
                Vector3Int cell = tilemap.WorldToCell(groundHit.point);
                TileBase tile = tilemap.GetTile(cell);
                if (tile != null)
                {
                    foreach (var mapping in tilemapSurfaceMappings)
                    {
                        if (mapping.tilemap == tilemap)
                            return mapping.GetSurfaceType(tile);
                    }
                }
            }
        }
        return SurfaceType.Default;
    }

    private AudioClip[] GetFootstepClipsForCurrentSurface()
    {
        SurfaceType surface = GetCurrentSurfaceType();

        if (surfaceSounds != null)
        {
            foreach (var set in surfaceSounds)
            {
                if (set.surfaceType == surface && set.clips != null && set.clips.Length > 0)
                    return set.clips;
            }
        }

        return footstepSounds;
    }

    private void PlayFootstepSounds()
    {
        float currentDelay = (currentState == CharacterState.Running) ? footstepDelayRunning : footstepDelay;

        if (Time.time > nextFootstepTime && audioSource != null)
        {
            AudioClip[] clips = GetFootstepClipsForCurrentSurface();
            if (clips != null && clips.Length > 0)
            {
                AudioClip clip = clips[Random.Range(0, clips.Length)];
                audioSource.PlayOneShot(clip);
                nextFootstepTime = Time.time + currentDelay;

                // Синхронизируем частицы со звуком шага
                if (enableFootstepParticles && footstepParticleSystem != null)
                {
                    EmitFootstepParticles();
                }
            }
        }
    }

    public void PlayCustomAnimation(int animationIndex)
    {
        if (movementLocked) return;
        if (animationIndex < 0 || animationIndex >= customAnimations.Length || animator == null)
            return;

        var animation = customAnimations[animationIndex];

        currentAnimationIndex = animationIndex;
        animationTimer = animation.duration;
        isAnimationLooping = animation.loop;
        currentState = CharacterState.CustomAnimation;

        rb.linearVelocity = Vector2.zero;
        isMoving = false;
        isAgainstWall = false;
        noMovementTime = 0f;

        animator.SetBool("IsMoving", false);
        animator.SetTrigger(animation.triggerName);
        animator.speed = 1f;
    }

    public void PlayCustomAnimation(string animationName)
    {
        for (int i = 0; i < customAnimations.Length; i++)
        {
            if (customAnimations[i].name == animationName)
            {
                PlayCustomAnimation(i);
                return;
            }
        }
        Debug.LogWarning($"Анимация с именем '{animationName}' не найдена!");
    }

    public void StopCustomAnimation()
    {
        currentAnimationIndex = -1;
        isAnimationLooping = false;
        currentState = CharacterState.Idle;

        if (animator != null)
        {
            foreach (var anim in customAnimations)
                animator.ResetTrigger(anim.triggerName);
        }
    }

    public bool IsCustomAnimationPlaying() => currentAnimationIndex >= 0;
    public int GetCurrentAnimationIndex() => currentAnimationIndex;
    public string GetCurrentAnimationName() => currentAnimationIndex >= 0 ? customAnimations[currentAnimationIndex].name : "None";

    public void UpSpeed() { Up += 0.3f; }
    public void DownSpeed() { Up -= 0.1f; }

    private IEnumerator RESETSPEED()
    {
        yield return new WaitForSecondsRealtime(3f);
        speed = 3f;
    }

    public void SetDirectionAndStop(Vector2 direction)
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (direction.magnitude > 0.1f)
            lastMovementDirection = direction.normalized;
        else if (lastMovementDirection.magnitude < 0.1f)
            lastMovementDirection = Vector2.down;

        if (animator != null)
        {
            animator.SetFloat("MoveX", lastMovementDirection.x);
            animator.SetFloat("MoveY", lastMovementDirection.y);
            animator.SetBool("IsMoving", false);
        }

        if (spriteRenderer != null)
            spriteRenderer.flipX = lastMovementDirection.x > 0;

        isMoving = false;
        currentState = CharacterState.Idle;
        isAgainstWall = false;
        noMovementTime = 0f;
    }

    public void SetUpgradeSpeedBonus(float bonus)
    {
        upgradeSpeedBonus = bonus;
    }
}