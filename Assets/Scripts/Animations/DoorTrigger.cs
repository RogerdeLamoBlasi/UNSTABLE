using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    public Animator doorAnimator;

    private bool opened;

    void OnTriggerEnter(Collider other)
    {
        if (opened)
            return;

        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            opened = true;
            doorAnimator.SetTrigger("Open");
        }
    }
}