using System.Collections.Generic;
using UnityEngine;

public class SlimeSurface : MonoBehaviour
{
    [Header("Colliders sólidos del slime")]
    public Collider[] solidColliders;

    private PlayerMovement currentPlayer;
    private HashSet<Collider> playerColliders =
        new HashSet<Collider>();

    void Start()
    {
        PlayerSlimeCollision player =
            FindFirstObjectByType<PlayerSlimeCollision>();

        if (player != null)
            player.RegisterSlime(this);
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerMovement player =
            other.GetComponentInParent<PlayerMovement>();

        if (player == null)
            return;

        if (currentPlayer != null && currentPlayer != player)
            return;

        currentPlayer = player;

        // Registrar cada collider una sola vez.
        if (!playerColliders.Add(other))
            return;

        if (playerColliders.Count == 1)
        {
            currentPlayer.SetSlimeSlow(true);
            //currentPlayer.SetSlimeMovement(true, transform.up);

            Debug.Log("SLIME: Jugador dentro.");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!playerColliders.Remove(other))
            return;

        if (playerColliders.Count == 0)
            ExitSlime();
    }

    void ExitSlime()
    {
        if (currentPlayer != null)
        {
            currentPlayer.SetSlimeSlow(false);
            //currentPlayer.SetSlimeMovement(false, Vector3.up);
        }

        currentPlayer = null;
        playerColliders.Clear();

        Debug.Log("SLIME: Jugador fuera.");
    }

    void OnDisable()
    {
        ExitSlime();
    }

    void OnDestroy()
    {
        PlayerSlimeCollision player =
            FindFirstObjectByType<PlayerSlimeCollision>();

        if (player != null)
            player.UnregisterSlime(this);
    }
}