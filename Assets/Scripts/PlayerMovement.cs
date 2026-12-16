using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5;
    public float jumpForce = 12;
    public float jumpGravity = -20;
    public float fallGravity = -35;
    public float airSpeedMultiplier = 1.3f;
    public float minZ = -2.7f;
    public float maxZ = 2.7f;
    public float rotationSpeed = 12f;
    public float HorizontalInput => movementInput.x;
    public Animator animator;

    private CharacterController controller;
    private Vector2 movementInput;
    private Vector3 velocity;
    private bool jumpPressed;
    private float windSpeed;
    private float coyoteTime = 0.15f;
    private float coyoteCounter;
    private float jumpBufferTime = 0.15f;
    private float jumpBufferCounter;
    private bool externalControl;
    private Vector3 swingMomentum;

    // Sistema de agarre del slime.
    private float slimeSpeedMultiplier = 1f;
    private bool insideSlimeGrip;
    private float slimeFallSpeed = 1.5f;

    private bool insideSlime;
    private Vector3 slimeGravityDirection = Vector3.down;
    private Vector3 slimeMovementUp = Vector3.up;

    // Sistema de sonidos.
    private float footstepTimer;
    private float footstepInterval = 0.4f;
    private bool wasGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        wasGrounded = controller.isGrounded;
    }

    public void OnMove(InputValue value)
    {
        movementInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && !externalControl)
            jumpPressed = true;
    }

    public void Bounce(float force)
    {
        velocity.y = force;

        AudioManager.Instance?.PlaySFX(
            AudioManager.Instance.bounceSound
        );
    }

    public void SetWind(float speed)
    {
        windSpeed = speed;
    }

    // Activar o desactivar el agarre del slime.
    public void SetSlimeGrip(bool value)
    {
        if (value != insideSlimeGrip)
        {
            AudioManager.Instance?.PlaySFX(
                value
                    ? AudioManager.Instance.slimeEnterSound
                    : AudioManager.Instance.slimeExitSound
            );
        }

        insideSlimeGrip = value;
        slimeSpeedMultiplier = value ? 0.45f : 1f;
    }

    // Movimiento especial del slime.
    // Actualmente no se utiliza.
    public void SetSlimeMovement(bool value, Vector3 surfaceNormal)
    {
        insideSlime = value;

        if (value)
        {
            slimeGravityDirection = -surfaceNormal.normalized;
            slimeMovementUp = surfaceNormal.normalized;
            velocity = Vector3.zero;
        }
        else
        {
            slimeGravityDirection = Vector3.down;
            slimeMovementUp = Vector3.up;
            velocity = Vector3.zero;
        }
    }

    public void SetExternalControl(bool value)
    {
        externalControl = value;

        if (value)
        {
            jumpPressed = false;
            jumpBufferCounter = 0;
            velocity = Vector3.zero;
            wasGrounded = false;
        }
    }

    public void SetVelocity(Vector3 newVelocity)
    {
        velocity.y = newVelocity.y;

        swingMomentum = new Vector3(
            newVelocity.x,
            0,
            newVelocity.z
        );

        movementInput = Vector2.zero;
    }

    public void ResetMovement()
    {
        movementInput = Vector2.zero;
        velocity = Vector3.zero;
        jumpPressed = false;
        coyoteCounter = 0;
        jumpBufferCounter = 0;
        footstepTimer = 0;
    }

    void Update()
    {
        if (externalControl)
            return;

        bool grounded = controller.isGrounded;

        // Sonido de aterrizaje (solo si caes con algo de velocidad).
        if (grounded && !wasGrounded && velocity.y < -3f)
        {
            AudioManager.Instance?.PlaySFX(
                AudioManager.Instance.landSound
            );
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", movementInput.magnitude);
            animator.SetBool("Falling", !grounded && velocity.y < 0);
        }

        if (grounded)
            coyoteCounter = coyoteTime;
        else
            coyoteCounter -= Time.deltaTime;

        if (jumpPressed)
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        float currentSpeed = grounded
            ? speed
            : speed * airSpeedMultiplier;

        currentSpeed *= slimeSpeedMultiplier;

        Vector3 movement = new Vector3(
            movementInput.x,
            0,
            movementInput.y
        );

        movement = Vector3.ClampMagnitude(movement, 1);

        if (movement.sqrMagnitude > 0.01f && animator != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);

            animator.transform.rotation = Quaternion.Slerp(
                animator.transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        Vector3 displacement;

        if (insideSlime)
        {
            // Este movimiento especial permanece desactivado.
            Vector3 verticalMovement =
                slimeMovementUp * movementInput.y;

            Vector3 horizontalMovement =
                Vector3.right * movementInput.x;

            movement = horizontalMovement + verticalMovement;
            movement = Vector3.ClampMagnitude(movement, 1);

            displacement = movement * currentSpeed * Time.deltaTime;

            velocity += slimeGravityDirection *
                        fallGravity * Time.deltaTime;

            displacement += velocity * Time.deltaTime;
        }
        else
        {
            displacement = movement * currentSpeed * Time.deltaTime;

            displacement += swingMomentum * Time.deltaTime;

            swingMomentum = Vector3.Lerp(
                swingMomentum,
                Vector3.zero,
                2f * Time.deltaTime
            );

            displacement.x += windSpeed * Time.deltaTime;

            if (grounded && velocity.y < 0)
                velocity.y = -2;

            // Salto normal o salto dentro del slime.
            if (jumpBufferCounter > 0 &&
                (coyoteCounter > 0 || insideSlimeGrip))
            {
                velocity.y = jumpForce;
                jumpBufferCounter = 0;
                coyoteCounter = 0;

                AudioManager.Instance?.PlaySFX(
                    AudioManager.Instance.jumpSound,
                    1f,
                    0.05f
                );

                if (animator != null)
                    animator.SetTrigger("Jump");
            }

            // Gravedad y frenado del slime.
            if (velocity.y < 0)
            {
                if (insideSlimeGrip)
                {
                    velocity.y +=
                        fallGravity * 0.2f * Time.deltaTime;

                    velocity.y = Mathf.Max(
                        velocity.y,
                        -slimeFallSpeed
                    );
                }
                else
                {
                    velocity.y += fallGravity * Time.deltaTime;
                }
            }
            else
            {
                velocity.y += jumpGravity * Time.deltaTime;
            }

            displacement.y = velocity.y * Time.deltaTime;
        }

        if (grounded &&
            velocity.y <= 0.1f &&
            movementInput.magnitude > 0.1f)
        {
            footstepTimer -= Time.deltaTime;

            if (footstepTimer <= 0f)
            {
                AudioManager.Instance?.PlaySFX(
                    AudioManager.Instance.footstepSound,
                    0.6f,
                    0.1f
                );

                footstepTimer = footstepInterval;
            }
        }
        else
        {
            footstepTimer = 0f;
        }

        jumpPressed = false;

        float targetZ = Mathf.Clamp(
            transform.position.z + displacement.z,
            minZ,
            maxZ
        );

        displacement.z = targetZ - transform.position.z;

        controller.Move(displacement);

        wasGrounded = grounded;
    }
}