using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Player's horizontal speed
    public float jumpForce = 7f; // Player's jump force
    private Rigidbody2D rb;
    private Animator animator;
    private bool isGrounded = false; // To track if the player is touching the ground
    private bool jumpRequested = false; // Flag to detect jump input

    public ScoreManager scoreManager; // Reference to the ScoreManager script
    public AudioClip jumpSound; // Jump sound effect
    public AudioClip waterSound; // Water sound effect
    private AudioSource audioSource; // Audio source for playing sounds

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        // Check if AudioSource is attached
        if (audioSource == null)
        {
            Debug.LogError("AudioSource component is missing on the player.");
        }
    }

    private void Update()
    {
        // Horizontal movement
        float moveInput = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        // Update animator parameters
        animator.SetBool("IsWalking", moveInput != 0);

        // Flip player sprite based on movement direction
        if (moveInput > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
        else if (moveInput < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }

        // Register jump request when Space or W is pressed and the player is grounded
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && isGrounded)
        {
            jumpRequested = true; // Set the jump request flag
        }
    }

    private void FixedUpdate()
    {
        // Process jump request in FixedUpdate
        if (jumpRequested && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            PlayJumpSound(); // Play jump sound
            jumpRequested = false; // Reset jump request flag
        }
    }

    private void PlayJumpSound()
    {
        // Play the jump sound effect if the audio source and clip are set
        if (audioSource != null && jumpSound != null)
        {
            audioSource.PlayOneShot(jumpSound);
        }
        else
        {
            Debug.LogWarning("Jump sound or AudioSource is not assigned.");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Set isGrounded to true if the player lands on an object tagged "Ground"
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        // Check if the player collides with Wood
        if (collision.gameObject.CompareTag("Wood"))
        {
            IncrementScore(collision.gameObject);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        // Set isGrounded to false if the player leaves an object tagged "Ground"
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // Ensure isGrounded remains true while touching the ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player collides with Wood
        if (other.CompareTag("Wood"))
        {
            IncrementScore(other.gameObject);
        }

        // Check if the player touches Water
        if (other.CompareTag("Water"))
        {
            // Play the water sound effect if assigned
            if (audioSource != null && waterSound != null)
            {
                audioSource.PlayOneShot(waterSound);
            }

            // Save the current score before loading the new scene
            PlayerPrefs.SetInt("CurrentScore", scoreManager.CurrentScore);

            // Load the game over screen here
            LoadGameOverScreen(); // Correct method to load the game over scene
        }
    }

    private void IncrementScore(GameObject woodObject)
    {
        // Check if the object has already been scored
        Wood woodScript = woodObject.GetComponent<Wood>();
        if (woodScript != null && !woodScript.isScored)
        {
            scoreManager.AddScore(1); // Increment the score by 1
            woodScript.isScored = true; // Mark this object as scored
        }
    }

    private void LoadGameOverScreen()
    {
        // Load the game over scene
        SceneManager.LoadScene("Die panal"); // Ensure this is the correct name of your die panel scene
    }

    public void IncreaseSpeed(float amount, float duration)
    {
        StartCoroutine(TemporaryStatChange(() => moveSpeed += amount, () => moveSpeed -= amount, duration));
    }

    public void IncreaseJumpForce(float amount, float duration)
    {
        StartCoroutine(TemporaryStatChange(() => jumpForce += amount, () => jumpForce -= amount, duration));
    }

    private IEnumerator TemporaryStatChange(System.Action applyChange, System.Action revertChange, float duration)
    {
        applyChange.Invoke();
        yield return new WaitForSeconds(duration);
        revertChange.Invoke();
    }
}
