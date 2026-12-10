using UnityEngine;

public class Tool : MonoBehaviour
{
    public string toolType;  // "Axe", "Pickaxe"
    public string[] effectiveAgainst;  // ����� ������� ����� ��������
    public int maxDurability = 30;
    private int currentDurability;

    void Start()
    {
        currentDurability = maxDurability;
    }

    public bool CanMine(string resourceType)
    {
        foreach (string type in effectiveAgainst)
        {
            if (type == resourceType) return true;
        }
        return false;
    }

    public void Use()
    {
        currentDurability--;
        if (currentDurability <= 0)
        {
            Debug.Log($"���������� {toolType} ��������!");
            Destroy(gameObject);
        }
    }
           
}