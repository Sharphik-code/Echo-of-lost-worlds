using UnityEngine;

public class ResourceNode : MonoBehaviour
{
    public string resourceType;  // "Wood", "Stone", "IronOre", "Fiber"
    public int hitsRequired = 3;
    public GameObject lootPrefab;
    public int lootAmount = 2;
    public HealthBar healthBarPrefab;

    private int currentHits;
    private HealthBar healthBar;

    void Start()
    {
        if (lootPrefab != null && lootPrefab.GetComponent<ResourceNode>() != null)
        {
            Debug.LogError("Лут не может быть ресурсом! Назначьте простой префаб без ResourceNode");
            lootPrefab = null;
        }

        if (healthBarPrefab != null)
        {
            //healthBar = Instantiate(healthBarPrefab, transform.position + Vector3.up, Quaternion.identity);
            healthBar.SetMaxHealth(hitsRequired);
            healthBar.SetHealth(hitsRequired);
        }
    }

    public void Mine()
    {
        currentHits++;
        if (healthBar != null)
            healthBar.SetHealth(hitsRequired - currentHits);

        if (currentHits >= hitsRequired)
        {
            // Выпадение лута (исправленная строка)
            for (int i = 0; i < lootAmount; i++)
            {
                Vector3 randomOffset = (Vector3)Random.insideUnitCircle; // Явное приведение к Vector3
                Instantiate(lootPrefab, transform.position + randomOffset, Quaternion.identity);
            }

            // Уничтожение ресурса
            if (healthBar != null) Destroy(healthBar.gameObject);
            Destroy(gameObject);
        }
    }
}