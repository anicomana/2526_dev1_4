using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject playerPrefab;
    public GameObject powerupPrefab;

    private PlayerController playerController;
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
        for (int i = 0; i < 3; i++)
        {
            Instantiate(enemyPrefab, GenerateSpawnPos(), enemyPrefab.transform.rotation);

        }

        SpawnPowerup();

    }

    public void SpawnPlayer()
    {
        Instantiate(playerPrefab, new Vector3(0, 1, 0), playerPrefab.transform.rotation);
        Instantiate(powerupPrefab, new Vector3(0, 1, 0), powerupPrefab.transform.rotation);
        playerController.powerupIndicator.SetActive(false);
    }

    public void SpawnPowerup()
    {
        Instantiate(powerupPrefab, GenerateSpawnPos(), powerupPrefab.transform.rotation);
    }
}
