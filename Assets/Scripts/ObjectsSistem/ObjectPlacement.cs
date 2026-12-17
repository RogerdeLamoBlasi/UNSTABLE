using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System;

public class ObjectPlacement : MonoBehaviour
{
    public Camera mainCamera;
    public LayerMask placementMask;
    public CharacterController playerController;
    public PlaceableObject selectedObject;
    public event Action ObjectPlaced;
    public event Action<PlaceableObject> ObjectDeleted;
    public float previewDistance = 10f;
    public Transform player;

    private GameObject previewObject;
    private GameObject movingObject;
    private Transform placementPoint;
    private Collider[] previewColliders;
    private Renderer[] previewRenderers;
    private bool lastValidState;
    private bool deleteMode;

    void Update()
    {
        if (Mouse.current == null || mainCamera == null)
            return;

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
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
        if (previewObject == null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame && hasHit)
            {
                PlacedObjectInfo info =
                    hit.collider.GetComponentInParent<PlacedObjectInfo>();

                if (info != null)
                {
                    if (deleteMode)
                    {
                        PlaceableObject objectData = info.objectData;
                        Destroy(info.gameObject);

                        if (objectData != null)
                        {
                            ObjectDeleted?.Invoke(objectData);
                        }
                    }
                    else
                    {
                        BeginMove(info.gameObject);
                    }
                }
            }
            return;
        }

        Vector3 targetPoint = hasHit
            ? hit.point
            : ray.GetPoint(previewDistance);

        if (hasHit && selectedObject != null &&
            selectedObject.canPlaceOnAnySurface)
        {
            previewObject.transform.rotation =
                Quaternion.FromToRotation(
                    Vector3.up,
                    hit.normal
                );
        }

        Vector3 pointOffset = placementPoint != null
            ? previewObject.transform.TransformVector(placementPoint.localPosition)
            : Vector3.zero;
        previewObject.transform.position = targetPoint - pointOffset;
        previewObject.SetActive(true);

        bool validPosition = hasHit &&
            IsValidSurface(hit) &&
            !HasOverlappingObjects(hit);

        SetPreviewAppearance(validPosition);

        if (validPosition && Mouse.current.leftButton.wasPressedThisFrame)
        {
            PlaceObject(hit);
        }
    }

    bool IsValidSurface(RaycastHit hit)
    {
        // La cuerda solo puede colocarse bajo superficies.
        if (selectedObject != null &&
            selectedObject.objectName == "Rope")
        {
            if (Vector3.Dot(hit.normal, Vector3.up) > -0.5f)
                return false;

            return true;
        }

        if (selectedObject == null ||
            !selectedObject.canPlaceOnAnySurface)
        {
            if (Vector3.Dot(hit.normal, Vector3.up) < 0.5f)
                return false;
        }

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
        foreach (Collider previewCollider in previewColliders)
        {
            if (previewCollider == null ||
                !previewCollider.enabled ||
                previewCollider.isTrigger)
                continue;

            Collider[] nearby = Physics.OverlapBox(
                previewCollider.bounds.center,
                previewCollider.bounds.extents,
                previewCollider.transform.rotation,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore
            );

            foreach (Collider other in nearby)
            {
                if (other == null ||
                    other == hit.collider ||
                    other.transform.IsChildOf(previewObject.transform))
                    continue;

                if (player != null &&
                    (other.transform == player ||
                     other.transform.IsChildOf(player)))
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
        PlacedObjectInfo parentInfo =
            hit.collider.GetComponentInParent<PlacedObjectInfo>();

        bool isAirBlower =
            (movingObject != null &&
             movingObject.GetComponentInChildren<AirBlower>(true) != null)
            ||
            (selectedObject != null &&
             selectedObject.prefab != null &&
             selectedObject.prefab.GetComponentInChildren<AirBlower>(true) != null);

        Transform parent = isAirBlower
            ? null
            : parentInfo != null
                ? parentInfo.transform
                : hit.collider.transform;

        if (movingObject != null)
        {
            movingObject.transform.SetPositionAndRotation(
                previewObject.transform.position,
                previewObject.transform.rotation
            );
            movingObject.transform.SetParent(parent, true);
            movingObject.SetActive(true);
            movingObject = null;
        }
        else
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
            info.objectData = selectedObject;
            placedObject.transform.SetParent(parent, true);

            ObjectPlaced?.Invoke();
        }

        Destroy(previewObject);
        ClearPreview();
    }


    void BeginMove(GameObject obj)
    {
        if (obj == null)
            return;

        PlacedObjectInfo info =
            obj.GetComponent<PlacedObjectInfo>();

        if (info != null)
            selectedObject = info.objectData;

        movingObject = obj;
        movingObject.SetActive(false);

        previewObject = Instantiate(movingObject);

        // Recuperar el tamaño real que tenía el objeto en la escena.
        previewObject.transform.SetParent(null, true);
        previewObject.transform.localScale = movingObject.transform.lossyScale;

        previewObject.SetActive(true);

        placementPoint = previewObject.transform.Find("PlacementPoint");
        previewColliders = previewObject.GetComponentsInChildren<Collider>();
        previewRenderers = previewObject.GetComponentsInChildren<Renderer>();
        IgnorePlayerCollisions();

        SetLayerRecursively(previewObject, 2);

        lastValidState = true;
        SetPreviewAppearance(false);
    }

    void IgnorePlayerCollision()
    {
        if (playerController == null)
            return;

        foreach (Collider previewCollider in previewColliders)
        {
            if (previewCollider != null)
            {
                Physics.IgnoreCollision(
                    previewCollider,
                    playerController,
                    true
                );
            }
        }
    }

    void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }

    void IgnorePlayerCollisions()
    {
        if (player == null || previewColliders == null)
            return;

        Collider[] playerColliders =
            player.GetComponentsInChildren<Collider>(true);

        foreach (Collider previewCollider in previewColliders)
        {
            if (previewCollider == null)
                continue;

            foreach (Collider playerCollider in playerColliders)
            {
                if (playerCollider == null)
                    continue;

                Physics.IgnoreCollision(
                    previewCollider,
                    playerCollider,
                    true
                );
            }
        }
    }

    void ClearPreview()
    {
        previewObject = null;
        placementPoint = null;
        previewColliders = null;
        previewRenderers = null;
        selectedObject = null;
    }

    public void CancelPlacement()
    {
        if (previewObject != null)
            Destroy(previewObject);

        if (movingObject != null)
        {
            movingObject.SetActive(true);
            movingObject = null;
        }

        ClearPreview();
    }

    public void SelectObject(PlaceableObject objectData)
    {
        CancelPlacement();
        selectedObject = objectData;

        if (selectedObject == null || selectedObject.prefab == null)
            return;

        previewObject = Instantiate(selectedObject.prefab);
        placementPoint = previewObject.transform.Find("PlacementPoint");
        previewColliders = previewObject.GetComponentsInChildren<Collider>();
        previewRenderers = previewObject.GetComponentsInChildren<Renderer>();
        IgnorePlayerCollision();

        SetLayerRecursively(previewObject, 2);
        lastValidState = true;
        SetPreviewAppearance(false);
    }

    public void ToggleDeleteMode()
    {
        deleteMode = !deleteMode;

        if (deleteMode)
            CancelPlacement();
    }

    public bool IsDeleteMode()
    {
        return deleteMode;
    }

    public void SetDeleteMode(bool value)
    {
        deleteMode = value;

        if (deleteMode)
            CancelPlacement();
    }
}