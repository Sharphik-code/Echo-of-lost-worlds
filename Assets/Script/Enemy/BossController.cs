using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossController : MonoBehaviour
{
    [System.Serializable]
    public class BossMode
    {
        public string modeName;
        public float duration;
        public float cooldownAfter;
        public AnimationTrigger animationTrigger;
        public bool spawnBullets;
        public float bulletInterval;
    }

    public enum AnimationTrigger
    {
        None,
        Mode1,
        Mode2,
        Mode3
    }

    [Header("Mode Settings")]
    public List<BossMode> modes = new List<BossMode>()
    {
        new BossMode() 
        {
            modeName = "Bullet Storm",
            duration = 10f,
            cooldownAfter = 3f,
            animationTrigger = AnimationTrigger.Mode1,
            spawnBullets = true,
            bulletInterval = 0.5f
        },
        new BossMode() // ����� � ��������� 1
        {
            modeName = "Power Strike",
            duration = 5f,
            cooldownAfter = 2f,
            animationTrigger = AnimationTrigger.Mode2,
            spawnBullets = false
        },
        new BossMode() // ����� � ��������� 2
        {
            modeName = "AOE Attack",
            duration = 7f,
            cooldownAfter = 4f,
            animationTrigger = AnimationTrigger.Mode3,
            spawnBullets = false
        }
    };

    [Header("References")]
    public GameObject homingBulletPrefab;
    public Animator bossAnimator;

    private BossMode currentMode;
    private float modeTimer;
    private float bulletTimer;
    private List<BossMode> availableModes = new List<BossMode>();
    private bool isFightActive = false;
    private Coroutine behaviorCoroutine;

    public Animator CamAnim;

    // ��������� ����� ��� ������ ���
    public void StartBossFight()
    {
        if (!isFightActive)
        {
            isFightActive = true;
            availableModes = new List<BossMode>(modes);
            behaviorCoroutine = StartCoroutine(BossBehavior());
            Debug.Log("Boss fight started!");
            CamAnim.enabled = true;
        }
    }

    // ��������� ����� ��� ��������� ���
    public void StopBossFight()
    {
        if (isFightActive)
        {
            isFightActive = false;
            if (behaviorCoroutine != null)
            {
                StopCoroutine(behaviorCoroutine);
            }
            Debug.Log("Boss fight stopped!");
            CamAnim.enabled = false;
        }
    }

    private IEnumerator BossBehavior()
    {
        while (isFightActive)
        {
            // �������� ��������� ����� �� ���������
            if (availableModes.Count == 0)
                availableModes = new List<BossMode>(modes);

            int randomIndex = Random.Range(0, availableModes.Count);
            currentMode = availableModes[randomIndex];
            availableModes.RemoveAt(randomIndex);

            // ��������� �����
            Debug.Log("Starting mode: " + currentMode.modeName);
            StartMode(currentMode);

            // �������� � ������
            modeTimer = 0f;
            bulletTimer = 0f;

            while (modeTimer < currentMode.duration && isFightActive)
            {
                modeTimer += Time.deltaTime;

                if (currentMode.spawnBullets)
                {
                    bulletTimer += Time.deltaTime;
                    if (bulletTimer >= currentMode.bulletInterval)
                    {
                        bulletTimer = 0f;
                        SpawnBullet();
                    }
                }

                yield return null;
            }

            // Cooldown ����� ������ (���� ��� ��� �������)
            if (isFightActive)
            {
                Debug.Log($"Cooldown after {currentMode.modeName}: {currentMode.cooldownAfter}s");
                yield return new WaitForSeconds(currentMode.cooldownAfter);
            }
        }
    }

    private void StartMode(BossMode mode)
    {
        // ���������� ��������
        switch (mode.animationTrigger)
        {
            case AnimationTrigger.Mode1:
                bossAnimator.SetTrigger("Mode1");
                break;
            case AnimationTrigger.Mode2:
                bossAnimator.SetTrigger("Mode2");
                break;
            case AnimationTrigger.Mode3:
                bossAnimator.SetTrigger("Mode3");
                break;
        }
    }

    private void SpawnBullet()
    {
        if (homingBulletPrefab != null)
        {
            Instantiate(homingBulletPrefab, transform.position, Quaternion.identity);
        }
    }

    // ����� ��� ��������� �����
    public void DefeatBoss()
    {
        StopBossFight();
        bossAnimator.SetTrigger("Defeat");
        Destroy(gameObject, 3f); // ���������� ������ ����� 3 �������
        Debug.Log("Boss defeated!");
    }
}