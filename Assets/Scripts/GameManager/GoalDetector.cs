
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalDetector : MonoBehaviour
{
    public string nextScene = "MainMenu";

    private bool finished;

    void OnTriggerEnter(Collider other)
    {
        if (finished)
            return;

        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            finished = true;
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextScene);
        }
    }
}
