using UnityEngine;
using System.Collections;

public class HealerEnemy : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float followSpeed = 2f;
    [SerializeField] private float fleeDistance = 5f;
    [SerializeField] private float minFollowDistance = 3f;
    [SerializeField] private float healingRange = 4f;

    [Header("Healing Settings")]
    [SerializeField] private float healingAmount = 10f;
    [SerializeField] private float healingInterval = 2f;

    [Header("Visual Effects")]
    [SerializeField] private Color healingBeamColor = new Color(0, 1, 0.5f, 0.7f);
    [SerializeField] private float beamWidth = 0.2f;
    [SerializeField] private float beamDuration = 0.7f;
    [SerializeField] private Material beamMaterial;
    [SerializeField] private Vector3 beamHeightOffset = new Vector3(0, 0.5f, 0);

    private GameObject player;
    private float lastHealTime;
    private Vector3 randomDirection;
    private float directionChangeTime;
    private float nextDirectionChange;
    private LineRenderer lineRenderer;

    private Animator animator;

    [Header("Layer Settings")]
    [SerializeField] private string beamLayerName = "Default";
    private int beamLayer;

    private void Awake()
    {
        // Получаем номер слоя при инициализации
        beamLayer = LayerMask.NameToLayer(beamLayerName);
        if (beamLayer == -1)
        {
            Debug.LogWarning($"Layer '{beamLayerName}' not found! Using default layer.");
            beamLayer = 0;
        }

        InitializeBeamRenderer();
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Player not found! Add GameObject with 'Player' tag.");
            enabled = false;
            return;
        }

        lastHealTime = Time.time;
        CalculateNewRandomDirection();
    }

    private void InitializeBeamRenderer()
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();

        // Устанавливаем слой для LineRenderer
        lineRenderer.gameObject.layer = beamLayer;

        // Дополнительные настройки для лучшей видимости
        lineRenderer.allowOcclusionWhenDynamic = false;
        lineRenderer.receiveShadows = false;
        lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        // Настройка формы
        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;

        // Настройка внешнего вида
        lineRenderer.startWidth = beamWidth;
        lineRenderer.endWidth = beamWidth;
        lineRenderer.startColor = healingBeamColor;
        lineRenderer.endColor = healingBeamColor;

        // Назначение материала
        if (beamMaterial != null)
        {
            lineRenderer.material = beamMaterial;
        }
        else
        {
            lineRenderer.material = new Material(Shader.Find("Legacy Shaders/Particles/Alpha Blended Premultiply"));
            lineRenderer.material.color = healingBeamColor;
            Debug.LogWarning("No beam material assigned. Using default material.", this);
        }

        lineRenderer.enabled = false;
    }


    private void Update()
    {
        if (player == null) return;

        HandleMovement();

        if (Time.time - lastHealTime >= healingInterval)
        {
            HealAllies();
            lastHealTime = Time.time;
        }
    }

    private void HandleMovement()
    {
        Vector3 fleeDirection = transform.position - player.transform.position;
        float distanceToPlayer = fleeDirection.magnitude;

        if (distanceToPlayer < fleeDistance)
        {
            fleeDirection.Normalize();
            transform.position += fleeDirection * followSpeed * Time.deltaTime;
        }
        else
        {
            FollowAllies();
        }
    }

    private void FollowAllies()
    {
        GameObject[] allies = GameObject.FindGameObjectsWithTag("HI");
        GameObject closestAlly = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject ally in allies)
        {
            if (ally == gameObject) continue;

            float distance = Vector3.Distance(transform.position, ally.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestAlly = ally;
            }
        }

        if (closestAlly != null && closestDistance > minFollowDistance)
        {
            Vector3 direction = (closestAlly.transform.position - transform.position).normalized;
            transform.position += direction * followSpeed * Time.deltaTime;
        }
        else
        {
            WanderRandomly();
        }
    }

    private void WanderRandomly()
    {
        if (Time.time > directionChangeTime)
        {
            CalculateNewRandomDirection();
            directionChangeTime = Time.time + nextDirectionChange;
        }

        transform.position += randomDirection * followSpeed * 0.5f * Time.deltaTime;
    }

    private void CalculateNewRandomDirection()
    {
        randomDirection = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
        nextDirectionChange = Random.Range(2f, 5f);
    }

    private void HealAllies()
    {
        animator.SetTrigger("Attack");
        GameObject[] allies = GameObject.FindGameObjectsWithTag("HI");
        bool hasHealed = false;

        foreach (GameObject ally in allies)
        {
            if (ally == gameObject) continue;

            float distance = Vector3.Distance(transform.position, ally.transform.position);
            if (distance <= healingRange)
            {
                NPCHealthDisplay healthScript = ally.GetComponent<NPCHealthDisplay>();
                if (healthScript != null)
                {
                    healthScript.TakeDamage(-healingAmount);
                    StartCoroutine(ShowHealingBeam(ally.transform));
                    hasHealed = true;
                }
            }
        }

        if (!hasHealed && lineRenderer.enabled)
        {
            lineRenderer.enabled = false;
        }
    }

    private IEnumerator ShowHealingBeam(Transform target)
    {
        if (lineRenderer == null || target == null) yield break;

        lineRenderer.enabled = true;
        float startTime = Time.time;

        while (Time.time - startTime < beamDuration)
        {
            if (target == null || lineRenderer == null) yield break;

            lineRenderer.SetPosition(0, transform.position + beamHeightOffset);
            lineRenderer.SetPosition(1, target.position + beamHeightOffset);
            yield return null;
        }

        lineRenderer.enabled = false;
    }
}