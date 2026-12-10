using UnityEngine;

public class RoadModelTester : MonoBehaviour
{
    [Header("Тестовые модели")]
    public GameObject straightModel;
    public GameObject cornerModel;
    public GameObject tIntersectionModel;

    [Header("Настройки")]
    public float spacing = 5f;

    void Start()
    {
        TestModels();
    }

    void TestModels()
    {
        Vector3 startPos = transform.position;

        // Тест прямой дороги
        if (straightModel != null)
        {
            GameObject straight = Instantiate(straightModel, startPos, Quaternion.identity);
            straight.name = "Тест: Прямая дорога (Север-Юг)";

            // Добавляем стрелки для визуализации ориентации
            AddDirectionArrows(straight, Color.red, Color.blue);
        }

        // Тест угловой дороги
        if (cornerModel != null)
        {
            Vector3 cornerPos = startPos + Vector3.right * spacing;
            GameObject corner = Instantiate(cornerModel, cornerPos, Quaternion.identity);
            corner.name = "Тест: Угол (Север-Восток)";

            AddDirectionArrows(corner, Color.red, Color.blue);
        }

        // Тест Т-перекрестка
        if (tIntersectionModel != null)
        {
            Vector3 tPos = startPos + Vector3.right * spacing * 2;
            GameObject tIntersection = Instantiate(tIntersectionModel, tPos, Quaternion.identity);
            tIntersection.name = "Тест: Т-перекресток (Север-Восток-Юг)";

            AddDirectionArrows(tIntersection, Color.red, Color.green, Color.blue);
        }

        Debug.Log("Тестовые модели созданы. Проверьте ориентацию в сцене.");
    }

    void AddDirectionArrows(GameObject parent, Color northColor, Color eastColor, Color southColor = default, Color westColor = default)
    {
        if (southColor == default) southColor = Color.green;
        if (westColor == default) westColor = Color.yellow;

        CreateArrow(parent.transform, Vector3.forward, northColor, "Север");
        CreateArrow(parent.transform, Vector3.right, eastColor, "Восток");
        CreateArrow(parent.transform, Vector3.back, southColor, "Юг");
        CreateArrow(parent.transform, Vector3.left, westColor, "Запад");
    }

    void CreateArrow(Transform parent, Vector3 direction, Color color, string label)
    {
        GameObject arrow = GameObject.CreatePrimitive(PrimitiveType.Cube);
        arrow.transform.SetParent(parent);
        arrow.transform.localPosition = direction * 2f;
        arrow.transform.localScale = new Vector3(0.2f, 0.2f, 1f);
        arrow.transform.localRotation = Quaternion.LookRotation(direction);

        Renderer renderer = arrow.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = color;

        arrow.name = label;
    }
}