using UnityEngine;

public class SwingRope : MonoBehaviour
{
    public Transform anchorPoint;
    public Transform grabPoint;
    public LineRenderer ropeVisual;

    [Header("Physics")]
    public float ropeLength = 4f;
    public float gravity = 20f;
    public float damping = 0.995f;
    public float startAngle = 0.5f;

    private float angle;
    private float angularVelocity;
    private Vector3 previousGrabPosition;

    public Vector3 GrabPosition { get; private set; }
    public Vector3 GrabVelocity { get; private set; }

    void Start()
    {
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
        angularVelocity += direction * acceleration * Time.deltaTime;
    }
}