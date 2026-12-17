using System.Collections.Generic;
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
    private MovingPlatform currentMovingPlatform;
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

    // Sistema de AirBlower.
    private Dictionary<AirBlower, Vector3> airBlowerSources =
        new Dictionary<AirBlower, Vector3>();

    private Vector3 airBlowerMomentum;

    public float airBlowerMaxSpeed = 24f;
    public float airBlowerMomentumDrag = 2f;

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

    // Registrar o actualizar el viento de un ventilador.
    public void SetAirBlowerWind(AirBlower source, Vector3 wind)
    {
        if (source == null)
            return;

        airBlowerSources[source] = wind;
    }

    // Eliminar un ventilador cuando el jugador sale de su corriente.
    public void RemoveAirBlowerWind(AirBlower source)
    {
        if (source != null)
            airBlowerSources.Remove(source);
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

        airBlowerMomentum = Vector3.zero;
        airBlowerSources.Clear();
    }

    void Update()
    {
        if (externalControl)
            return;

        bool grounded = controller.isGrounded;

        // Sonido de aterrizaje.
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
            // Movimiento especial del slime.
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

            // Impulso de la cuerda.
            displacement += swingMomentum * Time.deltaTime;

            swingMomentum = Vector3.Lerp(
                swingMomentum,
                Vector3.zero,
                2f * Time.deltaTime
            );

            // Viento del sistema anterior.
            displacement.x += windSpeed * Time.deltaTime;

            // Combinar las fuerzas de todos los ventiladores activos.
            Vector3 totalAirBlowerAcceleration = Vector3.zero;

            foreach (KeyValuePair<AirBlower, Vector3> source
                     in airBlowerSources)
            {
                if (source.Key != null)
                    totalAirBlowerAcceleration += source.Value;
            }

            // Acumular impulso mientras haya viento.
            if (totalAirBlowerAcceleration.sqrMagnitude > 0.001f)
            {
                airBlowerMomentum +=
                    totalAirBlowerAcceleration * Time.deltaTime;

                airBlowerMomentum = Vector3.ClampMagnitude(
                    airBlowerMomentum,
                    airBlowerMaxSpeed
                );
            }
            else
            {
                airBlowerMomentum = Vector3.zero;
            }

            // Aplicar el impulso del ventilador.
            displacement += airBlowerMomentum * Time.deltaTime;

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

        // Sonidos de pasos.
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

        // Movimiento de la plataforma móvil.
        if (currentMovingPlatform != null)
        {
            displacement += currentMovingPlatform.MovementDelta;
            currentMovingPlatform = null;
        }

        // Limitar movimiento en profundidad.
        float targetZ = Mathf.Clamp(
            transform.position.z + displacement.z,
            minZ,
            maxZ
        );

        displacement.z = targetZ - transform.position.z;

        controller.Move(displacement);

        wasGrounded = grounded;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y < 0.5f)
            return;

        MovingPlatform platform =
            hit.collider.GetComponentInParent<MovingPlatform>();

        if (platform != null)
            currentMovingPlatform = platform;
    }

}