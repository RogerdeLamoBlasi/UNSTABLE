using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ObjectSelection : MonoBehaviour
{
    public ObjectPlacement objectPlacement;
    public LevelInventory levelInventory;
    public GameObject objectCardPrefab;
    public Transform objectsContainer;

    private GameObject selectedCard;

    void Start()
    {
        objectPlacement.ObjectPlaced += ConsumeSelectedCard;
        GenerateCards();
    }
    void GenerateCards()
    {
        foreach (InventoryEntry entry in levelInventory.objects)
        {
            if (entry.objectData == null)
                continue;

            for (int i = 0; i < entry.quantity; i++)
            {
                GameObject card = Instantiate(
                    objectCardPrefab,
                    objectsContainer
                );

                Image icon = card.transform.Find("ObjectIcon")
                    .GetComponent<Image>();

                TMP_Text objectName = card.transform.Find("ObjectName")
                    .GetComponent<TMP_Text>();

                icon.sprite = entry.objectData.icon;
                objectName.text = entry.objectData.objectName;

                PlaceableObject objectData = entry.objectData;

                card.GetComponent<Button>().onClick.AddListener(() =>
                {
                    selectedCard = card;
                    objectPlacement.SelectObject(objectData);
                });
            }
        }
    }

    public void ResetInventory()
    {
        objectPlacement.CancelPlacement();
        selectedCard = null;

        foreach (Transform child in objectsContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
        GenerateCards();
    }


    void ConsumeSelectedCard()
    {
        if (selectedCard != null)
        {
            Destroy(selectedCard);
            selectedCard = null;
        }
    }
}