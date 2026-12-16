using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class SwingInteraction : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public Key releaseKey = Key.Space;

    [Header("Swing")]
    public float swingAcceleration = 5f;
    public float hangOffset = 1f;

    private CharacterController controller;
    private SwingRope nearbyRope;
    private SwingRope currentRope;
    private bool isSwinging;
    private bool insideRopeTrigger;
    private bool canGrab = true;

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
            if (nearbyRope != null && canGrab)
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
        {
            nearbyRope = rope;
            insideRopeTrigger = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        SwingRope rope = other.GetComponentInParent<SwingRope>();

        if (rope != null && nearbyRope == rope)
        {
            nearbyRope = null;
            insideRopeTrigger = false;
            canGrab = true;
        }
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
        releaseVelocity.y += 2f;

        isSwinging = false;
        currentRope = null;

        canGrab = !insideRopeTrigger;

        playerMovement.SetExternalControl(false);
        playerMovement.SetVelocity(releaseVelocity);
    }
}