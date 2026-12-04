using UnityEngine;
using UnityEngine.InputSystem;

public class EditorCameraController : MonoBehaviour
{
    public float speed = 10f;
    public float minX = -10f;
    public float maxX = 30f;

    void Update()
    {
        if (Keyboard.current == null)
            return;
        float movement = 0;

        if (Keyboard.current.aKey.isPressed)
            movement = -1;
        if (Keyboard.current.dKey.isPressed)
            movement = 1;

        Vector3 position = transform.position;

        position.x += movement * speed * Time.deltaTime;
        position.x = Mathf.Clamp(position.x, minX, maxX);

        transform.position = position;
    }
}
