using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // Reference to the player's transform
    public Vector3 offset;   // Offset from the player's position
    public float smoothSpeed = 0.125f; // Speed of the camera's smooth movement
    public float fixedZPosition = -10f; // Fixed Z position for the camera

    private void LateUpdate()
    {
        if (player == null)
        {
            Debug.LogError("Player is not assigned!");
            return;
        }

        // Calculate the desired position with the offset
        Vector3 desiredPosition = player.position + offset;

        // Set the Z position to a fixed value
        desiredPosition.z = fixedZPosition;

        // Smoothly interpolate between the current position and the desired position
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Update the camera's position
        transform.position = smoothedPosition;
    }
}
