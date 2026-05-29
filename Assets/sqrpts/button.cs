using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections; // Add this for IEnumerator and coroutines

public class LoadSceneWithSound : MonoBehaviour
{
    public Button loadSceneButton; // Assign your button in the inspector
    public string sceneName; // The name of the scene to load
    public AudioClip loadSound; // The sound to play before loading the scene
    private AudioSource audioSource;

    private void Start()
    {
        // Get or add an AudioSource component
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        // Assign the button click event
        loadSceneButton.onClick.AddListener(OnLoadSceneButtonClicked);
    }

    private void OnLoadSceneButtonClicked()
    {
        // Play the sound
        audioSource.clip = loadSound;
        audioSource.Play();

        // Start coroutine to load the scene after the sound finishes
        StartCoroutine(LoadSceneAfterSound());
    }

    private IEnumerator LoadSceneAfterSound()
    {
        // Wait until the sound finishes
        yield return new WaitForSeconds(audioSource.clip.length);

        // Load the scene
        SceneManager.LoadScene(sceneName);
    }
}
