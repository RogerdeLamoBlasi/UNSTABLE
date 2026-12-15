using UnityEngine;

public class CollectibleObject : MonoBehaviour
{
    public PlaceableObject objectData;

    void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();

        if (player != null)
        {
            ObjectSelection inventory = FindFirstObjectByType<ObjectSelection>();

            if (inventory != null)
            {
                inventory.CollectObject(objectData);
                Destroy(gameObject);
            }
        }
    }
}