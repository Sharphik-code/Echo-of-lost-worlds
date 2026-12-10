using UnityEngine;

public class PlantingSpot : MonoBehaviour
{
    [Header("Plant Settings")]
    public PlantData plantData;

    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;
    public float interactDistance = 1.5f;

    [Header("UI")]
    public GameObject interactHint;

    [Header("Visual")]
    public SpriteRenderer spotRenderer;
    public Color availableColor = Color.green;
    public Color occupiedColor = Color.gray;

    private InventorySystem inventory;
    private Transform playerTransform;
    private bool playerInRange;
    [System.NonSerialized] public bool isOccupied;

    private void Awake()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        inventory = FindObjectOfType<InventorySystem>();

        if (interactHint != null)
            interactHint.SetActive(false);
    }

    private void Update()
    {
        if (isOccupied) return;

        float distance = Vector2.Distance(transform.position, playerTransform.position);
        bool inRange = distance <= interactDistance;
        bool hasSeed = HasRequiredSeed();

        if (inRange != playerInRange)
        {
            playerInRange = inRange;
            UpdateVisuals();
        }

        if (playerInRange && hasSeed && Input.GetKeyDown(interactKey))
        {
            PlantSeed();
        }
    }

    private bool HasRequiredSeed()
    {
        if (plantData == null || plantData.requiredSeedItem == null || inventory == null)
            return false;
        GameObject selected = inventory.GetItemInSlot(inventory.selectedSlot);
        return selected != null && selected.name == plantData.requiredSeedItem.name;
    }

    private void UpdateVisuals()
    {
        if (interactHint != null)
            interactHint.SetActive(playerInRange && HasRequiredSeed());
    }

    private void PlantSeed()
    {
        if (plantData == null || plantData.plantPrefab == null) return;

        inventory.RemoveSelectedItem();

        GameObject plant = Instantiate(plantData.plantPrefab, transform.position, Quaternion.identity);
        GrowingPlant growing = plant.GetComponent<GrowingPlant>();
        if (growing != null)
            growing.Initialize(plantData);

        isOccupied = true;

        if (interactHint != null)
            interactHint.SetActive(false);

        if (spotRenderer != null)
            spotRenderer.gameObject.SetActive(false);
    }
}
