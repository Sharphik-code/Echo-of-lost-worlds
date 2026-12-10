using UnityEngine;

public class SupportBeam : MonoBehaviour
{
    private bool isPlaced = false;

    public GameObject PickUp()
    {
        if (isPlaced) return null;

        gameObject.SetActive(false);  // "Поднимаем" (делаем невидимой)
        return gameObject;
    }

    public void Place(Vector3 position)
    {
        transform.position = position;
        gameObject.SetActive(true);
        isPlaced = true;
    }
}