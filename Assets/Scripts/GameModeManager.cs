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
    public bool IsEditorMode => editorMode;

    private bool editorMode;


    public void ToggleMode()
    {
        SetEditorMode(!editorMode);
    }

    public void SetEditorMode(bool value)
    {
        if (editorMode == value)
            return;

        editorMode = value;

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

    void Start()
    {
        SetEditorMode(true);
    }
}
