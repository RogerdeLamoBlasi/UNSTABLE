using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System;

public class ObjectPlacement : MonoBehaviour
{
    public Camera mainCamera;
    public LayerMask placementMask;
    public PlaceableObject selectedObject;
    public event Action ObjectPlaced;

    private GameObject previewObject;
    private Transform placementPoint;

    void Update()
    {
        if (previewObject == null || Mouse.current == null || mainCamera == null)
            return;

        Ray ray = mainCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f,
            placementMask, QueryTriggerInteraction.Ignore))
        {
            previewObject.SetActive(true);

            Vector3 pointOffset = placementPoint != null
                ? previewObject.transform.TransformVector(placementPoint.localPosition)
                : Vector3.zero;

            previewObject.transform.position = hit.point - pointOffset;

            bool pointerOverUI = EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject();

            if (!pointerOverUI && Mouse.current.leftButton.wasPressedThisFrame)
            {
                Instantiate(
                    selectedObject.prefab,
                    previewObject.transform.position,
                    previewObject.transform.rotation
                );

                Destroy(previewObject);
                previewObject = null;
                placementPoint = null;
                selectedObject = null;

                ObjectPlaced?.Invoke();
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

        previewObject = null;
        placementPoint = null;
        selectedObject = objectData;

        if (selectedObject == null || selectedObject.prefab == null)
            return;

        previewObject = Instantiate(selectedObject.prefab);

        placementPoint = previewObject.transform.Find("PlacementPoint");
    }
}