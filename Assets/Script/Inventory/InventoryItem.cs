using UnityEngine;

public abstract class InventoryItem : ScriptableObject
{
    [Header("Basic Info")]
    public string itemName;
    public Sprite icon;
    public ItemType itemType;
    [TextArea] public string description;

    public abstract void Use(HealthSystem healthSystem, UndertaleStyleSwordAttack attackSystem);
}