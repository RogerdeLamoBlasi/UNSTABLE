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
    public float HorizontalInput => movementInput.x;
    public float rotationSpeed = 12f;

    private Animator animator;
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


    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    // Detectar el movimiento del jugador desde el Input System
    public void OnMove(InputValue value)
    {
        movementInput = value.Get<Vector2>();
    }

    // Detectar si el jugador ha presionado el botón de salto
    public void OnJump(InputValue value)
    {
        if (value.isPressed && !externalControl)
        {
            jumpPressed = true;
        }
    }

    // Impulso vertical al jugador al rebotar en la seta
    public void Bounce(float force)
    {
        velocity.y = force;
    }

    // Establecer la velocidad del viento desde el AirBlower
    public void SetWind(float speed)
    {
        windSpeed = speed;
    }

    // Permitir o deshabilitar el control del jugador desde el Input System
    public void SetExternalControl(bool value)
    {
        externalControl = value;
        if (value)
        {
            jumpPressed = false;
            jumpBufferCounter = 0;
            velocity = Vector3.zero;
        }
    }
    public void SetVelocity(Vector3 newVelocity)
    {
        velocity.y = newVelocity.y;
        swingMomentum = new Vector3(newVelocity.x, 0, newVelocity.z);
        movementInput = Vector2.zero;
    }

    // Reiniciar el movimiento del jugador
    public void ResetMovement()
    {
        movementInput = Vector2.zero;
        velocity = Vector3.zero;
        jumpPressed = false;
        coyoteCounter = 0;
        jumpBufferCounter = 0;
    }

    void Update()
    {
        // Si el jugador está bajo control externo, no procesar el movimiento
        if (externalControl)
            return;

        // Comprobar si el jugador está en el suelo para permitir saltar y coyote time
        bool grounded = controller.isGrounded;

        if (animator != null)
        {
            animator.SetFloat("Speed", movementInput.magnitude);
            animator.SetBool("Falling", !grounded && velocity.y < 0);
        }

        if (grounded)
        {
            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        if (jumpPressed)
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // Calcular la velocidad actual del jugador dependiendo si está en el aire o en el suelo
        float currentSpeed = grounded
            ? speed
            : speed * airSpeedMultiplier;

        Vector3 movement = new Vector3(
            movementInput.x,
            0,
            movementInput.y
        );

        movement = Vector3.ClampMagnitude(movement, 1);

        // Girar el modelo hacia la dirección del movimiento
        if (movement.sqrMagnitude > 0.01f && animator != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);

            animator.transform.rotation = Quaternion.Slerp(
                animator.transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Limitar la magnitud del movimiento a 1 para evitar que el jugador se mueva más rápido en diagonal
        Vector3 displacement = movement * currentSpeed * Time.deltaTime;

        displacement += swingMomentum * Time.deltaTime;

        swingMomentum = Vector3.Lerp(
            swingMomentum,
            Vector3.zero,
            2f * Time.deltaTime
        );

        displacement.x += windSpeed * Time.deltaTime;

        // Limitar el movimiento del jugador en el eje Z para que no salga del área de juego
        float targetZ = Mathf.Clamp(
            transform.position.z + displacement.z,
            minZ,
            maxZ
        );

        displacement.z = targetZ - transform.position.z;

        // Aplicar la gravedad y el salto al jugador
        if (grounded && velocity.y < 0)
        {
            velocity.y = -2;
        }

        if (jumpBufferCounter > 0 && coyoteCounter > 0)
        {
            velocity.y = jumpForce;
            jumpBufferCounter = 0;
            coyoteCounter = 0;
            if (animator != null)
                animator.SetTrigger("Jump");
        }

        // Resetear el estado del salto para que no se mantenga presionado
        jumpPressed = false;

        if (velocity.y < 0)
        {
            velocity.y += fallGravity * Time.deltaTime;
        }
        else
        {
            velocity.y += jumpGravity * Time.deltaTime;
        }

        displacement.y = velocity.y * Time.deltaTime;

        controller.Move(displacement);
    }
}
