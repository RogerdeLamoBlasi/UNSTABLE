using UnityEngine;

public class FallDetector : MonoBehaviour
{
    public PauseManager pauseManager;

    private bool restarting;

    void OnTriggerEnter(Collider other)
    {
        if (restarting)
            return;

        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            restarting = true;
            pauseManager.RestartLevel();
            restarting = false;
        }
    }
}