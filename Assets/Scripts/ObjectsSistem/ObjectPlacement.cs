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
    public float previewDistance = 10f;

    private GameObject previewObject;
    private Transform placementPoint;
    private Collider[] previewColliders;
    private Renderer[] previewRenderers;
    private bool lastValidState;



    void Update()
    {
        if (previewObject == null || Mouse.current == null || mainCamera == null)
            return;

        Ray ray = mainCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        bool hasHit = Physics.Raycast(
            ray,
            out RaycastHit hit,
            1000f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        Vector3 targetPoint = hasHit
            ? hit.point
            : ray.GetPoint(previewDistance);

        Vector3 pointOffset = placementPoint != null
            ? previewObject.transform.TransformVector(placementPoint.localPosition)
            : Vector3.zero;

        previewObject.transform.position = targetPoint - pointOffset;
        previewObject.SetActive(true);

        bool pointerOverUI = EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject();

        bool validPosition = hasHit &&
            IsValidSurface(hit) &&
            !pointerOverUI &&
            !HasOverlappingObjects(hit);

        SetPreviewAppearance(validPosition);

        if (validPosition && Mouse.current.leftButton.wasPressedThisFrame)
        {
            PlaceObject(hit);
        }
    }

    bool IsValidSurface(RaycastHit hit)
    {
        if (Vector3.Dot(hit.normal, Vector3.up) < 0.5f)
            return false;

        Transform current = hit.collider.transform;

        while (current != null)
        {
            if ((placementMask.value & (1 << current.gameObject.layer)) != 0)
                return true;

            current = current.parent;
        }

        PlacedObjectInfo info =
            hit.collider.GetComponentInParent<PlacedObjectInfo>();

        return info != null && info.canSupportObjects;
    }

    bool HasOverlappingObjects(RaycastHit hit)
    {
        PlacedObjectInfo supportInfo =
            hit.collider.GetComponentInParent<PlacedObjectInfo>();

        foreach (Collider previewCollider in previewColliders)
        {
            if (previewCollider == null || !previewCollider.enabled ||
                previewCollider.isTrigger)
                continue;

            Collider[] nearby = Physics.OverlapBox(
                previewCollider.bounds.center,
                previewCollider.bounds.extents,
                Quaternion.identity,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore
            );

            foreach (Collider other in nearby)
            {
                if (other == null)
                    continue;

                if (other == hit.collider)
                    continue;

                if (supportInfo != null &&
                    (other.transform == supportInfo.transform ||
                     other.transform.IsChildOf(supportInfo.transform)))
                    continue;

                if (Physics.ComputePenetration(
                    previewCollider,
                    previewCollider.transform.position,
                    previewCollider.transform.rotation,
                    other,
                    other.transform.position,
                    other.transform.rotation,
                    out _,
                    out float penetration))
                {
                    if (penetration > 0.001f)
                        return true;
                }
            }
        }

        return false;
    }

    void SetPreviewAppearance(bool valid)
    {
        if (lastValidState == valid)
            return;

        lastValidState = valid;

        foreach (Renderer renderer in previewRenderers)
        {
            if (renderer == null)
                continue;

            if (valid)
            {
                renderer.SetPropertyBlock(null);
            }
            else
            {
                MaterialPropertyBlock block = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(block);

                block.SetColor("_BaseColor", Color.red);
                block.SetColor("_Color", Color.red);

                renderer.SetPropertyBlock(block);
            }
        }
    }

    void PlaceObject(RaycastHit hit)
    {
        GameObject placedObject = Instantiate(
            selectedObject.prefab,
            previewObject.transform.position,
            previewObject.transform.rotation
        );

        PlacedObjectInfo info =
            placedObject.GetComponent<PlacedObjectInfo>();

        if (info == null)
            info = placedObject.AddComponent<PlacedObjectInfo>();

        info.canSupportObjects = selectedObject.canSupportObjects;

        PlacedObjectInfo parentInfo =
            hit.collider.GetComponentInParent<PlacedObjectInfo>();

        Transform parent = parentInfo != null
            ? parentInfo.transform
            : hit.collider.transform;

        placedObject.transform.SetParent(parent, true);

        Destroy(previewObject);

        previewObject = null;
        placementPoint = null;
        previewColliders = null;
        previewRenderers = null;
        selectedObject = null;

        ObjectPlaced?.Invoke();
    }

    void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;

        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }
    public void CancelPlacement()
    {
        if (previewObject != null)
            Destroy(previewObject);

        previewObject = null;
        placementPoint = null;
        previewColliders = null;
        previewRenderers = null;
        selectedObject = null;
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

        previewColliders = previewObject.GetComponentsInChildren<Collider>();
        previewRenderers = previewObject.GetComponentsInChildren<Renderer>();

        SetLayerRecursively(previewObject, 2);

        lastValidState = true;
        SetPreviewAppearance(false);
    }
}