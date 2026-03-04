using UnityEngine;

public class BalloonSpawner : MonoBehaviour
{
    public GameObject balloonPrefab;  // assign prefab in Inspector
    public int balloonCount = 10;     // number of balloons to spawn
    public Vector3 spawnArea = new Vector3(5, 0, 5); // width (x), height (y), depth (z)

    void Start()
    {
        for (int i = 0; i < balloonCount; i++)
        {
            // Random spawn position
            Vector3 randomPos = new Vector3(
                Random.Range(-spawnArea.x, spawnArea.x),
                Random.Range(0, spawnArea.y + 1),  // spawn above ground
                Random.Range(-spawnArea.z, spawnArea.z)
            );

            // Spawn balloon
            GameObject balloon = Instantiate(balloonPrefab, randomPos, Quaternion.identity);

            // Assign random color
            Renderer rend = balloon.GetComponent<Renderer>();
            if (rend != null)
            {
                // Duplicate material to avoid changing original prefab
                rend.material = new Material(rend.material);
                rend.material.color = new Color(Random.value, Random.value, Random.value);
            }
        }
    }
}