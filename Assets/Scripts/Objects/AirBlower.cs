using UnityEngine;

public class AirBlower : MonoBehaviour
{
    public enum WindDirection
    {
        Right,
        Left
    }

    public WindDirection direction = WindDirection.Right;
    public float windSpeed = 5f;

    void OnTriggerStay(Collider other)
    {
        PlayerMovement player =
            other.GetComponentInParent<PlayerMovement>();

        if (player != null)
        {
            float force = direction == WindDirection.Right
                ? windSpeed
                : -windSpeed;

            player.SetWind(force);
        }
    }

    void OnTriggerExit(Collider other)
    {
        PlayerMovement player =
            other.GetComponentInParent<PlayerMovement>();

        if (player != null)
        {
            player.SetWind(0f);
        }
    }
}