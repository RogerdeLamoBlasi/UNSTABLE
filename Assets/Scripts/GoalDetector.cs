using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalDetector : MonoBehaviour
{
    public string mainMenuScene = "MainMenu";

    private bool finished;

    void OnTriggerEnter(Collider other)
    {
        if (finished)
            return;

        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            finished = true;
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuScene);
        }
    }
}