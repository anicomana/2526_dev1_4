using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject playerPrefab;
    private float spawnRangeX = 9;

    void Start()
    {
        SpawnEnemy();
        SpawnPlayer();
    }

    void Update()
    {
        
    }

    private Vector3 GenerateSpawnPos ()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomZ = Random.Range(-spawnRangeX, spawnRangeX);
        Vector2 randomPos = new Vector2(randomX, randomZ);
        return randomPos;
    }

    public void SpawnEnemy ()
    {
        Instantiate(enemyPrefab, GenerateSpawnPos(), enemyPrefab.transform.rotation);
    }

    public void SpawnPlayer ()
    {
        Instantiate(playerPrefab, new Vector3(0, 1, 0), playerPrefab.transform.rotation);
    }
}
