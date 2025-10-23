using System.Collections;
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Powerup Settings")]
    public GameObject powerUpPrefab;
    public Transform[] spawnPoints;

    [Header("Timing Settings")]
    public float minSpawnTime = 5f;
    public float maxSpawnTime = 15f;

    private void Start()
    {
        StartCoroutine(SpawnPowerups());
    }

    private IEnumerator SpawnPowerups()
    {
        while (true)
        {
            float spawnTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(spawnTime);

            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

            Instantiate(powerUpPrefab, spawnPoint.position, Quaternion.identity);
        }
    }
}