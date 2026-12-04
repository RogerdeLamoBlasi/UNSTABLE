using UnityEngine;

public class ObjectSelection : MonoBehaviour
{
    public ObjectPlacement objectPlacement;
    public PlaceableObject[] availableObjects;

    public void SelectObject(int index)
    {
        if (index < 0 || index >= availableObjects.Length)
            return;

        objectPlacement.SelectObject(availableObjects[index]);
    }
}
