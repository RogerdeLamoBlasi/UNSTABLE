
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject returnToEditorButton;
    public GameModeManager gameModeManager;
    public ObjectPlacement objectPlacement;
    public ObjectSelection objectSelection;
    public GameObject player;
    public PlayerMovement playerMovement;
    public Transform playerSpawnPoint;
    public string mainMenuScene = "MainMenu";

    void Start()
    {
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (pauseMenu.activeSelf)
                ContinueGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;

        returnToEditorButton.SetActive(
            !gameModeManager.IsEditorMode
        );

        pauseMenu.SetActive(true);
    }

    public void ContinueGame()
    {
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
    }

    public void RestartLevel()
    {
        if (gameModeManager.IsEditorMode)
        {
            objectPlacement.CancelPlacement();

            PlacedObjectInfo[] placedObjects =
                FindObjectsByType<PlacedObjectInfo>();

            foreach (PlacedObjectInfo info in placedObjects)
            {
                Destroy(info.gameObject);
            }

            objectSelection.ResetInventory();
        }
        else
        {
            CharacterController controller =
                player.GetComponent<CharacterController>();

            if (controller != null)
                controller.enabled = false;

            player.transform.SetPositionAndRotation(
                playerSpawnPoint.position,
                playerSpawnPoint.rotation
            );

            if (controller != null)
                controller.enabled = true;

            playerMovement.ResetMovement();
        }
        ContinueGame();
    }

    public void ReturnToEditor()
    {
        gameModeManager.SetEditorMode(true);
        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        player.transform.SetPositionAndRotation(
            playerSpawnPoint.position,
            playerSpawnPoint.rotation
        );

        if (controller != null)
            controller.enabled = true;

        playerMovement.ResetMovement();
        ContinueGame();
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
