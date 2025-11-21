using UnityEngine;

public class GameManager : MonoBehaviour
{
    private SpawnManager spawnManager;
    private PlayerController playerController;
    private Enemy enemy;
    void Start()
    {
         spawnManager = GetComponent<SpawnManager>();
         playerController = GetComponent<PlayerController>();
         enemy = GetComponent<Enemy>();
    }

    void Update()
    {
        if (playerController != null && !playerController.isAlive)
        {
            spawnManager.SpawnPlayer();
            Debug.Log("Player is dead. Restarting game...");
        }

        if (enemy != null && !enemy.isAlive)
        {
            spawnManager.SpawnEnemy();
            Debug.Log("Enemy is dead. Spawning new enemy...");
        }
    }
}
