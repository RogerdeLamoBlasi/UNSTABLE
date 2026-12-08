using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class GameModeManager : MonoBehaviour
{
    public CinemachineCamera playerCamera;
    public CinemachineCamera editorCamera;
    public PlayerMovement playerMovement;
    public PlayerInput playerInput;
    public GameObject editorCanvas;
    public ObjectPlacement objectPlacement;

    private bool editorMode;


void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.tabKey.wasPressedThisFrame)
        {
            ToggleMode();
        }
    }

    void ToggleMode()
    {
        editorMode = !editorMode;

        if (!editorMode)
        {
            objectPlacement.CancelPlacement();
        }

        playerCamera.enabled = !editorMode;
        editorCamera.enabled = editorMode;
        playerMovement.enabled = !editorMode;
        playerInput.enabled = !editorMode;

        editorCanvas.SetActive(editorMode);
    }
}
