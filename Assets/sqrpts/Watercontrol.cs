using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WaterManager : MonoBehaviour
{
    public float moveSpeed = 5f; // Current speed of the water
    public float originalMoveSpeed = 5f; // Original speed of the water
    public float increaseAmount = 1f; // Amount to increase the speed
    public float decreaseAmount = 1f; // Amount to decrease the speed

    // Public variables to control the timing
    public float increaseInterval = 3f; // Time interval for increasing speed
    public float decreaseInterval = 5f; // Time interval for decreasing speed

    public float startDelay = 2f; // Delay before the water starts moving
    private bool isMoving = false; // Flag to check if the water should move

    private void Start()
    {
        originalMoveSpeed = moveSpeed; // Store the original speed
        StartCoroutine(ControlWaterSpeed()); // Start the coroutine to control water speed
        Invoke(nameof(StartMovement), startDelay); // Start the movement after a delay
    }

    private void Update()
    {
        if (isMoving)
        {
            MoveWater();
        }
    }

    private void StartMovement()
    {
        isMoving = true; // Enable movement
    }

    private void MoveWater()
    {
        // Move the water object upward
        transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
    }

    private IEnumerator ControlWaterSpeed()
    {
        while (true)
        {
            // Increase the water speed every increaseInterval seconds
            yield return new WaitForSeconds(increaseInterval);
            IncreaseWaterSpeed(increaseAmount);

            // Decrease the water speed every decreaseInterval seconds
            yield return new WaitForSeconds(decreaseInterval);
            DecreaseWaterSpeed(decreaseAmount);
        }
    }

    private void IncreaseWaterSpeed(float amount)
    {
        moveSpeed += amount; // Increase the water speed
        if (moveSpeed > originalMoveSpeed) // Optional: Cap the speed
        {
            moveSpeed = originalMoveSpeed;
        }
    }

    private void DecreaseWaterSpeed(float amount)
    {
        moveSpeed -= amount; // Decrease the water speed
        if (moveSpeed < 0) // Optional: Prevent negative speed
        {
            moveSpeed = 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            RestartGame(); // Restart the game if colliding with the player
        }
    }

    private void RestartGame()
    {
        // Restart the currently active scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
