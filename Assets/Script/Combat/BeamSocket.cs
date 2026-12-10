using UnityEngine;

public class BeamSocket : MonoBehaviour
{
    public bool isOccupied = false;

    public void PlaceBeam(GameObject beam)
    {
        if (isOccupied) return;

        beam.GetComponent<SupportBeam>().Place(transform.position);
        isOccupied = true;

        // Проверка, все ли точки заполнены (стабилизация разлома)
        RiftManager.Instance.CheckStability();
    }
}