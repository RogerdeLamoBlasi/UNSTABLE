using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectPlacement : MonoBehaviour
{
    public Camera mainCamera;
    public LayerMask placementMask;
    public PlaceableObject selectedObject;

    private GameObject previewObject;

    void Start()
    {
        if (selectedObject != null)
            SelectObject(selectedObject);
    }

    void Update()
    {
        if (previewObject == null || Mouse.current == null)
            return;

        Ray ray = mainCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f,
            placementMask, QueryTriggerInteraction.Ignore))
        {
            previewObject.SetActive(true);
            previewObject.transform.position = hit.point;

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Instantiate(
                    selectedObject.prefab,
                    previewObject.transform.position,
                    previewObject.transform.rotation
                );
            }
        }
        else
        {
            previewObject.SetActive(false);
        }
    }

    public void SelectObject(PlaceableObject objectData)
    {
        if (previewObject != null)
            Destroy(previewObject);

        selectedObject = objectData;

        if (selectedObject == null || selectedObject.prefab == null)
            return;

        previewObject = Instantiate(selectedObject.prefab);
    }
}
