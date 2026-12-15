using UnityEngine;

public class SwingRope : MonoBehaviour
{
    public Transform anchorPoint;
    public Transform grabPoint;
    public LineRenderer ropeVisual;
    public Transform ropeModel;
    

    [Header("Physics")]
    public float ropeLength = 4f;
    public float gravity = 20f;
    public float damping = 0.995f;
    public float startAngle = 0.5f;
    public float maxSwingAngle = 85f;

    private float angle;
    private float angularVelocity;
    private Vector3 previousGrabPosition;
    private Transform[] ropeJoints;
    private Vector3[] jointStartPositions;
    private Quaternion[] jointStartRotations;

    public Vector3 GrabPosition { get; private set; }
    public Vector3 GrabVelocity { get; private set; }

    void Start()
    {
        Transform[] allObjects = ropeModel.GetComponentsInChildren<Transform>();

        System.Collections.Generic.List<Transform> joints =
            new System.Collections.Generic.List<Transform>();

        foreach (Transform obj in allObjects)
        {
            Debug.Log("Objeto encontrado: " + obj.name);

            if (obj.name.ToLower().Contains("joint"))
            {
                joints.Add(obj);
            }
        }

        ropeJoints = joints.ToArray();
        Debug.Log("Joints encontrados: " + ropeJoints.Length);
        jointStartPositions = new Vector3[ropeJoints.Length];
        jointStartRotations = new Quaternion[ropeJoints.Length];

        for (int i = 0; i < ropeJoints.Length; i++)
        {
            jointStartPositions[i] = ropeJoints[i].localPosition;
            jointStartRotations[i] = ropeJoints[i].localRotation;
        }

        angle = startAngle;
        UpdateRope();
        previousGrabPosition = GrabPosition;
    }

    void Update()
    {
        float dt = Time.deltaTime;

        if (dt <= 0f)
            return;

        float angularAcceleration =
            -(gravity / ropeLength) * Mathf.Sin(angle);

        angularVelocity += angularAcceleration * dt;
        angularVelocity *= Mathf.Pow(damping, dt * 60f);
        angle += angularVelocity * dt;

        // Limitar el ángulo de balanceo
        float maxAngle = maxSwingAngle * Mathf.Deg2Rad;

        if (angle > maxAngle)
        {
            angle = maxAngle;
            angularVelocity = Mathf.Min(angularVelocity, 0f);
        }
        else if (angle < -maxAngle)
        {
            angle = -maxAngle;
            angularVelocity = Mathf.Max(angularVelocity, 0f);
        }

        UpdateRope();

        GrabVelocity = (GrabPosition - previousGrabPosition) / dt;
        previousGrabPosition = GrabPosition;
    }

    void UpdateRope()
    {
        Vector3 offset = new Vector3(
            Mathf.Sin(angle) * ropeLength,
            -Mathf.Cos(angle) * ropeLength,
            0f
        );

        GrabPosition = anchorPoint.position + offset;
        grabPoint.position = GrabPosition;

        ropeVisual.SetPosition(
            0,
            ropeVisual.transform.InverseTransformPoint(anchorPoint.position)
        );

        ropeVisual.SetPosition(
            1,
            ropeVisual.transform.InverseTransformPoint(GrabPosition)
        );
        UpdateRopeJoints();
    }

    // Actualizar la rotación de las partes de la cuerda para que coincidan con el ángulo actual
    void UpdateRopeJoints()
    {
        if (ropeJoints.Length < 2)
            return;

        for (int i = 0; i < ropeJoints.Length; i++)
        {
            float t = (float)i / (ropeJoints.Length - 1);
            float jointAngle = -angle * t;

            Quaternion rotation = Quaternion.Euler(
                0f,
                0f,
                jointAngle * Mathf.Rad2Deg
            );

            ropeJoints[i].localRotation =
                jointStartRotations[i] * rotation;
        }
    }

    public void AddSwingForce(float direction, float acceleration)
    {
        angularVelocity += direction * acceleration * Time.deltaTime;
    }
}