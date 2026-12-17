using System.Collections.Generic;
using UnityEngine;

public class AirBlower : MonoBehaviour
{
    public enum WindDirection
    {
        Right,
        Left
    }

    public WindDirection direction = WindDirection.Right;

    [Header("Wind Settings")]
    public float windSpeed = 6f;

    private Dictionary<PlayerMovement, HashSet<Collider>> playersInside =
        new Dictionary<PlayerMovement, HashSet<Collider>>();

    void OnTriggerEnter(Collider other)
    {
        RegisterPlayerCollider(other);
    }

    void OnTriggerStay(Collider other)
    {
        PlayerMovement player = RegisterPlayerCollider(other);

        if (player == null)
            return;

        Vector3 windDirection =
            direction == WindDirection.Right
                ? transform.right
                : -transform.right;

        player.SetAirBlowerWind(
            this,
            windDirection * windSpeed
        );
    }

    PlayerMovement RegisterPlayerCollider(Collider other)
    {
        PlayerMovement player =
            other.GetComponentInParent<PlayerMovement>();

        if (player == null)
            return null;

        if (!playersInside.ContainsKey(player))
        {
            playersInside.Add(
                player,
                new HashSet<Collider>()
            );
        }

        playersInside[player].Add(other);

        return player;
    }

    void OnTriggerExit(Collider other)
    {
        PlayerMovement player =
            other.GetComponentInParent<PlayerMovement>();

        if (player == null)
            return;

        if (!playersInside.ContainsKey(player))
            return;

        playersInside[player].Remove(other);

        if (playersInside[player].Count == 0)
        {
            playersInside.Remove(player);
            player.RemoveAirBlowerWind(this);
        }
    }

    void OnDisable()
    {
        foreach (PlayerMovement player in playersInside.Keys)
        {
            if (player != null)
                player.RemoveAirBlowerWind(this);
        }

        playersInside.Clear();
    }
}