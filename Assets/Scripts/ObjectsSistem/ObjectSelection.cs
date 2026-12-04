using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ObjectSelection : MonoBehaviour
{
    public ObjectPlacement objectPlacement;
    public LevelInventory levelInventory;
    public GameObject objectCardPrefab;
    public Transform objectsContainer;

    private List<PlaceableObject> availableObjects = new List<PlaceableObject>();

    void Start()
    {
        GenerateCards();
    }

    void GenerateCards()
    {
        foreach (InventoryEntry entry in levelInventory.objects)
        {
            for (int i = 0; i < entry.quantity; i++)
            {
                GameObject card = Instantiate(objectCardPrefab, objectsContainer);

                Image icon = card.transform.Find("ObjectIcon").GetComponent<Image>();
                TMP_Text objectName = card.transform.Find("ObjectName").GetComponent<TMP_Text>();

                icon.sprite = entry.objectData.icon;
                objectName.text = entry.objectData.objectName;

                PlaceableObject objectData = entry.objectData;

                card.GetComponent<Button>().onClick.AddListener(() =>
                {
                    objectPlacement.SelectObject(objectData);
                });

                availableObjects.Add(objectData);
            }
        }
    }
}
