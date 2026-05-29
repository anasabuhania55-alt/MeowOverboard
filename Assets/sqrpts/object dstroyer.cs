using UnityEngine;

public class ObjectDestroyer1 : MonoBehaviour
{
    public Camera mainCamera; // Reference to the main camera

    private void Start()
    {
        // Automatically find the main camera if not assigned
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (mainCamera == null)
        {
            Debug.LogError("Main camera is not assigned!");
            return;
        }

        // Get the bottom Y position of the camera's view
        float cameraBottomY = mainCamera.transform.position.y - (mainCamera.orthographicSize);

        // Destroy the object if it moves below the camera's view
        if (transform.position.y < cameraBottomY)
        {
            Destroy(gameObject); // Destroy the object
        }
    }
}
