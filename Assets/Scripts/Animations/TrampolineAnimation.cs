using UnityEngine;

public class TrampolineAnimation : MonoBehaviour
{
    public Animator animator;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            animator.SetTrigger("Bounce");
        }
    }
}