using UnityEngine;

public class CollectibleRotation : MonoBehaviour
{
    public enum RotationAxis
    {
        X,
        Y,
        Z
    }

    public float rotationSpeed = 90f;
    public RotationAxis rotationAxis = RotationAxis.Z;

    void Update()
    {
        Vector3 axis = Vector3.zero;

        switch (rotationAxis)
        {
            case RotationAxis.X:
                axis = Vector3.right;
                break;

            case RotationAxis.Y:
                axis = Vector3.up;
                break;

            case RotationAxis.Z:
                axis = Vector3.forward;
                break;
        }

        transform.Rotate(axis * rotationSpeed * Time.deltaTime);
    }
}
