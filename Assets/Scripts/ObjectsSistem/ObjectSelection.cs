using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ObjectSelection : MonoBehaviour
{
    public ObjectPlacement objectPlacement;
    public LevelInventory levelInventory;
    public GameObject objectCardPrefab;
    public Transform objectsContainer;
    public Button deleteButton;
    public GameModeManager gameModeManager;

    private GameObject selectedCard;
    private Color normalDeleteColor = new Color(0.65f, 0.12f, 0.15f);
    private Color activeDeleteColor = new Color(1f, 0.05f, 0.05f);

    void Start()
    {
        objectPlacement.ObjectPlaced += ConsumeSelectedCard;
        objectPlacement.ObjectDeleted += ReturnDeletedObject;

        UpdateDeleteButton();
    }

    void GenerateCards()
    {
        foreach (InventoryEntry entry in levelInventory.objects)
        {
            if (entry.objectData == null)
                continue;

            for (int i = 0; i < entry.quantity; i++)
            {
                CreateCard(entry.objectData);
            }
        }
    }

    void CreateCard(PlaceableObject objectData)
    {
        GameObject card = Instantiate(
            objectCardPrefab,
            objectsContainer
        );

        Image icon = card.transform.Find("ObjectIcon")
            .GetComponent<Image>();

        TMP_Text objectName = card.transform.Find("ObjectName")
            .GetComponent<TMP_Text>();

        icon.sprite = objectData.icon;
        objectName.text = objectData.objectName;

        card.GetComponent<Button>().onClick.AddListener(() =>
        {
            objectPlacement.SetDeleteMode(false);
            UpdateDeleteButton();

            selectedCard = card;
            objectPlacement.SelectObject(objectData);
        });
    }

    public void CollectObject(PlaceableObject objectData)
    {
        if (objectData == null)
            return;

        CreateCard(objectData);
    }

    void ReturnDeletedObject(PlaceableObject objectData)
    {
        CreateCard(objectData);
    }

    public void ToggleDeleteMode()
    {
        objectPlacement.ToggleDeleteMode();
        selectedCard = null;
        UpdateDeleteButton();
    }

    void UpdateDeleteButton()
    {
        if (deleteButton == null)
            return;
        Image image = deleteButton.targetGraphic as Image;

        if (image != null)
        {
            image.color = objectPlacement.IsDeleteMode()
                ? activeDeleteColor
                : normalDeleteColor;
        }
    }

    public void Play()
    {
        objectPlacement.CancelPlacement();
        objectPlacement.SetDeleteMode(false);
        UpdateDeleteButton();
        selectedCard = null;
        gameModeManager.SetEditorMode(false);
    }

    public void ResetInventory()
    {
        objectPlacement.CancelPlacement();
        selectedCard = null;

        foreach (Transform child in objectsContainer)
        {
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