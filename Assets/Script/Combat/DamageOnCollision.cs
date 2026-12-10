using UnityEngine;

public class DamageOnCollision : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private bool destroyOnHit = false;
    [SerializeField] private bool useTrigger = true;

    [Header("Damage Control")]
    [SerializeField] private bool canDealDamage = true;
    [SerializeField] private bool autoFindHealthSystem = false;
    [SerializeField] private bool searchWholeScene = false; // ����: ������ �� ���� �����, ���� �� ������ �� �������

    [Header("Optional")]
    [SerializeField] private HealthSystem hs; // ������ ����������

    // ������������ HealthSystem ��� ������ �� ����� (����� �� ������ ������ ���)
    private HealthSystem cachedSceneHealthSystem;
    private bool sceneSearchPerformed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!useTrigger) return;
        HandleCollision(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (useTrigger) return;
        HandleCollision(collision.gameObject);
    }

    private void HandleCollision(GameObject other)
    {
        if (!canDealDamage) return;

        if (other.CompareTag("Player"))
        {
            Debug.Log("����");

            HealthSystem health = null;

            if (autoFindHealthSystem)
            {
                // 1. ���� �� ����� ������� ��� ��������
                health = other.GetComponent<HealthSystem>();
                if (health == null)
                    health = other.GetComponentInParent<HealthSystem>();

                // 2. ���� �� ����� � ������� ����� �� ���� �����
                if (health == null && searchWholeScene)
                {
                    health = FindHealthSystemInScene();
                    if (health != null)
                        Debug.Log($"HealthSystem ������ �� ������� '{health.gameObject.name}' ����� ����� �� �����.");
                }

                if (health == null)
                {
                    Debug.LogWarning($"HealthSystem �� ������ �� �� {other.name}, �� �� ���������, �� �� ���� �����!", other);
                    return;
                }
            }
            else
            {
                // ������ �����
                health = other.GetComponent<HealthSystem>();
                if (health == null && hs != null)
                    health = hs;

                if (health == null && searchWholeScene) // ���� � ������ ������ ����� ��������� ����� �� �����
                    health = FindHealthSystemInScene();

                if (health == null)
                {
                    Debug.LogWarning($"HealthSystem �� ������!", other);
                    return;
                }
            }

            health.TakeDamage(damageAmount, gameObject);
            if (destroyOnHit)
                Destroy(gameObject);
        }
    }

    // ����� HealthSystem �� ���� �������� ����� (�������� ���������)
    private HealthSystem FindHealthSystemInScene()
    {
        if (cachedSceneHealthSystem != null && cachedSceneHealthSystem.gameObject != null)
            return cachedSceneHealthSystem;

        if (!sceneSearchPerformed)
        {
            // ���������� FindFirstObjectByType ��� Unity 2022.1+ (��� FindObjectOfType ��� ������ ������)
            cachedSceneHealthSystem = FindFirstObjectByType<HealthSystem>();
            // ��� ������ ������: cachedSceneHealthSystem = FindObjectOfType<HealthSystem>();
            sceneSearchPerformed = true;
        }
        return cachedSceneHealthSystem;
    }

    // �������� ��� (���� HealthSystem ����������� ������������)
    public void ResetSceneSearchCache()
    {
        cachedSceneHealthSystem = null;
        sceneSearchPerformed = false;
    }

    public void SetCanDealDamage(bool state) => canDealDamage = state;
    public void EnableDamage() => canDealDamage = true;
    public void DisableDamage() => canDealDamage = false;
}