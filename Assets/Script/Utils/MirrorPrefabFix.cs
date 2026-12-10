using UnityEngine;

public class MirrorPrefabFix : MonoBehaviour
{
    private Transform parentTransform;
    private Vector3 lastParentScale;
    
    void Start()
    {
        // Получаем родительский объект
        parentTransform = transform.parent;
        
        if (parentTransform != null)
        {
            lastParentScale = parentTransform.localScale;
            UpdateMirroring();
        }
    }
    
    void Update()
    {
        if (parentTransform != null)
        {
            // Проверяем, изменился ли масштаб родителя
            if (parentTransform.localScale != lastParentScale)
            {
                UpdateMirroring();
                lastParentScale = parentTransform.localScale;
            }
        }
    }
    
    void UpdateMirroring()
    {
        
    }
}