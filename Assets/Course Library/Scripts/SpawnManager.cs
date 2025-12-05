using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject playerPrefab;
    public GameObject powerupPrefab;
    public int enemyCount = 3;

    private float spawnRangeX = 9;

    void Start()
    {
        SpawnEnemyWave();
        SpawnPlayer();
    }

    void Update()
    {
        
    }

    private Vector3 GenerateSpawnPos ()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomZ = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 randomPos = new Vector3(randomX, 0.1f, randomZ);
        return randomPos;
    }

    public void SpawnEnemyWave()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            Instantiate(enemyPrefab, GenerateSpawnPos(), enemyPrefab.transform.rotation);

        }

        SpawnPowerup();

    }

    public void SpawnPlayer()
    {
        Instantiate(playerPrefab, new Vector3(0, 1, 0), playerPrefab.transform.rotation);
    }

    public void SpawnPowerup()
    {
        Instantiate(powerupPrefab, GenerateSpawnPos(), powerupPrefab.transform.rotation);
    }
}
