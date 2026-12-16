using UnityEngine;

public class SwingRope : MonoBehaviour
{
    public Transform anchorPoint;
    public Transform grabPoint;
    public LineRenderer ropeVisual;

    [Header("Physics")]
    public float ropeLength = 4f;
    public float gravity = 20f;
    public float damping = 0.999f;
    public float startAngle = 0.5f;
    public float maxSwingAngle = 85f;

    [Header("Swing Control")]
    public float swingAcceleration = 18f;
    public float maxAngularVelocity = 5f;
    public float edgeResistance = 2f;

    private float angle;
    private float angularVelocity;
    private Vector3 previousGrabPosition;

    public Vector3 GrabPosition { get; private set; }
    public Vector3 GrabVelocity { get; private set; }

    void Start()
    {
        angle = startAngle;

        ropeVisual.positionCount = 2;

        UpdateRope();
        previousGrabPosition = GrabPosition;
    }

    void Update()
    {
        float dt = Time.deltaTime;

        if (dt <= 0f)
            return;

        // Gravedad natural del péndulo.
        float angularAcceleration =
            -(gravity / ropeLength) * Mathf.Sin(angle);

        angularVelocity += angularAcceleration * dt;

        // Rozamiento muy ligero.
        angularVelocity *= Mathf.Pow(damping, dt * 60f);

        // Limitar suavemente la velocidad cerca de los extremos.
        float maxAngle = maxSwingAngle * Mathf.Deg2Rad;
        float angleRatio = Mathf.Abs(angle) / maxAngle;

        if (angleRatio > 0.85f)
        {
            float edgeFactor = Mathf.InverseLerp(
                1f,
                0.85f,
                angleRatio
            );

            angularVelocity *= Mathf.Lerp(
                1f - edgeResistance * 0.01f,
                1f,
                edgeFactor
            );
        }

        angle += angularVelocity * dt;

        // Límite de seguridad.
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
    }

    public void AddSwingForce(float direction, float acceleration)
    {
        if (Mathf.Abs(direction) < 0.01f)
            return;

        float maxAngle = maxSwingAngle * Mathf.Deg2Rad;

        // Reducir el control solo muy cerca de los extremos.
        float edgeFactor = Mathf.InverseLerp(
            maxAngle,
            maxAngle * 0.75f,
            Mathf.Abs(angle)
        );

        edgeFactor = Mathf.Clamp01(edgeFactor);

        // Aplicar impulso.
        float force = acceleration * edgeFactor;

        angularVelocity += direction * force * Time.deltaTime;

        // Evitar velocidades descontroladas.
        angularVelocity = Mathf.Clamp(
            angularVelocity,
            -maxAngularVelocity,
            maxAngularVelocity
        );
    }
}