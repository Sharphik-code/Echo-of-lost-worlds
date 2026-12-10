using UnityEngine;

public class RiftManager : MonoBehaviour
{
    public static RiftManager Instance;

    public BeamSocket[] sockets;  // Все точки для балок
    public int beamsPlaced = 0;
    public GameObject unstableRift;  // Нестабильная версия
    public GameObject stableRift;    // Стабильная версия

    void Awake()
    {
        Instance = this;
        unstableRift.SetActive(true);
        stableRift.SetActive(false);
    }

    public void CheckStability()
    {
        beamsPlaced = 0;
        foreach (BeamSocket socket in sockets)
        {
            if (socket.isOccupied) beamsPlaced++;
        }

        if (beamsPlaced >= sockets.Length)
        {
            StabilizeRift();
        }
    }

    void StabilizeRift()
    {
        unstableRift.SetActive(false);
        stableRift.SetActive(true);
        Debug.Log("Разлом стабилизирован! Можно прыгать.");
    }
}