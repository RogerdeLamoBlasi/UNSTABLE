using UnityEngine;

[CreateAssetMenu(fileName = "New Placeable Object", menuName = "UNSTABLE/Placeable Object")]
public class PlaceableObject : ScriptableObject
{
    public string objectName;
    public GameObject prefab;
    public Sprite icon;
    [Header("Placement")]
    public bool canSupportObjects = true;
    public bool canPlaceOnAnySurface = false;
}
