
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MovingPlatform : MonoBehaviour
{
    public Vector3 movementDistance = new Vector3(5, 0, 0);
    public float speed = 2;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private Vector3 previousPosition;

    public Vector3 MovementDelta { get; private set; }

    void Start()
    {
        startPosition = transform.position;
        targetPosition = startPosition + movementDistance;
        previousPosition = transform.position;
    }

    void Update()
    {
        previousPosition = transform.position;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        MovementDelta = transform.position - previousPosition;

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            targetPosition = targetPosition == startPosition
                ? startPosition + movementDistance
                : startPosition;
        }
    }
}
