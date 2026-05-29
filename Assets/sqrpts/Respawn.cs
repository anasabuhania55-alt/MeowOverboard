using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StairSpawner : MonoBehaviour
{
    public GameObject objectToSpawn; // The object prefab to spawn
    public float spawnInterval = 1f; // Time between spawns
    public float spawnAreaWidth = 10f; // Width of the spawn area
    public float heightIncrement = 1f; // Height increment for each new object
    public float objectWidth = 1f; // Object width to prevent overlap

    private float currentHeight = 0f; // Track the current height of the spawn
    private bool spawnOnLeft = true; // Flag to alternate left/right spawning

    private void Start()
    {
        // Start the spawning coroutine
        StartCoroutine(SpawnObjects());
    }

    private IEnumerator SpawnObjects()
    {
        while (true)
        {
            // Spawn a new object
            SpawnObject();

            // Wait for the spawn interval
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnObject()
    {
        // Determine the X position based on the spawnOnLeft flag
        float spawnX = spawnOnLeft ? -spawnAreaWidth / 2 : spawnAreaWidth / 2;
        spawnOnLeft = !spawnOnLeft; // Alternate the side for the next spawn

        // Define the spawn position
        Vector3 spawnPosition = new Vector3(spawnX, currentHeight, 0);

        // Instantiate the object
        GameObject spawnedObject = Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);

        // Attach the ObjectDestroyer script to the spawned object
        ObjectDestroyer1 destroyer = spawnedObject.AddComponent<ObjectDestroyer1>();

        // Increment the height for the next spawn
        currentHeight += heightIncrement;
    }
}

// ObjectDestroyer script to destroy objects when they go out of the camera's view

