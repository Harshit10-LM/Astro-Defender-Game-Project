using UnityEngine;

public class MeteorSpawner : MonoBehaviour
{
    [Header("Meteor Prefabs")]
    public GameObject[] meteorPrefabs;

    [Header("Spawn Settings")]
    public float minSpawnTime = 0.8f;
    public float maxSpawnTime = 2f;
    public float minX = -8f;
    public float maxX = 8f;

    [Header("Speed")]
    public float minSpeed = 2f;
    public float maxSpeed = 5f;

    [Header("Difficulty Scaling")]
    public float difficultyInterval = 15f;
    public float spawnTimeReduction = 0.05f;
    public float speedIncrease = 0.3f;

    private float nextSpawnTime = 0f;
    private float nextDifficultyTime = 0f;

    void Update()
    {
        // Increase difficulty every 15 seconds
        if (Time.time >= nextDifficultyTime)
        {
            IncreaseDifficulty();
            nextDifficultyTime = Time.time + difficultyInterval;
        }

        if (Time.time >= nextSpawnTime)
        {
            SpawnMeteor();
            nextSpawnTime = Time.time +
                Random.Range(minSpawnTime, maxSpawnTime);
        }
    }

    void SpawnMeteor()
    {
        if (meteorPrefabs.Length == 0) return;

        // Pick a random meteor type
        int randomIndex = Random.Range(0, meteorPrefabs.Length);
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, transform.position.y, 0f);

        GameObject newMeteor = Instantiate(meteorPrefabs[randomIndex],
                               spawnPos, Quaternion.identity);

        MeteorController mc = newMeteor.GetComponent<MeteorController>();
        if (mc != null)
            mc.fallSpeed = Random.Range(minSpeed, maxSpeed);
    }

    void IncreaseDifficulty()
    {
        minSpawnTime = Mathf.Max(0.3f, minSpawnTime - spawnTimeReduction);
        maxSpawnTime = Mathf.Max(0.6f, maxSpawnTime - spawnTimeReduction);
        minSpeed = Mathf.Min(9f, minSpeed + speedIncrease);
        maxSpeed = Mathf.Min(9f, maxSpeed + speedIncrease);

        Debug.Log("Difficulty increased! Max speed: " + maxSpeed);
    }
}
