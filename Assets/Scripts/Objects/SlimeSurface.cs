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
            FindAnyObjectByType<PlayerSlimeCollision>();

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

        // Activar el agarre al entrar el primer collider.
        if (playerColliders.Count == 1)
        {
            currentPlayer.SetSlimeGrip(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!playerColliders.Remove(other))
            return;

        // Desactivar el agarre cuando salga el último collider.
        if (playerColliders.Count == 0)
            ExitSlime();
    }

    void ExitSlime()
    {
        if (currentPlayer != null)
        {
            currentPlayer.SetSlimeGrip(false);
        }

        currentPlayer = null;
        playerColliders.Clear();
    }

    void OnDisable()
    {
        ExitSlime();
    }

    void OnDestroy()
    {
        PlayerSlimeCollision player =
            FindAnyObjectByType<PlayerSlimeCollision>();

        if (player != null)
            player.UnregisterSlime(this);
    }
}