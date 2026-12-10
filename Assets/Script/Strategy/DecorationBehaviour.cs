using UnityEngine;
using System.Collections.Generic;

public class DecorationBehaviour : MonoBehaviour
{
    public enum DecorationType
    {
        Statue,
        Fountain,
        Tree,
        Bush,
        LampPost,
        Bench,
        Monument,
        Garden,
        Other
    }

    [Header("��������� ���������")]
    public string decorationName = "���������";
    public DecorationType decorationType = DecorationType.Other;

    [Header("�����������")]
    public List<LanguageTextPair> localizedName = new List<LanguageTextPair>();
    public bool canBeWalkedThrough = true;
    public bool isBuilt = true; // ��������� ������ ���������
    public float happinessBonus = 5f; // ������� �� �������
    public float happinessRadius = 10f; // ������ �������

    [Header("���������� �������")]
    public GameObject visualEffect;
    public ParticleSystem particles;

    [Header("��������")]
    public bool hasAnimation = false;
    public Animator animator;

    private ResourceManagerStrat resourceManager;
    private float happinessTimer = 0f;

    public string GetLocalizedName()
    {
        if (localizedName == null || localizedName.Count == 0)
            return decorationName;

        string currentLang = LanguageManager.CurrentLanguage;

        foreach (var pair in localizedName)
        {
            if (pair.languageCode == currentLang && !string.IsNullOrEmpty(pair.text))
                return pair.text;
        }

        bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");
        if (isDefault)
            return decorationName;
        else
            return decorationName;
    }

    public static string GetLocalizedDecorationType(DecorationType type)
    {
        string currentLang = LanguageManager.CurrentLanguage;
        bool isDefault = (currentLang == LanguageManager.DefaultLanguage) || (currentLang == "ru");

        string key = type switch
        {
            DecorationType.Statue => "decoration_statue",
            DecorationType.Fountain => "decoration_fountain",
            DecorationType.Tree => "decoration_tree",
            DecorationType.Bush => "decoration_bush",
            DecorationType.LampPost => "decoration_lamppost",
            DecorationType.Bench => "decoration_bench",
            DecorationType.Monument => "decoration_monument",
            DecorationType.Garden => "decoration_garden",
            _ => "decoration_other"
        };

        if (isDefault)
        {
            return key switch
            {
                "decoration_statue" => "Статуя",
                "decoration_fountain" => "Фонтан",
                "decoration_tree" => "Дерево",
                "decoration_bush" => "Куст",
                "decoration_lamppost" => "Фонарь",
                "decoration_bench" => "Скамейка",
                "decoration_monument" => "Памятник",
                "decoration_garden" => "Сад",
                _ => "Другое"
            };
        }

        return key;
    }

    void Start()
    {
        if (visualEffect != null)
            visualEffect.SetActive(true);

        if (particles != null)
            particles.Play();

        if (hasAnimation && animator != null)
            animator.enabled = true;

        resourceManager = ResourceManagerStrat.Instance;
        happinessTimer = 10f; // ��������� ������� ������ 10 ������

        Debug.Log($"��������� '{decorationName}' �������, ����� � �������: +{happinessBonus}%");
    }

    void Update()
    {
        if (happinessBonus > 0 && resourceManager != null)
        {
            happinessTimer -= Time.deltaTime;

            if (happinessTimer <= 0)
            {
                AffectHappiness();
                happinessTimer = 10f;
            }
        }
    }

    void AffectHappiness()
    {
        if (resourceManager != null)
        {
            // ����������� ������� � ����������� �� ���������
            resourceManager.ModifyResource(ResourceType.Satisfaction, happinessBonus * 0.1f);
        }
    }

    void OnDestroy()
    {
        if (particles != null)
        {
            particles.transform.parent = null;
            particles.Stop();
            Destroy(particles.gameObject, 2f);
        }

        Debug.Log($"��������� '{decorationName}' ����������");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireCube(transform.position + Vector3.up, Vector3.one);

        if (happinessBonus > 0)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, happinessRadius);
        }
    }
}