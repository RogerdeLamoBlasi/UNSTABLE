using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerSlimeCollision : MonoBehaviour
{
    private CharacterController playerController;

    private HashSet<Collider> ignoredColliders =
        new HashSet<Collider>();

    void Awake()
    {
        playerController = GetComponent<CharacterController>();
    }

    public void RegisterSlime(SlimeSurface slime)
    {
        if (slime == null || slime.solidColliders == null)
            return;

        foreach (Collider solid in slime.solidColliders)
        {
            if (solid == null || solid.isTrigger)
                continue;

            if (ignoredColliders.Add(solid))
            {
                Physics.IgnoreCollision(
                    playerController,
                    solid,
                    true
                );
            }
        }

        Debug.Log("Jugador: slime registrado.");
    }

    public void UnregisterSlime(SlimeSurface slime)
    {
        if (slime == null || slime.solidColliders == null)
            return;

        foreach (Collider solid in slime.solidColliders)
        {
            if (solid == null)
                continue;

            if (ignoredColliders.Remove(solid))
            {
                Physics.IgnoreCollision(
                    playerController,
                    solid,
                    false
                );
            }
        }
    }

    void OnDisable()
    {
        foreach (Collider solid in ignoredColliders)
        {
            if (solid != null)
            {
                Physics.IgnoreCollision(
                    playerController,
                    solid,
                    false
                );
            }
        }

        ignoredColliders.Clear();
    }
}