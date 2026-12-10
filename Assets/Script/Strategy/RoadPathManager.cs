using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class RoadPathManager : MonoBehaviour
{
    public static RoadPathManager Instance;

    [Header("Настройки пути")]
    public float nodeSpacing = 2f;
    public float connectionDistance = 15f;

    [Header("Визуализация")]
    public bool showNetwork = true;
    public bool showNodes = false;

    private Dictionary<Vector2Int, ZoneBehaviour> roadGrid = new Dictionary<Vector2Int, ZoneBehaviour>();
    private Dictionary<ZoneBehaviour, List<RoadNode>> roadNodes = new Dictionary<ZoneBehaviour, List<RoadNode>>();
    private List<RoadNode> allNodes = new List<RoadNode>();
    private BuildingSystem buildingSystem;

    [System.Serializable]
    public class RoadNode
    {
        public Vector3 position;
        public ZoneBehaviour road;
        public List<RoadNode> connections = new List<RoadNode>();
        public float gCost;
        public float hCost;
        public float fCost => gCost + hCost;
        public RoadNode parent;

        public RoadNode(Vector3 pos, ZoneBehaviour roadRef)
        {
            position = pos;
            road = roadRef;
            position.y = 0.1f; // Немного выше земли
        }
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        buildingSystem = FindObjectOfType<BuildingSystem>();
    }

    void Start()
    {
        // Собираем все существующие дороги
        RefreshRoadNetwork();
    }

    public void RefreshRoadNetwork()
    {
        roadGrid.Clear();
        roadNodes.Clear();
        allNodes.Clear();

        // Находим все дороги
        ZoneBehaviour[] allZones = FindObjectsOfType<ZoneBehaviour>();
        foreach (ZoneBehaviour zone in allZones)
        {
            if (zone.zoneType == ZoneBehaviour.BuildingType.Road)
            {
                Vector3 worldPos = zone.transform.position;
                Vector2Int gridPos = new Vector2Int(
                    Mathf.FloorToInt(worldPos.x / buildingSystem.gridSize),
                    Mathf.FloorToInt(worldPos.z / buildingSystem.gridSize)
                );

                if (!roadGrid.ContainsKey(gridPos))
                {
                    roadGrid.Add(gridPos, zone);
                    GenerateNodesForRoad(zone, gridPos);
                }
            }
        }

        UpdateAllConnections();
        Debug.Log($"Дорожная сеть обновлена: {roadGrid.Count} дорог, {allNodes.Count} узлов");
    }

    public void RegisterRoad(ZoneBehaviour road, Vector2Int gridPos)
    {
        if (!roadGrid.ContainsKey(gridPos))
        {
            roadGrid.Add(gridPos, road);
            GenerateNodesForRoad(road, gridPos);
        }
        else
        {
            roadGrid[gridPos] = road;
        }

        UpdateAllConnections();
    }

    public void UnregisterRoad(Vector2Int gridPos)
    {
        if (roadGrid.ContainsKey(gridPos))
        {
            ZoneBehaviour road = roadGrid[gridPos];

            // Удаляем ноды этой дороги
            if (roadNodes.ContainsKey(road))
            {
                foreach (RoadNode node in roadNodes[road])
                {
                    allNodes.Remove(node);
                }
                roadNodes.Remove(road);
            }

            roadGrid.Remove(gridPos);
            UpdateAllConnections();
        }
    }

    void GenerateNodesForRoad(ZoneBehaviour road, Vector2Int gridPos)
    {
        List<RoadNode> nodes = new List<RoadNode>();

        // Центральная нода
        RoadNode centerNode = new RoadNode(road.transform.position, road);
        nodes.Add(centerNode);
        allNodes.Add(centerNode);

        // Ноды в точках соединений
        for (int i = 0; i < 4; i++)
        {
            if (road.HasRoadConnection((ZoneBehaviour.Direction)i))
            {
                Vector3 connectionPoint = road.GetRoadConnectionPoint((ZoneBehaviour.Direction)i);
                RoadNode connectionNode = new RoadNode(connectionPoint, road);
                nodes.Add(connectionNode);
                allNodes.Add(connectionNode);
            }
        }

        // Соединяем ноды внутри одной дороги
        for (int i = 0; i < nodes.Count; i++)
        {
            for (int j = i + 1; j < nodes.Count; j++)
            {
                if (Vector3.Distance(nodes[i].position, nodes[j].position) < connectionDistance)
                {
                    ConnectNodes(nodes[i], nodes[j]);
                }
            }
        }

        roadNodes[road] = nodes;
    }

    void ConnectNodes(RoadNode nodeA, RoadNode nodeB)
    {
        if (!nodeA.connections.Contains(nodeB))
            nodeA.connections.Add(nodeB);

        if (!nodeB.connections.Contains(nodeA))
            nodeB.connections.Add(nodeA);
    }

    public void UpdateRoadConnections(ZoneBehaviour road, Vector2Int gridPos)
    {
        if (!roadNodes.ContainsKey(road)) return;

        // Удаляем старые соединения с другими дорогами
        foreach (RoadNode node in roadNodes[road])
        {
            node.connections.RemoveAll(n => n.road != road);
        }

        // Ищем соседние дороги и создаем соединения
        Vector2Int[] neighborOffsets = {
            new Vector2Int(0, 1),   // Север
            new Vector2Int(1, 0),   // Восток
            new Vector2Int(0, -1),  // Юг
            new Vector2Int(-1, 0)   // Запад
        };

        for (int i = 0; i < 4; i++)
        {
            if (road.HasRoadConnection((ZoneBehaviour.Direction)i))
            {
                Vector2Int neighborPos = gridPos + neighborOffsets[i];
                if (roadGrid.TryGetValue(neighborPos, out ZoneBehaviour neighborRoad))
                {
                    ConnectRoads(road, neighborRoad, (ZoneBehaviour.Direction)i);
                }
            }
        }
    }

    void ConnectRoads(ZoneBehaviour roadA, ZoneBehaviour roadB, ZoneBehaviour.Direction directionFromA)
    {
        if (!roadNodes.ContainsKey(roadA) || !roadNodes.ContainsKey(roadB)) return;

        // Находим ближайшие ноды на границе соединения
        RoadNode nodeA = FindClosestNodeToConnection(roadA, directionFromA);
        RoadNode nodeB = FindClosestNodeToConnection(roadB, GetOppositeDirection(directionFromA));

        if (nodeA != null && nodeB != null)
        {
            ConnectNodes(nodeA, nodeB);
        }
    }

    RoadNode FindClosestNodeToConnection(ZoneBehaviour road, ZoneBehaviour.Direction direction)
    {
        if (!roadNodes.ContainsKey(road)) return null;

        Vector3 targetPoint = road.GetRoadConnectionPoint(direction);
        RoadNode closestNode = null;
        float closestDistance = float.MaxValue;

        foreach (RoadNode node in roadNodes[road])
        {
            float distance = Vector3.Distance(node.position, targetPoint);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestNode = node;
            }
        }

        return closestNode;
    }

    ZoneBehaviour.Direction GetOppositeDirection(ZoneBehaviour.Direction dir)
    {
        switch (dir)
        {
            case ZoneBehaviour.Direction.North: return ZoneBehaviour.Direction.South;
            case ZoneBehaviour.Direction.East: return ZoneBehaviour.Direction.West;
            case ZoneBehaviour.Direction.South: return ZoneBehaviour.Direction.North;
            case ZoneBehaviour.Direction.West: return ZoneBehaviour.Direction.East;
            default: return ZoneBehaviour.Direction.North;
        }
    }

    void UpdateAllConnections()
    {
        foreach (var kvp in roadGrid)
        {
            UpdateRoadConnections(kvp.Value, kvp.Key);
        }
    }

    public List<Vector3> FindPath(Vector3 start, Vector3 end)
    {
        List<Vector3> path = new List<Vector3>();

        // Находим ближайшие ноды к началу и концу
        RoadNode startNode = FindNearestNode(start);
        RoadNode endNode = FindNearestNode(end);

        if (startNode == null || endNode == null)
        {
            Debug.LogWarning("Не удалось найти путь: отсутствуют ноды дорог");
            path.Add(start);
            path.Add(end);
            return path;
        }

        // Используем A* для поиска пути
        List<RoadNode> nodePath = FindPathAStar(startNode, endNode);

        if (nodePath == null || nodePath.Count == 0)
        {
            path.Add(start);
            path.Add(end);
            return path;
        }

        // Преобразуем ноды в точки пути
        path.Add(start);
        foreach (RoadNode node in nodePath)
        {
            path.Add(node.position);
        }
        path.Add(end);

        return OptimizePath(path);
    }

    RoadNode FindNearestNode(Vector3 position)
    {
        if (allNodes.Count == 0) return null;

        RoadNode nearestNode = null;
        float nearestDistance = float.MaxValue;

        foreach (RoadNode node in allNodes)
        {
            float distance = Vector3.Distance(position, node.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestNode = node;
            }
        }

        return nearestNode;
    }

    List<RoadNode> FindPathAStar(RoadNode start, RoadNode end)
    {
        List<RoadNode> openSet = new List<RoadNode>();
        HashSet<RoadNode> closedSet = new HashSet<RoadNode>();

        // Сбросить значения нод
        foreach (RoadNode node in allNodes)
        {
            node.gCost = float.MaxValue;
            node.hCost = Vector3.Distance(node.position, end.position);
            node.parent = null;
        }

        start.gCost = 0;
        openSet.Add(start);

        while (openSet.Count > 0)
        {
            RoadNode currentNode = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].fCost < currentNode.fCost ||
                    (openSet[i].fCost == currentNode.fCost && openSet[i].hCost < currentNode.hCost))
                {
                    currentNode = openSet[i];
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == end)
            {
                return RetracePath(start, end);
            }

            foreach (RoadNode neighbor in currentNode.connections)
            {
                if (closedSet.Contains(neighbor)) continue;

                float newMovementCostToNeighbor = currentNode.gCost +
                    Vector3.Distance(currentNode.position, neighbor.position);

                if (newMovementCostToNeighbor < neighbor.gCost || !openSet.Contains(neighbor))
                {
                    neighbor.gCost = newMovementCostToNeighbor;
                    neighbor.hCost = Vector3.Distance(neighbor.position, end.position);
                    neighbor.parent = currentNode;

                    if (!openSet.Contains(neighbor))
                        openSet.Add(neighbor);
                }
            }
        }

        return null;
    }

    List<RoadNode> RetracePath(RoadNode startNode, RoadNode endNode)
    {
        List<RoadNode> path = new List<RoadNode>();
        RoadNode currentNode = endNode;

        while (currentNode != startNode && currentNode != null)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }

        path.Reverse();
        return path;
    }

    List<Vector3> OptimizePath(List<Vector3> path)
    {
        if (path.Count <= 2) return path;

        List<Vector3> optimizedPath = new List<Vector3>();
        optimizedPath.Add(path[0]);

        for (int i = 1; i < path.Count - 1; i++)
        {
            Vector3 prevDir = (path[i] - optimizedPath[optimizedPath.Count - 1]).normalized;
            Vector3 nextDir = (path[i + 1] - path[i]).normalized;

            // Если направление сильно меняется, оставляем точку
            if (Vector3.Dot(prevDir, nextDir) < 0.95f)
            {
                optimizedPath.Add(path[i]);
            }
        }

        optimizedPath.Add(path[path.Count - 1]);
        return optimizedPath;
    }

    public Vector3 GetNearestPathPoint(Vector3 position)
    {
        RoadNode nearestNode = FindNearestNode(position);
        return nearestNode != null ? nearestNode.position : position;
    }

    public ZoneBehaviour GetNearestRoad(Vector3 position)
    {
        RoadNode nearestNode = FindNearestNode(position);
        return nearestNode != null ? nearestNode.road : null;
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying || !showNetwork) return;

        // Рисуем сеть дорог
        Gizmos.color = Color.cyan;
        foreach (var kvp in roadGrid)
        {
            if (kvp.Value == null) continue;

            Vector3 pos = kvp.Value.transform.position;
            pos.y = 0.1f;
            Gizmos.DrawWireCube(pos, Vector3.one * 0.5f);
        }

        // Рисуем ноды и соединения
        if (showNodes)
        {
            Gizmos.color = Color.yellow;
            foreach (RoadNode node in allNodes)
            {
                Gizmos.DrawSphere(node.position, 0.2f);

                Gizmos.color = Color.green;
                foreach (RoadNode connectedNode in node.connections)
                {
                    Gizmos.DrawLine(node.position, connectedNode.position);
                }
                Gizmos.color = Color.yellow;
            }
        }
    }
}