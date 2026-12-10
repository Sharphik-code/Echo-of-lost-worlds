using UnityEngine;

public class SkeletonUpgradeSystem : MonoBehaviour
{
    [Header("Bone Stats")]
    [SerializeField] private float armStrength = 1f;
    [SerializeField] private float legSpeed = 1f;
    [SerializeField] private float skullIntellect = 1f;
    [SerializeField] private float spineBalance = 1f;

    [Header("Penalties")]
    [SerializeField] private float speedPenaltyPerArm = 0.05f;
    [SerializeField] private float balancePenaltyPerLeg = 0.1f;

    private PlayerExperience playerExp;
    private HealthSystem healthSystem;

    private void Awake()
    {
        playerExp = GetComponent<PlayerExperience>();
        healthSystem = GetComponent<HealthSystem>();
    }

    public bool UpgradeArm()
    {
        if (playerExp != null && playerExp.SpendBonePoints(1))
        {
            armStrength += 0.2f;
            legSpeed -= 0.05f;
            UpdateStats();
            return true; // Успешное улучшение
        }
        return false; // Не удалось улучшить
    }

    // Аналогично для ног
    public bool UpgradeLeg()
    {
        if (playerExp != null && playerExp.SpendBonePoints(1))
        {
            legSpeed += 0.15f;
            armStrength -= 0.1f;
            UpdateStats();
            return true;
        }
        return false;
    }

    private void UpdateStats()
    {
        // Применяем статы к игроку
        //healthSystem.SetDamageMultiplier(armStrength);
        //GetComponent<PlayerMovement>().SetSpeedMultiplier(legSpeed);

        // Визуальное обновление скелета (можно через изменение scale костей)
        //Transform leftArm = transform.Find("LeftArm");
        //leftArm.localScale = Vector3.one * (1 + armStrength * 0.1f);
    }
}