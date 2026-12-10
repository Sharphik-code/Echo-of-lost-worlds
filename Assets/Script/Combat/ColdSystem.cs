using UnityEngine;
using UnityEngine.UI;

public class ColdSystem : MonoBehaviour
{
    [Header("Cold Settings")]
    public Slider coldSlider;
    public float coldDecreaseRate = 0.1f;
    public float coldRestoreAmount = 30f;
    public float passiveWarmRate = 5f;
    public float maxColdValue = 100f;
    public float minColdValue = 0f;
    public float interactionRange = 1.5f;

    [Header("UI Settings")]
    public GameObject interactPrompt;

    [Header("Damage Settings")]
    public float healthDecreaseRate = 5f;
    public float damageInterval = 1f;

    [Header("Warm-up Cooldown")]
    public float warmUpCooldown = 2f;

    private float currentColdValue;
    private float nextDamageTime;
    private float nextWarmUpTime;
    private float nextCampfireRefresh;
    private HealthSystem healthSystem;
    private GameObject[] campfires;
    private bool isNearCampfire = false;

    void Start()
    {
        currentColdValue = maxColdValue;

        if (coldSlider != null)
        {
            coldSlider.maxValue = maxColdValue;
            coldSlider.minValue = minColdValue;
            coldSlider.value = currentColdValue;
        }

        RefreshCampfireList();
        healthSystem = GetComponent<HealthSystem>();

        if (healthSystem == null)
        {
            Debug.LogError("HealthSystem component not found on the player!");
        }

        if (interactPrompt != null)
        {
            interactPrompt.SetActive(false);
        }
    }

    void Update()
    {
        RefreshCampfireListPeriodically();

        bool wasNearCampfire = isNearCampfire;
        isNearCampfire = CheckCampfireProximity();

        if (isNearCampfire != wasNearCampfire)
        {
            UpdateInteractPrompt(isNearCampfire);
        }

        if (isNearCampfire)
        {
            currentColdValue += passiveWarmRate * Time.deltaTime;
        }
        else
        {
            currentColdValue -= coldDecreaseRate * Time.deltaTime;
        }

        if (isNearCampfire && Input.GetKeyDown(KeyCode.E) && Time.time >= nextWarmUpTime)
        {
            currentColdValue += coldRestoreAmount;
            nextWarmUpTime = Time.time + warmUpCooldown;
        }

        if (currentColdValue <= minColdValue && healthSystem != null)
        {
            if (Time.time >= nextDamageTime)
            {
                healthSystem.TakeDamage(healthDecreaseRate * damageInterval);
                nextDamageTime = Time.time + damageInterval;
            }
        }

        currentColdValue = Mathf.Clamp(currentColdValue, minColdValue, maxColdValue);

        if (coldSlider != null)
        {
            coldSlider.value = currentColdValue;
        }
    }

    private void RefreshCampfireListPeriodically()
    {
        if (Time.time < nextCampfireRefresh) return;
        nextCampfireRefresh = Time.time + 3f;
        RefreshCampfireList();
    }

    private void RefreshCampfireList()
    {
        campfires = GameObject.FindGameObjectsWithTag("Campfire");
    }

    private bool CheckCampfireProximity()
    {
        if (campfires == null || campfires.Length == 0) return false;

        foreach (var campfire in campfires)
        {
            if (campfire != null)
            {
                float distance = Vector3.Distance(transform.position, campfire.transform.position);
                if (distance <= interactionRange)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void UpdateInteractPrompt(bool show)
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(show);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}