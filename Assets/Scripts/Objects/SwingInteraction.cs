using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class SwingInteraction : MonoBehaviour
{
    public PlayerMovement playerMovement;

    [Header("Controls")]
    public Key grabKey = Key.E;
    public Key releaseKey = Key.Space;

    [Header("Swing")]
    public float swingAcceleration = 5f;
    public float hangOffset = 1f;

    private CharacterController controller;
    private SwingRope nearbyRope;
    private SwingRope currentRope;
    private bool isSwinging;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (!isSwinging)
        {
            if (nearbyRope != null &&
                Keyboard.current[grabKey].wasPressedThisFrame)
            {
                StartSwing(nearbyRope);
            }

            return;
        }
        if (Keyboard.current[releaseKey].wasPressedThisFrame)
        {
            StopSwing();
            return;
        }

        float direction = playerMovement.HorizontalInput;

        currentRope.AddSwingForce(
            direction,
            swingAcceleration
        );

        Vector3 targetPosition =
            currentRope.GrabPosition -
            Vector3.up * hangOffset;

        Vector3 displacement = targetPosition - transform.position;

        controller.Move(displacement);
    }

    void OnTriggerEnter(Collider other)
    {
        SwingRope rope = other.GetComponentInParent<SwingRope>();

        if (rope != null)
            nearbyRope = rope;
    }

    void OnTriggerExit(Collider other)
    {
        SwingRope rope = other.GetComponentInParent<SwingRope>();

        if (rope != null && nearbyRope == rope)
            nearbyRope = null;
    }

    void StartSwing(SwingRope rope)
    {
        currentRope = rope;
        isSwinging = true;

        playerMovement.SetExternalControl(true);
    }

    void StopSwing()
    {
        Vector3 releaseVelocity = currentRope.GrabVelocity;

        isSwinging = false;
        currentRope = null;

        playerMovement.SetExternalControl(false);
        playerMovement.SetVelocity(releaseVelocity);
    }
}