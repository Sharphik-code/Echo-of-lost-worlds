using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class AnimatedGradientText : BaseMeshEffect
{
    [SerializeField] private Color[] gradientColors = new Color[] { Color.red, Color.blue, Color.green };
    [SerializeField] private float speed = 1f;
    [SerializeField] private GradientMode gradientMode = GradientMode.Horizontal;
    
    public enum GradientMode { Horizontal, Vertical, Radial }
    
    private float offset = 0f;
    
    protected override void Start()
    {
        base.Start();
        if (graphic != null)
            graphic.SetVerticesDirty();
    }
    
    void Update()
    {
        if (gradientColors == null || gradientColors.Length < 2)
            return;
            
        offset += Time.deltaTime * speed;
        if (graphic != null)
            graphic.SetVerticesDirty();
    }
    
    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || gradientColors == null || gradientColors.Length < 2)
            return;

        List<UIVertex> vertices = new List<UIVertex>();
        vh.GetUIVertexStream(vertices);

        if (vertices.Count == 0) return;

        // Находим границы текста
        float minX = float.MaxValue, minY = float.MaxValue;
        float maxX = float.MinValue, maxY = float.MinValue;
        
        for (int i = 0; i < vertices.Count; i++)
        {
            Vector3 position = vertices[i].position;
            if (position.x < minX) minX = position.x;
            if (position.y < minY) minY = position.y;
            if (position.x > maxX) maxX = position.x;
            if (position.y > maxY) maxY = position.y;
        }

        // Применяем градиент
        for (int i = 0; i < vertices.Count; i++)
        {
            UIVertex vertex = vertices[i];
            
            float t = GetGradientValue(vertex.position, minX, maxX, minY, maxY);
            t = Mathf.Repeat(t + offset, 1f);
            
            Color gradientColor = EvaluateGradient(t);
            vertex.color = new Color(
                gradientColor.r, 
                gradientColor.g, 
                gradientColor.b, 
                vertex.color.a
            );
            
            vertices[i] = vertex;
        }

        vh.Clear();
        vh.AddUIVertexTriangleStream(vertices);
    }
    
    private float GetGradientValue(Vector3 position, float minX, float maxX, float minY, float maxY)
    {
        float width = maxX - minX;
        float height = maxY - minY;
        
        if (width <= 0.001f || height <= 0.001f)
            return 0f;

        switch (gradientMode)
        {
            case GradientMode.Horizontal:
                return Mathf.InverseLerp(minX, maxX, position.x);
                
            case GradientMode.Vertical:
                return Mathf.InverseLerp(minY, maxY, position.y);
                
            case GradientMode.Radial:
                Vector2 center = new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
                Vector2 dir = new Vector2(position.x - center.x, position.y - center.y);
                float maxDistance = new Vector2(width * 0.5f, height * 0.5f).magnitude;
                float distance = dir.magnitude / maxDistance;
                return Mathf.Clamp01(distance);
                
            default:
                return 0f;
        }
    }
    
    private Color EvaluateGradient(float t)
    {
        if (gradientColors.Length == 1) 
            return gradientColors[0];
        
        t = Mathf.Clamp01(t) * (gradientColors.Length - 1);
        int index = Mathf.FloorToInt(t);
        float localT = t - index;
        
        if (index >= gradientColors.Length - 1)
            return gradientColors[gradientColors.Length - 1];
            
        return Color.Lerp(gradientColors[index], gradientColors[index + 1], localT);
    }
    
    // Этот метод требуется для BaseMeshEffect в новых версиях Unity
    #if UNITY_2022_1_OR_NEWER
    public override void ModifyMesh(Mesh mesh)
    {
        // Оставляем пустым, используем ModifyMesh с VertexHelper
    }
    #endif
}