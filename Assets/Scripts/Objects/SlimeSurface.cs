using UnityEngine;

public class SlimeSurface : MonoBehaviour
{
    [Header("Colliders")]
    public Collider solidCollider;

    private PlayerMovement currentPlayer;
    private CharacterController playerController;

    void OnTriggerEnter(Collider other)
    {
        PlayerMovement player =
            other.GetComponentInParent<PlayerMovement>();

        if (player == null || currentPlayer != null)
            return;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller == null)
            return;

        currentPlayer = player;
        playerController = controller;

        // Permitir que el jugador atraviese el slime.
        if (solidCollider != null)
        {
            Physics.IgnoreCollision(
                solidCollider,
                playerController,
                true
            );
        }

        // Activar el movimiento especial.
        currentPlayer.SetSlimeSlow(true);
        currentPlayer.SetSlimeMovement(true, transform.up);

        Debug.Log("Jugador ha entrado en el slime");
    }

    void OnTriggerExit(Collider other)
    {
        PlayerMovement player =
            other.GetComponentInParent<PlayerMovement>();

        if (player == null || player != currentPlayer)
            return;

        ExitSlime();
    }

    void ExitSlime()
    {
        if (solidCollider != null && playerController != null)
        {
            Physics.IgnoreCollision(
                solidCollider,
                playerController,
                false
            );
        }

        if (currentPlayer != null)
        {
            currentPlayer.SetSlimeSlow(false);
            currentPlayer.SetSlimeMovement(false, Vector3.up);
        }

        currentPlayer = null;
        playerController = null;

        Debug.Log("Jugador ha salido del slime");
    }

    void OnDisable()
    {
        if (currentPlayer != null)
            ExitSlime();
    }
}