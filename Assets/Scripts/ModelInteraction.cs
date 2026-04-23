using UnityEngine;
using UnityEngine.EventSystems;

public class ModelInteraction : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 2.0f; // Increased speed for testing

    void Update()
    {
        // Mobile Touch
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            // Don't check UI via EventSystem for now to test if rotation is blocked by it
            if (touch.phase == TouchPhase.Moved)
            {
                RotateModel(touch.deltaPosition);
            }
        }
        // Mouse
        else if (Input.GetMouseButton(0))
        {
            Vector2 mouseDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
            RotateModel(mouseDelta * 5f);
        }
    }

    void RotateModel(Vector2 delta)
    {
        // Rotate around World Y and Right axes
        transform.Rotate(Vector3.up, -delta.x * rotationSpeed, Space.World);
        transform.Rotate(Vector3.right, delta.y * rotationSpeed, Space.World);
        Debug.Log("Rotating by: " + delta);
    }
}
