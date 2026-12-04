using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventoryEntry
{
    public PlaceableObject objectData;
    public int quantity;
}

[CreateAssetMenu(fileName = "New Level Inventory", menuName = "UNSTABLE/Level Inventory")]
public class LevelInventory : ScriptableObject
{
    public List<InventoryEntry> objects = new List<InventoryEntry>();
}
